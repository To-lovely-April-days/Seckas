using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using EastWin.eMH2000.Driver.Processes;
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
using EastWin.eMH2000.Driver.Processes;
using HandyControl.Controls;
using HandyControl.Tools.Extension;
using NPOI.SS.Formula.Functions;
using BioFoundry.Controls.Languages;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml;

namespace EastWin.eMH2000.Driver
{
    [Export(typeof(Instrument))]
    public class eMH2000Instrument : Instrument
    {

        public eMH2000Driver Driver;
        public const string ImageUri = "pack://application:,,,/EastWin.eMH2000.Driver;component/Images/eMH2000.png";
        public const string TopDownImageUri = "pack://application:,,,/EastWin.eMH2000.Driver;component/Images/eMH2000 top view.png";



        public eMH2000Instrument()
        {
            base.Name = "eMH2000";
            base.Manufacturer = "EastWin";
            base.ImageLocation = ImageUri;
            base.TopDownImage = TopDownImageUri;
            base.WidthInMillimeters = 624.0;
            base.HeithInMillimeters = 460.0;
            base.MinimumSupportedBioFoundryVersion = "1.0";
            base.Category = InstrumentCategory.OSC;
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
            base.Parameters.Variables.Add(new StringVariable(LanguageManager.Instance.GetLangValue("COM Port"), SerialPort.GetPortNames().FirstOrDefault<string>())
            {
                Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
                HelpText = "The COM Port that the instrument is connected to."
            });
            base.Processes = new ObservableCollection<InstrumentProcess>
            {
                new eMH2000Process
                {
                    Instrument = this
                }
            };
            // base.Nests.Add("Nest");
            this.Commands = new List<InstrumentCommand>
            {
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Initialize"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("Initialize"),
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("通讯")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("SN码")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("软件版本")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("抓板状态")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("模块温度(℃)")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("内部温度(℃)")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("转速(rpm)")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("设备状态")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("剩余时间(s)")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("设备故障")
                            {
                                HelpText = "The response."
                            },
                        }
                    },
                    Action = delegate(Parameters p)
                    {

                        var baseValue = Driver.Initialize();
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("通讯")
                                {
                                    BaseValue = baseValue.Item1
                                },
                                new StringVariable("SN码")
                                {
                                    BaseValue = baseValue.Item2
                                },
                                new StringVariable("软件版本")
                                {
                                    BaseValue = baseValue.Item3
                                },
                                new StringVariable("抓板状态")
                                {
                                    BaseValue = baseValue.Item4
                                },
                                new StringVariable("模块温度(℃)")
                                {
                                    BaseValue = baseValue.Item5
                                },
                                new StringVariable("内部温度(℃)")
                                {
                                    BaseValue = baseValue.Item6
                                },
                                new StringVariable("转速(rpm)")
                                {
                                    BaseValue = baseValue.Item7
                                },
                                new StringVariable("设备状态")
                                {
                                    BaseValue = baseValue.Item8
                                },
                                new StringVariable("剩余时间(s)")
                                {
                                    BaseValue = baseValue.Item9
                                },
                                new StringVariable("设备故障")
                                {
                                    BaseValue = baseValue.Item10
                                }
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("SetTemperature"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("SetTemperature"),
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                             new BooleanVariable(LanguageManager.Instance.GetLangValue("sw"),true)
                             {
                                HelpText = "OK",
                             },

                             new NumberVariable(LanguageManager.Instance.GetLangValue("targetTemperature"),false,4.0,double.MaxValue,90.0)
                             {
                                HelpText = "OK",
                             },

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
                        bool sw = p.GetValue<bool>(LanguageManager.Instance.GetLangValue("sw"));
                        double temperature = p.GetValue<double>(LanguageManager.Instance.GetLangValue("targetTemperature"));
                        string baseValue = Driver.SetTemperature(sw,temperature);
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
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("ReadTemperature"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("ReadTemperature"),
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("温度控制")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("目标温度(℃)")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("模块温度(℃)")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("内部温度(℃)")
                            {
                                HelpText = "The response."
                            },
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        var baseValue = Driver.ReadTemperatureAll();

                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("温度控制")
                                {
                                    BaseValue = baseValue.Item1
                                },
                                new StringVariable("目标温度(℃)")
                                {
                                    BaseValue = baseValue.Item2
                                },
                                new StringVariable("模块温度(℃)")
                                {
                                    BaseValue = baseValue.Item3
                                },
                                new StringVariable("内部温度(℃)")
                                {
                                    BaseValue = baseValue.Item4
                                },
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("SetRotateSpeed"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("SetRotateSpeed"),
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                             new NumberVariable(LanguageManager.Instance.GetLangValue("RotateSpeed"),true,200,3000)
                             {
                                HelpText = "OK",
                             },
                             new NumberVariable(LanguageManager.Instance.GetLangValue("time"),true,0,3600)
                             {
                                HelpText = "OK",
                             },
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
                        int speed = p.GetValue<int>(LanguageManager.Instance.GetLangValue("RotateSpeed"));
                        int time = p.GetValue<int>(LanguageManager.Instance.GetLangValue("time"));
                        string baseValue = Driver.SetSpeed(speed,time);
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
                    },
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("ReadRotateSpeed"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("ReadRotateSpeed"),
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("实际速度（rpm）")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("剩余时间（s）")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("设定速度（rpm）")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("设定时间（s）")
                            {
                                HelpText = "The response."
                            },
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        var baseValue = Driver.ReadSpeedAll();
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("实际速度（rpm）")
                                {
                                    BaseValue = baseValue.Item1
                                },
                                new StringVariable("剩余时间（s）")
                                {
                                    BaseValue = baseValue.Item2
                                },
                                new StringVariable("设定速度（rpm）")
                                {
                                    BaseValue = baseValue.Item3
                                },
                                new StringVariable("设定时间（s）")
                                {
                                    BaseValue = baseValue.Item4
                                },
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Run"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("Run"),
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
                        string baseValue = Driver.Run();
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
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Stop"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("Stop"),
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
                        string baseValue = Driver.Stop();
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
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("UnLockPlate"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("UnLockPlate"),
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
                        string baseValue = Driver.UnLockPlate();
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
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("LockPlate"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("LockPlate"),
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
                        string baseValue = Driver.LockPlate();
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
                },



            };
        }

        //Initialize
        public override void Initialize()
        {
            base.Initialize();
            if (this.Driver == null)
            {
                this.Driver = new eMH2000Driver(delegate (string t)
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
            this.StopIsRequested = true;
            this.Driver.Disconnect();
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
                    BioFoundry.ApplicationManager.Commands.Command command = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Execute Sequence").CreateNewInstance();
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
                    BioFoundry.ApplicationManager.Commands.Command command2 = (robotInstrument as Instrument).Commands.First((InstrumentCommand c) => c.Name == "Execute Sequence").CreateNewInstance();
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
