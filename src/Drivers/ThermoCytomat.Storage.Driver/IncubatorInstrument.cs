using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Drivers;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Storages;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.StorageBaseDrvier;
using BioFoundry.StorageBaseDrvier.Processes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Data;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Security.Policy;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;
using StorageManager = BioFoundry.StorageBaseDrvier.StorageManager;
using UniversalStorageInstrument = BioFoundry.StorageBaseDrvier.UniversalStorageInstrument;

namespace ThermoCytomat.Storage.Driver
{
	[Export(typeof(Instrument))]
	public class IncubatorInstrument : UniversalStorageInstrument
	{ 
		public static object ContentLocker { get; set; } = new object(); 
        private IncubatorDriver Driver;
		 
        public const string IconImageUri = "pack://application:,,,/ThermoCytomat.Storage.Driver;component/Images/Icon.png";
		 
        public new const string TopDownImageUri = "pack://application:,,,/ThermoCytomat.Storage.Driver;component/Images/Top.png";
		 
        private ProgramManager ProgramManagerPrivate;

        public override bool StopIsRequested
		{
			get
			{
				return base.StopIsRequested;
			}
			set
			{
				base.StopIsRequested = value;
				if (value && this.Driver != null)
				{
					this.Driver.Stop();
				}
			}
		}
		 
		public override bool PauseHasBeenRequested
		{
			get
			{
				return base.PauseHasBeenRequested;
			}
			set
			{
				base.PauseHasBeenRequested = value;
				if (this.Driver != null)
				{
					this.Driver.Pause(value);
				}
			}
		}
		 
		public bool BarcodeSearch
		{
			get
			{
				return base.Parameters.GetOrDefault<bool>("Barcode Search", false);
			}
		}
		 
		public int BarcodeOffset
		{
			get
			{
				return base.Parameters.GetOrDefault<int>("Barcode Offset", 200);
			}
		}
		 
		public bool UseOffset
		{
			get
			{
				return base.Parameters.GetOrDefault<bool>("Use Offset", false);
			}
		}
		 
		[XmlIgnore]
		public new ProgramManager ProgramManager
		{
			get
			{
				if (this.ProgramManagerPrivate == null)
				{
					this.ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
				}
				return this.ProgramManagerPrivate;
			}
		}
		 
		public IncubatorInstrument()
		{
			base.Name = "Storage";
			base.Manufacturer = "Thermo";
			this.TrySetPropertyIfExists<string>("DefaultInstanceName", "Incubator");
			this.TrySetPropertyIfExists<bool>("ImplementsStreamlinedProcessTiming", true);
			base.Description = "Storage driver supporting all standard Liconic storage options, including open and temperature controlled devices.";
			base.ImageLocation = IconImageUri;
			base.TopDownImage = "pack://application:,,,/ThermoCytomat.Storage.Driver;component/Images/STX220SA Left-TopDown.png";
			base.HeithInMillimeters = 889.0;
			base.WidthInMillimeters = 737.0;
			base.MinimumSupportedBioFoundryVersion = "1.0.0";
			base.Category = BioFoundry.Base.Common.InstrumentCategory.Storage;
			base.IsLinkable = true;
			base.Documentation = new InstrumentDocumentation
			{
				Connection = "The incubator must be connected to the computer running BioFoundry (or the BioFoundry Remote Client) via a serial cable. If the incubator has an internal barcode scanner, the BioFoundry computer must connect to the incubator's barcode scanner port using a separate serial cable.",
				Installation = "For automated installation, use the 'Update' feature from within BioFoundry in the 'About' window. To manually install the driver, copy the following file(s) to the 'C:\\Program Files (x86)\\BioFoundry\\Drivers' folder:  \r\n```\r\nThermoCytomat.Storage.Driver.dll  \r\nBioSero.GreenButtonGo.Storage.dll   \r\n```\r\nOmit the '(x86)' in the destination folder on 32-bit operating systems. If the file was downloaded from the Internet, it may be necessary to unblock the file. First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or uncheck the 'Unblock' button if it exists.\r\n\r\nNote: A .startupconfig file can be created and configured to send commands to the instrument on initialization. Please contact Biosero for more information if this needed.",
				Introduction = string.Concat(new string[]
				{
					"The ",
					base.Manufacturer,
					" ",
					base.Name,
					" driver provides an interface to the ",
					base.Manufacturer,
					" ",
					base.Name,
					" for BioFoundry."
				}),
				RequiredHardware = base.Manufacturer + " " + base.Name + " and a null-modem serial cable. An additional serial cable may be needed for control of the internal barcode scanner.",
				Supporting3rdPartySoftware = "No software required, though it is often beneficial to have the Liconic StoreX software that comes with the incubator installed on the computer running BioFoundry (or the BioFoundry Remote Client). The StoreX software has issues connecting to COM ports higher than 10, so it is recommended that the Liconic be connected to a lower COM port."
			};
			//base.Configurations.Add(new InstrumentConfiguration
			//{
			//	Name = "STX440 L",
			//	ImageUrl = "pack://application:,,,/ThermoCytomat.Storage.Driver;component/Images/STX220SA Left-TopDown.png",
			//	WidthInMilliMeters = 737d,
			//	HeightInMilliMeters = 889.0
			//});
		
			base.SelectedConfiguration = base.Configurations.FirstOrDefault<InstrumentConfiguration>();
			base.StorageConfigurations = new ObservableCollection<StorageConfiguration>
			{
				new StorageConfiguration("Storage Configuration 1", 9, 0)
			};
			if (base.SelectedStorageConfiguration == null && base.StorageConfigurations != null && base.StorageConfigurations.Count > 0)
			{
				base.SelectedStorageConfiguration = base.StorageConfigurations.FirstOrDefault<StorageConfiguration>();
			}
			base.Processes = new ObservableCollection<InstrumentProcess>
			{
				new AutomatedStorageGetPlateFromHotelProcess
				{
					Instrument = this,
					ImageSource = base.ImageLocation
				},
				new AutomatedStoragePutPlateInHotelProcess
				{
					Instrument = this,
					ImageSource = base.ImageLocation
				},
				new EditHotelsProcess
				{
					Instrument = this,
					ImageSource = base.ImageLocation
				},
				new AutomatedStorageIncubateProcess
				{
					Instrument = this,
					ImageSource = base.ImageLocation
				},
				new AutomatedStorageHoldProcess
				{
					Instrument = this,
					ImageSource = base.ImageLocation
				}
			};
			base.Parameters.Variables.Add(new StringVariable("COM Port", SerialPort.GetPortNames().FirstOrDefault<string>())
			{
				Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
				HelpText = "The COM Port that the incubator is connected to. Note: Requires null modem cable."
			});
			base.Parameters.Variables.Add(new StringVariable("Barcode COM Port", string.Empty)
			{
				Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
				HelpText = "The COM Port that the barcode reader is connected to."
			});
			base.Parameters.Variables.Add(new BooleanVariable("Barcode Search", false)
			{
				HelpText = "If set to \"True\", the barcode reader performs an additional, more thorough scan (moving slightly up and down) when a scan attempt results in an error."
			});
			//base.Parameters.Variables.Add(new BooleanVariable("Use Offset", false)
			//{
			//	HelpText = "If set to \"True\", the barcode reader is able to scan barcodes at a height that is offset relative to the height of each shelf that it scans for barcodes."
			//});
			//base.Parameters.Variables.Add(new NumberVariable("Barcode Offset", true, -2147483648.0, 2147483647.0, 200.0)
			//{
			//	HelpText = "The offset height of the barcode reader for scanning barcodes."
			//});
			base.Parameters.Variables.Add(new BooleanVariable("Use Plate Presence Sensor", true)
			{
				HelpText = "If to \"True\", the 'Cassette Plate Presence Sensor' is used to detect if a plate is present prior to reading a barcode, and the read is skipped for that location if a barcode is not present."
			});
			this.Commands = new List<InstrumentCommand>
            {   
				new InstrumentCommand
                {
                    Name = "Initialize",
                    ImageLocation = IconImageUri,
                    HelpText = "initializes the Rotation Storage.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Timeout (sec)", true, 1.0, 100, 50.0)
                            {
                                HelpText = "The time in seconds to wait before timing out if the command doesn't complete."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                          this.Driver.InitializeMachine(p.GetValue<int>("Timeout (sec)") );
                        return   Parameters.Empty();
                    }
                },
                new InstrumentCommand
				{
					Name = "Reset",
					ImageLocation = IconImageUri,
                    HelpText = "Resets and then re-initializes the incubator.",
					
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Result")
                            {
                                HelpText = " Delete error bit and error code"
                            }
                        }
                    },
                    Action = delegate(Parameters p)
					{
						string resStr=    this.Driver.Reset();
                        return  new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("Result", resStr)
                            }
                        };
                    }
				},
			
				//Get Plate
				new InstrumentCommand
				{
					Name = "Get Plate",
					ImageLocation = IconImageUri,
                    HelpText = "Retrieves the selected plate from the storage.",
					DescriptionBuilder = (Parameters ip, Parameters op) => string.Concat(new string[]
					{
						base.InstanceName,
						" - Get Plate ",
                        ip.Get("Hotel Name").BaseValue,
                        ", ",
						ip.Get("Shelf").BaseValue
					}),
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
                            new StringVariable("Hotel Name", "Hotel 1")
                            {
                                HelpText = "The Stacker containing the plate to pull from the incubator."
                            },
                            new NumberVariable("Shelf", true, 1.0, 100.0, 1.0)
							{
								HelpText = "The shelf containing the plate to pull from the incubator."
							},
							new BooleanVariable("Read Barcode")
							{
								HelpText = "If set to \"True\", the incubator will scan the barcode on the plate before removing it and return the barcode value."
							},
							new BooleanVariable("Exit On Plate Ready", false)
							{
								HelpText = "If set to \"True\", will wait for the 'Plate-Ready Flag' instead of the 'Ready Flag' while waiting for commands to complete."
							}, 							
							new BooleanVariable("Ignore Sensor", false)
							{
								HelpText = "If set to \"True\", the plate presence sensor will be ignored. This can be used if there is an issue with the sensor picking up certain plates until the sensor an be moved or adjusted, but is not recommended for production use as it will ignore a potential error scenario."
							}
						}
					},
					OutputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Barcode")
							{
								HelpText = "The barcode value of the plate that has been designated to be removed from the incubator. This value will return empty if the \"Read Barcode\" input parameter is set to \"False\"."
							}
						}
					},
					Action = delegate(Parameters p)
					{
						string text = string.Empty;
						string tempBarcode = string.Empty;
						bool isIgnoreSensor = p.GetOrDefault<bool>("Ignore Sensor", false);
						try
						{  
                            string hotelName = p.GetValue<string>("Hotel Name");
                            int shelf = p.GetValue<int>("Shelf");
							ShelfRow shelfRow = base.StorageManager.AllShelves.FirstOrDefault((ShelfRow s) => s.Hotel == hotelName && s.Shelf == shelf); 
							if (shelfRow == null)
							{
								throw new ArgumentException($"Could not find a stacker which stacker name={hotelName} and shelf num={shelf}" );
							}
							 
                            int hotel_Physical_Position = shelfRow.Hotel_Physical_Position;
                            if (!(base.SelectedStorageConfiguration.PlateSources.FirstOrDefault((PlateSource c) => c.Name == hotelName) is RandomAccessHotel))
                            {
                                throw new ArgumentException("Could not find a storage configuration that contains a hotel named " + hotelName);
                            }
							 
                             int shelfNum=shelf +StorageManager.AllShelves.Where(t=>t.Hotel_Physical_Position<hotel_Physical_Position)?.Count() ?? 0;

							bool isReadBarcode = p.GetValue<bool>("Read Barcode");
							bool isExitOnPlateReady = p.GetOrDefault<bool>("Exit On Plate Ready", false);
						
							if (isReadBarcode)
							{
								tempBarcode = shelfRow.Barcode;
								if (string.IsNullOrEmpty(tempBarcode))
								{
									tempBarcode = shelfRow.Previous_Barcode;
								}
							}
							text = this.Driver.GetPlate(string.Format("{0:D3}", shelfNum), isReadBarcode, isExitOnPlateReady, tempBarcode, isIgnoreSensor);
							string empty = string.Empty;
							shelfRow.Barcode = string.Empty;
							if (string.IsNullOrEmpty(text) && isReadBarcode)
							{
								throw new InvalidOperationException(string.Concat(new string[]
								{
									base.InstanceName,
									" got a blank barcode from content manager when it tried to log a get operation on hotel ",
									shelfRow.Hotel,
									" shelf ",
									shelf.ToString()
								}));
							}
							if (!string.IsNullOrEmpty(empty))
							{
								this.SetGetTime(empty);
							}
						}
						catch (Exception ex)
						{
							throw new InstrumentException(this, ex.Message, ex);
						}
						return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new StringVariable("Barcode", text)
							}
						};
					},
					SimulatedAction = delegate(Parameters p)
					{
						string text = string.Empty;
						try
                        {
                            string hotelName = p.GetValue<string>("Hotel Name");
                            int shelf = p.GetValue<int>("Shelf"); 
                            ShelfRow shelfRow = base.StorageManager.AllShelves.FirstOrDefault((ShelfRow s) => s.Hotel == hotelName && s.Shelf == shelf);
                            if (shelfRow == null)
                            {
                                throw new ArgumentException($"Could not find a stacker which Shelf which stack name={hotelName} and shelf num={shelf}" );
                            }
							 
							if (!(base.SelectedStorageConfiguration.PlateSources.FirstOrDefault((PlateSource c) => c.Name == hotelName) is RandomAccessHotel))
							{
								throw new ArgumentException("Could not find a storage configuration that contains a stacker named " + hotelName);
							}
							text = shelfRow.Barcode;
							string empty = string.Empty;
							shelfRow.Barcode = string.Empty;
							if (!string.IsNullOrEmpty(empty))
							{
								this.SetGetTime(empty);
							}
						}
						catch (Exception ex)
						{
							throw new InstrumentException(this, ex.Message, ex);
						}
						return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new StringVariable("Barcode", text)
							}
						};
					}
				},
				//Load Plate
				new InstrumentCommand
				{
					Name = "Load Plate",
					ImageLocation =IconImageUri,
					HelpText = "Loads the plate on the transfer nest into the incubator at the selected location.",
					DescriptionBuilder = ((Parameters ip, Parameters op) => string.Concat(new string[]
					{
						base.InstanceName,
						" - Load Plate ",
                        ip.Get("Hotel Name").BaseValue,
                        ", ",
						ip.Get("Shelf").BaseValue
					})),
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Hotel Name", "Hotel 1")
                            {
								HelpText = "The hotel (referred to as a \"stack\" in the thermo documentation) containing the plate to pull from the incubator."
							},
							new NumberVariable("Shelf", true, 1.0, 51, 1.0)
							{
								HelpText = "The shelf to place the plate on."
							},
							new StringVariable("Barcode")
							{
								HelpText = "Optional - The barcode of the plate to load."
							},
							new BooleanVariable("Read Barcode")
							{
								HelpText = "If set to \"True\", the incubator will scan the barcode on the plate being loaded and update the incubator contents using the new barcode value."
							},
							new BooleanVariable("Ignore Sensor", false)
							{
								HelpText = "If set to \"True\", the plate presence sensor will be ignored. This can be used if there is an issue with the sensor picking up certain plates until the sensor can be moved or adjusted, but is not recommended for production use as it will ignore a potential error scenario."
							}
						}
					},
					OutputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Barcode")
							{
								HelpText = "The barcode of the plate being loaded into the incubator."
							}
						}
					},
					Action = delegate(Parameters p)
					{ 
						bool isIgnoreSensor = p.GetOrDefault<bool>("Ignore Sensor", false);
						int shelf = 0;
						string hotelName=string.Empty ;
                        string barCode = p.GetValue<string>("Barcode");
						try
                        {
                            hotelName = p.GetValue<string>("Hotel Name");
                            shelf = p.GetValue<int>("Shelf");
							ShelfRow shelfRow = base.StorageManager.AllShelves.FirstOrDefault((ShelfRow s) => s.Hotel == hotelName && s.Shelf == shelf);

							if (shelfRow == null)
							{
                                  throw new ArgumentException($"Could not find a stacker which Shelf which stack name={hotelName} and shelf num={shelf}" );
                            }
							 
                             hotelName=shelfRow.Hotel;
							RandomAccessHotel randomAccessHotel = base.SelectedStorageConfiguration.PlateSources.FirstOrDefault((PlateSource c) => c.Name == hotelName) as RandomAccessHotel;
							if (randomAccessHotel == null)
							{
								throw new ArgumentException("Could not find a storage configuration that contains a hotel named " + hotelName);
							}


                            int hotel_Physical_Position = shelfRow.Hotel_Physical_Position;
                             int shelfNum=shelf +StorageManager.AllShelves.Where(t=>t.Hotel_Physical_Position<hotel_Physical_Position)?.Count() ?? 0; 
                            bool isReadBarcode = p.GetValue<bool>("Read Barcode");
                            string text2= this.Driver.LoadPlate(string.Format("{0:D3}", shelfNum), isReadBarcode, isIgnoreSensor);
							if (isReadBarcode)
							{
								shelfRow.Barcode = text2;
                                barCode = text2;
							}
							else if (!string.IsNullOrEmpty(barCode))
							{
								shelfRow.Barcode = barCode;
							}
							else
							{
                                barCode = shelfRow.Barcode;
							}
						}
						catch (Exception ex)
						{
							throw new InstrumentException(this, string.Concat(new string[]
							{
								"Loading ",
                                barCode,
                                " to hotel ",
								hotelName,
								" shelf ",
								shelf.ToString(),
								Environment.NewLine,
								ex.Message
							}), ex);
						}
						return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new StringVariable("Barcode")
								{
									BaseValue = barCode
                                }
							}
						};
					},
					SimulatedAction = delegate(Parameters p)
					{
						string barcode = p.GetValue<string>("Barcode");
						try
                        {
                            string hotelName = p.GetValue<string>("Hotel Name");
                            int shelf = p.GetValue<int>("Shelf");
							ShelfRow shelfRow = base.StorageManager.AllShelves.FirstOrDefault((ShelfRow s) => s.Hotel == hotelName && s.Shelf == shelf);
							if (shelfRow == null)
                            {
                                  throw new ArgumentException($"Could not find a stacker which Shelf which stack name={hotelName} and shelf num={shelf}" );
                            }
							if (!string.IsNullOrEmpty(barcode))
							{
								shelfRow.Barcode = barcode;
							}
							else
							{
                                barcode = shelfRow.Barcode;
							}
						}
						catch (Exception ex)
						{
							throw new InstrumentException(this, ex.Message, ex);
						}
						return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new StringVariable("Barcode")
								{
									BaseValue = barcode
                                }
							}
						};
					}
				},
		
				//Put Plate On Transfer
				new InstrumentCommand
                {
                    Name = "Put Plate On Transfer Nest",
                    ImageLocation =IconImageUri,
                    HelpText = "Plate a plate on transfer Nest when the shovel have plate.",

                   Action = delegate(Parameters p)
                    { 
                        try
                        { 
                             this.Driver.GetPlateFromTransferStation();
                        }
                        catch (Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return Parameters.Empty();
                    }
                },

				//Get Plate from Transfer Nest to wait postion
				new InstrumentCommand
                {
                    Name = "Get Plate From Transfer Nest",
                    ImageLocation =IconImageUri,
                    HelpText = "Get a plate from transfer Nest to wait postion.",

                   Action = delegate(Parameters p)
                    {
                        try
                        {
                             this.Driver.PlacePlateOnTransferStation();
                        }
                        catch (Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return Parameters.Empty();
                    }
                },

				//Find In Hotel By Barcode Or Zone
				new InstrumentCommand 
				{
					Name = "Find In Hotel By Barcode Or Zone",
					HelpText = "Find an available plate by barcode or by zone.",
					ImageLocation =IconImageUri,
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Barcode")
							{
								HelpText = "The barcode of the plate to find."
							},
							new StringVariable("Zone")
							{
								HelpText = "The zone in which to find the plate."
							},
							new BooleanVariable("Perform Get", true)
							{
								HelpText = "Whether or not to get the plate."
							},
							new BooleanVariable("Read Barcode", false)
							{
								HelpText = "Whether or not to read the plate's barcode."
							}
						}
					},
					OutputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Hotel Name")
							{
								HelpText = "The name of the hotel where the plate was found."
							},
							new NumberVariable("Shelf", true)
							{
								HelpText = "The shelf where the plate was found."
							},
							new StringVariable("Labware")
							{
								HelpText = "The labware of the plate that was found."
							},
							new StringVariable("Barcode")
							{
								HelpText = "The barcode of the plate that was found."
							}
						}
					},
					IsSimulatable = false,
					Action = delegate(Parameters p)
					{
						string barcode = p.GetValue<string>("Barcode");
						string zone = p.GetValue<string>("Zone");
						if (string.IsNullOrWhiteSpace(zone))
						{
							zone =BioFoundry.StorageBaseDrvier. StorageManager.GetAllHotelZonesWithPlates(this, false).FirstOrDefault<string>() ?? "";
						}
						bool flag = false;
						ShelfRow shelfRow;
						if (string.IsNullOrWhiteSpace(barcode))
						{
							if (string.IsNullOrWhiteSpace(zone))
							{
								throw new InvalidOperationException(base.InstanceName + " - Find in hotel by barcode or zone had a blank barcode and zone; one must be entered");
							}
							shelfRow = base.StorageManager.AllShelves.Where(delegate(ShelfRow shelf)
							{
								if (!string.IsNullOrWhiteSpace(shelf.Barcode))
								{
									IEnumerable<string> source = shelf.Zone.Trim().Split(",".ToArray<char>(), StringSplitOptions.RemoveEmptyEntries);
									var zones=zone.Trim().Split(",".ToArray<char>(), StringSplitOptions.RemoveEmptyEntries);

                                    Func<string, bool> predicate= (string s) =>zones .Any((string z) => z == s);
                                    if (source.Any(predicate) && !shelf.Has_Been_Run)
									{
										return string.IsNullOrWhiteSpace(shelf.Placed_By_Process);
									}
								}
								return false;
							}).FirstOrDefault<ShelfRow>();
                
                            if (shelfRow == null)
							{
								throw new InvalidOperationException(string.Concat(new string[]
								{
									"Find In Hotel By Barcode Or Zone could not find a shelf from which to get a plate. Barcode: ",
									barcode,
									". Zone: ",
									zone,
									"."
								}));
							}
							barcode = shelfRow.Barcode;
							flag = true;
						}
						else
						{
							shelfRow = (from shelf in base.StorageManager.AllShelves
							where shelf.Barcode.Trim() == barcode.Trim()
							select shelf).FirstOrDefault<ShelfRow>();
						}
						if (string.IsNullOrWhiteSpace(barcode))
						{
							throw new InvalidOperationException("Storage - Find in Hotel by Barcode or Zone - returned a blank barcode after finding the shelf");
						}
						if (shelfRow == null)
						{
							throw new InvalidOperationException(string.Concat(new string[]
							{
								"Storage could not find a shelf with Zone: '",
								zone,
								"' Barcode: '",
								barcode,
								"'"
							}));
						}
						shelfRow.Previous_Barcode = shelfRow.Barcode;
						shelfRow.Barcode = string.Empty;
						zone = shelfRow.Zone;
						if (flag)
						{
							this.SetGetTime(zone);
						}
						string text = shelfRow.Labware;
						if (string.IsNullOrWhiteSpace(text) || text == "NULL")
						{
							VariableBase variableBase = (from v in this.ProgramManager.CurrentProgram.Variables
							where v.Name == "Current Labware"
							select v).FirstOrDefault<VariableBase>();
							if (variableBase != null)
							{
								text = variableBase.BaseValue;
							}
						}
						bool is_Lidded = shelfRow.Is_Lidded;
						bool is_Sealed = shelfRow.Is_Sealed;
						base.StorageManager.UpdateCurrentRunTableByBarcode(barcode, new string[]
						{
							"IS_SEALED",
							"IS_LIDDED",
							"OWNS_LID"
						}, new string[]
						{
							is_Sealed.ToString(),
							is_Lidded.ToString(),
							is_Lidded.ToString()
						});
						this.CalculateNextEventTimeForInputThrottle();
						return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new StringVariable("Barcode")
								{
									BaseValue = barcode
								},
								new NumberVariable("Shelf")
								{
									BaseValue = shelfRow.Shelf.ToString()
								},
								new StringVariable("Labware")
								{
									BaseValue = text
								},
								new StringVariable("Hotel Name")
								{
									BaseValue = shelfRow.Hotel
								}
							}
						};
					}
				},

				//Lift Below
                new InstrumentCommand
                {
                    Name = "Lift Below",
                    ImageLocation = IconImageUri,
                    HelpText = " Lower height motor below storage location ###.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
							new NumberVariable("Hotel", true, 1.0, 9d, 1.0), 
							new NumberVariable("Shelf", true, 1.0, 30, 1.0) 
                        }
                    },
					 
                    Action = delegate(Parameters p)
                    {
						try
						{
                             int hotel = p.GetValue<int>("Hotel");
                            int shelf = p.GetValue<int>("Shelf");
							ShelfRow shelfRow = base.StorageManager.AllShelves.FirstOrDefault((ShelfRow s) => s.Hotel_Physical_Position == hotel && s.Shelf == shelf);
							if (shelfRow == null)
							{
								throw new ArgumentException($"Could not find a stacker which stacker num={hotel} and shelf num={shelf}" );
							}
							string hotelName=shelfRow.Hotel;
							int hotel_Physical_Position = shelfRow.Hotel_Physical_Position;
							if (!(base.SelectedStorageConfiguration.PlateSources.FirstOrDefault((PlateSource c) => c.Name == hotelName) is RandomAccessHotel))
							{
								throw new ArgumentException("Could not find a storage configuration that contains a hotel named " + hotelName);
							}

							 int shelfNum=shelf +StorageManager.AllShelves.Where(t=>t.Hotel_Physical_Position<hotel_Physical_Position)?.Count() ?? 0;
							 this.Driver.GoLowerHeightMotorBelowStorageLocation(shelfNum);

                        }
                        catch (Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }

                        return Parameters.Empty();
                    }
                },
                
				//Lift Raise
				new InstrumentCommand
                {
                    Name = "Lift Raise",
                    ImageLocation = IconImageUri,
                    HelpText = "Raise height motor above storage location ###.",
                      InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Hotel", true, 1.0, 9d, 1.0),
                            new NumberVariable("Shelf", true, 1.0, 30, 1.0)
                        }
                    },

                    Action = delegate(Parameters p)
                    {
                        try
                        {
                             int hotel = p.GetValue<int>("Hotel");
                            int shelf = p.GetValue<int>("Shelf");
                            ShelfRow shelfRow = base.StorageManager.AllShelves.FirstOrDefault((ShelfRow s) => s.Hotel_Physical_Position == hotel && s.Shelf == shelf);
                            if (shelfRow == null)
                            {
                                throw new ArgumentException($"Could not find a stacker which stacker num={hotel} and shelf num={shelf}" );
                            }
                            string hotelName=shelfRow.Hotel;
                            int hotel_Physical_Position = shelfRow.Hotel_Physical_Position;
                            if (!(base.SelectedStorageConfiguration.PlateSources.FirstOrDefault((PlateSource c) => c.Name == hotelName) is RandomAccessHotel))
                            {
                                throw new ArgumentException("Could not find a storage configuration that contains a hotel named " + hotelName);
                            }

                             int shelfNum=shelf +StorageManager.AllShelves.Where(t=>t.Hotel_Physical_Position<hotel_Physical_Position)?.Count() ?? 0;
                             this.Driver.GoRaiseHeightMotorAboveStorageLocation(shelfNum);

                        }
                        catch (Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }

                        return Parameters.Empty();
                    }
                },



				//Register Plate In Hotel
				new InstrumentCommand
				{
					Name = "Register Plate In Hotel",
					HelpText = "Attempts to finds an empty location in the hotel and registers the plate in that location.",
					ImageLocation =IconImageUri,
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Barcode")
							{
								HelpText = "The barcode of the plate to register."
							},
							new StringVariable("Zone")
							{
								HelpText = "The zone to register the plate into."
							},
							new StringVariable("Labware", "{Current Labware}")
							{
								HelpText = "The labware type of the plate.  Leave blank to skip updating the labware."
							},
							new BooleanVariable("Prefer Original Location", true)
							{
								HelpText = "If true, places plate in zone but in original spot if available. If false, places in first available shelf in zone."
							}
						}
					},
					OutputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Hotel Name")
							{
								HelpText = "The name of the hotel that was found."
							},
							new NumberVariable("Shelf", true)
							{
								HelpText = "The shelf that was found."
							}
						}
					},
					IsSimulatable = false,
					Action = delegate(Parameters p)
					{
						string str = base.InstanceName + "Register Plate In Hotel";
						string orDefault = p.GetOrDefault<string>("Barcode", string.Empty);
						if (string.IsNullOrWhiteSpace(orDefault))
						{
							throw new InvalidOperationException(str + " was submitted a blank barcode");
						}
						bool orDefault2 = p.GetOrDefault<bool>("Prefer Original Location", true);
						var ss= "Plate On " + base.InstanceName; 
                        string orDefault3 = p.GetOrDefault<string>("Zone", string.Empty);
						string name = Process.FindCurrentInstrumentProcess().Name;
						string name2 = Process.FindCurrentPlateProcess().Name;
						string name3 = Process.FindCurrentWorkcellProcess().Name;
						string placed_By_Process = string.Concat(new string[]
						{
							name3,
							".",
							name2,
							".",
							name
						});
						ShelfRow shelfToLoad = base.GetShelfToLoad(orDefault3, orDefault, orDefault2);
						shelfToLoad.Has_Been_Run = true;
						shelfToLoad.Barcode = orDefault;
						shelfToLoad.Placed_By_Process = placed_By_Process;
						string orDefault4 = p.GetOrDefault<string>("Labware", string.Empty);
						string currentRunTableName = base.StorageManager.GetCurrentRunTableName();
						if (base.RuntimeDataManager.ContainsTable(currentRunTableName))
						{
							RunTableRow runTableRowForCurrentProcess = base.StorageManager.GetRunTableRowForCurrentProcess(orDefault);
							shelfToLoad.Is_Sealed = runTableRowForCurrentProcess.IsSealed;
							shelfToLoad.Is_Lidded = runTableRowForCurrentProcess.IsLidded;
							if (string.IsNullOrEmpty(orDefault4))
							{
								shelfToLoad.Labware = runTableRowForCurrentProcess.LabwareType;
							}
						}
						if (!string.IsNullOrEmpty(orDefault4))
						{
							shelfToLoad.Labware = orDefault4;
						}
						return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new StringVariable("Hotel Name")
								{
									BaseValue = shelfToLoad.Hotel
								},
								new NumberVariable("Shelf")
								{
									BaseValue = shelfToLoad.Shelf.ToString()
								}
							}
						};
					}
				},
			
				//Dequeue Barcode From Table
				new InstrumentCommand
				{
					Name = "Dequeue Barcode From Table",
					HelpText = "Finds a plate and removes it from the storage datatable.",
					ImageLocation =IconImageUri,
					DescriptionBuilder = ((Parameters ip, Parameters op) => base.InstanceName + " - Dequeue Barcode from Table " + ip.Get("Table Name").BaseValue),
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Table Name")
							{
								HelpText = "Name of the table from which to dequeue the barcode."
							},
							new BooleanVariable("Any Available", true)
							{
								HelpText = "Depreciated, left for backwards compatibility."
							},
							new StringVariable("No Plate Strategy", WorklistResponseStrategy.Wait.ToString())
							{
								HelpText = "Strategy of how to handle no plate found.",
								Options = new ObservableCollection<string>
								{
									WorklistResponseStrategy.Error.ToString(),
									WorklistResponseStrategy.Reshuffle.ToString(),
									WorklistResponseStrategy.NextAvailable.ToString()
								},
								ConstrainToOptions = true
							},
							new StringVariable("Current Batch")
							{
								HelpText = "Constrain results to this batch."
							}
						}
					},
					OutputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Barcode")
							{
								HelpText = "The barcode of the plate found."
							},
							new StringVariable("Data")
							{
								HelpText = "The data from the data column for the plate."
							},
							new StringVariable("Batch")
							{
								HelpText = "The batch from the batch column for the plate."
							}
						}
					},
					IsSimulatable = false,
					Action = delegate(Parameters p)
					{
					     string deq=	base.InstanceName + " Dequeue Barcode From Table";
						string empty = string.Empty;
						string orDefault = p.GetOrDefault<string>("Current Batch", string.Empty);
						string value = p.GetValue<string>("Table Name");
						string value2 = p.GetValue<string>("No Plate Strategy");
						WorklistResponseStrategy responseStrategy = WorklistResponseStrategy.Wait;
						if (!Enum.TryParse<WorklistResponseStrategy>(value2, out responseStrategy))
						{
							throw new InvalidOperationException("Dequeue Barcode could not parse a value for the 'No plate strategy'");
						}
						bool flag = true;
						if (!this.AnyQueuedBarcodesReady(responseStrategy, value, true, out empty, out flag, orDefault))
						{
							throw new InvalidOperationException("Dequeue Barcode found no ready plate in the worklist");
						}
						if (!flag)
						{
							throw new InvalidOperationException("Dequeue Barcode could not find a suitable plate according to the 'No plate strategy' that was present in storage");
						}
						TimePointWorklistItem timePointWorklistItem = base.StorageManager.DeQueueBarcode(value, empty, orDefault);
						CompletedTimePointWorklistItem fromWorklistItem = CompletedTimePointWorklistItem.GetFromWorklistItem(timePointWorklistItem, Clock.Get().Now);
						base.StorageManager.RecordCompletedWorklistItem(fromWorklistItem);
						return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new StringVariable("Barcode")
								{
									BaseValue = empty
								},
								new StringVariable("Data")
								{
									BaseValue = timePointWorklistItem.Data
								},
								new StringVariable("Batch")
								{
									BaseValue = timePointWorklistItem.Batch
								}
							}
						};
					}
				},
				
				//"Find In Incubation
				new InstrumentCommand
				{
					Name = "Find In Incubation",
					HelpText = "Finds a plate in incubation.",
					ImageLocation =IconImageUri,
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Zone")
							{
								HelpText = "The zone in which to find the plate."
							}
						}
					},
					OutputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Hotel Name")
							{
								HelpText = "The name of the hotel where the incubating plate was found."
							},
							new NumberVariable("Shelf")
							{
								HelpText = "The name of the shelf where the incubating plate was found."
							},
							new StringVariable("Labware")
							{
								HelpText = "The labware of the incubating plate."
							},
							new StringVariable("Barcode")
							{
								HelpText = "The barcode of the incubating plate."
							}
						}
					},
					IsSimulatable = false,
					Action = delegate(Parameters p)
					{
						ShelfRow shelfRow;
						TimeSpan timeSpan;
						InstrumentProcess instrumentProcess;
						string text;
						UniversalIncubateProcess.FindMostOverdueIncubateShelf(p.GetValue<string>("Zone"), out shelfRow, out timeSpan, out instrumentProcess, out text, null);
						if (shelfRow == null)
						{
							throw new InvalidOperationException(base.InstanceName + " could not find a finished incubating plate");
						}
						shelfRow.Previous_Barcode = shelfRow.Barcode;
						shelfRow.Barcode = string.Empty;
						string text2 = shelfRow.Labware;
						if (string.IsNullOrWhiteSpace(text2) || text2 == "NULL")
						{
							VariableBase variableBase = (from v in this.ProgramManager.CurrentProgram.Variables
							where v.Name == "Current Labware"
							select v).FirstOrDefault<VariableBase>();
							if (variableBase != null)
							{
								text2 = variableBase.BaseValue;
							}
						}
						bool is_Lidded = shelfRow.Is_Lidded;
						bool is_Sealed = shelfRow.Is_Sealed;
						base.StorageManager.UpdateCurrentRunTableByBarcode(shelfRow.Previous_Barcode, new string[]
						{
							"IS_SEALED",
							"IS_LIDDED",
							"OWNS_LID"
						}, new string[]
						{
							is_Sealed.ToString(),
							is_Lidded.ToString(),
							is_Lidded.ToString()
						});
						return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new StringVariable("Hotel Name")
								{
									BaseValue = shelfRow.Hotel
								},
								new NumberVariable("Shelf")
								{
									BaseValue = shelfRow.Shelf.ToString()
								},
								new StringVariable("Barcode")
								{
									BaseValue = shelfRow.Previous_Barcode
								},
								new StringVariable("Labware")
								{
									BaseValue = text2
								}
							}
						};
					}
				},
				
				//Register Incubation
				new InstrumentCommand
				{
					Name = "Register Incubation",
					HelpText = "Registers the plate incubation.",
					ImageLocation = IconImageUri,
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Barcode")
							{
								HelpText = "The barcode of the plate to register."
							},
							new StringVariable("Zone")
							{
								HelpText = "The Zone in which to incubate the plate."
							},
							new NumberVariable("Incubation Time (min)", false, 0.0, double.MaxValue, 10.0)
							{
								HelpText = "The duration of the incubation in minutes."
							},
							new BooleanVariable("Prefer Original Location", true)
							{
								HelpText = "If true, places plate in zone but in original spot if available. If false, places in first available shelf in zone."
							}
						}
					},
					OutputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Hotel Name")
							{
								HelpText = "The name of the hotel found for incubation."
							},
							new NumberVariable("Shelf")
							{
								HelpText = "The shelf found for incubation."
							}
						}
					},
					IsSimulatable = false,
					Action = delegate(Parameters p)
					{
						Parameters result;
						try
						{
							double value = p.GetValue<double>("Incubation Time (min)");
							string value2 = p.GetValue<string>("Barcode");
							string text = p.GetValue<string>("Zone");
							bool flag;
							Dictionary<string, List<ShelfRow>> allHotelZonesWithRoom = BioFoundry.StorageBaseDrvier.StorageManager.GetAllHotelZonesWithRoom(this, out flag, 1);
							if (string.IsNullOrWhiteSpace(text))
							{
								if (!flag)
								{
									throw new InvalidOperationException("'Register Incubation' could not find an empty shelf in any zone.");
								}
								text = allHotelZonesWithRoom.ElementAt(0).Value[0].Zone;
							}
							else if (!allHotelZonesWithRoom.ContainsKey(text))
							{
								throw new InvalidOperationException("'Register Incubation' could not find an empty shelf in zone '" + text + "'.");
							}
							bool value3 = p.GetValue<bool>("Prefer Original Location");
							VariableBase variableBase = (from v in this.ProgramManager.CurrentProgram.Variables
							where v.Name == VariableNameHelper.CurrentInstrumentProcessVariableName
							select v).FirstOrDefault<VariableBase>();
							if (variableBase == null || string.IsNullOrWhiteSpace(variableBase.BaseValue))
							{
								throw new InvalidOperationException(base.InstanceName + " - Register Incubation can find no variable named '" + VariableNameHelper.CurrentInstrumentProcessVariableName + "'");
							}
							string name = Process.FindCurrentInstrumentProcess().Name;
							string name2 = Process.FindCurrentPlateProcess().Name;
							string name3 = Process.FindCurrentWorkcellProcess().Name;
							string placed_By_Process = string.Concat(new string[]
							{
								name3,
								".",
								name2,
								".",
								name
							});
							ShelfRow shelfToLoad = base.GetShelfToLoad(text, value2, value3);
							Clock clock = Clock.Get();
							shelfToLoad.IncubationStart = clock.Now;
							shelfToLoad.IncubationDuration = TimeSpan.FromMinutes(value);
							if (clock.GetType().GetMethods().Any((MethodInfo m) => m.Name == "AddEventTime"))
							{
								clock.AddEventTime(shelfToLoad.IncubationStart + shelfToLoad.IncubationDuration + TimeSpan.FromSeconds(1.0));
							}
							shelfToLoad.Has_Been_Run = false;
							shelfToLoad.Placed_By_Process = placed_By_Process;
							RunTableRow runTableRowForCurrentProcess = base.StorageManager.GetRunTableRowForCurrentProcess(value2);
							shelfToLoad.Is_Sealed = runTableRowForCurrentProcess.IsSealed;
							shelfToLoad.Is_Lidded = runTableRowForCurrentProcess.IsLidded;
							shelfToLoad.Labware = runTableRowForCurrentProcess.LabwareType;
							shelfToLoad.Barcode = value2;
							result = new Parameters
							{
								Variables = new ObservableCollection<VariableBase>
								{
									new StringVariable("Hotel Name")
									{
										BaseValue = shelfToLoad.Hotel
									},
									new NumberVariable("Shelf")
									{
										BaseValue = shelfToLoad.Shelf.ToString()
									}
								}
							};
						}
						catch (Exception ex)
						{
							throw new InstrumentException(this, ex.Message, ex);
						}
						return result;
					}
				},
				
				//Edit Content
				new InstrumentCommand
				{
					Name = "Edit Content",
					HelpText = "Show the user interface for editing the storage content.",
					ImageLocation = IconImageUri,
					IsSimulatable = false,
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>()
					},
					Action = delegate(Parameters p)
					{
						this.StopIsRequested = false;
						Application.Current.Dispatcher.Invoke(delegate()
						{
							try
							{
								base.StorageManager.DataTableHelper.CreateShelfAndStackRows();
								this.LaunchStorageContentView();
								BootStrapCache.MessagingService.SafePublish<StorageEditorInteractionNotificationMessage>(new StorageEditorInteractionNotificationMessage(this), false);
							}
							catch (Exception ex)
							{
								throw new InvalidOperationException(base.InstanceName + " - Edit Content threw an exception. Message: " + ex.Message);
							}
							finally
							{
								base.StorageManager.DataTableHelper.StorageTypeVisibilityOverride = StorageTypeVisibility.Auto;
							}
						});
						return Parameters.Empty();
					}
				},
				
				//Load Worklist
				new InstrumentCommand
				{
					Name = "Load Worklist",
					HelpText = "Loads the plates from the specified file into a worklist table.",
					ImageLocation = IconImageUri,
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("File Name")
							{
								IsFile = true,
								FileExtensionFilter = "Data File (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|All Files (*.*)|*.*",
								HelpText = "The file name and path."
							},
							new StringVariable("Table Name")
							{
								HelpText = "The name of the table to populate from the file."
							},
							new BooleanVariable("Clear Table", true)
							{
								HelpText = "If true, will clear the table before populating it with the data from the file."
							}
						}
					},
					IsSimulatable = false,
					Action = delegate(Parameters p)
					{
						string value = p.GetValue<string>("File Name");
						string text = base.RuntimeDataManager.CleanName(p.GetValue<string>("Table Name"));
						bool orDefault = p.GetOrDefault<bool>("Clear Table", true);
						base.EnsureQueueAndArchiveTablesExist(text);
						if (orDefault)
						{
							base.RuntimeDataManager.ClearTable(text);
						}
						IncubatorInstrument.ParseTimepointWorklistFile(value, text);
						return Parameters.Empty();
					}
				},
			
				//Enqueue Barcode
				new InstrumentCommand
				{
					Name = "Enqueue Barcode",
					HelpText = "Enqueues a barcode to the specified table.",
					ImageLocation = IconImageUri,
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Barcode")
							{
								HelpText = "The barcode to enqueue.  If coma separated, will enqueue multiple plates."
							},
							new StringVariable("Table Name")
							{
								HelpText = "The name of the table in which to enqueue the barcode."
							},
							new BooleanVariable("Clear", false)
							{
								HelpText = "If true, will clear the table before enqueing the barcode."
							}
						}
					},
					IsSimulatable = false,
					Action = delegate(Parameters p)
					{
						string value = p.GetValue<string>("Barcode");
						string value2 = p.GetValue<string>("Table Name");
						bool orDefault = p.GetOrDefault<bool>("Clear", false);
						base.StorageManager.EnQueueBarcodes(value2, value.Split(new char[]
						{
							','
						}).ToList<string>(), orDefault);
						return Parameters.Empty();
					}
				},
			
				//Populate Hotels
				new InstrumentCommand
				{
					Name = "Populate Hotels",
					HelpText = "Populates the hotel with plates.",
					ImageLocation =IconImageUri,
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new NumberVariable("Number of Plates", true, 0.0, 2147483647.0, 0.0)
							{
								HelpText = "The number of plates to populate the hotel with."
							},
							new StringVariable("Barcode Prefix")
							{
								HelpText = "The prefix for the barcode."
							},
							new StringVariable("Zone")
							{
								HelpText = "The zone to populate."
							}
						}
					},
					IsSimulatable = false,
					Action = delegate(Parameters p)
					{
						string value = p.GetValue<string>("Barcode Prefix");
						int value2 = p.GetValue<int>("Number of Plates");
						string value3 = p.GetValue<string>("Zone");
						bool flag;
						Dictionary<string, List<ShelfRow>> dictionary = BioFoundry.StorageBaseDrvier.StorageManager.GetAllHotelZonesWithRoom(this, out flag, value2);
						if (string.IsNullOrWhiteSpace(value3))
						{
							if (!flag)
							{
								throw new InvalidOperationException("'Populate Hotels' couldn't find enough empty shelves in any combination of zones to add " + value2.ToString() + " plates.");
							}
						}
						else
						{
							if (!dictionary.ContainsKey(value3) || dictionary[value3].Count < value2)
							{
								throw new InvalidOperationException(string.Concat(new string[]
								{
									"'Populate Hotels' could not find enough empty shelves in zone '",
									value3,
									"' to add ",
									value2.ToString(),
									" plates."
								}));
							}
							dictionary = new Dictionary<string, List<ShelfRow>>
							{
								{
									value3,
									dictionary[value3]
								}
							};
						}
						int num = 1;
						for (int i = 0; i < value2; i++)
						{
							ShelfRow shelfRow = dictionary.ElementAt(0).Value[0];
							dictionary.ElementAt(0).Value.RemoveAt(0);
							if (dictionary.ElementAt(0).Value.Count == 0)
							{
								dictionary.Remove(dictionary.ElementAt(0).Key);
							}
							string barcode = (value + " " + num.ToString()).Trim();
							num++;
							shelfRow.Barcode = barcode;
							shelfRow.Has_Been_Run = false;
						}
						return Parameters.Empty();
					}
				},
		
				//Clear Storage
				new InstrumentCommand
				{
					Name = "Clear Storage",
					HelpText = "Clears plates from the storage.",
					ImageLocation = IconImageUri,
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>()
					},
					IsSimulatable = false,
					Action = delegate(Parameters p)
					{
						foreach (ShelfRow shelfRow in base.StorageManager.AllShelves)
						{
							shelfRow.Clear();
						}
						return Parameters.Empty();
					}
				},
			
				//Import Contents From File
				new InstrumentCommand
				{
					Name = "Import Contents From File",
					HelpText = "Imports plates into storage from a file.",
					ImageLocation =IconImageUri,
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Hotel File Name", string.Empty)
							{
								HelpText = "The file name and path for the file with which to populate the hotels.",
								IsFile = true,
								FileExtensionFilter = "Data File (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|All Files (*.*)|*.*"
							}
						}
					},
					IsSimulatable = false,
					Action = delegate(Parameters p)
					{
						Application.Current.Dispatcher.Invoke(delegate()
						{
							string value = p.GetValue<string>("Hotel File Name");
							if (!string.IsNullOrWhiteSpace(value))
							{
								this.LoadRandomAccessFromFile(value);
							}
						});
						return Parameters.Empty();
					}
				},
		 
				//Scan Barcode At Position
				new InstrumentCommand
				{
					Name = "Scan Barcode At Position",
					ImageLocation =IconImageUri,
					HelpText = "Scans and returns the barcode value of the plate at the selected location.",
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new NumberVariable("Hotel Position", true, 1.0, 100.0, 1.0)
							{
								HelpText = "The hotel (referred to as a \"stack\" in the LiCONiC documentation) position (numeric) containing the plate that will be scanned."
							},
							new NumberVariable("Shelf", true, 1.0, 100.0, 1.0)
							{
								HelpText = "The shelf containing the plate that will be scanned."
							},
							new NumberVariable("Timeout (sec)", false, 0.0, double.MaxValue, 0.2)
							{
								HelpText = "The amount of time allotted to the \"Scan Barcode At Position\" command before it results in an error."
							}
						}
					},
					OutputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Barcode")
							{
								HelpText = "The barcode value of the scanned plate."
							},
							new BooleanVariable("Plate Detected")
							{
								HelpText = "This is 'True' when the option 'Use Plate Presence Sensor' is set and plate was detected by the 'Plate Presence' sensor."
							}
						}
					},
					Action = delegate(Parameters p)
					{
						string text = string.Empty;
						bool flag = false;
						try
						{
							double value = p.GetValue<double>("Timeout (sec)");
							int hotel = p.GetValue<int>("Hotel Position");
							int shelf = p.GetValue<int>("Shelf");
							ShelfRow shelfRow = base.StorageManager.AllShelves.FirstOrDefault((ShelfRow s) => s.Hotel_Physical_Position == hotel && s.Shelf == shelf);
							if (shelfRow == null)
							{
								throw new InvalidOperationException(string.Format("Could not find a hotel or shelf at {0},{1}", hotel, shelf));
							}
							double hotelPitch = base.StorageManager.GetHotelPitch(shelfRow);
							Log.Trace(string.Concat(new string[]
							{
								"Scanning - Hotel ",
								hotel.ToString(),
								", Shelf ",
								shelf.ToString(),
								", Pitch = ",
								hotelPitch.ToString()
							}));
							int pitch = this.CalculatePitch(hotelPitch);
							Thread.Sleep(350);
							text = this.Driver.ScanBarcodeAt(hotel, shelf, pitch, base.StorageManager.GetHotelFromShelf(shelfRow).Shelves, TimeSpan.FromSeconds(value), out flag, 0);
							this.Driver.EndPositionForBarcodeRead();
						}
						catch (Exception ex)
						{
							throw new InstrumentException(this, ex.Message, ex);
						}
						return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new StringVariable("Barcode", text),
								new BooleanVariable("Plate Detected")
								{
									BaseValue = (flag ).ToString()
								}
							}
						};
					}
				},
			
				//Inventory
				new InstrumentCommand
				{
					Name = "Inventory",
					ImageLocation =IconImageUri,
					HelpText = "Scans all shelves in the selected zone for barcodes. All detected barcodes will be updated in the content editor.",
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Zone")
							{
								HelpText = "The selected zone to scan for barcodes. Leave empty for all shelves.  Use comma separated list for multiple zones."
							},
							new NumberVariable("Settling Time (ms)", true, 0.0, 2147483647.0, 0.0)
							{
								HelpText = "The amount of time that the barcode scanner will wait to settle in between each individual barcode scan."
							},
							new NumberVariable("Timeout (sec)", false, 0.0, double.MaxValue, 0.2)
							{
								HelpText = "The amount of time allotted to each barcode scan before it results in a timeout error."
							}
						}
					},
					Action = delegate(Parameters p)
					{
						string value = p.GetValue<string>("Zone");
						Log.Trace(base.InstanceName + " - Starting inventory action on zone '" + value + "'");
						string empty = string.Empty;
						try
						{
							string text = DateTime.Now.ToString(Clock.Get().DateTimeFormat);
							List<string> list = new List<string>();
							this.Driver.WaitForReady(TimeSpan.FromSeconds(45.0));
							double value2 = p.GetValue<double>("Timeout (sec)");
							List<string> list2 = value.Trim().Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).ToList<string>();
							ObservableCollection<ShelfRow> source = null;
							object contentLocker = IncubatorInstrument.ContentLocker;
							lock (contentLocker)
							{
								source = base.StorageManager.AllShelves;
							}
							List<ShelfRow> list3 = new List<ShelfRow>();
							if (value == string.Empty || list2 == null || list2.Count == 0)
							{
								list3 = source.ToList<ShelfRow>();
							}
							else
							{
								using (List<string>.Enumerator enumerator = list2.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										string singleZone = enumerator.Current;
										foreach (ShelfRow item in (from c in source
										where c.Zone == singleZone.Trim()
										select c).ToList<ShelfRow>())
										{
											list3.Add(item);
										}
									}
								}
							}
							foreach (ShelfRow shelfRow in list3)
							{
								if (!string.IsNullOrWhiteSpace(shelfRow.Barcode))
								{
									list.Add(shelfRow.Barcode);
								}
							}
							Dictionary<string, int> dictionary = new Dictionary<string, int>();
							foreach (ShelfRow shelfRow2 in list3)
							{
								if (!dictionary.ContainsKey(shelfRow2.Hotel))
								{
									dictionary.Add(shelfRow2.Hotel, shelfRow2.Hotel_Physical_Position);
								}
							}
							List<ShelfRow> list4 = this.Driver.InventoryToDataBase(list3, dictionary, base.StorageManager, TimeSpan.FromSeconds(value2), p.GetOrDefault<int>("Settling Time (ms)", 0));
							RuntimeDataManager runtimeDataManager = BootStrapCache.RuntimeDataManager;
							string text2 = runtimeDataManager.CleanName(base.InstanceName + "_New_Barcodes");
							runtimeDataManager.CreateOrClearTable(text2, new string[]
							{
								"Barcode",
								"Hotel",
								"Shelf",
								"Time"
							});
							contentLocker = IncubatorInstrument.ContentLocker;
							lock (contentLocker)
							{
								using (List<ShelfRow>.Enumerator enumerator2 = list4.GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										ShelfRow content = enumerator2.Current;
										ShelfRow shelfRow3 = base.StorageManager.AllShelves.FirstOrDefault((ShelfRow r) => r.Barcode == content.Barcode && r.Shelf != content.Shelf && r.Hotel != content.Hotel);
										if (shelfRow3 != null)
										{
											shelfRow3.Barcode = "";
											Log.Trace(string.Concat(new string[]
											{
												base.InstanceName,
												" Inventory found ",
												content.Barcode,
												" location has changed from ",
												shelfRow3.Hotel,
												",",
												shelfRow3.Shelf.ToString(),
												" to ",
												content.Hotel,
												",",
												content.Shelf.ToString()
											}));
										}
										ShelfRow shelfRow4 = (from c in base.StorageManager.AllShelves
										where c.Hotel == content.Hotel && c.Shelf == content.Shelf
										select c).FirstOrDefault<ShelfRow>();
										if (shelfRow4 == null)
										{
											throw new InvalidOperationException(string.Concat(new string[]
											{
												base.InstanceName,
												" could not find a shelf to update with source name ",
												content.Hotel,
												" and shelf number ",
												content.Shelf.ToString()
											}));
										}
										shelfRow4.Barcode = content.Barcode;
										if (!list.Contains(shelfRow4.Barcode))
										{
											runtimeDataManager.InsertOnly(text2, new string[]
											{
												"Barcode",
												"Hotel",
												"Shelf",
												"Time"
											}, new string[]
											{
												shelfRow4.Barcode,
												shelfRow4.Hotel,
												shelfRow4.Shelf.ToString(),
												text
											});
										}
									}
								}
							}
						}
						catch (Exception ex)
						{
							throw new InstrumentException(this, ex.Message, ex);
						}
						Log.Trace(base.InstanceName + " - Completed inventory action on zone '" + value + "'");
						return Parameters.Empty();
					},
					SimulatedAction = delegate(Parameters p)
					{
						string empty = string.Empty;
						try
						{
							double value = p.GetValue<double>("Timeout (sec)");
							string zone = p.GetValue<string>("Zone");
							List<ShelfRow> list = (from c in base.StorageManager.AllShelves
							where c.Zone == zone
							select c).ToList<ShelfRow>();
							Dictionary<string, int> dictionary = new Dictionary<string, int>();
							foreach (ShelfRow shelfRow in list)
							{
								if (!dictionary.ContainsKey(shelfRow.Hotel))
								{
									dictionary.Add(shelfRow.Hotel, shelfRow.Hotel_Physical_Position);
								}
							}
							using (List<ShelfRow>.Enumerator enumerator = this.SimulateInventoryToDataBase(list, dictionary, base.StorageManager, TimeSpan.FromSeconds(value)).GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									ShelfRow content = enumerator.Current;
									ShelfRow shelfRow2 = (from c in base.StorageManager.AllShelves
									where c.Hotel == content.Hotel && c.Shelf == content.Shelf
									select c).FirstOrDefault<ShelfRow>();
									if (shelfRow2 == null)
									{
										throw new InvalidOperationException(string.Concat(new string[]
										{
											base.InstanceName,
											" could not find a shelf to update with source name ",
											content.Hotel,
											" and shelf number ",
											content.Shelf.ToString()
										}));
									}
									shelfRow2.Barcode = content.Barcode;
								}
							}
						}
						catch (Exception ex)
						{
							throw new InstrumentException(this, ex.Message, ex);
						}
						return Parameters.Empty();
					}
				},
			
				//Send Command
				new InstrumentCommand
				{
					Name = "Send Command",
					ImageLocation = IconImageUri,
					HelpText = "Sends a low-level command to the instrument and returns the response.",
					DescriptionBuilder = ((Parameters ip, Parameters op) => base.InstanceName + " - Send Command " + ip.GetValue<string>("Command")),
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Command")
							{
								HelpText = "The command to send."
							}
						}
					},
					OutputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Response")
							{
								HelpText = "The response from the instrument."
							}
						}
					},
					Action = delegate(Parameters p)
					{
						string text = this.Driver.WriteMessage(p.GetValue<string>("Command"), 50);
						Parameters parameters = new Parameters();
						parameters.Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Response")
						};
						parameters.SetValue<string>("Response", text);
						return parameters;
					}
				},
				 
				//Stop
				new InstrumentCommand
				{
					Name = "Stop",
					HelpText = "Stops any currently running instrument commands that are waiting on status updates.",
					ImageLocation = IconImageUri,
					InputParameters = new Parameters(),
					IgnoreBusy = true,
					Action = delegate(Parameters p)
					{
						if (this.Driver == null)
						{
							return Parameters.Empty();
						}
						base.LogInstrumentTrace("Requesting Incubator Stop");
						this.Driver.StopHasBeenRequested = true;
						Task.Factory.StartNew(delegate()
						{
							Thread.Sleep(2000);
							this.Driver.StopHasBeenRequested = false;
						});
						return Parameters.Empty();
					}
				},
			
				//Send Barcode Reader Command
				new InstrumentCommand
				{
					Name = "Send Barcode Reader Command",
					ImageLocation = IconImageUri,
					HelpText = "Sends a low-level command to the barcode reader and returns the response.",
					DescriptionBuilder = ((Parameters ip, Parameters op) => base.InstanceName + " - Send Command " + ip.GetValue<string>("Command")),
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Command")
							{
								HelpText = "The command to send."
							},
							new NumberVariable("Timeout (sec)", false, 0.0, 10.0, 0.5)
							{
								HelpText = "The amount of time allotted to the reader response before it results in an error."
							}
						}
					},
					OutputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Response")
							{
								HelpText = "The response."
							}
						}
					},
					Action = delegate(Parameters p)
					{
						string baseValue;
						this.Driver.SendRecvBarcodeReader(p.GetValue<string>("Command"), p.GetValue<double>("Timeout (sec)"), out baseValue);
						return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new StringVariable("Response")
								{
									BaseValue = baseValue
								}
							}
						};
					}
				},
				
				// Rotation TurnTable
				new InstrumentCommand
				{
					Name = "Rotate",
					ImageLocation = IconImageUri,
					HelpText = "Rotates the specified stack to be in front of the shovel.",
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new NumberVariable("Stack", true, 1.0, 9, 1.0)
							{
								HelpText = "The stack to rotate in front of the shovel, before rotation, the Shovel must be retracted"
                            }
						}
					},
					Action = delegate(Parameters p)
					{
						int hotelNum = p.GetValue<int>("Stack");
						try
						{
                            ShelfRow shelfRow = base.StorageManager.AllShelves.FirstOrDefault((ShelfRow s) => s.Hotel_Physical_Position == hotelNum);
                            if (shelfRow == null)
                            {
                                throw new ArgumentException("Could not find a stacker which no " + hotelNum);
                            }

                            int firstShelftNumOfStacker=1; 
                            if(hotelNum>1)
							{ 
								 firstShelftNumOfStacker=StorageManager.AllShelves.Where(t=>t.Hotel_Physical_Position<hotelNum).Count()+1;
                            } 
                             this.Driver.Rotate(firstShelftNumOfStacker);
						}
						catch (Exception ex)
						{
							throw new InstrumentException(this, ex.Message, ex);
						}
						return Parameters.Empty();
					}
				}
			};
		}
		 
		public override InstrumentProcess GetEditContentProcess()
		{
			return new EditHotelsProcess
			{
				ImageSource = IconImageUri
            };
		}
		 
		private void CalculateNextEventTimeForInputThrottle()
		{
			Clock clock = Clock.Get();
			if (clock.GetType().GetMethods().Any((MethodInfo m) => m.Name == "AddEventTime"))
			{
				VariableBase plateProcessNameVariable = this.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Current Plate Process");
				VariableBase workcellProcessNameVariable = this.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Current Workcell Process");
				if (plateProcessNameVariable != null && workcellProcessNameVariable != null)
				{
					WorkcellProcess workcellProcess = this.ProgramManager.CurrentProgram.Assays.FirstOrDefault((WorkcellProcess w) => w.Name == workcellProcessNameVariable.BaseValue);
					if (workcellProcess != null)
					{
						Process process = workcellProcess.SubProcesses.FirstOrDefault((Process p) => p.Name == plateProcessNameVariable.BaseValue);
						if (process != null)
						{
							Process process2 = process.SubProcesses.FirstOrDefault<Process>();
							foreach (double value in new List<double>(this.GetInputThrottles(process2)))
							{
								clock.AddEventTime(clock.Now + TimeSpan.FromMinutes(value) + TimeSpan.FromSeconds(1.0));
							}
						}
					}
				}
			}
		}
		 
		private IEnumerable<double> GetInputThrottles(Process process)
		{
			if (process is StoragePoolProcess)
			{
				foreach (Process process2 in process.SubProcesses)
				{
					if (process2 is InstrumentProcess)
					{
						VariableBase variableBase = (process2 as InstrumentProcess).SelectedStrategy.Parameters.Variables.FirstOrDefault((VariableBase v) => v.Name.Contains("Throttle (min)"));
						double num;
						if (variableBase != null && double.TryParse(Variable.ReplaceVariablesInText(variableBase.BaseValue, this.ProgramManager.CurrentProgram.Variables), out num))
						{
							yield return num;
						}
					}
				}
				IEnumerator<Process> enumerator = null;
			}
			else if (process is InstrumentProcess)
			{
				VariableBase variableBase2 = (process as InstrumentProcess).SelectedStrategy.Parameters.Variables.FirstOrDefault((VariableBase v) => v.Name.Contains("Throttle (min)"));
				double num2;
				if (variableBase2 != null && double.TryParse(Variable.ReplaceVariablesInText(variableBase2.BaseValue, this.ProgramManager.CurrentProgram.Variables), out num2))
				{
					yield return num2;
				}
			}
			yield break; 
		}
		 
		public static void ParseTimepointWorklistFile(string fileName, string tableName)
		{
			ExcelFileParser.DateTimeFormat = Clock.Get().DateTimeFormat;
			DataTable dataTable;
			if (ExcelFileParser.IsExcelFile(fileName))
			{
				dataTable = ExcelFileParser.ParseToDataTable(fileName);
			}
			else
			{
				dataTable = CsvFileParser.ParseToDataTable(fileName, true);
			}
			ObservableDataTableCollection<TimePointWorklistItem> observableDataTableCollection = BootStrapCache.RuntimeDataManager.LoadCollectionFromTable<TimePointWorklistItem>(tableName);
			List<TimePointWorklistItem> list = new List<TimePointWorklistItem>();
			foreach (DataRow dataRow in dataTable.Rows.Cast<DataRow>().Skip(1))
			{
				if (dataRow.ItemArray.Length != 0)
				{
					TimePointWorklistItem timePointWorklistItem = new TimePointWorklistItem();
					timePointWorklistItem.Barcode = dataRow[0].ToString();
					if (dataRow.ItemArray.Length > 1)
					{
						timePointWorklistItem.Time = ((dataRow[1] is DateTime) ? ((DateTime)dataRow[1]).ToString(Clock.Get().DateTimeFormat) : dataRow[1].ToString());
					}
					else
					{
						timePointWorklistItem.Time = string.Empty;
					}
					if (dataRow.ItemArray.Length > 2)
					{
						timePointWorklistItem.Data = dataRow[2].ToString();
					}
					if (dataRow.ItemArray.Length > 3)
					{
						timePointWorklistItem.EstimatedDuration = dataRow[3].ToString().Trim();
					}
					list.Add(timePointWorklistItem);
				}
			}
			foreach (TimePointWorklistItem timePointWorklistItem2 in from i in list
			orderby i.ParseTime()
			select i)
			{
				observableDataTableCollection.Add(timePointWorklistItem2);
				timePointWorklistItem2.Sync = true;
			}
		}
		 
		public override void OnInstrumentRenamed(string oldName, string newName, bool variables, bool sequences, bool teachPoints, bool procedures, bool commands, bool processes, bool tables)
		{
			base.OnInstrumentRenamed(oldName, newName, variables, sequences, teachPoints, procedures, commands, processes, tables);
			if (tables)
			{
				base.StorageManager.DataTableHelper.RenameDataTables(oldName, newName);
			}
		}
		 
		public override void BuildDataTables(Program program, RuntimeDataManager database)
		{
			StorageConfiguration selectedStorageConfiguration = base.SelectedStorageConfiguration;
			foreach (StorageConfiguration selectedStorageConfiguration2 in base.StorageConfigurations)
			{
				base.SelectedStorageConfiguration = selectedStorageConfiguration2;
				base.StorageManager.DataTableHelper.BuildDataTables();
			}
			base.SelectedStorageConfiguration = selectedStorageConfiguration;
		}
		 
		private void SetGetTime(string zone)
		{
			if (base.ZoneGetTimes.ContainsKey(zone))
			{
				base.ZoneGetTimes[zone] = Clock.Get().Now;
				return;
			}
			base.ZoneGetTimes.Add(zone, Clock.Get().Now);
		}
		 
		public List<ShelfRow> SimulateInventoryToDataBase(List<ShelfRow> shelvesToScan, Dictionary<string, int> hotelLookup, StorageManager manager, TimeSpan timeout)
		{
			int num = 0;
			List<ShelfRow> list = new List<ShelfRow>();
			foreach (ShelfRow shelfRow in shelvesToScan)
			{
				string barcode = string.Empty;
				try
				{
					barcode = num.ToString();
					num++;
				}
				catch (Exception)
				{
					barcode = string.Empty;
				}
				list.Add(new ShelfRow
				{
					Hotel = shelfRow.Hotel,
					Shelf = shelfRow.Shelf,
					Barcode = barcode
				});
			}
			return list;
		}
		 
		public int CalculatePitch(double pitchInMM)
		{
			int num = 788;
			if (base.SelectedConfiguration != null && base.SelectedConfiguration.Name.Contains("STR"))
			{
				num = 910;
			}
			double num2 = (double)num / 21.0;  //23.0; 2023-07-05 xiao
            return (int)(pitchInMM * num2);
		}
		 
		public override void SimulateInitialization()
		{
			base.ZoneGetTimes.Clear();
			base.SimulateInitialization();
		}
		 
		public override void Initialize()
		{
			base.ZoneGetTimes.Clear();
			base.Initialize();
			try
			{
				if (this.Driver != null)
				{
					this.Driver.ClosePort();
				}
				this.Driver = new IncubatorDriver(new Action<string>(base.LogInstrumentTrace));
				this.Driver.BarcodeOffset = this.BarcodeOffset;
				this.Driver.BarcodeSearch = this.BarcodeSearch;
				this.Driver.SetPitch = true;
				string value = base.Parameters.GetValue<string>("COM Port");
				string value2 = base.Parameters.GetValue<string>("Barcode COM Port");
				bool orDefault = base.Parameters.GetOrDefault<bool>("Use Plate Presence Sensor", true); 
				bool enableRotation = false;
				try
				{
					enableRotation = ((from s in base.StorageManager.AllShelves
					select s.Hotel).Distinct<string>().Count<string>() > 2);
				}
				catch
				{
					enableRotation = false;
				}
				try
				{
					this.Driver.Initialize(value, value2, enableRotation, orDefault);
					this.Driver.StopHasBeenRequested = false;
				}
				catch (Exception ex)
				{
					if (!ex.Message.Contains("Open Communication"))
					{
						throw ex;
					}
					if (this.Driver != null)
					{
						this.Driver.ClosePort();
					}
					this.Driver = new IncubatorDriver(new Action<string>(base.LogInstrumentTrace));
					this.Driver.BarcodeOffset = this.BarcodeOffset;
					this.Driver.BarcodeSearch = this.BarcodeSearch;
					this.Driver.SetPitch = true;
					enableRotation = false;
					try
					{
						enableRotation = ((from s in base.StorageManager.AllShelves
						select s.Hotel).Distinct<string>().Count<string>() > 2);
					}
					catch
					{
						enableRotation = false;
					}
					this.Driver.Initialize(value, value2, enableRotation, orDefault);
					this.Driver.StopHasBeenRequested = false;
				}
			}
			catch (Exception ex2)
			{
				if (this.Driver != null)
				{
					this.Shutdown();
				}
				throw ex2;
			}
			 
		}
		 
		public override void Shutdown()
		{
			if (this.Driver != null)
			{
				this.Driver.Dispose();
			}
		}
		 
		private void TrySetPropertyIfExists<T>(string propertyName, T value)
		{
			try
			{
				PropertyInfo propertyInfo = base.GetType().GetProperties().FirstOrDefault((PropertyInfo p) => p.Name == propertyName);
				if (propertyInfo != null)
				{
					propertyInfo.SetValue(this, value, null);
				}
			}
			catch
			{
			}
		}

	}
}
