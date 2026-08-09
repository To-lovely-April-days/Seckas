using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioTek.Washer.Driver;
using BioTek.Washer.Driver.Processes;
using NPOI.HPSF;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO.Ports;
using System.Linq;
using static BioFoundry.ApplicationManager.Managers.ProgramManager;

namespace BioTek.Washer.Driver
{
	[Export(typeof(Instrument))]
	public class TS50Instrument : Instrument
	{
		private WasherDriver Driver;
		private const string ImageUri = "pack://application:,,,/BioTek.Washer.Driver;component/Images/50TS.jpg";
		private const string TopDownImageUri = "pack://application:,,,/BioTek.Washer.Driver;component/Images/50TS.jpg";

		
		private bool mStop=false;
		public override bool StopIsRequested
		{
			get
			{
				return base.StopIsRequested;
			}
			set
			{
				base.StopIsRequested = value;
				if(mStop !=value)
				{
                    mStop=value;
                    if (value && this.Driver != null)
                    {
                        this.Driver.Stop();
                    }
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



		public TS50Instrument()
		{
			base.Name = "TS50";
			base.Manufacturer = "BioTek";
			base.ImageLocation = ImageUri;
			base.TopDownImage = TopDownImageUri;
			base.WidthInMillimeters = 550;
			base.HeithInMillimeters = 550;
			base.MinimumSupportedBioFoundryVersion = "1.0";
			base.Category = InstrumentCategory.Dispensers_and_Washers;
			base.Documentation = new InstrumentDocumentation
			{
				Connection = "The " + base.Name + " must be connected to the computer running BioFoundry (or the BioFoundry Remote Client) via a serial cable.",
				Installation = "Copy the driver file into the '\\Drivers\\' of run folder on the integration computer.    If the file was downloaded from the Internet, it may be necessary to unblock the file.  First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or check the 'Unblock' button if it exists.",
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
				RequiredHardware = base.Manufacturer + " " + base.Name + " and a straight through serial cable",
				Supporting3rdPartySoftware = "None."
			};
			base.Parameters.Variables.Add(new StringVariable("COM Port", SerialPort.GetPortNames().FirstOrDefault<string>())
			{
				Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
				HelpText = "The COM Port that the instrument is connected to."
			});
			base.Processes = new ObservableCollection<InstrumentProcess>
			{
				new TS50WashProcess
				{
					Instrument = this
				}
			};
			this.Commands = new List<InstrumentCommand>
			{
				new InstrumentCommand
				{
					Name = "Run Protocol",
					ImageLocation =ImageUri,
					HelpText = "Run one Wash Procedure",
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							 new StringVariable("Protocol", string.Empty, false)
							{
								HelpText = "The LHC File In Machine"
							},
						}
					},
					Action = delegate(Parameters p)
					{
						string value = p.GetValue<string>("Protocol");
						this.Driver.RunPotocol(value);
                        return Parameters.Empty();
					}
				},

				new InstrumentCommand
				{
					Name = "Pause",
					ImageLocation =ImageUri,
					HelpText = "Pause one Wash Procedure",
					Action = delegate(Parameters p)
					{
						this.Driver.Pause(true);
						return Parameters.Empty();
					}
				},

				new InstrumentCommand
				{
					Name = "Stop",
					ImageLocation =ImageUri,
					HelpText = "Stop one Wash Procedure",
					Action = delegate(Parameters p)
					{
						this.Driver.Stop();
						return Parameters.Empty();
					}
				},

				new InstrumentCommand
				{
					Name = "Get Status",
					ImageLocation =ImageUri,
					HelpText = "Get the status of machine",

					OutputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Status")
							{
								HelpText = "The status of machine"
							}
						}
					},
					Action = delegate(Parameters p)
					{
						 string baseValue = this.Driver.GetStatus();
						return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new StringVariable("Status")
								{
									BaseValue = baseValue
								}
							}
						};
					}
				}
			};
 
        }
 
		public override void Initialize()
		{
			base.Initialize();
			if (this.Driver == null)
			{
				this.Driver = new WasherDriver(delegate(string t)
				{
					base.TraceLog(t); 
				});
				this.Driver.IsFirstRun = true;
			}
			string value = base.Parameters.GetValue<string>("COM Port");
			this.Driver.Connect(value);
			this.StopIsRequested = false;
		}

		public override void Shutdown()
		{
			//this.Driver.Disconnect();
		}

	}
}
