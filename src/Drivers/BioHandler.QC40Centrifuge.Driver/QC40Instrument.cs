using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioHandler.QC40Centrifuge.Driver.Processes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection; 

namespace BioHandler.QC40Centrifuge.Driver
{
	[Export(typeof(Instrument))]
	public class QC40Instrument : Instrument
	{
		public const string IconImageUri = "pack://application:,,,/BioHandler.QC40Centrifuge.Driver;component/Images/Icon-3.png";

		public const string TopDownImageUri = "pack://application:,,,/BioHandler.QC40Centrifuge.Driver;component/Images/Top-3.png";

		public QC40Driver Driver;

		public override bool StopIsRequested
		{
			get
			{
				return base.StopIsRequested;
			}
			set
			{
				base.StopIsRequested = value;
				if (value && Driver != null)
				{
					Driver.Stop();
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
				if (Driver != null)
				{
					Driver.Pause(value);
				}
			}
		}

		public QC40Instrument()
		{
			base.Name = "QC40 Centrifuge";
			base.Manufacturer = "BioHandler";
			base.ImageLocation = IconImageUri;
			base.TopDownImage = base.TopDownImage;
			base.Category = InstrumentCategory.Centrifugation;
			base.WidthInMillimeters = 450.0;
			base.HeithInMillimeters = 600.0;
			base.MinimumSupportedBioFoundryVersion = "1.0";
			base.Configurations.Add(new InstrumentConfiguration
			{
				Name = "QC40-4",
				ImageUrl = "pack://application:,,,/BioHandler.QC40Centrifuge.Driver;component/Images/Top-4.png",
				WidthInMilliMeters = 450.0,
				HeightInMilliMeters = 600.0
			});
			base.Configurations.Add(new InstrumentConfiguration
			{
				Name = "QC40-3",
				ImageUrl = TopDownImageUri,
				WidthInMilliMeters = 450.0,
				HeightInMilliMeters = 600.0
			});
			if (base.SelectedConfiguration == null)
			{
				base.SelectedConfiguration = base.Configurations.FirstOrDefault();
			}
			base.Documentation = new InstrumentDocumentation
			{
				Connection = "The QC40 must be connected to the computer running Green Button Go (or the Green Button Go Remote Client).",
				Installation = "Copy the BioHandler.QC40.Driver.dll file into the 'C:\\Program Files (x86)\\Green Button Go\\Drivers\\' folder on the integration computer.  Omit the '(x86)' on 32-bit operating systems.  If the file was downloaded from the Internet, it may be necessary to unblock the file.  First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or check the 'Unblock' button if it exists. Ensure that the QC40 software and companion USB to CAN drivers are installed. See QC40 documentation for more details.",
				Introduction = "The " + base.Manufacturer + " " + base.Name + " driver provides an interface to the " + base.Manufacturer + " " + base.Name + " for Green Button Go.",
				RequiredHardware = base.Manufacturer + " " + base.Name + ".",
				Supporting3rdPartySoftware = "QC40 software and USB to CAN driver."
			};
			base.Nests.Clear();
			base.Nests.Add("Bucket 1");
			base.Nests.Add("Bucket 2");

            base.Parameters.Variables.Add(new StringVariable("COM Port", SerialPort.GetPortNames().FirstOrDefault())
            {
                Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
                HelpText = "Serial port to connect through."
            });
            base.Parameters.Variables.Add(new NumberVariable("Address", isInteger: true, 1, 255, 1)
            {
                HelpText = "Modbus Address"
            });

            base.Parameters.Variables.Add(new NumberVariable("Baud Rate", isInteger: true, 2400.0, 921600.0, 9600.0)
            {
                HelpText = "Value holding the Baud Rate, which is the rate of which how much information can be sent in a certain amount of time."
            });
          
            base.Parameters.Variables.Add(new StringVariable("Parity", "Even")
            {
                HelpText = "Value holding the value of the Parity,",
                Options = new ObservableCollection<string> { "Even", "Mark", "None", "Odd", "Space" },
                ConstrainToOptions = true
            });
            base.Parameters.Variables.Add(new NumberVariable("Data Bits", isInteger: true, 0.0, 8.0, 7.0)
            {
                HelpText = "Value containing the Data Bits."
            });
            base.Parameters.Variables.Add(new StringVariable("Stop Bits", "One")
            {
                HelpText = "Value holding the stop bits for use with instrument",
                Options = new ObservableCollection<string> { "None", "One", "OnePointFive", "Two" },
                ConstrainToOptions = true
            });

            base.Processes = new ObservableCollection<InstrumentProcess>
			{
				new QC40SpinProcess
				{
					Instrument = this
				}
			};
			Commands = new List<InstrumentCommand>
			{ 
				new InstrumentCommand
				{
					Name = "Open Shield",
					ImageLocation = IconImageUri,
					HelpText = "Opens the shield and allows robot access to the specified centrifuge bucket.",
					DescriptionBuilder = (Parameters ip, Parameters op) => base.InstanceName + " - Open Shield to Bucket " + ip.GetValue<string>("Bucket"),
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new NumberVariable("Bucket", isInteger: true, 1, 2, 1)
							{
								HelpText = "The bucket to present when the shield is open."
							}
						}
					},
					Action = delegate(Parameters p)
					{
						Driver.OpenShield(p.GetValue<int>("Bucket"));
						return Parameters.Empty();
					}
				},
             
                new InstrumentCommand
				{
					Name = "Close Shield",
					ImageLocation = IconImageUri,
					HelpText = "Close Shield",
					Action = delegate
					{
						Driver.CloseShield();
						return Parameters.Empty();
					}
				},
				new InstrumentCommand
				{
					Name = "Get Speed",
					ImageLocation = IconImageUri, 
					OutputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new NumberVariable("Speed", isInteger: false) 
						}
					},
					Action = delegate
					{
						double speed = Driver.GetSpeed();
						return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new NumberVariable("Speed", isInteger: false)
								{
									BaseValue = speed.ToString()
								}
							}
						};
					}
				},

                new InstrumentCommand
                {
                    Name = "Get Force",
                    ImageLocation = IconImageUri,
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Force", isInteger: false)
                        }
                    },
                    Action = delegate
                    {
                        double force = Driver.GetCentrifugalForce();
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new NumberVariable("Force", isInteger: false)
                                {
                                    BaseValue = force.ToString()
                                }
                            }
                        };
                    }
                },

                new InstrumentCommand
				{
					Name = "Spin",
					ImageLocation = IconImageUri,
					HelpText = "Spins the centrifuge using the given parameter.",
					DescriptionBuilder = (Parameters ip, Parameters op) => base.InstanceName + " - Spin " + ip.GetValue<double>("Duration (min)") + " sec.",
					InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new NumberVariable("Gs", isInteger: true, 250.0, 4000.0, 1000.0)
							{
								HelpText = "The desired Gs: 250-4000."
							},
							new NumberVariable("Acceleration", isInteger: true, 10.0, 50.0, 40.0)
							{
								HelpText = "The desired acceleration: 10-50."
							},
							new NumberVariable("Deceleration", isInteger: true, 1.0, 50.0, 50.0)
							{
								HelpText = "The desired deceleration: 1-100%."
							},
							new NumberVariable("Duration (min)", isInteger: false, 1.0, 99, 5)
							{
								HelpText = "The duration of the spin, in seconds."
							}
						}
					},
					Action = delegate(Parameters p)
					{
						ushort value =(ushort) (p.GetValue<int>("Gs"));
                        ushort value2 =(ushort) ( p.GetValue<int>("Acceleration"));
                        ushort value3 = (ushort) (p.GetValue<int>("Deceleration"));
						double value4 = p.GetValue<double>("Duration (min)");
						Driver.Spin(value, value2, value3, TimeSpan.FromMinutes(value4));
						return Parameters.Empty();
					}
				}
			};
		}

		private Assembly Domain_AssemblyResolve(object sender, ResolveEventArgs args)
		{
			string name = new AssemblyName(args.Name).Name;
			string text = base.Parameters.GetValue<string>("Software Path") + "\\" + name + ".dll";
			if (!File.Exists(text))
			{
				return null;
			}
			return Assembly.LoadFrom(text);
		}

		public override void OnLoaded()
		{
			base.OnLoaded();
			base.Grip = NestGrip.Landscape;
		}

		public override void Initialize()
		{
			base.Initialize();
			if (Driver == null)
			{
                int addr = base.Parameters.GetValue<int>("Address");
                Driver = new QC40Driver(delegate(string t)
				{
					TraceLog(t);
				},(byte) addr);
			}
            string comNo = base.Parameters.GetValue<string>("COM Port");
            int baudRate = base.Parameters.GetValue<int>("Baud Rate");
            int dataBits = base.Parameters.GetOrDefault("Data Bits", 7);

            string parityStr = base.Parameters.GetOrDefault("Parity", "EVEN");
            Parity parity = (Parity)Enum.Parse(typeof(Parity), parityStr);

            string stopBits = base.Parameters.GetOrDefault("Stop Bits", "One");
            StopBits sBits = (StopBits)Enum.Parse(typeof(StopBits), stopBits);

            Driver.Connect(comNo, baudRate, parity,dataBits,sBits);

            Driver.CycleStatusUpdate -= Driver_CycleStatusUpdate;
            Driver.CycleStatusUpdate += Driver_CycleStatusUpdate;
			this.StopIsRequested = false;
        }

		private void Driver_CycleStatusUpdate(object sender, CycleStatusUpdateEventArgument e)
		{
			base.Progress = e.PercentCompleteZeroTo100;
		}

		public override void Shutdown()
		{
			Driver.Disconnect();
		}

		public override InstrumentCommand GetExtendNestCommand(string nest)
		{
			InstrumentCommand instrumentCommand = Commands.FirstOrDefault((InstrumentCommand c) => c.Name == "Open Shield").CreateNewInstance() as InstrumentCommand;
			if (nest.Contains("Bucket 1"))
			{
				instrumentCommand.InputParameters.Variables.First().BaseValue = "1";
			}
			else
			{
				instrumentCommand.InputParameters.Variables.First().BaseValue = "2";
			}
			return instrumentCommand;
		}

		public override InstrumentCommand GetRetractNestCommand(string nest)
		{
			return Commands.First((InstrumentCommand c) => c.Name == "Close Shield").CreateNewInstance() as InstrumentCommand;
		}

		public override IEnumerable<Procedure> BuildProcedures(Program program, IRobotInstrument robotInstrument)
		{
			bool isPlateMover = BootStrapCache.ProgramManager.CurrentProgram.Instruments.Any((Instrument i) => i is IRobotInstrument && (i as IRobotInstrument).Robot.PlateTransferStyle == PlateTransferStyle.Move);
			string title;
			foreach (string nest in base.Nests)
			{
				string nestName = base.InstanceName + ((nest == "Default") ? "" : (" " + nest));
				string variableName = "Plate On " + nestName;
				title = "Get Plate From " + nestName;
				if (!program.Procedures.Any((Procedure p) => p.Title == title) && !isPlateMover)
				{
					Procedure procedure = Procedure.Create(title, program, open: false);
					InstrumentCommand command1 = GetExtendNestCommand(nest);
					if (command1 != null)
					{
						command1.IsAsyncronous = false;
						command1.WaitForInstrumentToBeReadyBeforeExecution = true;
						procedure.AddWorkflow(new WorkflowCommandHandler
						{
							Command = command1.CreateNewInstance(),
							IsAsyncronous = false
						});
					}
					Command command = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Execute Sequence").CreateNewInstance();
					command.InputParameters.SetValue("Sequence", "Get Plate From " + nestName);
					command.InputParameters.Variables.First((VariableBase v) => v.Name == "Current Labware").BaseValue = "{Current Labware}";
					command.EstimatedCommandDuration = TimeSpan.FromSeconds(3.0);
					procedure.AddWorkflow(new WorkflowCommandHandler
					{
						Command = command
					});
					procedure.AddWorkflow(new WorkflowCommandHandler
					{
						Command = new SetVariableCommand
						{
							TargetVariable = "Plate On " + robotInstrument.InstanceName,
							Left = variableName,
							LeftIsVariable = true
						}
					});
					procedure.AddWorkflow(new WorkflowCommandHandler
					{
						Command = new SetVariableCommand
						{
							TargetVariable = variableName,
							Left = ""
						}
					});
					InstrumentCommand command2 = GetRetractNestCommand(nest);
					if (command2 != null)
					{
						command2.WaitForInstrumentToBeReadyBeforeExecution = true;
						command2.IsAsyncronous = false;
						procedure.AddWorkflow(new WorkflowCommandHandler
						{
							Command = command2.CreateNewInstance(),
							IsAsyncronous = false
						});
					}
					yield return procedure;
				}
				title = "Put Plate On " + nestName;
				if (!program.Procedures.Any((Procedure p) => p.Title == title) && !isPlateMover)
				{
					Procedure procedure2 = Procedure.Create(title, program);
					InstrumentCommand command3 = GetExtendNestCommand(nest);
					if (command3 != null)
					{
						command3.WaitForInstrumentToBeReadyBeforeExecution = true;
						command3.IsAsyncronous = false;
						procedure2.AddWorkflow(new WorkflowCommandHandler
						{
							Command = command3.CreateNewInstance(),
							IsAsyncronous = false
						});
					}
					Command command2 = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Execute Sequence").CreateNewInstance();
					command2.InputParameters.SetValue("Sequence", "Put Plate On " + nestName);
					command2.InputParameters.Variables.First((VariableBase v) => v.Name == "Current Labware").BaseValue = "{Current Labware}";
					command2.EstimatedCommandDuration = TimeSpan.FromSeconds(3.0);
					procedure2.AddWorkflow(new WorkflowCommandHandler
					{
						Command = command2
					});
					procedure2.AddWorkflow(new WorkflowCommandHandler
					{
						Command = new SetVariableCommand
						{
							TargetVariable = variableName,
							Left = "Plate On " + robotInstrument.InstanceName,
							LeftIsVariable = true
						}
					});
					procedure2.AddWorkflow(new WorkflowCommandHandler
					{
						Command = new SetVariableCommand
						{
							TargetVariable = "Plate On " + robotInstrument.InstanceName,
							Left = ""
						}
					});
					yield return procedure2;
				}
			}
		}
	}
}
