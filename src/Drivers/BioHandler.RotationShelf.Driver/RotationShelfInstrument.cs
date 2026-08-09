using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioHandler.RotationShelf.Driver.Processes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO.Ports;
using System.Linq;
using static BioFoundry.ApplicationManager.Managers.ProgramManager;

namespace BioHandler.RotationShelf.Driver
{
	[Export(typeof(Instrument))]
	public class RotationShelfInstrument : Instrument
	{

        public RotationShelfDriver Driver; 
        public const string ImageUri = "pack://application:,,,/BioHandler.RotationShelf.Driver;component/Images/a4s.png"; 
        public const string TopDownImageUri = "pack://application:,,,/BioHandler.RotationShelf.Driver;component/Images/a4s top view.png";
     
		public RotationShelfInstrument()
		{
			base.Name = "Rotate Shelf";
			base.Manufacturer = "BioHanlder";
			base.ImageLocation = ImageUri;
			base.TopDownImage = TopDownImageUri;
			base.WidthInMillimeters = 324.0;
			base.HeithInMillimeters = 260.0;
			base.MinimumSupportedBioFoundryVersion = "1.0";
			base.Category = InstrumentCategory.Storage;
			base.Documentation = new InstrumentDocumentation
			{
				Connection = "The " + base.Name + " must be connected to the computer running BioFoundry (or the BioFoundry Remote Client) via a serial cable.",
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
				RequiredHardware = base.Manufacturer + " " + base.Name + " and a straight through CanBus cable.",
				Supporting3rdPartySoftware = "None."
			};
			base.Parameters.Variables.Add(new NumberVariable("DeviceIndex",true,0,1,0)
			{ 
				HelpText = "CanBus device index for usb type"
			});

            base.Parameters.Variables.Add(new NumberVariable("CanIndex", true, 0, 1, 0)
            {
                HelpText = "chanel index of can device"
            });

            base.Parameters.Variables.Add(new NumberVariable("InitialAngle", false, -360, 360, 0)
            {
                HelpText = "Angle for put plate"
            });

            base.Processes = new ObservableCollection<InstrumentProcess>
			{ 
                new RotationProcess
				{
					Instrument = this
				}
			};
			this.Commands = new List<InstrumentCommand>
			{
				new InstrumentCommand
				{
                    Name = "Rotation",
                    ImageLocation = ImageUri,
                    HelpText = "Rotate specifed angle",
                    InputParameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{ 
							new NumberVariable("Angle (°)", true, -360, 360,0)
						}
					},
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
						{
							new NumberVariable("ResAngle (°)")
						}
                    },
                    Action = delegate(Parameters p)
					{
						double angle = p.GetValue<double>("Angle (°)"); 
                       var initAngle=   base.Parameters.GetOrDefault<double>("InitialAngle",0d);

                        var res=	this.Driver.Rotate(angle-initAngle);
                        return new Parameters
						{
							Variables = new ObservableCollection<VariableBase>
							{
								new NumberVariable("ResAngle (°)")
								{
									BaseValue = res.ToString()
                                }
                            }
                        }; 
					}
				},

                new InstrumentCommand
                {
                    Name = "Send Data",
                    ImageLocation = ImageUri,
                    HelpText = "Send comand to shelf",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("FrameID", true, 0, 100,0),
                            new StringVariable("Value",  "IP", false),
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("ResValue")
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        int frameId = p.GetValue<int>("FrameID");
                       string data=  p.GetValue<string>("Value");
                        var res=    this.Driver.SendData(frameId,data);

                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("ResValue")
                                {
                                    BaseValue = res
                                }
                            }
                        };
                    }
                },

            };
		}

		public override void Initialize()
		{
			base.Initialize();
			if (this.Driver == null)
			{ 
                int deviceInd = base.Parameters.GetValue<int>("DeviceIndex");

                int canInd = base.Parameters.GetValue<int>("CanIndex");
                this.Driver = new RotationShelfDriver(deviceInd, canInd,delegate(string t)
				{
					base.TraceLog(t);
				});
			}
            this.Driver.Connect();

            this.StopIsRequested = false;
		}

		public override void Shutdown()
		{
			this.Driver.Close();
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
                 
                    Command command = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Execute Sequence").CreateNewInstance();
                    command.InputParameters.SetValue("Sequence", "Get Plate From " + nestName);
                    command.InputParameters.Variables.First((VariableBase v) => v.Name == "Current Labware").BaseValue = "{Current Labware}";
                    command.EstimatedCommandDuration = TimeSpan.FromSeconds(3.0);
                    command.UseProcessTimeForEstimatedDuration = true;
                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = command
                    });
                    RecordPlateMoveCommand recordPlateMoveCommand = new RecordPlateMoveCommand();
                    recordPlateMoveCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Source Nest").BaseValue = variableName;
                    recordPlateMoveCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Destination Nest").BaseValue = "Plate On " + robotInstrument.InstanceName;
                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = recordPlateMoveCommand
                    });
                    InstrumentCommand retractNestCommand = GetRetractNestCommand(nest);
                    if (retractNestCommand != null)
                    {
                        retractNestCommand.WaitForInstrumentToBeReadyBeforeExecution = true;
                        procedure.AddWorkflow(new WorkflowCommandHandler
                        {
                            Command = retractNestCommand.CreateNewInstance()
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
                    //procedure2.AddWorkflow(new WorkflowCommandHandler
                    //{
                    //    Command = new SetVariableCommand
                    //    {
                    //        TargetVariable = "Plate On " + robotInstrument.InstanceName,
                    //        Left = ""
                    //    }
                    //});
                    yield return procedure2;
                }
            }
        }

        public override InstrumentCommand GetExtendNestCommand(string nest)
        {
            InstrumentCommand instrumentCommand = Commands.FirstOrDefault((InstrumentCommand c) => c.Name == "Rotation").CreateNewInstance() as InstrumentCommand;
          instrumentCommand.InputParameters.Variables.Where(t=>t.Name== "Angle (°)") .First().BaseValue = "90";
           // instrumentCommand.InputParameters.Variables.First().BaseValue = 0; 
            return instrumentCommand;
        }

    }
}
