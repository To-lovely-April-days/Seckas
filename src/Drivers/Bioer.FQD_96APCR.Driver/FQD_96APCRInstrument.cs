using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using Bioer.FQd_96APCR.Driver.Processes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO.Ports;
using System.Linq;
using static BioFoundry.ApplicationManager.Managers.ProgramManager;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager;
using Bioer.FQD_96APCR.Driver.Processes;
using HandyControl.Controls;
using HandyControl.Tools.Extension;
using NPOI.SS.Formula.Functions;
using BioFoundry.Controls.Languages;

namespace Bioer.FQD_96APCR.Driver
{
    [Export(typeof(Instrument))]
    public class FQD_96APCRInstrument : Instrument
    {

        public FQD_96APCRDriver Driver;
        public const string ImageUri = "pack://application:,,,/Bioer.FQD_96APCR.Driver;component/Images/FQD_96APCR.png";
        public const string TopDownImageUri = "pack://application:,,,/Bioer.FQD_96APCR.Driver;component/Images/FQD_96APCR top view.png";

        string fqdDefaultName = DateTime.Now.ToString("yyyyMMddHHmm") + ".fqd";
        string xlsDefaultName = DateTime.Now.ToString("yyyyMMddHHmm") + ".xls";

        public FQD_96APCRInstrument()
        {
            base.Name = "FQD_96APCR";
            base.Manufacturer = "Bioer";
            base.ImageLocation = ImageUri;
            base.TopDownImage = TopDownImageUri;
            base.WidthInMillimeters = 724.0;
            base.HeithInMillimeters = 460.0;
            base.MinimumSupportedBioFoundryVersion = "1.0";
            base.Category = InstrumentCategory.Thermocyclers;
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
                RequiredHardware = base.Manufacturer + " " + base.Name + " and a straight through serial cable or USB cable.",
                Supporting3rdPartySoftware = "None."
            };

            base.Processes = new ObservableCollection<InstrumentProcess>
            { 
                new FQD_96APCRProcess
                {
                    Instrument = this
                }
            };
            // base.Nests.Add("Nest");
            this.Commands = new List<InstrumentCommand>
            {

                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Open Door"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("Open Door"),
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable(LanguageManager.Instance.GetLangValue("Catalog"),"C:\\Bioer\\Gene9660\\bin")
                            {
                                HelpText = LanguageManager.Instance.GetLangValue("Please enter") + " " + LanguageManager.Instance.GetLangValue("Catalog")
                            },
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        string catalog = p.GetValue<string>(LanguageManager.Instance.GetLangValue("Catalog"));
                        Driver.OpenDoorCommand(catalog);
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Close Door"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("Close Door"),
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable(LanguageManager.Instance.GetLangValue("Catalog"),"C:\\Bioer\\Gene9660\\bin")
                            {
                                HelpText = LanguageManager.Instance.GetLangValue("Please enter")+" "+LanguageManager.Instance.GetLangValue("Catalog")
                            },
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        string catalog = p.GetValue<string>(LanguageManager.Instance.GetLangValue("Catalog"));
                        Driver.CloseDoorCommand(catalog);

                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Operation PCR"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("Operation PCR"),
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable(LanguageManager.Instance.GetLangValue("Catalog"),"C:\\Bioer\\Gene9660\\bin")
                            {
                                HelpText = LanguageManager.Instance.GetLangValue("Please enter")+" "+LanguageManager.Instance.GetLangValue("Catalog")
                            },
                            new StringVariable(LanguageManager.Instance.GetLangValue("XmlName"),"")
                            {
                                HelpText = LanguageManager.Instance.GetLangValue("Please enter")+" "+LanguageManager.Instance.GetLangValue("XmlName"),
                                IsFile = true,
                            },
                            new StringVariable(LanguageManager.Instance.GetLangValue("FqdName"),fqdDefaultName)
                            {
                                HelpText = LanguageManager.Instance.GetLangValue("Please enter")+" "+LanguageManager.Instance.GetLangValue("FqdName")
                            },
                            new StringVariable(LanguageManager.Instance.GetLangValue("XlsName"),xlsDefaultName)
                            {
                                HelpText = LanguageManager.Instance.GetLangValue("Please enter")+" "+LanguageManager.Instance.GetLangValue("XlsName")
                            },
                            new NumberVariable(LanguageManager.Instance.GetLangValue("MaxDelay(min)"),true,0,9999,180)
                            {
                                HelpText =  LanguageManager.Instance.GetLangValue("Please enter")+" "+LanguageManager.Instance.GetLangValue("MaxDelay(min)")
                            },
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        string catalog = p.GetValue<string>(LanguageManager.Instance.GetLangValue("Catalog"));
                        string xmlName = p.GetValue<string>(LanguageManager.Instance.GetLangValue("XmlName"));
                        string fqdName = p.GetValue<string>(LanguageManager.Instance.GetLangValue("FqdName"));
                        string xlsName = p.GetValue<string>(LanguageManager.Instance.GetLangValue("XlsName"));
                        int maxDelay = p.GetValue<int>(LanguageManager.Instance.GetLangValue("MaxDelay(min)"));
                        this.Driver.OperationCommand(catalog,xmlName, fqdName,xlsName,maxDelay);
                        return Parameters.Empty();
                    }
                },

            };
        }

        public override void Initialize()
        {
            base.Initialize();
            if (this.Driver == null)
            {
                this.Driver = new FQD_96APCRDriver(delegate (string t)
                {
                    base.TraceLog(t);
                });
            }
            //string value = base.Parameters.GetValue<string>("COM Port");
            //this.Driver.Connect(value);
            this.StopIsRequested = false;
        }

        public override void Shutdown()
        {
            this.StopIsRequested = true;
            //this.Driver.Disconnect();
        }

        public override InstrumentCommand GetExtendNestCommand(string nest)
        {
            InstrumentCommand instrumentCommand = this.Commands.FirstOrDefault((InstrumentCommand c) => c.Name == LanguageManager.Instance.GetLangValue("Open Door")).CreateNewInstance() as InstrumentCommand;

            return instrumentCommand;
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

                    yield return procedure2;
                }
            }
        }



    }
}
