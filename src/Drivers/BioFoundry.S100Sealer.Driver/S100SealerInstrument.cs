using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using BioFoundry.S100Sealer.Driver;
using BioFoundry.S100Sealer.Driver.Processes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO.Ports;
using System.Linq;
using static BioFoundry.ApplicationManager.Managers.ProgramManager;

namespace _4titude.a4SSealer.Driver
{
	[Export(typeof(Instrument))]
	public class S100SealerInstrument : Instrument
	{ 
        public S100SealerDriver Driver; 
        public const string ImageUri = "pack://application:,,,/BioFoundry.S100Sealer.Driver;component/Images/a4s.png"; 
        public const string TopDownImageUri = "pack://application:,,,/BioFoundry.S100Sealer.Driver;component/Images/a4s top view.png";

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

		public S100SealerInstrument()
		{
			base.Name = "S100 Sealer";
			base.Manufacturer = "BioHandler";
			base.ImageLocation = ImageUri;
			base.TopDownImage = TopDownImageUri;
			base.WidthInMillimeters = 724.0;
			base.HeithInMillimeters = 230.0;
			base.MinimumSupportedBioFoundryVersion = "1.0";
			base.Category =InstrumentCategory. Sealing_and_Desealing;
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
				RequiredHardware = base.Manufacturer + " " + base.Name + " and a straight through serial cable or USB cable.",
				Supporting3rdPartySoftware = "None."
			};
			base.Parameters.Variables.Add(new StringVariable(LanguageManager.Instance.GetLangValue("COM Port"), SerialPort.GetPortNames().FirstOrDefault<string>())
			{
				Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
				HelpText = "The COM Port that the instrument is connected to."
			});
			base.Processes = new ObservableCollection<InstrumentProcess>
			{
				new S100SealerSealProcess
				{
					Instrument = this
				}
			};
			this.Commands = new List<InstrumentCommand>
			{
				new InstrumentCommand
				{
					Name = "System Reset",
					ImageLocation =ImageUri,
					HelpText = "Resets the instrument",
					Action = delegate(Parameters p)
					{
						this.Driver.SystemReset();
						return Parameters.Empty();
					}
				},
				new InstrumentCommand
				{
					Name = "Seal",
					ImageLocation =ImageUri,
					HelpText = "Sends a seal command to the instrument.",
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new BooleanVariable("Ignore Warnings", true)
							{
								HelpText = "If true, will not throw errors when status returns warning messages."
							},
							new NumberVariable("Timeout (sec)", false, 30.0, double.MaxValue,30)
							{
								HelpText = "The amount of time in seconds that is allotted to the Seal command before a timeout error is thrown."
							}
						}
					},
					Action = delegate(Parameters p)
					{
						double value = p.GetValue<double>("Timeout (sec)");
						bool orDefault = p.GetOrDefault<bool>("Ignore Warnings", true);
						this.Driver.Seal(value, orDefault);
						return Parameters.Empty();
					}
				},
			
				
				new InstrumentCommand
				{
					Name = "Send Command",
					ImageLocation =ImageUri,
					HelpText = "Sends a low-level command to the instrument and returns the response.",
					DescriptionBuilder = ((Parameters ip, Parameters op) => base.InstanceName + " - Send Command " + ip.GetValue<string>("Command")),
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Command", string.Empty, true)
							{
								HelpText = "The Command to send."
							},
							new NumberVariable("Timeout (sec)", false, 15.0, double.MaxValue,30)
							{
								HelpText = "The amount of time in seconds that is allotted to the given command before a timeout error is thrown."
							}
						}
					},
					OutputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Result")
							{
								HelpText = "The response."
							}
						}
					},
					Action = delegate(Parameters p)
					{
						string value = p.GetValue<string>("Command");
						double value2 = p.GetValue<double>("Timeout (sec)");
						string baseValue = this.Driver.SendCommand(value, value2);
						return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new StringVariable("Result")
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
				this.Driver = new S100SealerDriver(delegate(string t)
				{
					base.TraceLog(t);
				});
			}
			string value = base.Parameters.GetValue<string>(LanguageManager.Instance.GetLangValue("COM Port"));
			this.Driver.Connect(value);
			this.StopIsRequested = false;
		}

		public override void Shutdown()
		{
			this.Driver.Disconnect();
		}

		public override void HandleErrorAfterUserNotification(InstrumentCommand commandThatErrored,  RuntimeExceptionResponse userResponse)
		{
			base.HandleErrorAfterUserNotification(commandThatErrored, userResponse);
			if (commandThatErrored.Name == "System Reset")
			{
				return;
			}
			if (userResponse == RuntimeExceptionResponse.Retry && this.Driver != null)
			{
				try
				{
					this.Driver.SystemReset();
				}
				catch (Exception ex)
				{
					Log.InstrumentTrace("Error on System Reset after user selected to retry.  Error Message:" + ex.Message);
				}
			}
		}

	}
}
