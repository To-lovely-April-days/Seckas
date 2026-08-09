using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.LiquidHandler;
using BioFoundry.LiquidHandler.Deck;
using BioFoundry.LiquidHandler.Processes;
using BioHandlerControl;
using LiquidTransferWorkstation.Driver.Processes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LiquidTransferWorkstation.Driver
{
    [Export(typeof(Instrument))]
    public class LiquidTransferWorkstationInstrument: SequenceBasedLiquidHandlerInstrument
    {
        /// <summary>
        /// 初始化BioHandlerRemoteControl类的新实例
        /// </summary>
        BioHandlerRemoteControl bioHandlerRemoteControl = new BioHandlerRemoteControl();

        public AutoResetEvent autoevent = new AutoResetEvent(false);

        public LiquidTransferWorkstationInstrument()
        {
            base.Category = InstrumentCategory.Liquid_Handling;
            base.Name = "LiquidTransfer";
            base.Manufacturer = "Workstation";
            base.ImageLocation = "pack://application:,,,/LiquidTransferWorkstation.Driver;component/Images/正视图biohandler.png";
            base.TopDownImage = "pack://application:,,,/LiquidTransferWorkstation.Driver;component/Images/正视图biohandler.png";
            base.MinimumSupportedBioFoundryVersion = "3.0.0.0";
            base.WidthInMillimeters = 1097;
            base.HeightInMillimeters = 680;
            base.Documentation = new InstrumentDocumentation
            {
                Connection = "The LiquidTransferWorkstation must be connected to the computer running Green Button Go (or the Green Button Go Remote Client) via a serial cable.",
                Installation = "For automated installation, use the 'Update' feature from within Green Button Go in the 'About' window.  \r\n\r\nTo manually install the driver, copy the following file(s) to the 'C:\\Program Files (x86)\\Green Button Go\\Drivers' folder:  \r\n```\r\nLiquidTransferWorkstation.Driver.dll\r\nJAKARobotControl.dll\r\n```\r\nOmit the '(x86)' in the destination folder on 32-bit operating systems. If the file was downloaded from the Internet, it may be necessary to unblock the file. First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or uncheck the 'Unblock' button if it exists.",
                Introduction = "The " + base.Manufacturer + " " + base.Name + " driver provides an interface to the " + base.Manufacturer + " " + base.Name + " for Green Button Go.",
                RequiredHardware = base.Manufacturer + " " + base.Name + ", Control Box with AC Power Cord, E-Stop with Cable, 44-Pin D-Sub Cable (for Robot to Control Box connection), two ethernet cables (one for Nucleic acid extractor to Control Box connection, and another for Control Box to User PC Connection), and a USB Cable for the option to modify the Controller IP Address. There should also be a memory stick that ships with the JAKA Robot. This memory stick has the parameter file and software setup file.\nIf the arm is purchased with a rail, the only additional hardware items are the rail and a power supply",
                Supporting3rdPartySoftware = "LiquidTransferWorkstation Teach Pendant software. The setup file can be found on the memory stick that shipped with the arm."
            };

            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "Standard Reach",
                ImageUrl = "pack://application:,,,/LiquidTransferWorkstation.Driver;component/Images/正视图biohandler.png",
                WidthInMilliMeters = 1000,
                HeightInMilliMeters = 1000
            });

            if (base.SelectedConfiguration == null)
            {
                base.SelectedConfiguration = base.Configurations.FirstOrDefault();
            }

            List<DeckLayout> defaultDeckLayouts1 = this.DefaultDeckLayouts;
            DeckLayout deckLayout1 = new DeckLayout();
            deckLayout1.Name = "i5";
            deckLayout1.DeckImageUri = "pack://application:,,,/Beckman.BiomekISeries.Driver;component/Images/i5Deck.png";
            deckLayout1.HeightInMM = 810.0;
            deckLayout1.WidthInMM = 1120.0;
            deckLayout1.NestWidth = 66.0;
            deckLayout1.NestHeight = 46.0;
            ObservableCollection<Nest> observableCollection1 = new ObservableCollection<Nest>();
            observableCollection1.Add(new Nest()
            {
                Name = "Position 1",
                X = 58.0,
                Y = 80.0,
                Height = 46.0,
                Width = 66.0
            });
            observableCollection1.Add(new Nest()
            {
                Name = "Position 2",
                X = 58.0,
                Y = 135.0,
                Height = 46.0,
                Width = 66.0
            });
            observableCollection1.Add(new Nest()
            {
                Name = "Position 3",
                X = 58.0,
                Y = 190.0,
                Height = 46.0,
                Width = 66.0
            });
            observableCollection1.Add(new Nest()
            {
                Name = "Position 4",
                X = 58.0,
                Y = 245.0,
                Height = 46.0,
                Width = 66.0
            });
            observableCollection1.Add(new Nest()
            {
                Name = "Position 5",
                X = 58.0,
                Y = 300.0,
                Height = 46.0,
                Width = 66.0
            });
            deckLayout1.Nests = observableCollection1;
            defaultDeckLayouts1.Add(deckLayout1);
            List<DeckLayout> defaultDeckLayouts2 = this.DefaultDeckLayouts;
            DeckLayout deckLayout2 = new DeckLayout();
            deckLayout2.Name = "i7";
            deckLayout2.DeckImageUri = "pack://application:,,,/Beckman.BiomekISeries.Driver;component/Images/i7Deck.png";
            deckLayout2.HeightInMM = 830.0;
            deckLayout2.WidthInMM = 1720.0;
            deckLayout2.NestWidth = 66.0;
            deckLayout2.NestHeight = 46.0;
            ObservableCollection<Nest> observableCollection2 = new ObservableCollection<Nest>();
            observableCollection2.Add(new Nest()
            {
                Name = "Position 1",
                X = 58.0,
                Y = 80.0,
                Height = 46.0,
                Width = 66.0
            });
            observableCollection2.Add(new Nest()
            {
                Name = "Position 2",
                X = 58.0,
                Y = 135.0,
                Height = 46.0,
                Width = 66.0
            });
            observableCollection2.Add(new Nest()
            {
                Name = "Position 3",
                X = 58.0,
                Y = 190.0,
                Height = 46.0,
                Width = 66.0
            });
            observableCollection2.Add(new Nest()
            {
                Name = "Position 4",
                X = 58.0,
                Y = 245.0,
                Height = 46.0,
                Width = 66.0
            });
            observableCollection2.Add(new Nest()
            {
                Name = "Position 5",
                X = 58.0,
                Y = 300.0,
                Height = 46.0,
                Width = 66.0
            });
            deckLayout2.Nests = observableCollection2;
            defaultDeckLayouts2.Add(deckLayout2);

            //base.Parameters.Variables.Add(new StringVariable("RemoteIP")
            //{
            //    HelpText = "Serial ip to connect through."
            //});

            //base.Parameters.Variables.Add(new NumberVariable("RemotePort")
            //{
            //    HelpText = "Value holding the Baud Rate, which is the rate of which how much information can be sent in a certain amount of time."
            //});

            base.Processes = new ObservableCollection<InstrumentProcess>
            {
                new LoadProjectProcess
                {
                    Instrument = this
                },
                new GetSetProcess
                {
                    Instrument = this
                },
                //new SetVariablesProcess
                //{
                //    Instrument = this
                //},
                new InitializeProcess
                {
                    Instrument = this
                },
                new RunProtocolProcess
                {
                    Instrument = this
                },
                new PauseProcess
                {
                    Instrument = this
                },
                new ConitnueProcess
                {
                    Instrument = this
                },
                new StopProcess
                {
                    Instrument = this
                },
                new SequenceProcess
                {
                    Instrument = this,
                    ImageSource="pack://application:,,,/LiquidTransferWorkstation.Driver;component/Images/正视图biohandler.png"
                }
            };

            Commands = new List<InstrumentCommand>
            {
                new InstrumentCommand
                {
                    Name="LoadProtocol",
                    ImageLocation="pack://application:,,,/LiquidTransferWorkstation.Driver;component/Images/正视图biohandler.png",
                    HelpText="Log in to the LiquidTransferWorkstation, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("param1")
                            {
                                HelpText="Variable containing the barcode."
                            },
                            new StringVariable("param2")
                            {
                                HelpText="The  file to load.",
                                IsFile=true,
                                FileExtensionFilter="BioFoundry Files (*.pro)|*.pro|All Files (*.*)|*.*",
                                CanBeEmpty = false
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
                            new StringVariable("param3")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        Parameters result=null;
                        bool cc=false;
                        try
                        {
                            string param1=p.GetValue<string>("param1");
                            string param2=p.GetValue<string>("param2");
                            string time=p.GetValue<string>("Time consumption");

                            Initialize();
                            //if (bioHandlerRemoteControl.GetStatus()?.OpenCtsable??false)
                            //{
                            //    cc= bioHandlerRemoteControl.LoadProtocol(param1+param2);
                            //}
                             if (bioHandlerRemoteControl.GetStatus().OpenCtsable)
                            {
                                cc= bioHandlerRemoteControl.LoadProtocol(param1+param2);
                            }
                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("param3")
                            };

                            //WaitRecive();

                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("param3",cc?"LoadProtocol:true":"LoadProtocol:notexist");
                            result=parameters;
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return result;
                    }
                    //SimulatedAction=delegate(Parameters p)
                    //{
                    //    Parameters result=null;
                    //    bool cc=false;
                    //    try
                    //    {
                    //        string param1=p.GetValue<string>("param1");
                    //        string param2=p.GetValue<string>("param2");
                    //        string time=p.GetValue<string>("Time consumption");

                    //        Initialize();
                    //        //if (bioHandlerRemoteControl.GetStatus()?.OpenCtsable??false)
                    //        //{
                    //        //    cc= bioHandlerRemoteControl.LoadProtocol(param1+param2);
                    //        //}
                    //         if (bioHandlerRemoteControl.GetStatus().OpenCtsable)
                    //        {
                    //            cc= bioHandlerRemoteControl.LoadProtocol(param1+param2);
                    //        }
                    //        //获取响应命令
                    //        Parameters parameters=new Parameters();
                    //        parameters.Variables = new ObservableCollection<VariableBase>
                    //        {
                    //            new StringVariable("param3")
                    //        };

                    //        //WaitRecive();

                    //        System.Threading.Thread.Sleep(int.Parse(time));

                    //        parameters.SetValue("param3",cc?"LoadProtocol:true":"LoadProtocol:notexist");
                    //        result=parameters;
                    //    }
                    //    catch(Exception ex)
                    //    {
                    //        throw new InstrumentException(this, ex.Message, ex);
                    //    }
                    //    return result;
                    //}
                },
                new InstrumentCommand
                {
                    Name="GetSetParameter",
                    ImageLocation="pack://application:,,,/LiquidTransferWorkstation.Driver;component/Images/正视图biohandler.png",
                    HelpText="Log in to the LiquidTransferWorkstation, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                             new StringVariable("V1")
                            {
                                HelpText="Variable containing the barcode."
                            },
                              new StringVariable("V2")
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
                            new StringVariable("param3")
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
                            string v1=p.GetValue<string>("V1");
                            string v2=p.GetValue<string>("V2");
  
                            string time=p.GetValue<string>("Time consumption");
                            Initialize();
                            var cc= bioHandlerRemoteControl.GetVariables();

                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("param3")
                            };

                            //WaitRecive();
                            ///暂时先注释，等待袁工修改好设置参数返回值后放开
                            //System.Threading.Thread.Sleep(int.Parse(time));
                            //cc.ForEach(x =>
                            //{
                            //    if(x.Name=="V1") x.Value=Double.Parse(v1);
                            //    if(x.Name=="V2") x.Value=Double.Parse(v2);
                            //});
                            //var sa= bioHandlerRemoteControl.SetVariables(cc);

                            //parameters.SetValue("param3",sa?"SetVariables:true":"SetVariables:false");
                            parameters.SetValue("params3",cc);
                            result=parameters;
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return result;
                    }
                    //SimulatedAction=delegate(Parameters p)
                    //{
                    //    Parameters result;
                    //    try
                    //    {
                    //        string v1=p.GetValue<string>("V1");
                    //        string v2=p.GetValue<string>("V2");
                    //        string time=p.GetValue<string>("Time consumption");
                    //        Initialize();
                    //        var cc= bioHandlerRemoteControl.GetVariables();

                    //        //获取响应命令
                    //        Parameters parameters=new Parameters();
                    //        parameters.Variables = new ObservableCollection<VariableBase>
                    //        {
                    //            new StringVariable("param3")
                    //        };

                    //        //WaitRecive();
                    //        System.Threading.Thread.Sleep(int.Parse(time));
                    //      var sa= bioHandlerRemoteControl.SetVariables(cc);

                    //        parameters.SetValue("param3",sa?"SetVariables:true":"SetVariables:false");
                    //        result=parameters;
                    //    }
                    //    catch(Exception ex)
                    //    {
                    //        throw new InstrumentException(this, ex.Message, ex);
                    //    }
                    //    return result;
                    //}
                },
                new InstrumentCommand
                {
                    Name="Initialize",
                    ImageLocation="pack://application:,,,/LiquidTransferWorkstation.Driver;component/Images/正视图biohandler.png",
                    HelpText="Log in to the LiquidTransferWorkstation, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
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
                            new StringVariable("param3")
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

                            string time=p.GetValue<string>("Time consumption");

                            Initialize();
                           var sa= bioHandlerRemoteControl.Initialize();

                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("param3")
                            };

                            //WaitRecive();

                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("param3",sa?"Initialize:true":"Initialize:false");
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
                    Name="RunProtocol",
                    ImageLocation="pack://application:,,,/LiquidTransferWorkstation.Driver;component/Images/正视图biohandler.png",
                    HelpText="Log in to the LiquidTransferWorkstation, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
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
                            new StringVariable("param3")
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

                            string time=p.GetValue<string>("Time consumption");

                            Initialize();
                             var sa = bioHandlerRemoteControl.RunProtocol();

                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("param3")
                            };

                            //WaitRecive();

                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("param3",sa?"RunProtocol:true":"RunProtocol:false");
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
                    Name="Pause",
                    ImageLocation="pack://application:,,,/LiquidTransferWorkstation.Driver;component/Images/正视图biohandler.png",
                    HelpText="Log in to the LiquidTransferWorkstation, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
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
                            new StringVariable("param3")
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

                            string time=p.GetValue<string>("Time consumption");

                            Initialize();
                           var sa= bioHandlerRemoteControl.Pause();

                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("param3")
                            };

                            //WaitRecive();

                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("param3",sa?"Pause:true":"Pause:false");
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
                    Name="Conitnue",
                    ImageLocation="pack://application:,,,/LiquidTransferWorkstation.Driver;component/Images/正视图biohandler.png",
                    HelpText="Log in to the LiquidTransferWorkstation, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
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
                            new StringVariable("param3")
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

                            string time=p.GetValue<string>("Time consumption");

                            Initialize();
                           var sa= bioHandlerRemoteControl.Continue();

                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("param3")
                            };

                            //WaitRecive();

                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("param3",sa?"Conitnue:true":"Conitnue:false");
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
                    Name="Stop",
                    ImageLocation="pack://application:,,,/LiquidTransferWorkstation.Driver;component/Images/正视图biohandler.png",
                    HelpText="Log in to the LiquidTransferWorkstation, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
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
                            new StringVariable("param3")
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

                            string time=p.GetValue<string>("Time consumption");

                            Initialize();
                             var sa = bioHandlerRemoteControl.Stop();

                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("param3")
                            };

                            //WaitRecive();

                            System.Threading.Thread.Sleep(int.Parse(time));

                            parameters.SetValue("param3",sa?"Stop:true":"Stop:false");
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


        public override async void Initialize()
        {
            //取得获取该Drive与移液工作站服务器的连接状态
            if (!bioHandlerRemoteControl.GetConnectStatus())
            {
                await bioHandlerRemoteControl.ConnectAsync();
            }
        }

        public void WaitRecive()
        {
            autoevent.WaitOne();
        }
    }
}
