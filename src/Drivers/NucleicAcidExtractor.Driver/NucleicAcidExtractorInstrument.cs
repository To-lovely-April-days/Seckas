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
using BioFoundry.Controls.Languages;
using HandyControl.Controls;
using Newtonsoft.Json;
using NPOI.HSSF.Record;
using NPOI.SS.Formula.Functions;
using NucleicAcidExtractor.Driver.Processes;
using Org.BouncyCastle.Bcpg;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace NucleicAcidExtractor.Driver
{
    [Export(typeof(Instrument))]
    public class NucleicAcidExtractorInstrument : Instrument
    {

        public NucleDriver nucleDriver;

        public string Ip {
            get
            {
                return base.Parameters.GetValue<string>(LanguageManager.Instance.GetLangValue("RemoteIP"));
            }
            set
            {
                if (base.Parameters.GetValue<string>(LanguageManager.Instance.GetLangValue("RemoteIP")) != value)
                {
                    base.Parameters.SetValue<string>(LanguageManager.Instance.GetLangValue("RemoteIP"), value);
                    this.OnPropertyChanged(LanguageManager.Instance.GetLangValue("RemoteIP"));
                }
            }
        }

        public string Port { 
            get 
            {
                return base.Parameters.GetValue<string>(LanguageManager.Instance.GetLangValue("RemotePort"));
            } 
            set
            {
                if (base.Parameters.GetValue<string>(LanguageManager.Instance.GetLangValue("RemotePort")) != value)
                {
                    base.Parameters.SetValue<string>(LanguageManager.Instance.GetLangValue("RemotePort"), value);
                    this.OnPropertyChanged(LanguageManager.Instance.GetLangValue("RemotePort"));
                }
            } 
        }

        public string Message
        {
            get 
            {
                return base.Parameters.GetValue<string>("Message");
            }
            set 
            {
                if (base.Parameters.GetValue<string>("Message") != value)
                {
                    base.Parameters.SetValue<string>("Message", value);
                    this.OnPropertyChanged("Message");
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
                if (this.nucleDriver != null)
                {
                    this.nucleDriver.Send("ST-4");
                }
            }
        }

        //public override bool StopIsRequested
        //{
        //    get
        //    {
        //        return base.StopIsRequested;
        //    }
        //    set
        //    {
        //        base.StopIsRequested = value;
        //        if (value && this.nucleDriver != null)
        //        {
        //            this.nucleDriver.Send("EX-x");
        //        }
        //    }
        //}

        public NucleicAcidExtractorInstrument()
        {
            nucleDriver = new NucleDriver();
            base.Category = InstrumentCategory.NucleicAcidExtractor;
            base.Name = "AcidExtractor";
            base.Manufacturer = "Nucleic";
            base.ImageLocation = "pack://application:,,,/NucleicAcidExtractor.Driver;component/Images/Icon.png";
            base.TopDownImage = "pack://application:,,,/NucleicAcidExtractor.Driver;component/Images/Top.png";
            base.MinimumSupportedBioFoundryVersion = "3.0.0.0";
            base.WidthInMillimeters = 1097;
            base.HeightInMillimeters = 680;
            base.Documentation = new InstrumentDocumentation
            {
                Connection = "The Nucleic acid extractor must be connected to the computer running Green Button Go (or the Green Button Go Remote Client) via a serial cable.",
                Installation = "For automated installation, use the 'Update' feature from within Green Button Go in the 'About' window.  \r\n\r\nTo manually install the driver, copy the following file(s) to the 'C:\\Program Files (x86)\\Green Button Go\\Drivers' folder:  \r\n```\r\nNucleicAcidExtractor.Driver.dll\r\nJAKARobotControl.dll\r\n```\r\nOmit the '(x86)' in the destination folder on 32-bit operating systems. If the file was downloaded from the Internet, it may be necessary to unblock the file. First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or uncheck the 'Unblock' button if it exists.",
                Introduction = "The " + base.Manufacturer + " " + base.Name + " driver provides an interface to the " + base.Manufacturer + " " + base.Name + " for Green Button Go.",
                RequiredHardware = base.Manufacturer + " " + base.Name + ", Control Box with AC Power Cord, E-Stop with Cable, 44-Pin D-Sub Cable (for Robot to Control Box connection), two ethernet cables (one for Nucleic acid extractor to Control Box connection, and another for Control Box to User PC Connection), and a USB Cable for the option to modify the Controller IP Address. There should also be a memory stick that ships with the JAKA Robot. This memory stick has the parameter file and software setup file.\nIf the arm is purchased with a rail, the only additional hardware items are the rail and a power supply",
                Supporting3rdPartySoftware = "Nucleic acid extractor Teach Pendant software. The setup file can be found on the memory stick that shipped with the arm."
            };

            base.Nests.Clear();
            base.Nests.Add("Plate 1");
            base.Nests.Add("Plate 2");
            base.Nests.Add("Plate 3");
            base.Nests.Add("Plate 4");

            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "Standard Reach",
                ImageUrl = "pack://application:,,,/NucleicAcidExtractor.Driver;component/Images/Top.png",
                WidthInMilliMeters = 1574.8,
                HeightInMilliMeters = 1574.8
            });

            if (base.SelectedConfiguration == null)
            {
                base.SelectedConfiguration = base.Configurations.FirstOrDefault();
            }

            base.Parameters.Variables.Add(new StringVariable(LanguageManager.Instance.GetLangValue("RemoteIP"))
            {
                //Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
                HelpText = "Serial ip to connect through."
            });

            base.Parameters.Variables.Add(new NumberVariable(LanguageManager.Instance.GetLangValue("RemotePort"))
            {
                HelpText = "Value holding the Baud Rate, which is the rate of which how much information can be sent in a certain amount of time."
            });

            base.Processes = new ObservableCollection<InstrumentProcess>
            {
                //new NaeLoginProcess
                //{
                //    Instrument = this
                //},
                //new NaeSelectItemProcess
                //{
                //    Instrument = this
                //},
                //new NaeInitializationProcess
                //{
                //    Instrument = this
                //},
                new NaeRotateProcess
                {
                    Instrument = this
                },
                new NaeStartExperimentProcess
                {
                    Instrument = this
                }
                //new NaeSuspendProcess
                //{
                //    Instrument = this
                //},
                //new NaeProceedProcess
                //{
                //    Instrument = this
                //},
                //new NaeExitNamingProcess
                //{
                //    Instrument = this
                //}
            };


            Commands = new List<InstrumentCommand>
            {
                new InstrumentCommand
                {
                    Name="Login",
                    ImageLocation="pack://application:,,,/NucleicAcidExtractor.Driver;component/Images/Icon.png",
                    HelpText="Log in to the nucleic acid extractor, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text1")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("text2")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("Time consumption","5000")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    OutputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text3")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        Parameters result;
                        try
                        {
                            string text1=p.GetValue<string>("text1");
                            string text2=p.GetValue<string>("text2");
                            string time=p.GetValue<string>("Time consumption");

                            //Initialize();
                            nucleDriver.Send(text1+text2);


                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("text3")
                            };

                            nucleDriver.WaitRecive();

                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("text3",nucleDriver.Message);
                            result=parameters;
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return result;
                    }
                },
                new InstrumentCommand
                {
                    Name="Select Item",
                    ImageLocation="pack://application:,,,/NucleicAcidExtractor.Driver;component/Images/Icon.png",
                    HelpText="To select an item, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text1")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("text2")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("Time consumption","5000")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    OutputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text3")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        Parameters result;
                        try
                        {
                            string text1=p.GetValue<string>("text1");
                            string text2=p.GetValue<string>("text2");
                            string time=p.GetValue<string>("Time consumption");

                            //Initialize();
                            nucleDriver.Send(text1+text2);

                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("text3")
                            };

                            nucleDriver.WaitRecive();

                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("text3",nucleDriver.Message);
                            result=parameters;
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return result;
                    }
                },
                new InstrumentCommand
                {
                    Name="Initialization",
                    ImageLocation="pack://application:,,,/NucleicAcidExtractor.Driver;component/Images/Icon.png",
                    HelpText="Partial initialization before motion, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text1")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("text2")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("Time consumption","5000")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    OutputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text3")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        Parameters result;
                        try
                        {
                            string text1=p.GetValue<string>("text1");
                            string text2=p.GetValue<string>("text2");
                            string time=p.GetValue<string>("Time consumption");
                            //Initialize();
                            nucleDriver.Send(text1+text2);

                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("text3")
                            };

                            nucleDriver.WaitRecive();
                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("text3",nucleDriver.Message);
                            result=parameters;
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return result;
                    }
                },
                new InstrumentCommand
                {
                    Name="Rotate",
                    ImageLocation="pack://application:,,,/NucleicAcidExtractor.Driver;component/Images/Icon.png",
                    HelpText="Rotate to position x, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text1")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("text2")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("Time consumption","5000")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    OutputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text3")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        Parameters result;
                        try
                        {
                            string text1=p.GetValue<string>("text1");
                            string text2=p.GetValue<string>("text2");
                            string time=p.GetValue<string>("Time consumption");
                            //Initialize();
                            nucleDriver.Send(text1+text2);

                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("text3")
                            };

                            nucleDriver.WaitRecive();
                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("text3",nucleDriver.Message);
                            result=parameters;
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return result;
                    }
                },
                new InstrumentCommand
                {
                    Name="Start experiment",
                    ImageLocation="pack://application:,,,/NucleicAcidExtractor.Driver;component/Images/Icon.png",
                    HelpText="To start the experiment, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text1")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("text2")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("Time consumption","5000")
                            {
                                HelpText="Variable containing the barcode."
                            }

                        }
                    },
                    OutputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text3")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        Parameters result;
                        try
                        {
                            string text1=p.GetValue<string>("text1");
                            string text2=p.GetValue<string>("text2");
                            string time=p.GetValue<string>("Time consumption");

                            //Initialize();
                            nucleDriver.Send(text1+text2);

                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("text3")
                            };

                            nucleDriver.WaitRecive();
                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("text3",nucleDriver.Message);
                            result=parameters;
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return result;
                    }
                },
                new InstrumentCommand
                {
                    Name="Suspend",
                    ImageLocation="pack://application:,,,/NucleicAcidExtractor.Driver;component/Images/Icon.png",
                    HelpText="Pause, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text1")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("text2")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("Time consumption","5000")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    OutputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text3")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        Parameters result;
                        try
                        {
                            string text1=p.GetValue<string>("text1");
                            string text2=p.GetValue<string>("text2");
                            string time=p.GetValue<string>("Time consumption");

                            //Initialize();
                            nucleDriver.Send(text1+text2);

                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("text3")
                            };

                            nucleDriver.WaitRecive();
                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("text3",nucleDriver.Message);
                            result=parameters;
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return result;
                    }
                },
                new InstrumentCommand
                {
                    Name="Proceed",
                    ImageLocation="pack://application:,,,/NucleicAcidExtractor.Driver;component/Images/Icon.png",
                    HelpText="To continue, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text1")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("text2")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("Time consumption","5000")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    OutputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text3")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        Parameters result;
                        try
                        {
                            string text1=p.GetValue<string>("text1");
                            string text2=p.GetValue<string>("text2");
                            string time=p.GetValue<string>("Time consumption");

                            //Initialize();
                            nucleDriver.Send(text1+text2);

                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("text3")
                            };

                            nucleDriver.WaitRecive();
                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("text3",nucleDriver.Message);
                            result=parameters;
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return result;
                    }
                },
                new InstrumentCommand
                {
                    Name="Exit Naming",
                    ImageLocation="pack://application:,,,/NucleicAcidExtractor.Driver;component/Images/Icon.png",
                    HelpText="Exit naming, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text1")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("text2")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("Time consumption","5000")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    OutputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text3")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        Parameters result;
                        try
                        {
                            string text1=p.GetValue<string>("text1");
                            string text2=p.GetValue<string>("text2");
                            string time=p.GetValue<string>("Time consumption");

                            //Initialize();
                            nucleDriver.Send(text1+text2);

                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("text3")
                            };

                            nucleDriver.WaitRecive();
                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("text3",nucleDriver.Message);
                            result=parameters;
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return result;
                    }
                }
            };
        }

        public override void Initialize()
        {
            base.Initialize();

            bool result = false;
            if (!string.IsNullOrEmpty(Ip) && !string.IsNullOrEmpty(Port))
            {
                result= nucleDriver.Conect(Ip, Port);
            }
            if (result)
            {
                nucleDriver.Send("LG-admin,admin");
                //Thread.Sleep(1000);

                //nucleDriver.WaitRecive();
            }
            if(nucleDriver.Message== "LGE")
            {
                nucleDriver.Send("OP-Model");
                Thread.Sleep(1000);
            }

            if(nucleDriver.Message == "OPE")
            {
                nucleDriver.Send("RU-3");
                Thread.Sleep(5000);
            }

            if(nucleDriver.Message == "RTO")
            {
                
            }
        }

        public override void Shutdown()
        {
            base.Shutdown();
            if (nucleDriver.GetState())
            {
                nucleDriver.Send("EX-Model");
                nucleDriver.Disconnect();
            }
        }

        public override InstrumentCommand GetExtendNestCommand(string nest)
        {
            InstrumentCommand instrumentCommand = Commands.FirstOrDefault((InstrumentCommand c) => c.Name == "Rotate").CreateNewInstance() as InstrumentCommand;
            if (nest.Contains("Plate 1"))
            {
                instrumentCommand.InputParameters.Variables.First().BaseValue = "1";
            }
            else if(nest.Contains("Plate 2"))
            {
                instrumentCommand.InputParameters.Variables.First().BaseValue = "2";
            }
            else if (nest.Contains("Plate 3"))
            {
                instrumentCommand.InputParameters.Variables.First().BaseValue = "3";
            }
            else
            {
                instrumentCommand.InputParameters.Variables.First().BaseValue = "4";
            }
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
                    //InstrumentCommand command2 = GetExtendNestCommand(nest);
                    //if (command2 != null)
                    //{
                    //    command2.WaitForInstrumentToBeReadyBeforeExecution = true;
                    //    command2.IsAsyncronous = false;
                    //    procedure.AddWorkflow(new WorkflowCommandHandler
                    //    {
                    //        Command = command2.CreateNewInstance(),
                    //        IsAsyncronous = false
                    //    });
                    //}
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
