using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Datas;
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
using Liconic.Storage.Driver.Processes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Data;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;
using StorageManager = BioFoundry.StorageBaseDrvier.StorageManager;

namespace Liconic.Storage.Driver
{
    [Export(typeof(Instrument))]
    public class IncubatorInstrument : UniversalStorageInstrument
    {

        public static object ContentLocker { get; set; } = new object();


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
        public ProgramManager ProgramManager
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
            base.Manufacturer = "LiCONiC";
            this.TrySetPropertyIfExists<string>("DefaultInstanceName", "Incubator");
            this.TrySetPropertyIfExists<bool>("ImplementsStreamlinedProcessTiming", true);
            base.Description = "Storage driver supporting all standard Liconic storage options, including open and temperature controlled devices.";
            base.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            base.TopDownImage = "pack://application:,,,/Liconic.Storage.Driver;component/Images/STX220SA Left-TopDown.png";
            base.HeithInMillimeters = 889.0;
            base.WidthInMillimeters = 736.5999999999999;
            //base.MinimumSupportedGreenButtonGoVersion = "3.6.6799.624";
            base.Category = (BioFoundry.Base.Common.InstrumentCategory)2;
            base.IsLinkable = true;
            base.Documentation = new InstrumentDocumentation
            {
                Connection = "The incubator must be connected to the computer running Green Button Go (or the Green Button Go Remote Client) via a serial cable. If the incubator has an internal barcode scanner, the Green Button Go computer must connect to the incubator's barcode scanner port using a separate serial cable.",
                Installation = "For automated installation, use the 'Update' feature from within Green Button Go in the 'About' window. To manually install the driver, copy the following file(s) to the 'C:\\Program Files (x86)\\Green Button Go\\Drivers' folder:  \r\n```\r\nLiconic.Storage.Driver.dll  \r\nBioSero.GreenButtonGo.Storage.dll   \r\n```\r\nOmit the '(x86)' in the destination folder on 32-bit operating systems. If the file was downloaded from the Internet, it may be necessary to unblock the file. First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or uncheck the 'Unblock' button if it exists.\r\n\r\nNote: A .startupconfig file can be created and configured to send commands to the instrument on initialization. Please contact Biosero for more information if this needed.",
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
                    " for Green Button Go."
                }),
                RequiredHardware = base.Manufacturer + " " + base.Name + " and a null-modem serial cable. An additional serial cable may be needed for control of the internal barcode scanner.",
                Supporting3rdPartySoftware = "No software required, though it is often beneficial to have the Liconic StoreX software that comes with the incubator installed on the computer running Green Button Go (or the Green Button Go Remote Client). The StoreX software has issues connecting to COM ports higher than 10, so it is recommended that the Liconic be connected to a lower COM port."
            };
            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "STX440 L",
                ImageUrl = "pack://application:,,,/Liconic.Storage.Driver;component/Images/STX220SA Left-TopDown.png",
                WidthInMilliMeters = 736.5999999999999,
                HeightInMilliMeters = 889.0
            });
            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "STX220SA L",
                ImageUrl = "pack://application:,,,/Liconic.Storage.Driver;component/Images/STX220SA Left-TopDown.png",
                WidthInMilliMeters = 736.5999999999999,
                HeightInMilliMeters = 889.0
            });
            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "STX220SA R",
                ImageUrl = "pack://application:,,,/Liconic.Storage.Driver;component/Images/STX220SA Right-TopDown.png",
                WidthInMilliMeters = 736.5999999999999,
                HeightInMilliMeters = 889.0
            });
            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "STX44",
                ImageUrl = "pack://application:,,,/Liconic.Storage.Driver;component/Images/liconicstx44.png",
                WidthInMilliMeters = 508.0,
                HeightInMilliMeters = 660.4
            });
            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "STR240",
                ImageUrl = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Liconic STR240.png",
                WidthInMilliMeters = 746.0,
                HeightInMilliMeters = 973.0
            });
            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "LPX44",
                ImageUrl = "pack://application:,,,/Liconic.Storage.Driver;component/Images/LPX44-TopDown.png",
                WidthInMilliMeters = 381.0,
                HeightInMilliMeters = 596.9
            });
            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "LPX220 L",
                ImageUrl = "pack://application:,,,/Liconic.Storage.Driver;component/Images/LPX220 Left-TopDown.png",
                WidthInMilliMeters = 558.8,
                HeightInMilliMeters = 914.4
            });
            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "LPX220 R",
                ImageUrl = "pack://application:,,,/Liconic.Storage.Driver;component/Images/LPX220 Right-TopDown.png",
                WidthInMilliMeters = 558.8,
                HeightInMilliMeters = 914.4
            });
            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "LPX220 Side L",
                ImageUrl = "pack://application:,,,/Liconic.Storage.Driver;component/Images/LPX220 LeftSide-TopDown.png",
                WidthInMilliMeters = 779.78,
                HeightInMilliMeters = 703.5799999999999
            });
            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "LPX220 Side R",
                ImageUrl = "pack://application:,,,/Liconic.Storage.Driver;component/Images/LPX220 RightSide-TopDown.png",
                WidthInMilliMeters = 779.78,
                HeightInMilliMeters = 703.5799999999999
            });
            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "STX110 BT",
                ImageUrl = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Liconic STR240.png",
                WidthInMilliMeters = 746.0,
                HeightInMilliMeters = 973.0
            });
            base.SelectedConfiguration = Enumerable.FirstOrDefault<InstrumentConfiguration>(base.Configurations);
            ObservableCollection<StorageConfiguration> observableCollection = new ObservableCollection<StorageConfiguration>();
            observableCollection.Add(new StorageConfiguration("Storage Configuration 1", 2, 1));
            base.StorageConfigurations = observableCollection;
            if (base.SelectedStorageConfiguration == null && base.StorageConfigurations != null && base.StorageConfigurations.Count > 0)
            {
                base.SelectedStorageConfiguration = Enumerable.FirstOrDefault<StorageConfiguration>(base.StorageConfigurations);
            }
            ObservableCollection<InstrumentProcess> observableCollection2 = new ObservableCollection<InstrumentProcess>();
            observableCollection2.Add(new AutomatedStorageGetPlateFromHotelProcess
            {
                Instrument = this,
                ImageSource = base.ImageLocation
            });
            observableCollection2.Add(new AutomatedStoragePutPlateInHotelProcess
            {
                Instrument = this,
                ImageSource = base.ImageLocation
            });
            observableCollection2.Add(new EditHotelsProcess
            {
                Instrument = this,
                ImageSource = base.ImageLocation
            });
            observableCollection2.Add(new AutomatedStorageIncubateProcess
            {
                Instrument = this,
                ImageSource = base.ImageLocation
            });
            observableCollection2.Add(new AutomatedStorageHoldProcess
            {
                Instrument = this,
                ImageSource = base.ImageLocation
            });
            observableCollection2.Add(new IncubatorProcess
            {
                Instrument = this,
                ImageSource = base.ImageLocation
            });


            base.Processes = observableCollection2;
            base.Parameters.Variables.Add(new StringVariable("COM Port", Enumerable.FirstOrDefault<string>(SerialPort.GetPortNames()))
            {
                Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
                HelpText = "The COM Port that the incubator is connected to. Note: Requires null modem cable."
            });
            //base.Parameters.Variables.Add(new StringVariable("Barcode COM Port", string.Empty)
            //{
            //    Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
            //    HelpText = "The COM Port that the barcode reader is connected to."
            //});
            //base.Parameters.Variables.Add(new BooleanVariable("Barcode Search", false)
            //{
            //    HelpText = "If set to \"True\", the barcode reader performs an additional, more thorough scan (moving slightly up and down) when a scan attempt results in an error."
            //});
            base.Parameters.Variables.Add(new BooleanVariable("Use Offset", false)
            {
                HelpText = "If set to \"True\", the barcode reader is able to scan barcodes at a height that is offset relative to the height of each shelf that it scans for barcodes."
            });
            //base.Parameters.Variables.Add(new NumberVariable("Barcode Offset", true, -2147483648.0, 2147483647.0, 200.0)
            //{
            //    HelpText = "The offset height of the barcode reader for scanning barcodes."
            //});
            base.Parameters.Variables.Add(new BooleanVariable("Use Plate Presence Sensor", true)
            {
                HelpText = "If to \"True\", the 'Cassette Plate Presence Sensor' is used to detect if a plate is present prior to reading a barcode, and the read is skipped for that location if a barcode is not present."
            });
            List<InstrumentCommand> list = new List<InstrumentCommand>();
            InstrumentCommand instrumentCommand = new InstrumentCommand();

            #region Reset soft reset

            //reset
            instrumentCommand.Name = "Reset";
            instrumentCommand.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand.HelpText = "Resets and then re-initializes the incubator.";
            Parameters parameters = new Parameters();
            ObservableCollection<VariableBase> observableCollection3 = new ObservableCollection<VariableBase>();
            observableCollection3.Add(new NumberVariable("Timeout (sec)", false, 1.0, double.MaxValue, 80.0)
            {
                HelpText = "The time in seconds to wait before timing out if the command doesn't complete."
            });
            parameters.Variables = observableCollection3;
            instrumentCommand.InputParameters = parameters;
            instrumentCommand.Action = delegate (Parameters p)
            {
                this.Driver.Reset(TimeSpan.FromSeconds(p.GetValue<double>("Timeout (sec)")));
                return Parameters.Empty();
            };
            list.Add(instrumentCommand);

            //soft reset
            InstrumentCommand instrumentCommand2 = new InstrumentCommand();
            instrumentCommand2.Name = "Soft Reset";
            instrumentCommand2.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand2.HelpText = "Sends the 'Soft Reset' command to the instrument.";
            Parameters parameters2 = new Parameters();
            ObservableCollection<VariableBase> observableCollection4 = new ObservableCollection<VariableBase>();
            observableCollection4.Add(new NumberVariable("Timeout (sec)", false, 1.0, double.MaxValue, 80.0)
            {
                HelpText = "The time in seconds to wait before timing out if the command doesn't complete."
            });
            parameters2.Variables = observableCollection4;
            instrumentCommand2.InputParameters = parameters2;
            instrumentCommand2.Action = delegate (Parameters p)
            {
                this.Driver.SoftReset(TimeSpan.FromSeconds(p.GetValue<double>("Timeout (sec)")));
                return Parameters.Empty();
            };
            list.Add(instrumentCommand2);

            #endregion
            #region Get Plate
            //get plate
            InstrumentCommand instrumentCommand3 = new InstrumentCommand();
            instrumentCommand3.Name = "Get Plate";
            instrumentCommand3.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand3.HelpText = "Retrieves the selected plate from the incubator.";
            instrumentCommand3.DescriptionBuilder = ((Parameters ip, Parameters op) => string.Concat(new string[]
            {
                base.InstanceName,
                " - Get Plate ",
                ip.Get("Hotel Name").BaseValue,
                ", ",
                ip.Get("Shelf").BaseValue
            }));
            Parameters parameters3 = new Parameters();
            ObservableCollection<VariableBase> observableCollection5 = new ObservableCollection<VariableBase>();
            observableCollection5.Add(new StringVariable("Hotel Name", "Hotel 1")
            {
                HelpText = "The hotel (referred to as a \"stack\" in the LiCONiC documentation) containing the plate to pull from the incubator."
            });
            observableCollection5.Add(new NumberVariable("Shelf", true, 1.0, 100.0, 1.0)
            {
                HelpText = "The shelf containing the plate to pull from the incubator."
            });
            observableCollection5.Add(new BooleanVariable("Read Barcode",false)
            {
                HelpText = "If set to \"True\", the incubator will scan the barcode on the plate before removing it and return the barcode value."
            });
            observableCollection5.Add(new BooleanVariable("Exit On Plate Ready", false)
            {
                HelpText = "If set to \"True\", will wait for the 'Plate-Ready Flag' instead of the 'Ready Flag' while waiting for commands to complete."
            });
            observableCollection5.Add(new BooleanVariable("Place On Handoff", true)
            {
                HelpText = "If set to \"True\", the incubator will place the plate on the handoff nest.  Otherwise the plate will stay internal to the incubator on the shovel. This parameter enables reshuffling of plates inside the device."
            });
            observableCollection5.Add(new BooleanVariable("Ignore Sensor", false)
            {
                HelpText = "If set to \"True\", the plate presence sensor will be ignored. This can be used if there is an issue with the sensor picking up certain plates until the sensor an be moved or adjusted, but is not recommended for production use as it will ignore a potential error scenario."
            });
            parameters3.Variables = observableCollection5;
            instrumentCommand3.InputParameters = parameters3;
            Parameters parameters4 = new Parameters();
            ObservableCollection<VariableBase> observableCollection6 = new ObservableCollection<VariableBase>();
            observableCollection6.Add(new StringVariable("Barcode")
            {
                HelpText = "The barcode value of the plate that has been designated to be removed from the incubator. This value will return empty if the \"Read Barcode\" input parameter is set to \"False\"."
            });
            parameters4.Variables = observableCollection6;
            instrumentCommand3.OutputParameters = parameters4;
            instrumentCommand3.Action = delegate (Parameters p)
            {
                string text = string.Empty;
                string text2 = string.Empty;
                bool orDefault = p.GetOrDefault<bool>("Ignore Sensor", false);
                try
                {
                    bool orDefault2 = p.GetOrDefault<bool>("Place On Handoff", true);
                    string hotelName = p.GetValue<string>("Hotel Name");
                    int shelf = p.GetValue<int>("Shelf");
                    ShelfRow shelfRow = Enumerable.FirstOrDefault<ShelfRow>(base.StorageManager.AllShelves, (ShelfRow s) => s.Hotel == hotelName && s.Shelf == shelf);
                    if (shelfRow == null)
                    {
                        throw new ArgumentException("Could not find a hotel named " + hotelName);
                    }
                    int hotel_Physical_Position = shelfRow.Hotel_Physical_Position;
                    bool value = p.GetValue<bool>("Read Barcode");
                    bool orDefault3 = p.GetOrDefault<bool>("Exit On Plate Ready", false);
                    RandomAccessHotel randomAccessHotel = Enumerable.FirstOrDefault<PlateSource>(base.SelectedStorageConfiguration.PlateSources, (PlateSource c) => c.Name == hotelName) as RandomAccessHotel;
                    if (randomAccessHotel == null)
                    {
                        throw new ArgumentException("Could not find a storage configuration that contains a hotel named " + hotelName);
                    }
                    int pitch = this.CalculatePitch(randomAccessHotel.Pitch);
                    if (value)
                    {
                        text2 = shelfRow.Barcode;
                        if (string.IsNullOrEmpty(text2))
                        {
                            text2 = shelfRow.Previous_Barcode;
                        }
                    }
                    text = this.Driver.GetPlate(hotel_Physical_Position, shelf, value, pitch, randomAccessHotel.Shelves, orDefault3, text2, orDefault2, orDefault);
                    string empty = string.Empty;
                    shelfRow.Barcode = string.Empty;
                    if (string.IsNullOrEmpty(text) && value)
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
                Parameters parameters37 = new Parameters();
                ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
                observableCollection40.Add(new StringVariable("Barcode", text));
                parameters37.Variables = observableCollection40;
                return parameters37;
            };
            instrumentCommand3.SimulatedAction = delegate (Parameters p)
            {
                string text = string.Empty;
                try
                {
                    string hotelName = p.GetValue<string>("Hotel Name");
                    int shelf = p.GetValue<int>("Shelf");
                    ShelfRow shelfRow = Enumerable.FirstOrDefault<ShelfRow>(base.StorageManager.AllShelves, (ShelfRow s) => s.Hotel == hotelName && s.Shelf == shelf);
                    if (shelfRow == null)
                    {
                        throw new ArgumentException("Could not find a hotel named " + hotelName);
                    }
                    int hotel_Physical_Position = shelfRow.Hotel_Physical_Position;
                    if (!(Enumerable.FirstOrDefault<PlateSource>(base.SelectedStorageConfiguration.PlateSources, (PlateSource c) => c.Name == hotelName) is RandomAccessHotel))
                    {
                        throw new ArgumentException("Could not find a storage configuration that contains a hotel named " + hotelName);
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
                Parameters parameters37 = new Parameters();
                ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
                observableCollection40.Add(new StringVariable("Barcode", text));
                parameters37.Variables = observableCollection40;
                return parameters37;
            };
            list.Add(instrumentCommand3); 
            #endregion

            #region Load Plate
            //load plate
            InstrumentCommand instrumentCommand4 = new InstrumentCommand();
            instrumentCommand4.Name = "Load Plate";
            instrumentCommand4.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand4.HelpText = "Loads the plate on the transfer nest into the incubator at the selected location.";
            instrumentCommand4.DescriptionBuilder = ((Parameters ip, Parameters op) => string.Concat(new string[]
            {
                base.InstanceName,
                " - Load Plate ",
                ip.Get("Hotel Name").BaseValue,
                ", ",
                ip.Get("Shelf").BaseValue
            }));
            Parameters parameters5 = new Parameters();
            ObservableCollection<VariableBase> observableCollection7 = new ObservableCollection<VariableBase>();
            observableCollection7.Add(new StringVariable("Hotel Name", "Hotel 1")
            {
                HelpText = "The hotel (referred to as a \"stack\" in the LiCONiC documentation) containing the plate to pull from the incubator."
            });
            observableCollection7.Add(new NumberVariable("Shelf", true, 1.0, 100.0, 1.0)
            {
                HelpText = "The shelf to place the plate on."
            });
            observableCollection7.Add(new StringVariable("Barcode")
            {
                HelpText = "Optional - The barcode of the plate to load."
            });
            observableCollection7.Add(new BooleanVariable("Read Barcode",false)
            {
                HelpText = "If set to \"True\", the incubator will scan the barcode on the plate being loaded and update the incubator contents using the new barcode value."
            });
            observableCollection7.Add(new BooleanVariable("From Handoff", true)
            {
                HelpText = "If set to \"True\", the incubator will pull the plate from the exterior handoff nest.  Otherwise it will load the plate already on the shovel."
            });
            observableCollection7.Add(new BooleanVariable("Ignore Sensor", false)
            {
                HelpText = "If set to \"True\", the plate presence sensor will be ignored. This can be used if there is an issue with the sensor picking up certain plates until the sensor can be moved or adjusted, but is not recommended for production use as it will ignore a potential error scenario."
            });
            parameters5.Variables = observableCollection7;
            instrumentCommand4.InputParameters = parameters5;
            Parameters parameters6 = new Parameters();
            ObservableCollection<VariableBase> observableCollection8 = new ObservableCollection<VariableBase>();
            observableCollection8.Add(new StringVariable("Barcode")
            {
                HelpText = "The barcode of the plate being loaded into the incubator."
            });
            parameters6.Variables = observableCollection8;
            instrumentCommand4.OutputParameters = parameters6;
            instrumentCommand4.Action = delegate (Parameters p)
            {
                bool orDefault = p.GetOrDefault<bool>("From Handoff", true);
                bool orDefault2 = p.GetOrDefault<bool>("Ignore Sensor", false);
                int shelf = 0;
                string hotelName = "";
                string text = p.GetValue<string>("Barcode");
                try
                {
                    hotelName = p.GetValue<string>("Hotel Name");
                    shelf = p.GetValue<int>("Shelf");
                    ShelfRow shelfRow = Enumerable.FirstOrDefault<ShelfRow>(base.StorageManager.AllShelves, (ShelfRow s) => s.Hotel == hotelName && s.Shelf == shelf);
                    if (shelfRow == null)
                    {
                        throw new ArgumentException("Could not find a hotel named " + hotelName);
                    }
                    int hotel_Physical_Position = shelfRow.Hotel_Physical_Position;
                    bool value = p.GetValue<bool>("Read Barcode");
                    RandomAccessHotel randomAccessHotel = Enumerable.FirstOrDefault<PlateSource>(base.SelectedStorageConfiguration.PlateSources, (PlateSource c) => c.Name == hotelName) as RandomAccessHotel;
                    if (randomAccessHotel == null)
                    {
                        throw new ArgumentException("Could not find a storage configuration that contains a hotel named " + hotelName);
                    }
                    int pitch = this.CalculatePitch(randomAccessHotel.Pitch);
                    string text2 = this.Driver.LoadPlate(hotel_Physical_Position, shelf, value, pitch, randomAccessHotel.Shelves, orDefault, orDefault2);
                    if (value)
                    {
                        shelfRow.Barcode = text2;
                        text = text2;
                    }
                    else if (!string.IsNullOrEmpty(text))
                    {
                        shelfRow.Barcode = text;
                    }
                    else
                    {
                        text = shelfRow.Barcode;
                    }
                }
                catch (Exception ex)
                {
                    throw new InstrumentException(this, string.Concat(new string[]
                    {
                        "Loading ",
                        text,
                        " to hotel ",
                        hotelName,
                        " shelf ",
                        shelf.ToString(),
                        Environment.NewLine,
                        ex.Message
                    }), ex);
                }
                Parameters parameters37 = new Parameters();
                ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
                observableCollection40.Add(new StringVariable("Barcode")
                {
                    BaseValue = text
                });
                parameters37.Variables = observableCollection40;
                return parameters37;
            };
            instrumentCommand4.SimulatedAction = delegate (Parameters p)
            {
                string text = p.GetValue<string>("Barcode");
                try
                {
                    string hotelName = p.GetValue<string>("Hotel Name");
                    int shelf = p.GetValue<int>("Shelf");
                    ShelfRow shelfRow = Enumerable.FirstOrDefault<ShelfRow>(base.StorageManager.AllShelves, (ShelfRow s) => s.Hotel == hotelName && s.Shelf == shelf);
                    if (shelfRow == null)
                    {
                        throw new ArgumentException("Could not find a hotel named " + hotelName);
                    }
                    if (!string.IsNullOrEmpty(text))
                    {
                        shelfRow.Barcode = text;
                    }
                    else
                    {
                        text = shelfRow.Barcode;
                    }
                }
                catch (Exception ex)
                {
                    throw new InstrumentException(this, ex.Message, ex);
                }
                Parameters parameters37 = new Parameters();
                ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
                observableCollection40.Add(new StringVariable("Barcode")
                {
                    BaseValue = text
                });
                parameters37.Variables = observableCollection40;
                return parameters37;
            };
            list.Add(instrumentCommand4);
            #endregion


            #region Edit Content
            //Edit Content
            list.Add(new InstrumentCommand
            {
                Name = "Edit Content",
                HelpText = "Show the user interface for editing the storage content.",
                ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png",
                IsSimulatable = false,
                InputParameters = new Parameters
                {
                    Variables = new ObservableCollection<VariableBase>()
                },
                Action = delegate (Parameters p)
                {
                    this.StopIsRequested = false;
                    Application.Current.Dispatcher.Invoke(delegate ()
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
                            base.StorageManager.DataTableHelper.StorageTypeVisibilityOverride = (StorageTypeVisibility)2;
                        }
                    });
                    return Parameters.Empty();
                }
            });

            #endregion

            #region Clear Storage
            //Clear Storage
            list.Add(new InstrumentCommand
            {
                Name = "Clear Storage",
                HelpText = "Clears plates from the storage.",
                ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png",
                InputParameters = new Parameters
                {
                    Variables = new ObservableCollection<VariableBase>()
                },
                IsSimulatable = false,
                Action = delegate (Parameters p)
                {
                    foreach (ShelfRow shelfRow in base.StorageManager.AllShelves)
                    {
                        shelfRow.Clear();
                    }
                    return Parameters.Empty();
                }
            }); 
            #endregion

            #region Import Contents From File
            InstrumentCommand instrumentCommand13 = new InstrumentCommand();
            instrumentCommand13.Name = "Import Contents From File";
            instrumentCommand13.HelpText = "Imports plates into storage from a file.";
            instrumentCommand13.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            Parameters parameters20 = new Parameters();
            ObservableCollection<VariableBase> observableCollection23 = new ObservableCollection<VariableBase>();
            observableCollection23.Add(new StringVariable("Hotel File Name", string.Empty)
            {
                HelpText = "The file name and path for the file with which to populate the hotels.",
                IsFile = true,
                FileExtensionFilter = "Data File (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|All Files (*.*)|*.*"
            });
            parameters20.Variables = observableCollection23;
            instrumentCommand13.InputParameters = parameters20;
            instrumentCommand13.IsSimulatable = false;
            instrumentCommand13.Action = delegate (Parameters p)
            {
                Application.Current.Dispatcher.Invoke(delegate ()
                {
                    string value = p.GetValue<string>("Hotel File Name");
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        this.LoadRandomAccessFromFile(value);
                    }
                });
                return Parameters.Empty();
            };
            list.Add(instrumentCommand13); 
            #endregion

            #region Get Current Temp.
            //Get Current Temp.
            InstrumentCommand instrumentCommand14 = new InstrumentCommand();
            instrumentCommand14.Name = "Get Current Temp.";
            instrumentCommand14.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand14.HelpText = "Returns the current temperature of the incubator in °C.";
            Parameters parameters21 = new Parameters();
            ObservableCollection<VariableBase> observableCollection24 = new ObservableCollection<VariableBase>();
            observableCollection24.Add(new NumberVariable("Temperature °C")
            {
                HelpText = "The current temperature of the incubator in °C."
            });
            parameters21.Variables = observableCollection24;
            instrumentCommand14.OutputParameters = parameters21;
            instrumentCommand14.Action = delegate (Parameters p)
            {
                double num = 0.0;
                try
                {
                    num = this.Driver.ReadCurrentTemperature();
                }
                catch (Exception ex)
                {
                    throw new InstrumentException(this, ex.Message, ex);
                }
                Parameters parameters37 = new Parameters();
                ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
                observableCollection40.Add(new NumberVariable("Temperature °C")
                {
                    BaseValue = num.ToString()
                });
                parameters37.Variables = observableCollection40;
                return parameters37;
            };
            list.Add(instrumentCommand14); 
            #endregion


            #region Set Target Temp.

            //Set Target Temp.
            InstrumentCommand instrumentCommand15 = new InstrumentCommand();
            instrumentCommand15.Name = "Set Target Temp.";
            instrumentCommand15.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand15.HelpText = "Sets the target temperature of the incubator in °C.";
            Parameters parameters22 = new Parameters();
            ObservableCollection<VariableBase> observableCollection25 = new ObservableCollection<VariableBase>();
            observableCollection25.Add(new NumberVariable("Temperature °C", false)
            {
                HelpText = "The target temperature of the incubator in °C."
            });
            parameters22.Variables = observableCollection25;
            instrumentCommand15.InputParameters = parameters22;
            instrumentCommand15.Action = delegate (Parameters p)
            {
                this.Driver.SetTargetTemperature(p.GetValue<double>("Temperature °C"));
                return Parameters.Empty();
            };
            list.Add(instrumentCommand15); 
            #endregion


            #region Get Current CO2

            //Get Current CO2
            InstrumentCommand instrumentCommand16 = new InstrumentCommand();
            instrumentCommand16.Name = "Get Current CO2";
            instrumentCommand16.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand16.HelpText = "Returns the current level of CO2 in units of 1/100% of volume.";
            Parameters parameters23 = new Parameters();
            ObservableCollection<VariableBase> observableCollection26 = new ObservableCollection<VariableBase>();
            observableCollection26.Add(new NumberVariable("CO2")
            {
                HelpText = "The current level of CO2 in 1/100% of volume."
            });
            parameters23.Variables = observableCollection26;
            instrumentCommand16.OutputParameters = parameters23;
            instrumentCommand16.Action = delegate (Parameters p)
            {
                double num = 0.0;
                try
                {
                    num = this.Driver.ReadCurrentCO2();
                }
                catch (Exception ex)
                {
                    throw new InstrumentException(this, ex.Message, ex);
                }
                Parameters parameters37 = new Parameters();
                ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
                observableCollection40.Add(new NumberVariable("CO2")
                {
                    BaseValue = num.ToString()
                });
                parameters37.Variables = observableCollection40;
                return parameters37;
            };
            list.Add(instrumentCommand16); 
            #endregion

            #region Set Target CO2
            //Set Target CO2
            InstrumentCommand instrumentCommand17 = new InstrumentCommand();
            instrumentCommand17.Name = "Set Target CO2";
            instrumentCommand17.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand17.HelpText = "Sets the target level of CO2 in units of 1/100% of volume.";
            Parameters parameters24 = new Parameters();
            ObservableCollection<VariableBase> observableCollection27 = new ObservableCollection<VariableBase>();
            observableCollection27.Add(new NumberVariable("CO2", false, 0.0, double.MaxValue)
            {
                HelpText = "The target level of CO2 in 1/100% of volume."
            });
            parameters24.Variables = observableCollection27;
            instrumentCommand17.InputParameters = parameters24;
            instrumentCommand17.Action = delegate (Parameters p)
            {
                try
                {
                    this.Driver.SetTargetCO2(p.GetValue<double>("CO2"));
                }
                catch (Exception ex)
                {
                    throw new InstrumentException(this, ex.Message, ex);
                }
                return Parameters.Empty();
            };
            list.Add(instrumentCommand17); 
            #endregion

            #region Get Current Humidity
            //Get Current Humidity
            InstrumentCommand instrumentCommand18 = new InstrumentCommand();
            instrumentCommand18.Name = "Get Current Humidity";
            instrumentCommand18.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand18.HelpText = "Returns the current level of humidity in units of 1/10%.";
            Parameters parameters25 = new Parameters();
            ObservableCollection<VariableBase> observableCollection28 = new ObservableCollection<VariableBase>();
            observableCollection28.Add(new NumberVariable("Humidity")
            {
                HelpText = "The current level of humidity in 1/10%"
            });
            parameters25.Variables = observableCollection28;
            instrumentCommand18.OutputParameters = parameters25;
            instrumentCommand18.Action = delegate (Parameters p)
            {
                double num = 0.0;
                try
                {
                    num = this.Driver.ReadCurrentHumidity();
                }
                catch (Exception ex)
                {
                    throw new InstrumentException(this, ex.Message, ex);
                }
                Parameters parameters37 = new Parameters();
                ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
                observableCollection40.Add(new NumberVariable("Humidity")
                {
                    BaseValue = num.ToString()
                });
                parameters37.Variables = observableCollection40;
                return parameters37;
            };
            list.Add(instrumentCommand18); 
            #endregion

            //Set Target Humidity
            #region Set Target Humidity
            InstrumentCommand instrumentCommand19 = new InstrumentCommand();
            instrumentCommand19.Name = "Set Target Humidity";
            instrumentCommand19.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand19.HelpText = "Sets the target level of humidity in units of 1/10% relative humidity.";
            Parameters parameters26 = new Parameters();
            ObservableCollection<VariableBase> observableCollection29 = new ObservableCollection<VariableBase>();
            observableCollection29.Add(new NumberVariable("Humidity")
            {
                HelpText = "The target level of humidity in 1/10% relative humidity."
            });
            parameters26.Variables = observableCollection29;
            instrumentCommand19.InputParameters = parameters26;
            instrumentCommand19.Action = delegate (Parameters p)
            {
                this.Driver.SetTargetHumidity(p.GetValue<double>("Humidity"));
                return Parameters.Empty();
            };
            list.Add(instrumentCommand19); 
            #endregion

            #region Scan Barcode At Position
            ////Scan Barcode At Position
            //InstrumentCommand instrumentCommand20 = new InstrumentCommand();
            //instrumentCommand20.Name = "Scan Barcode At Position";
            //instrumentCommand20.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            //instrumentCommand20.HelpText = "Scans and returns the barcode value of the plate at the selected location.";
            //Parameters parameters27 = new Parameters();
            //ObservableCollection<VariableBase> observableCollection30 = new ObservableCollection<VariableBase>();
            //observableCollection30.Add(new NumberVariable("Hotel Position", true, 1.0, 100.0, 1.0)
            //{
            //    HelpText = "The hotel (referred to as a \"stack\" in the LiCONiC documentation) position (numeric) containing the plate that will be scanned."
            //});
            //observableCollection30.Add(new NumberVariable("Shelf", true, 1.0, 100.0, 1.0)
            //{
            //    HelpText = "The shelf containing the plate that will be scanned."
            //});
            //observableCollection30.Add(new NumberVariable("Timeout (sec)", false, 0.0, double.MaxValue, 0.2)
            //{
            //    HelpText = "The amount of time allotted to the \"Scan Barcode At Position\" command before it results in an error."
            //});
            //parameters27.Variables = observableCollection30;
            //instrumentCommand20.InputParameters = parameters27;
            //Parameters parameters28 = new Parameters();
            //ObservableCollection<VariableBase> observableCollection31 = new ObservableCollection<VariableBase>();
            //observableCollection31.Add(new StringVariable("Barcode")
            //{
            //    HelpText = "The barcode value of the scanned plate."
            //});
            //observableCollection31.Add(new BooleanVariable("Plate Detected")
            //{
            //    HelpText = "This is 'True' when the option 'Use Plate Presence Sensor' is set and plate was detected by the 'Plate Presence' sensor."
            //});
            //parameters28.Variables = observableCollection31;
            //instrumentCommand20.OutputParameters = parameters28;
            //instrumentCommand20.Action = delegate (Parameters p)
            //{
            //    string text = string.Empty;
            //    bool flag = false;
            //    try
            //    {
            //        double value = p.GetValue<double>("Timeout (sec)");
            //        int hotel = p.GetValue<int>("Hotel Position");
            //        int shelf = p.GetValue<int>("Shelf");
            //        ShelfRow shelfRow = Enumerable.FirstOrDefault<ShelfRow>(base.StorageManager.AllShelves, (ShelfRow s) => s.Hotel_Physical_Position == hotel && s.Shelf == shelf);
            //        if (shelfRow == null)
            //        {
            //            throw new InvalidOperationException(string.Format("Could not find a hotel or shelf at {0},{1}", hotel, shelf));
            //        }
            //        double hotelPitch = base.StorageManager.GetHotelPitch(shelfRow);
            //        Log.Trace(string.Concat(new string[]
            //        {
            //            "Scanning - Hotel ",
            //            hotel.ToString(),
            //            ", Shelf ",
            //            shelf.ToString(),
            //            ", Pitch = ",
            //            hotelPitch.ToString()
            //        }));
            //        int pitch = this.CalculatePitch(hotelPitch);
            //        this.Driver.PositionForBarcodeRead();
            //        Thread.Sleep(350);
            //        text = this.Driver.ScanBarcodeAt(hotel, shelf, pitch, base.StorageManager.GetHotelFromShelf(shelfRow).Shelves, TimeSpan.FromSeconds(value), out flag, 0);
            //        this.Driver.EndPositionForBarcodeRead();
            //    }
            //    catch (Exception ex)
            //    {
            //        throw new InstrumentException(this, ex.Message, ex);
            //    }
            //    Parameters parameters37 = new Parameters();
            //    ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
            //    observableCollection40.Add(new StringVariable("Barcode", text));
            //    observableCollection40.Add(new BooleanVariable("Plate Detected")
            //    {
            //        BaseValue = (flag && this.Driver.UseCassettePlatePresenceSensor).ToString()
            //    });
            //    parameters37.Variables = observableCollection40;
            //    return parameters37;
            //};
            //list.Add(instrumentCommand20); 
            #endregion


            #region Inventory

            ////Inventory
            //InstrumentCommand instrumentCommand21 = new InstrumentCommand();
            //instrumentCommand21.Name = "Inventory";
            //instrumentCommand21.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            //instrumentCommand21.HelpText = "Scans all shelves in the selected zone for barcodes. All detected barcodes will be updated in the content editor.";
            //Parameters parameters29 = new Parameters();
            //ObservableCollection<VariableBase> observableCollection32 = new ObservableCollection<VariableBase>();
            //observableCollection32.Add(new StringVariable("Zone")
            //{
            //    HelpText = "The selected zone to scan for barcodes. Leave empty for all shelves.  Use comma separated list for multiple zones."
            //});
            //observableCollection32.Add(new NumberVariable("Settling Time (ms)", true, 0.0, 2147483647.0, 0.0)
            //{
            //    HelpText = "The amount of time that the barcode scanner will wait to settle in between each individual barcode scan."
            //});
            //observableCollection32.Add(new NumberVariable("Timeout (sec)", false, 0.0, double.MaxValue, 0.2)
            //{
            //    HelpText = "The amount of time allotted to each barcode scan before it results in a timeout error."
            //});
            //parameters29.Variables = observableCollection32;
            //instrumentCommand21.InputParameters = parameters29;
            //instrumentCommand21.Action = delegate (Parameters p)
            //{
            //    string value = p.GetValue<string>("Zone");
            //    Log.Trace(base.InstanceName + " - Starting inventory action on zone '" + value + "'");
            //    string empty = string.Empty;
            //    try
            //    {
            //        string text = DateTime.Now.ToString(Clock.Get().DateTimeFormat);
            //        List<string> list2 = new List<string>();
            //        this.Driver.WaitForReady(TimeSpan.FromSeconds(45.0));
            //        double value2 = p.GetValue<double>("Timeout (sec)");
            //        List<string> list3 = Enumerable.ToList<string>(value.Trim().Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries));
            //        ObservableCollection<ShelfRow> observableCollection40 = null;
            //        object contentLocker = IncubatorInstrument.ContentLocker;
            //        lock (contentLocker)
            //        {
            //            observableCollection40 = base.StorageManager.AllShelves;
            //        }
            //        List<ShelfRow> list4 = new List<ShelfRow>();
            //        if (value == string.Empty || list3 == null || list3.Count == 0)
            //        {
            //            list4 = Enumerable.ToList<ShelfRow>(observableCollection40);
            //        }
            //        else
            //        {
            //            using (List<string>.Enumerator enumerator = list3.GetEnumerator())
            //            {
            //                while (enumerator.MoveNext())
            //                {
            //                    string singleZone = enumerator.Current;
            //                    foreach (ShelfRow item in Enumerable.ToList<ShelfRow>(Enumerable.Where<ShelfRow>(observableCollection40, (ShelfRow c) => c.Zone == singleZone.Trim())))
            //                    {
            //                        list4.Add(item);
            //                    }
            //                }
            //            }
            //        }
            //        foreach (ShelfRow shelfRow in list4)
            //        {
            //            if (!string.IsNullOrWhiteSpace(shelfRow.Barcode))
            //            {
            //                list2.Add(shelfRow.Barcode);
            //            }
            //        }
            //        Dictionary<string, int> dictionary = new Dictionary<string, int>();
            //        foreach (ShelfRow shelfRow2 in list4)
            //        {
            //            if (!dictionary.ContainsKey(shelfRow2.Hotel))
            //            {
            //                dictionary.Add(shelfRow2.Hotel, shelfRow2.Hotel_Physical_Position);
            //            }
            //        }
            //        List<ShelfRow> list5 = this.Driver.InventoryToDataBase(list4, dictionary, base.StorageManager, TimeSpan.FromSeconds(value2), p.GetOrDefault<int>("Settling Time (ms)", 0));
            //        RuntimeDataManager runtimeDataManager = BootStrapCache.RuntimeDataManager;
            //        string text2 = runtimeDataManager.CleanName(base.InstanceName + "_New_Barcodes");
            //        runtimeDataManager.CreateOrClearTable(text2, new string[]
            //        {
            //            "Barcode",
            //            "Hotel",
            //            "Shelf",
            //            "Time"
            //        });
            //        contentLocker = IncubatorInstrument.ContentLocker;
            //        lock (contentLocker)
            //        {
            //            using (List<ShelfRow>.Enumerator enumerator2 = list5.GetEnumerator())
            //            {
            //                while (enumerator2.MoveNext())
            //                {
            //                    ShelfRow content = enumerator2.Current;
            //                    ShelfRow shelfRow3 = Enumerable.FirstOrDefault<ShelfRow>(base.StorageManager.AllShelves, (ShelfRow r) => r.Barcode == content.Barcode && r.Shelf != content.Shelf && r.Hotel != content.Hotel);
            //                    if (shelfRow3 != null)
            //                    {
            //                        shelfRow3.Barcode = "";
            //                        Log.Trace(string.Concat(new string[]
            //                        {
            //                            base.InstanceName,
            //                            " Inventory found ",
            //                            content.Barcode,
            //                            " location has changed from ",
            //                            shelfRow3.Hotel,
            //                            ",",
            //                            shelfRow3.Shelf.ToString(),
            //                            " to ",
            //                            content.Hotel,
            //                            ",",
            //                            content.Shelf.ToString()
            //                        }));
            //                    }
            //                    ShelfRow shelfRow4 = Enumerable.FirstOrDefault<ShelfRow>(Enumerable.Where<ShelfRow>(base.StorageManager.AllShelves, (ShelfRow c) => c.Hotel == content.Hotel && c.Shelf == content.Shelf));
            //                    if (shelfRow4 == null)
            //                    {
            //                        throw new InvalidOperationException(string.Concat(new string[]
            //                        {
            //                            base.InstanceName,
            //                            " could not find a shelf to update with source name ",
            //                            content.Hotel,
            //                            " and shelf number ",
            //                            content.Shelf.ToString()
            //                        }));
            //                    }
            //                    shelfRow4.Barcode = content.Barcode;
            //                    if (!list2.Contains(shelfRow4.Barcode))
            //                    {
            //                        runtimeDataManager.InsertOnly(text2, new string[]
            //                        {
            //                            "Barcode",
            //                            "Hotel",
            //                            "Shelf",
            //                            "Time"
            //                        }, new string[]
            //                        {
            //                            shelfRow4.Barcode,
            //                            shelfRow4.Hotel,
            //                            shelfRow4.Shelf.ToString(),
            //                            text
            //                        });
            //                    }
            //                }
            //            }
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        throw new InstrumentException(this, ex.Message, ex);
            //    }
            //    Log.Trace(base.InstanceName + " - Completed inventory action on zone '" + value + "'");
            //    return Parameters.Empty();
            //};
            //instrumentCommand21.SimulatedAction = delegate (Parameters p)
            //{
            //    string empty = string.Empty;
            //    try
            //    {
            //        double value = p.GetValue<double>("Timeout (sec)");
            //        string zone = p.GetValue<string>("Zone");
            //        List<ShelfRow> list2 = Enumerable.ToList<ShelfRow>(Enumerable.Where<ShelfRow>(base.StorageManager.AllShelves, (ShelfRow c) => c.Zone == zone));
            //        Dictionary<string, int> dictionary = new Dictionary<string, int>();
            //        foreach (ShelfRow shelfRow in list2)
            //        {
            //            if (!dictionary.ContainsKey(shelfRow.Hotel))
            //            {
            //                dictionary.Add(shelfRow.Hotel, shelfRow.Hotel_Physical_Position);
            //            }
            //        }
            //        using (List<ShelfRow>.Enumerator enumerator = this.SimulateInventoryToDataBase(list2, dictionary, base.StorageManager, TimeSpan.FromSeconds(value)).GetEnumerator())
            //        {
            //            while (enumerator.MoveNext())
            //            {
            //                ShelfRow content = enumerator.Current;
            //                ShelfRow shelfRow2 = Enumerable.FirstOrDefault<ShelfRow>(Enumerable.Where<ShelfRow>(base.StorageManager.AllShelves, (ShelfRow c) => c.Hotel == content.Hotel && c.Shelf == content.Shelf));
            //                if (shelfRow2 == null)
            //                {
            //                    throw new InvalidOperationException(string.Concat(new string[]
            //                    {
            //                        base.InstanceName,
            //                        " could not find a shelf to update with source name ",
            //                        content.Hotel,
            //                        " and shelf number ",
            //                        content.Shelf.ToString()
            //                    }));
            //                }
            //                shelfRow2.Barcode = content.Barcode;
            //            }
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        throw new InstrumentException(this, ex.Message, ex);
            //    }
            //    return Parameters.Empty();
            //};
            //list.Add(instrumentCommand21); 
            #endregion

            #region Send Command
            //Send Command
            InstrumentCommand instrumentCommand22 = new InstrumentCommand();
            instrumentCommand22.Name = "Send Command";
            instrumentCommand22.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand22.HelpText = "Sends a low-level command to the instrument and returns the response.";
            instrumentCommand22.DescriptionBuilder = ((Parameters ip, Parameters op) => base.InstanceName + " - Send Command " + ip.GetValue<string>("Command"));
            Parameters parameters30 = new Parameters();
            ObservableCollection<VariableBase> observableCollection33 = new ObservableCollection<VariableBase>();
            observableCollection33.Add(new StringVariable("Command")
            {
                HelpText = "The command to send."
            });
            parameters30.Variables = observableCollection33;
            instrumentCommand22.InputParameters = parameters30;
            Parameters parameters31 = new Parameters();
            ObservableCollection<VariableBase> observableCollection34 = new ObservableCollection<VariableBase>();
            observableCollection34.Add(new StringVariable("Response")
            {
                HelpText = "The response from the instrument."
            });
            parameters31.Variables = observableCollection34;
            instrumentCommand22.OutputParameters = parameters31;
            instrumentCommand22.Action = delegate (Parameters p)
            {
                string text = this.Driver.WriteMessage(p.GetValue<string>("Command"), 50);
                Parameters parameters37 = new Parameters();
                ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
                observableCollection40.Add(new StringVariable("Response"));
                parameters37.Variables = observableCollection40;
                parameters37.SetValue<string>("Response", text);
                return parameters37;
            };
            list.Add(instrumentCommand22); 
            #endregion

            #region Start Shaker

            //Start Shaker
            InstrumentCommand instrumentCommand23 = new InstrumentCommand();
            instrumentCommand23.Name = "Start Shaker";
            instrumentCommand23.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand23.HelpText = "If the model of incubator in use is capable of shaking, this command enables the incubator to start shaking at the selected speed.";
            Parameters parameters32 = new Parameters();
            ObservableCollection<VariableBase> observableCollection35 = new ObservableCollection<VariableBase>();
            observableCollection35.Add(new NumberVariable("Speed", true, 1.0, 100.0, 10.0)
            {
                HelpText = "The speed at which the incubator shakes the plates in its inventory."
            });
            parameters32.Variables = observableCollection35;
            instrumentCommand23.InputParameters = parameters32;
            instrumentCommand23.Action = delegate (Parameters p)
            {
                this.Driver.SetShakerSpeed(p.GetValue<int>("Speed"));
                this.Driver.ActivateShaker();
                return Parameters.Empty();
            };
            list.Add(instrumentCommand23); 
            #endregion



            #region Stop Shaker
            list.Add(new InstrumentCommand
            {
                Name = "Stop Shaker",
                ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png",
                HelpText = "If the model of incubator in use is capable of shaking, this command stops any shaking that has previously been enabled.",
                Action = delegate (Parameters p)
                {
                    this.Driver.StopShaker();
                    return Parameters.Empty();
                }
            }); 
            #endregion

            #region Shake for Time

            InstrumentCommand instrumentCommand24 = new InstrumentCommand();
            instrumentCommand24.Name = "Shake for Time";
            instrumentCommand24.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand24.HelpText = "If the model of incubator in use is capable of shaking, this command enables the incubator to start shaking at the selected speed for a specified amount of time before stopping.";
            Parameters parameters33 = new Parameters();
            ObservableCollection<VariableBase> observableCollection36 = new ObservableCollection<VariableBase>();
            observableCollection36.Add(new NumberVariable("Speed", true, 1.0, 100.0, 10.0)
            {
                HelpText = "The speed at which the incubator shakes the plates in its inventory."
            });
            observableCollection36.Add(new NumberVariable("Duration (sec)", true, 1.0, 100000.0, 10.0)
            {
                HelpText = ""
            });
            parameters33.Variables = observableCollection36;
            instrumentCommand24.InputParameters = parameters33;
            instrumentCommand24.Action = delegate (Parameters p)
            {
                int value = p.GetValue<int>("Duration (sec)");
                this.Driver.SetShakerSpeed(p.GetValue<int>("Speed"));
                this.Driver.ActivateShaker();
                DateTime t = DateTime.UtcNow + TimeSpan.FromSeconds((double)value);
                do
                {
                    Thread.Sleep(1000);
                    if (DateTime.UtcNow > t)
                    {
                        goto IL_6D;
                    }
                }
                while (!this.Driver.StopHasBeenRequested);
                Log.Trace("Stop has been requested.  Ending 'Shake for Time'.");
            IL_6D:
                this.Driver.StopShaker();
                return Parameters.Empty();
            };
            list.Add(instrumentCommand24);

            #endregion

            #region Stop
            //Stop
            list.Add(new InstrumentCommand
            {
                Name = "Stop",
                HelpText = "Stops any currently running instrument commands that are waiting on status updates.",
                ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png",
                InputParameters = new Parameters(),
                IgnoreBusy = true,
                Action = delegate (Parameters p)
                {
                    if (this.Driver == null)
                    {
                        return Parameters.Empty();
                    }
                    base.LogInstrumentTrace("Requesting Incubator Stop");
                    this.Driver.StopHasBeenRequested = true;
                    Task.Factory.StartNew(delegate ()
                    {
                        Thread.Sleep(2000);
                        this.Driver.StopHasBeenRequested = false;
                    });
                    return Parameters.Empty();
                }
            });

            #endregion

            #region Send Barcode Reader Command

            //InstrumentCommand instrumentCommand25 = new InstrumentCommand();
            //instrumentCommand25.Name = "Send Barcode Reader Command";
            //instrumentCommand25.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            //instrumentCommand25.HelpText = "Sends a low-level command to the barcode reader and returns the response.";
            //instrumentCommand25.DescriptionBuilder = ((Parameters ip, Parameters op) => base.InstanceName + " - Send Command " + ip.GetValue<string>("Command"));
            //Parameters parameters34 = new Parameters();
            //ObservableCollection<VariableBase> observableCollection37 = new ObservableCollection<VariableBase>();
            //observableCollection37.Add(new StringVariable("Command")
            //{
            //    HelpText = "The command to send."
            //});
            //observableCollection37.Add(new NumberVariable("Timeout (sec)", false, 0.0, 10.0, 0.5)
            //{
            //    HelpText = "The amount of time allotted to the reader response before it results in an error."
            //});
            //parameters34.Variables = observableCollection37;
            //instrumentCommand25.InputParameters = parameters34;
            //Parameters parameters35 = new Parameters();
            //ObservableCollection<VariableBase> observableCollection38 = new ObservableCollection<VariableBase>();
            //observableCollection38.Add(new StringVariable("Response")
            //{
            //    HelpText = "The response."
            //});
            //parameters35.Variables = observableCollection38;
            //instrumentCommand25.OutputParameters = parameters35;
            //instrumentCommand25.Action = delegate (Parameters p)
            //{
            //    string baseValue;
            //    this.Driver.SendRecvBarcodeReader(p.GetValue<string>("Command"), p.GetValue<double>("Timeout (sec)"), out baseValue);
            //    Parameters parameters37 = new Parameters();
            //    ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
            //    observableCollection40.Add(new StringVariable("Response")
            //    {
            //        BaseValue = baseValue
            //    });
            //    parameters37.Variables = observableCollection40;
            //    return parameters37;
            //};
            //list.Add(instrumentCommand25);

            #endregion


            #region Rotate
            InstrumentCommand instrumentCommand26 = new InstrumentCommand();
            instrumentCommand26.Name = "Rotate";
            instrumentCommand26.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand26.HelpText = "Rotates the specified stack to be in front of the shovel.";
            Parameters parameters36 = new Parameters();
            ObservableCollection<VariableBase> observableCollection39 = new ObservableCollection<VariableBase>();
            observableCollection39.Add(new NumberVariable("Stack", true, 1.0, 2147483647.0, 1.0)
            {
                HelpText = "The stack to rotate in front of the shovel."
            });
            parameters36.Variables = observableCollection39;
            instrumentCommand26.InputParameters = parameters36;
            instrumentCommand26.Action = delegate (Parameters p)
            {
                int value = p.GetValue<int>("Stack");
                try
                {
                    this.Driver.SetStack(value);
                }
                catch (Exception ex)
                {
                    throw new InstrumentException(this, ex.Message, ex);
                }
                return Parameters.Empty();
            };
            list.Add(instrumentCommand26);
            #endregion



            #region Register Incubation
            //Register Incubation
            InstrumentCommand instrumentCommand9 = new InstrumentCommand();
            instrumentCommand9.Name = "Register Incubation";
            instrumentCommand9.HelpText = "Registers the plate incubation.";
            instrumentCommand9.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            Parameters parameters15 = new Parameters();
            ObservableCollection<VariableBase> observableCollection18 = new ObservableCollection<VariableBase>();
            observableCollection18.Add(new StringVariable("Barcode")
            {
                HelpText = "The barcode of the plate to register."
            });
            observableCollection18.Add(new StringVariable("Zone")
            {
                HelpText = "The Zone in which to incubate the plate."
            });
            observableCollection18.Add(new NumberVariable("Incubation Time (min)", false, 0.0, double.MaxValue, 10.0)
            {
                HelpText = "The duration of the incubation in minutes."
            });
            observableCollection18.Add(new BooleanVariable("Prefer Original Location", true)
            {
                HelpText = "If true, places plate in zone but in original spot if available. If false, places in first available shelf in zone."
            });
            parameters15.Variables = observableCollection18;
            instrumentCommand9.InputParameters = parameters15;
            Parameters parameters16 = new Parameters();
            ObservableCollection<VariableBase> observableCollection19 = new ObservableCollection<VariableBase>();
            observableCollection19.Add(new StringVariable("Hotel Name")
            {
                HelpText = "The name of the hotel found for incubation."
            });
            observableCollection19.Add(new NumberVariable("Shelf")
            {
                HelpText = "The shelf found for incubation."
            });
            parameters16.Variables = observableCollection19;
            instrumentCommand9.OutputParameters = parameters16;
            instrumentCommand9.IsSimulatable = false;
            instrumentCommand9.Action = delegate (Parameters p)
            {
                Parameters result;
                try
                {
                    double value = p.GetValue<double>("Incubation Time (min)");
                    string value2 = p.GetValue<string>("Barcode");
                    string text = p.GetValue<string>("Zone");
                    bool flag;
                    Dictionary<string, List<ShelfRow>> allHotelZonesWithRoom = StorageManager.GetAllHotelZonesWithRoom(this, out flag, 1);
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        if (!flag)
                        {
                            throw new InvalidOperationException("'Register Incubation' could not find an empty shelf in any zone.");
                        }
                        text = Enumerable.ElementAt<KeyValuePair<string, List<ShelfRow>>>(allHotelZonesWithRoom, 0).Value[0].Zone;
                    }
                    else if (!allHotelZonesWithRoom.ContainsKey(text))
                    {
                        throw new InvalidOperationException("'Register Incubation' could not find an empty shelf in zone '" + text + "'.");
                    }
                    bool value3 = p.GetValue<bool>("Prefer Original Location");
                    VariableBase variableBase = Enumerable.FirstOrDefault<VariableBase>(Enumerable.Where<VariableBase>(this.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == VariableNameHelper.CurrentInstrumentProcessVariableName));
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
                    if (Enumerable.Any<MethodInfo>(clock.GetType().GetMethods(), (MethodInfo m) => m.Name == "AddEventTime"))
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
                    Parameters parameters37 = new Parameters();
                    ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
                    observableCollection40.Add(new StringVariable("Hotel Name")
                    {
                        BaseValue = shelfToLoad.Hotel
                    });
                    observableCollection40.Add(new NumberVariable("Shelf")
                    {
                        BaseValue = shelfToLoad.Shelf.ToString()
                    });
                    parameters37.Variables = observableCollection40;
                    result = parameters37;
                }
                catch (Exception ex)
                {
                    throw new InstrumentException(this, ex.Message, ex);
                }
                return result;
            };
            list.Add(instrumentCommand9);
            #endregion


            #region Find In Incubation
            //Find In Incubation
            InstrumentCommand instrumentCommand8 = new InstrumentCommand();
            instrumentCommand8.Name = "Find In Incubation";
            instrumentCommand8.HelpText = "Finds a plate in incubation.";
            instrumentCommand8.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            Parameters parameters13 = new Parameters();
            ObservableCollection<VariableBase> observableCollection16 = new ObservableCollection<VariableBase>();
            observableCollection16.Add(new StringVariable("Zone")
            {
                HelpText = "The zone in which to find the plate."
            });
            parameters13.Variables = observableCollection16;
            instrumentCommand8.InputParameters = parameters13;
            Parameters parameters14 = new Parameters();
            ObservableCollection<VariableBase> observableCollection17 = new ObservableCollection<VariableBase>();
            observableCollection17.Add(new StringVariable("Hotel Name")
            {
                HelpText = "The name of the hotel where the incubating plate was found."
            });
            observableCollection17.Add(new NumberVariable("Shelf")
            {
                HelpText = "The name of the shelf where the incubating plate was found."
            });
            observableCollection17.Add(new StringVariable("Labware")
            {
                HelpText = "The labware of the incubating plate."
            });
            observableCollection17.Add(new StringVariable("Barcode")
            {
                HelpText = "The barcode of the incubating plate."
            });
            parameters14.Variables = observableCollection17;
            instrumentCommand8.OutputParameters = parameters14;
            instrumentCommand8.IsSimulatable = false;
            instrumentCommand8.Action = delegate (Parameters p)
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
                    VariableBase variableBase = Enumerable.FirstOrDefault<VariableBase>(Enumerable.Where<VariableBase>(this.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Current Labware"));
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
                Parameters parameters37 = new Parameters();
                ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
                observableCollection40.Add(new StringVariable("Hotel Name")
                {
                    BaseValue = shelfRow.Hotel
                });
                observableCollection40.Add(new NumberVariable("Shelf")
                {
                    BaseValue = shelfRow.Shelf.ToString()
                });
                observableCollection40.Add(new StringVariable("Barcode")
                {
                    BaseValue = shelfRow.Previous_Barcode
                });
                observableCollection40.Add(new StringVariable("Labware")
                {
                    BaseValue = text2
                });
                parameters37.Variables = observableCollection40;
                return parameters37;
            };
            list.Add(instrumentCommand8);
            #endregion



            #region Find In Hotel By Barcode Or Zone
            //Find In Hotel By Barcode Or Zone
            InstrumentCommand instrumentCommand5 = new InstrumentCommand();
            instrumentCommand5.Name = "Find In Hotel By Barcode Or Zone";
            instrumentCommand5.HelpText = "Find an available plate by barcode or by zone.";
            instrumentCommand5.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            Parameters parameters7 = new Parameters();
            ObservableCollection<VariableBase> observableCollection9 = new ObservableCollection<VariableBase>();
            observableCollection9.Add(new StringVariable("Barcode")
            {
                HelpText = "The barcode of the plate to find."
            });
            observableCollection9.Add(new StringVariable("Zone")
            {
                HelpText = "The zone in which to find the plate."
            });
            observableCollection9.Add(new BooleanVariable("Perform Get", true)
            {
                HelpText = "Whether or not to get the plate."
            });
            observableCollection9.Add(new BooleanVariable("Read Barcode", false)
            {
                HelpText = "Whether or not to read the plate's barcode."
            });
            parameters7.Variables = observableCollection9;
            instrumentCommand5.InputParameters = parameters7;
            Parameters parameters8 = new Parameters();
            ObservableCollection<VariableBase> observableCollection10 = new ObservableCollection<VariableBase>();
            observableCollection10.Add(new StringVariable("Hotel Name")
            {
                HelpText = "The name of the hotel where the plate was found."
            });
            observableCollection10.Add(new NumberVariable("Shelf", true)
            {
                HelpText = "The shelf where the plate was found."
            });
            observableCollection10.Add(new StringVariable("Labware")
            {
                HelpText = "The labware of the plate that was found."
            });
            observableCollection10.Add(new StringVariable("Barcode")
            {
                HelpText = "The barcode of the plate that was found."
            });
            parameters8.Variables = observableCollection10;
            instrumentCommand5.OutputParameters = parameters8;
            instrumentCommand5.IsSimulatable = false;
            instrumentCommand5.Action = delegate (Parameters p)
            {
                string barcode = p.GetValue<string>("Barcode");
                string zone = p.GetValue<string>("Zone");
                if (string.IsNullOrWhiteSpace(zone))
                {
                    zone = (Enumerable.FirstOrDefault<string>(StorageManager.GetAllHotelZonesWithPlates(this, false)) ?? "");
                }
                bool flag = false;
                ShelfRow shelfRow;
                if (string.IsNullOrWhiteSpace(barcode))
                {
                    if (string.IsNullOrWhiteSpace(zone))
                    {
                        throw new InvalidOperationException(base.InstanceName + " - Find in hotel by barcode or zone had a blank barcode and zone; one must be entered");
                    }
                    Func<string, bool> a = null;
                    shelfRow = Enumerable.FirstOrDefault<ShelfRow>(Enumerable.Where<ShelfRow>(base.StorageManager.AllShelves, delegate (ShelfRow shelf)
                    {
                        if (!string.IsNullOrWhiteSpace(shelf.Barcode))
                        {
                            IEnumerable<string> enumerable = shelf.Zone.Trim().Split(Enumerable.ToArray<char>(","), StringSplitOptions.RemoveEmptyEntries);
                            Func<string, bool> func;
                            if ((func = a) == null)
                            {
                                func = (a = ((string s) => Enumerable.Any<string>(zone.Trim().Split(Enumerable.ToArray<char>(","), StringSplitOptions.RemoveEmptyEntries), (string z) => z == s)));
                            }
                            if (Enumerable.Any<string>(enumerable, func) && !shelf.Has_Been_Run)
                            {
                                return string.IsNullOrWhiteSpace(shelf.Placed_By_Process);
                            }
                        }
                        return false;
                    }));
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
                    shelfRow = Enumerable.FirstOrDefault<ShelfRow>(Enumerable.Where<ShelfRow>(base.StorageManager.AllShelves, (ShelfRow shelf) => shelf.Barcode.Trim() == barcode.Trim()));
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
                    VariableBase variableBase = Enumerable.FirstOrDefault<VariableBase>(Enumerable.Where<VariableBase>(this.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Current Labware"));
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
                Parameters parameters37 = new Parameters();
                ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
                observableCollection40.Add(new StringVariable("Barcode")
                {
                    BaseValue = barcode
                });
                observableCollection40.Add(new NumberVariable("Shelf")
                {
                    BaseValue = shelfRow.Shelf.ToString()
                });
                observableCollection40.Add(new StringVariable("Labware")
                {
                    BaseValue = text
                });
                observableCollection40.Add(new StringVariable("Hotel Name")
                {
                    BaseValue = shelfRow.Hotel
                });
                parameters37.Variables = observableCollection40;
                return parameters37;
            };
            list.Add(instrumentCommand5);
            #endregion

            #region Register Plate In Hotel
            //Register Plate In Hotel
            InstrumentCommand instrumentCommand6 = new InstrumentCommand();
            instrumentCommand6.Name = "Register Plate In Hotel";
            instrumentCommand6.HelpText = "Attempts to finds an empty location in the hotel and registers the plate in that location.";
            instrumentCommand6.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            Parameters parameters9 = new Parameters();
            ObservableCollection<VariableBase> observableCollection11 = new ObservableCollection<VariableBase>();
            observableCollection11.Add(new StringVariable("Barcode")
            {
                HelpText = "The barcode of the plate to register."
            });
            observableCollection11.Add(new StringVariable("Zone")
            {
                HelpText = "The zone to register the plate into."
            });
            observableCollection11.Add(new StringVariable("Labware", "{Current Labware}")
            {
                HelpText = "The labware type of the plate.  Leave blank to skip updating the labware."
            });
            observableCollection11.Add(new BooleanVariable("Prefer Original Location", true)
            {
                HelpText = "If true, places plate in zone but in original spot if available. If false, places in first available shelf in zone."
            });
            parameters9.Variables = observableCollection11;
            instrumentCommand6.InputParameters = parameters9;
            Parameters parameters10 = new Parameters();
            ObservableCollection<VariableBase> observableCollection12 = new ObservableCollection<VariableBase>();
            observableCollection12.Add(new StringVariable("Hotel Name")
            {
                HelpText = "The name of the hotel that was found."
            });
            observableCollection12.Add(new NumberVariable("Shelf", true)
            {
                HelpText = "The shelf that was found."
            });
            parameters10.Variables = observableCollection12;
            instrumentCommand6.OutputParameters = parameters10;
            instrumentCommand6.IsSimulatable = false;
            instrumentCommand6.Action = delegate (Parameters p)
            {
                string str = base.InstanceName + "Register Plate In Hotel";
                string orDefault = p.GetOrDefault<string>("Barcode", string.Empty);
                if (string.IsNullOrWhiteSpace(orDefault))
                {
                    throw new InvalidOperationException(str + " was submitted a blank barcode");
                }
                bool orDefault2 = p.GetOrDefault<bool>("Prefer Original Location", true);
                //"Plate On " + InstanceName;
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
                Parameters parameters37 = new Parameters();
                ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
                observableCollection40.Add(new StringVariable("Hotel Name")
                {
                    BaseValue = shelfToLoad.Hotel
                });
                observableCollection40.Add(new NumberVariable("Shelf")
                {
                    BaseValue = shelfToLoad.Shelf.ToString()
                });
                parameters37.Variables = observableCollection40;
                return parameters37;
            };
            list.Add(instrumentCommand6);
            #endregion

            #region Dequeue Barcode From Table
            //Dequeue Barcode From Table
            InstrumentCommand instrumentCommand7 = new InstrumentCommand();
            instrumentCommand7.Name = "Dequeue Barcode From Table";
            instrumentCommand7.HelpText = "Finds a plate and removes it from the storage datatable.";
            instrumentCommand7.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            instrumentCommand7.DescriptionBuilder = ((Parameters ip, Parameters op) => base.InstanceName + " - Dequeue Barcode from Table " + ip.Get("Table Name").BaseValue);
            Parameters parameters11 = new Parameters();
            ObservableCollection<VariableBase> observableCollection13 = new ObservableCollection<VariableBase>();
            observableCollection13.Add(new StringVariable("Table Name")
            {
                HelpText = "Name of the table from which to dequeue the barcode."
            });
            observableCollection13.Add(new BooleanVariable("Any Available", true)
            {
                HelpText = "Depreciated, left for backwards compatibility."
            });
            StringVariable stringVariable = new StringVariable("No Plate Strategy", 3.ToString());
            stringVariable.HelpText = "Strategy of how to handle no plate found.";
            ObservableCollection<string> observableCollection14 = new ObservableCollection<string>();
            observableCollection14.Add(0.ToString());
            observableCollection14.Add(1.ToString());
            observableCollection14.Add(2.ToString());
            stringVariable.Options = observableCollection14;
            stringVariable.ConstrainToOptions = true;
            observableCollection13.Add(stringVariable);
            observableCollection13.Add(new StringVariable("Current Batch")
            {
                HelpText = "Constrain results to this batch."
            });
            parameters11.Variables = observableCollection13;
            instrumentCommand7.InputParameters = parameters11;
            Parameters parameters12 = new Parameters();
            ObservableCollection<VariableBase> observableCollection15 = new ObservableCollection<VariableBase>();
            observableCollection15.Add(new StringVariable("Barcode")
            {
                HelpText = "The barcode of the plate found."
            });
            observableCollection15.Add(new StringVariable("Data")
            {
                HelpText = "The data from the data column for the plate."
            });
            observableCollection15.Add(new StringVariable("Batch")
            {
                HelpText = "The batch from the batch column for the plate."
            });
            parameters12.Variables = observableCollection15;
            instrumentCommand7.OutputParameters = parameters12;
            instrumentCommand7.IsSimulatable = false;
            instrumentCommand7.Action = delegate (Parameters p)
            {
                //InstanceName + " Dequeue Barcode From Table";
                string empty = string.Empty;
                string orDefault = p.GetOrDefault<string>("Current Batch", string.Empty);
                string value = p.GetValue<string>("Table Name");
                string value2 = p.GetValue<string>("No Plate Strategy");
                WorklistResponseStrategy worklistResponseStrategy = (WorklistResponseStrategy)3;
                if (!Enum.TryParse<WorklistResponseStrategy>(value2, out worklistResponseStrategy))
                {
                    throw new InvalidOperationException("Dequeue Barcode could not parse a value for the 'No plate strategy'");
                }
                bool flag = true;
                //if (!this.AnyQueuedBarcodesReady(worklistResponseStrategy, value, true, ref empty, ref flag, orDefault))
                //{
                //    throw new InvalidOperationException("Dequeue Barcode found no ready plate in the worklist");
                //}
                if (!flag)
                {
                    throw new InvalidOperationException("Dequeue Barcode could not find a suitable plate according to the 'No plate strategy' that was present in storage");
                }
                TimePointWorklistItem timePointWorklistItem = base.StorageManager.DeQueueBarcode(value, empty, orDefault);
                CompletedTimePointWorklistItem fromWorklistItem = CompletedTimePointWorklistItem.GetFromWorklistItem(timePointWorklistItem, Clock.Get().Now);
                base.StorageManager.RecordCompletedWorklistItem(fromWorklistItem);
                Parameters parameters37 = new Parameters();
                ObservableCollection<VariableBase> observableCollection40 = new ObservableCollection<VariableBase>();
                observableCollection40.Add(new StringVariable("Barcode")
                {
                    BaseValue = empty
                });
                observableCollection40.Add(new StringVariable("Data")
                {
                    BaseValue = timePointWorklistItem.Data
                });
                observableCollection40.Add(new StringVariable("Batch")
                {
                    BaseValue = timePointWorklistItem.Batch
                });
                parameters37.Variables = observableCollection40;
                return parameters37;
            };
            list.Add(instrumentCommand7);
            #endregion


            #region Load Worklist

            //Load Worklist
            InstrumentCommand instrumentCommand10 = new InstrumentCommand();
            instrumentCommand10.Name = "Load Worklist";
            instrumentCommand10.HelpText = "Loads the plates from the specified file into a worklist table.";
            instrumentCommand10.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            Parameters parameters17 = new Parameters();
            ObservableCollection<VariableBase> observableCollection20 = new ObservableCollection<VariableBase>();
            observableCollection20.Add(new StringVariable("File Name")
            {
                IsFile = true,
                FileExtensionFilter = "Data File (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|All Files (*.*)|*.*",
                HelpText = "The file name and path."
            });
            observableCollection20.Add(new StringVariable("Table Name")
            {
                HelpText = "The name of the table to populate from the file."
            });
            observableCollection20.Add(new BooleanVariable("Clear Table", true)
            {
                HelpText = "If true, will clear the table before populating it with the data from the file."
            });
            parameters17.Variables = observableCollection20;
            instrumentCommand10.InputParameters = parameters17;
            instrumentCommand10.IsSimulatable = false;
            instrumentCommand10.Action = delegate (Parameters p)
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
            };
            list.Add(instrumentCommand10);
            #endregion

            #region Enqueue Barcode
            //Enqueue Barcode
            InstrumentCommand instrumentCommand11 = new InstrumentCommand();
            instrumentCommand11.Name = "Enqueue Barcode";
            instrumentCommand11.HelpText = "Enqueues a barcode to the specified table.";
            instrumentCommand11.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            Parameters parameters18 = new Parameters();
            ObservableCollection<VariableBase> observableCollection21 = new ObservableCollection<VariableBase>();
            observableCollection21.Add(new StringVariable("Barcode")
            {
                HelpText = "The barcode to enqueue.  If coma separated, will enqueue multiple plates."
            });
            observableCollection21.Add(new StringVariable("Table Name")
            {
                HelpText = "The name of the table in which to enqueue the barcode."
            });
            observableCollection21.Add(new BooleanVariable("Clear", false)
            {
                HelpText = "If true, will clear the table before enqueing the barcode."
            });
            parameters18.Variables = observableCollection21;
            instrumentCommand11.InputParameters = parameters18;
            instrumentCommand11.IsSimulatable = false;
            instrumentCommand11.Action = delegate (Parameters p)
            {
                string value = p.GetValue<string>("Barcode");
                string value2 = p.GetValue<string>("Table Name");
                bool orDefault = p.GetOrDefault<bool>("Clear", false);
                base.StorageManager.EnQueueBarcodes(value2, Enumerable.ToList<string>(value.Split(new char[]
                {
                    ','
                })), orDefault);
                return Parameters.Empty();
            };
            list.Add(instrumentCommand11);

            #endregion

            #region Populate Hotels
            //Populate Hotels
            InstrumentCommand instrumentCommand12 = new InstrumentCommand();
            instrumentCommand12.Name = "Populate Hotels";
            instrumentCommand12.HelpText = "Populates the hotel with plates.";
            instrumentCommand12.ImageLocation = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";
            Parameters parameters19 = new Parameters();
            ObservableCollection<VariableBase> observableCollection22 = new ObservableCollection<VariableBase>();
            observableCollection22.Add(new NumberVariable("Number of Plates", true, 0.0, 2147483647.0, 0.0)
            {
                HelpText = "The number of plates to populate the hotel with."
            });
            observableCollection22.Add(new StringVariable("Barcode Prefix")
            {
                HelpText = "The prefix for the barcode."
            });
            observableCollection22.Add(new StringVariable("Zone")
            {
                HelpText = "The zone to populate."
            });
            parameters19.Variables = observableCollection22;
            instrumentCommand12.InputParameters = parameters19;
            instrumentCommand12.IsSimulatable = false;
            instrumentCommand12.Action = delegate (Parameters p)
            {
                string value = p.GetValue<string>("Barcode Prefix");
                int value2 = p.GetValue<int>("Number of Plates");
                string value3 = p.GetValue<string>("Zone");
                bool flag;
                Dictionary<string, List<ShelfRow>> dictionary = StorageManager.GetAllHotelZonesWithRoom(this, out flag, value2);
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
                    ShelfRow shelfRow = Enumerable.ElementAt<KeyValuePair<string, List<ShelfRow>>>(dictionary, 0).Value[0];
                    Enumerable.ElementAt<KeyValuePair<string, List<ShelfRow>>>(dictionary, 0).Value.RemoveAt(0);
                    if (Enumerable.ElementAt<KeyValuePair<string, List<ShelfRow>>>(dictionary, 0).Value.Count == 0)
                    {
                        dictionary.Remove(Enumerable.ElementAt<KeyValuePair<string, List<ShelfRow>>>(dictionary, 0).Key);
                    }
                    string barcode = (value + " " + num.ToString()).Trim();
                    num++;
                    shelfRow.Barcode = barcode;
                    shelfRow.Has_Been_Run = false;
                }
                return Parameters.Empty();
            };
            list.Add(instrumentCommand12);
            #endregion




            this.Commands = list;
        }

       
        public override InstrumentProcess GetEditContentProcess()
        {
            return new EditHotelsProcess
            {
                ImageSource = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png"
            };
        }

        
        private void CalculateNextEventTimeForInputThrottle()
        {
            Clock clock = Clock.Get();
            if (Enumerable.Any<MethodInfo>(clock.GetType().GetMethods(), (MethodInfo m) => m.Name == "AddEventTime"))
            {
                VariableBase plateProcessNameVariable = Enumerable.FirstOrDefault<VariableBase>(this.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Current Plate Process");
                VariableBase workcellProcessNameVariable = Enumerable.FirstOrDefault<VariableBase>(this.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Current Workcell Process");
                if (plateProcessNameVariable != null && workcellProcessNameVariable != null)
                {
                    WorkcellProcess workcellProcess = Enumerable.FirstOrDefault<WorkcellProcess>(this.ProgramManager.CurrentProgram.Assays, (WorkcellProcess w) => w.Name == workcellProcessNameVariable.BaseValue);
                    if (workcellProcess != null)
                    {
                        Process process = Enumerable.FirstOrDefault<Process>(workcellProcess.SubProcesses, (Process p) => p.Name == plateProcessNameVariable.BaseValue);
                        if (process != null)
                        {
                            Process process2 = Enumerable.FirstOrDefault<Process>(process.SubProcesses);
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
                        VariableBase variableBase = Enumerable.FirstOrDefault<VariableBase>((process2 as InstrumentProcess).SelectedStrategy.Parameters.Variables, (VariableBase v) => v.Name.Contains("Throttle (min)"));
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
                VariableBase variableBase2 = Enumerable.FirstOrDefault<VariableBase>((process as InstrumentProcess).SelectedStrategy.Parameters.Variables, (VariableBase v) => v.Name.Contains("Throttle (min)"));
                double num2;
                if (variableBase2 != null && double.TryParse(Variable.ReplaceVariablesInText(variableBase2.BaseValue, this.ProgramManager.CurrentProgram.Variables), out num2))
                {
                    yield return num2;
                }
            }
            yield break;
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
            foreach (DataRow dataRow in Enumerable.Skip<DataRow>(Enumerable.Cast<DataRow>(dataTable.Rows), 1))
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
            foreach (TimePointWorklistItem timePointWorklistItem2 in Enumerable.OrderBy<TimePointWorklistItem, DateTime>(list, (TimePointWorklistItem i) => i.ParseTime()))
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
            double num2 = (double)num / 23.0;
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
                this.Driver.UseOffset = this.UseOffset;
                this.Driver.BarcodeOffset = this.BarcodeOffset;
                this.Driver.BarcodeSearch = this.BarcodeSearch;
                this.Driver.SetPitch = true;
                string value = base.Parameters.GetValue<string>("COM Port");
                //string value2 = base.Parameters.GetValue<string>("Barcode COM Port");
                string value2 = string.Empty;
                bool orDefault = base.Parameters.GetOrDefault<bool>("Use Plate Presence Sensor", true);
                this.Driver.StartupConfigFile = ConfigurationManager.AppDataFolder + "\\" + base.InstanceName + ".startupconfig";
                bool enableRotation = false;
                try
                {
                    enableRotation = (Enumerable.Count<string>(Enumerable.Distinct<string>(Enumerable.Select<ShelfRow, string>(base.StorageManager.AllShelves, (ShelfRow s) => s.Hotel))) > 2);
                }
                catch
                {
                    enableRotation = false;
                }
                try
                {
                    this.Driver.Initialize(value, value2, enableRotation, orDefault);
                    this.Driver.Initialize();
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
                    this.Driver.UseOffset = this.UseOffset;
                    this.Driver.BarcodeOffset = this.BarcodeOffset;
                    this.Driver.BarcodeSearch = this.BarcodeSearch;
                    this.Driver.SetPitch = true;
                    enableRotation = false;
                    try
                    {
                        enableRotation = (Enumerable.Count<string>(Enumerable.Distinct<string>(Enumerable.Select<ShelfRow, string>(base.StorageManager.AllShelves, (ShelfRow s) => s.Hotel))) > 2);
                    }
                    catch
                    {
                        enableRotation = false;
                    }
                    this.Driver.Initialize(value, value2, enableRotation, orDefault);
                    this.Driver.Initialize();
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
            try
            {
                this.Driver.RunStartupConfig();
            }
            catch (Exception ex3)
            {
                if (this.Driver != null)
                {
                    this.Shutdown();
                }
                throw ex3;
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
                PropertyInfo propertyInfo = Enumerable.FirstOrDefault<PropertyInfo>(base.GetType().GetProperties(), (PropertyInfo p) => p.Name == propertyName);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(this, value, null);
                }
            }
            catch
            {
            }
        }

        
        private IncubatorDriver Driver;

        
        public const string IconImageUri = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Icon.png";

        
        public const string TopDownImageUri = "pack://application:,,,/Liconic.Storage.Driver;component/Images/Top.png";

        
        private ProgramManager ProgramManagerPrivate;
    }
}
