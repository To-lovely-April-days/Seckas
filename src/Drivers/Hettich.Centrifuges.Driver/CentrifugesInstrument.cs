using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using Hettich.Centrifuges.Driver.Processes;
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
using Hettich.Centrifuges.Driver.Processes;
using HandyControl.Controls;
using HandyControl.Tools.Extension;
using NPOI.SS.Formula.Functions;
using BioFoundry.Controls.Languages;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml;

namespace Hettich.Centrifuges.Driver
{
    [Export(typeof(Instrument))]
    public class CentrifugesInstrument : Instrument
    {

        public CentrifugesDriver Driver;
        public const string ImageUri = "pack://application:,,,/Hettich.Centrifuges.Driver;component/Images/Centrifuges.png";
        public const string TopDownImageUri = "pack://application:,,,/Hettich.Centrifuges.Driver;component/Images/Centrifuges top view.png";



        public CentrifugesInstrument()
        {
            base.Name = "Centrifuges";
            base.Manufacturer = "Hettich";
            base.ImageLocation = ImageUri;
            base.TopDownImage = TopDownImageUri;
            base.WidthInMillimeters = 724.0;
            base.HeithInMillimeters = 460.0;
            base.MinimumSupportedBioFoundryVersion = "1.0";
            base.Category = InstrumentCategory.Centrifuge;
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
                new CentrifugesProcess
                {
                    Instrument = this
                }
            };
            // base.Nests.Add("Nest");
            this.Commands = new List<InstrumentCommand>
            {
                //new InstrumentCommand
                //{
                //    Name = LanguageManager.Instance.GetLangValue("Test"),
                //    ImageLocation = ImageUri,
                //    HelpText = LanguageManager.Instance.GetLangValue("Test"),
                //    OutputParameters = new Parameters
                //    {
                //        Variables = new ObservableCollection<VariableBase>
                //        {
                //            new StringVariable("Result")
                //            {
                //                HelpText = "The response."
                //            }
                //        }
                //    },
                //    Action = delegate(Parameters p)
                //    {
                //        string baseValue = Driver.EnqueryTelegram();
                //        return new Parameters
                //        {
                //            Variables = new ObservableCollection<VariableBase>
                //            {
                //                new StringVariable("Result")
                //                {
                //                    BaseValue = baseValue
                //                }
                //            }
                //        };
                //    }
                //},
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Initialize"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("Initialize"),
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
                        string baseValue = Driver.Initialize();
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
                    Name = LanguageManager.Instance.GetLangValue("ReadPositioningHatchState"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("ReadPositioningHatchState"),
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
                        string baseValue = Driver.ReadPositioningHatchState();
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
                    Name = LanguageManager.Instance.GetLangValue("ReadCentrifugeState1"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("ReadCentrifugeState1"),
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
                        string baseValue = Driver.ReadCentrifugeState1();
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
                    Name = LanguageManager.Instance.GetLangValue("ReadCentrifugeState2"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("ReadCentrifugeState2"),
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
                        string baseValue = Driver.ReadCentrifugeState2();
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
                    Name = LanguageManager.Instance.GetLangValue("ReadTargetRotorPosition"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("ReadTargetRotorPosition"),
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
                        string baseValue = Driver.ReadTargetRotorPosition();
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
                    Name = LanguageManager.Instance.GetLangValue("ReadTemperatureActualValue"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("ReadTemperatureActualValue"),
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
                        string baseValue = Driver.ReadTemperatureActualValue();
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
                    Name = LanguageManager.Instance.GetLangValue("SetTemperature"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("SetTemperature"),
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                             new NumberVariable(LanguageManager.Instance.GetLangValue("temperature"),true,-20,40)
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
                        int temperature = p.GetValue<int>(LanguageManager.Instance.GetLangValue("temperature"));
                        string baseValue = Driver.SetTemperature(temperature);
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
                    Name = LanguageManager.Instance.GetLangValue("OpenHatch"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("OpenHatch"),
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
                        string baseValue = Driver.OpenHatch();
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
                    Name = LanguageManager.Instance.GetLangValue("CloseHatch"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("CloseHatch"),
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
                        string baseValue = Driver.CloseHatch();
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
                    Name = LanguageManager.Instance.GetLangValue("RecallProgram"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("RecallProgram"),
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                             new NumberVariable(LanguageManager.Instance.GetLangValue("programNumber"),true,1,89)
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
                        int? programNumber = p.GetValue<int>(LanguageManager.Instance.GetLangValue("programNumber"));
                        string baseValue = Driver.RecallProgram(programNumber);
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
                    Name = LanguageManager.Instance.GetLangValue("RunProgram"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("RunProgram"),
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
                        string baseValue = Driver.RunProgram();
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
                    Name = LanguageManager.Instance.GetLangValue("StopProgram"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("StopProgram"),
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
                        string baseValue = Driver.StopProgram();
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
                    Name = LanguageManager.Instance.GetLangValue("LockUserLock5"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("LockUserLock5"),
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
                        string baseValue = Driver.LockUserLock5();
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
                    Name = LanguageManager.Instance.GetLangValue("MovePosition1"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("MovePosition1"),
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
                        string baseValue = Driver.MovePosition1();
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
                    Name = LanguageManager.Instance.GetLangValue("MovePosition2"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("MovePosition2"),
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
                        string baseValue = Driver.MovePosition2();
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
                    Name = LanguageManager.Instance.GetLangValue("MovePosition3"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("MovePosition3"),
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
                        string baseValue = Driver.MovePosition3();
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
                    Name = LanguageManager.Instance.GetLangValue("MovePosition4"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("MovePosition4"),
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
                        string baseValue = Driver.MovePosition4();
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
                //new InstrumentCommand
                //{
                //    Name = LanguageManager.Instance.GetLangValue("MovePositionFast"),
                //    ImageLocation = ImageUri,
                //    HelpText = LanguageManager.Instance.GetLangValue("MovePositionFast"),
                //    OutputParameters = new Parameters
                //    {
                //        Variables = new ObservableCollection<VariableBase>
                //        {
                //            new StringVariable("Result")
                //            {
                //                HelpText = "The response."
                //            }
                //        }
                //    },
                //    Action = delegate(Parameters p)
                //    {
                //        string baseValue = Driver.MovePositionFast();
                //        return new Parameters
                //        {
                //            Variables = new ObservableCollection<VariableBase>
                //            {
                //                new StringVariable("Result")
                //                {
                //                    BaseValue = baseValue
                //                }
                //            }
                //        };
                //    }
                //},
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("ENDMovePosition"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("ENDMovePosition"),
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
                        string baseValue = Driver.ENDMovePosition();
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
                    Name = LanguageManager.Instance.GetLangValue("TerminatePositioning"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("TerminatePositioning"),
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
                        string baseValue = Driver.TerminatePositioning();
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
                    Name = LanguageManager.Instance.GetLangValue("DefineProgram"),
                    ImageLocation = ImageUri,
                    HelpText = LanguageManager.Instance.GetLangValue("DefineProgram"),
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                             new NumberVariable(LanguageManager.Instance.GetLangValue("programNumber"),true,1,89)
                             {
                                HelpText = "OK",
                             },
                             new NumberVariable(LanguageManager.Instance.GetLangValue("runtimeMin"),true,0,999)
                             {
                                HelpText = "OK",
                             },
                             new NumberVariable(LanguageManager.Instance.GetLangValue("runtimeSec"),true,0,59)
                             {
                                HelpText = "OK",
                             },
                             new NumberVariable(LanguageManager.Instance.GetLangValue("radius"),true,10,330,110)
                             {
                                HelpText = "OK",
                             },
                             new NumberVariable(LanguageManager.Instance.GetLangValue("speed"),true,50,4500)
                             {
                                HelpText = "OK",
                             },
                             new NumberVariable(LanguageManager.Instance.GetLangValue("runUpLevel"),true,1,9)
                             {
                                HelpText = "OK",
                             },
                             new NumberVariable(LanguageManager.Instance.GetLangValue("runDownLevel"),true,0,9)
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
                        int? programNumber = p.GetValue<int>(LanguageManager.Instance.GetLangValue("programNumber"));
                        int? runtimeMin = p.GetValue<int>(LanguageManager.Instance.GetLangValue("runtimeMin"));
                        int? runtimeSec = p.GetValue<int>(LanguageManager.Instance.GetLangValue("runtimeSec"));
                        int? radius = p.GetValue<int>(LanguageManager.Instance.GetLangValue("radius"));
                        int? speed = p.GetValue<int>(LanguageManager.Instance.GetLangValue("speed"));
                        int? runUpLevel = p.GetValue<int>(LanguageManager.Instance.GetLangValue("runUpLevel"));
                        int? runDownLevel= p.GetValue<int>(LanguageManager.Instance.GetLangValue("runDownLevel"));

                        string baseValue =this.Driver.DefineProgram(programNumber,runtimeMin,runtimeSec,radius, speed,runUpLevel,runDownLevel);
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
                //new InstrumentCommand
                //{
                //    Name = LanguageManager.Instance.GetLangValue("Take Plate"),
                //    ImageLocation = ImageUri,
                //    HelpText = LanguageManager.Instance.GetLangValue("Take Plate"),
                //    InputParameters = new Parameters
                //    {
                //        Variables = new ObservableCollection<VariableBase>
                //        {
                //            new StringVariable(LanguageManager.Instance.GetLangValue("Location"),"1")
                //            {
                //                HelpText = LanguageManager.Instance.GetLangValue("Please enter") + " " + LanguageManager.Instance.GetLangValue("Location")
                //            },
                //        }
                //    },
                //    Action = delegate(Parameters p)
                //    {
                //        int location = p.GetValue<int>(LanguageManager.Instance.GetLangValue("Location"));
                //        Driver.TakePlateCommand(location);
                //        return Parameters.Empty();
                //    }
                //},
                //new InstrumentCommand
                //{
                //    Name = LanguageManager.Instance.GetLangValue("Refund Plate"),
                //    ImageLocation = ImageUri,
                //    HelpText = LanguageManager.Instance.GetLangValue("Refund Plate"),
                //    InputParameters = new Parameters
                //    {
                //        Variables = new ObservableCollection<VariableBase>
                //        {
                //            new StringVariable(LanguageManager.Instance.GetLangValue("Location"),"1")
                //            {
                //                HelpText = LanguageManager.Instance.GetLangValue("Please enter") + " " + LanguageManager.Instance.GetLangValue("Location")
                //            },
                //        }
                //    },
                //    Action = delegate(Parameters p)
                //    {
                //        int location = p.GetValue<int>(LanguageManager.Instance.GetLangValue("Location"));
                //        Driver.RefundPlateCommand(location);
                //        return Parameters.Empty();
                //    }
                //},
                //new InstrumentCommand
                //{
                //    Name = LanguageManager.Instance.GetLangValue("Rotate Location"),
                //    ImageLocation = ImageUri,
                //    HelpText = LanguageManager.Instance.GetLangValue("Rotate Location"),
                //    InputParameters = new Parameters
                //    {
                //        Variables = new ObservableCollection<VariableBase>
                //        {
                //            new StringVariable(LanguageManager.Instance.GetLangValue("Location"),"1")
                //            {
                //                HelpText = LanguageManager.Instance.GetLangValue("Please enter") + " " + LanguageManager.Instance.GetLangValue("Location")
                //            },
                //        }
                //    },
                //    Action = delegate(Parameters p)
                //    {
                //        int location = p.GetValue<int>(LanguageManager.Instance.GetLangValue("Location"));
                //        Driver.RotateLocation(location);
                //        return Parameters.Empty();
                //    }
                //},
                //new InstrumentCommand
                //{
                //    Name = LanguageManager.Instance.GetLangValue("Report Location"),
                //    ImageLocation = ImageUri,
                //    HelpText = LanguageManager.Instance.GetLangValue("Report Location"),

                //    Action = delegate(Parameters p)
                //    {
                //        int location = Driver.ReportLocation();
                //        return Parameters = new Parameters{ Variables=new ObservableCollection<VariableBase>
                //        {
                //            new NumberVariable(LanguageManager.Instance.GetLangValue("Location"),true,0,5,location)
                //            {
                //                HelpText = LanguageManager.Instance.GetLangValue("Please enter") + " " + LanguageManager.Instance.GetLangValue("Location")
                //            },
                //        }};
                //    }
                //},
                //new InstrumentCommand
                //{
                //    Name = LanguageManager.Instance.GetLangValue("SetProgram"),
                //    ImageLocation = ImageUri,
                //    HelpText = LanguageManager.Instance.GetLangValue("SetProgram"),
                //    InputParameters = new Parameters
                //    {
                //        Variables = new ObservableCollection<VariableBase>
                //        {
                //             new NumberVariable(LanguageManager.Instance.GetLangValue("Constant Speed"),true,0,9999,30)
                //             {
                //                HelpText = "OK",
                //             },
                //             new NumberVariable(LanguageManager.Instance.GetLangValue("Constant Temperature"),true,0,9999,30)
                //             {
                //                HelpText = "OK",
                //             },
                //             new NumberVariable(LanguageManager.Instance.GetLangValue("Run Time(s)"),true,0,9999,30)
                //             {
                //                HelpText = "OK,Time"
                //             }
                //        }
                //    },
                //    Action = delegate(Parameters p)
                //    {
                //        int constantSpeed = p.GetValue<int>(LanguageManager.Instance.GetLangValue("Constant Speed"));
                //        int constantTemperature= p.GetValue<int>(LanguageManager.Instance.GetLangValue("Constant Temperature"));
                //        int runTime = p.GetValue<int>(LanguageManager.Instance.GetLangValue("Run Time(s)"));
                //        this.Driver.SetProgram(constantSpeed,constantTemperature, runTime);
                //        return Parameters.Empty();
                //    }
                //},

            };
        }

        //Initialize
        public override void Initialize()
        {
            base.Initialize();
            if (this.Driver == null)
            {
                this.Driver = new CentrifugesDriver(delegate (string t)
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
