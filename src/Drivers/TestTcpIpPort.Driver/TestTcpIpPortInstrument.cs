using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.RemoteExecution;
using BioFoundry.ApplicationManager.Variables;
using HandyControl.Controls;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Threading;
using TestTcpIpPort.Driver.Processes;

namespace TestTcpIpPort.Driver
{
    [Export(typeof(Instrument))]
    public class TestTcpIpPortInstrument : Instrument
    {
        //public override bool PauseHasBeenRequested {
        //    get => base.PauseHasBeenRequested;
        //    set =>
        //        { 
                
        //        base.PauseHasBeenRequested = value;

        //        if (true)
        //        {
        //            //调用设备的pause方法
        //            this.driver.pause();
        //        }
        //        else {
        //            //调用设备的resume方法
        //            this.driver.resume();
        //        }
                
        //    } }



        //private TcpIpPort tcpIpPort;

        public HiGDriver Driver;
        public TestTcpIpPortInstrument()
        {
            //base.IsRemote = true;
            //base.RemoteIP = "192.168.1.101";
            //base.RemotePort = 888;
            //tcpIpPort = new TcpIpPort();
            //tcpIpPort.HostName = "192.168.1.101";
            //tcpIpPort.Port = 888;

            base.Name = "TestTcpIp";
            base.Manufacturer = "TestTcpIp";
            base.ImageLocation = "pack://application:,,,/TestTcpIpPort.Driver;component/Images/Icon.png";
            base.TopDownImage = "pack://application:,,,/TestTcpIpPort.Driver;component/Images/Top.png";
            base.MinimumSupportedBioFoundryVersion = "3.0.0.0";
            base.WidthInMillimeters = 100;
            base.HeightInMillimeters = 100;
            base.Documentation = new InstrumentDocumentation
            {
                Connection = "The Nucleic acid extractor must be connected to the computer running Green Button Go (or the Green Button Go Remote Client) via a serial cable.",
                Installation = "For automated installation, use the 'Update' feature from within Green Button Go in the 'About' window.  \r\n\r\nTo manually install the driver, copy the following file(s) to the 'C:\\Program Files (x86)\\Green Button Go\\Drivers' folder:  \r\n```\r\nNucleicAcidExtractor.Driver.dll\r\nJAKARobotControl.dll\r\n```\r\nOmit the '(x86)' in the destination folder on 32-bit operating systems. If the file was downloaded from the Internet, it may be necessary to unblock the file. First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or uncheck the 'Unblock' button if it exists.",
                Introduction = "The " + base.Manufacturer + " " + base.Name + " driver provides an interface to the " + base.Manufacturer + " " + base.Name + " for Green Button Go.",
                RequiredHardware = base.Manufacturer + " " + base.Name + ", Control Box with AC Power Cord, E-Stop with Cable, 44-Pin D-Sub Cable (for Robot to Control Box connection), two ethernet cables (one for Nucleic acid extractor to Control Box connection, and another for Control Box to User PC Connection), and a USB Cable for the option to modify the Controller IP Address. There should also be a memory stick that ships with the JAKA Robot. This memory stick has the parameter file and software setup file.\nIf the arm is purchased with a rail, the only additional hardware items are the rail and a power supply",
                Supporting3rdPartySoftware = "Nucleic acid extractor Teach Pendant software. The setup file can be found on the memory stick that shipped with the arm."
            };

            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "Standard Reach",
                ImageUrl = "pack://application:,,,/TestTcpIpPort.Driver;component/Images/Top.png",
                WidthInMilliMeters = 100,
                HeightInMilliMeters = 100
            });

            if (base.SelectedConfiguration == null)
            {
                base.SelectedConfiguration = base.Configurations.FirstOrDefault();
            }

            base.Parameters.Variables.Add(new StringVariable("RemoteIP", "192.168.17.128")
            {
                //Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
                HelpText = "Serial ip to connect through."
            });

            base.Parameters.Variables.Add(new NumberVariable("RemotePort", true, 2400.0, 921600.0, 888)
            {
                HelpText = "Value holding the Baud Rate, which is the rate of which how much information can be sent in a certain amount of time."
            });

            base.Processes = new ObservableCollection<InstrumentProcess>
            {
                ////按顺序练手
                ////1.弹出框-测试是否正常执行到指定command
                //new TestMessageBoxShowProcess
                //{
                //    Instrument = this
                //},
                ////2.测试输入值、输出值
                // new TestInputOutProcess
                //{
                //    Instrument = this
                //},
                // //3.测试获取上一次的输出值，作为本次的输入值--连续2个command操作 
                //new TestCurInputGetFromPrevOutProcess
                //{
                //    Instrument = this
                //},
                // //4.测试循环  --1.单纯的输出。 
                //new TestCircleProcess
                //{
                //    Instrument = this
                //},
                 //5.做一个延时5分支的组件
                new TestDelayProcess
                {
                    Instrument = this
                },
                 //6.测试spin
                new TestSpinProcess
                {
                    Instrument = this
                }
            };

            Commands = new List<InstrumentCommand>
            {
                #region 1.弹出框
                new InstrumentCommand
                {
                    Name="TestMessageBoxShow",
                    ImageLocation="pack://application:,,,/TestTcpIpPort.Driver;component/Images/Icon.png",
                    HelpText="Exit naming, please enter the command",
                    SimulatedAction=delegate(Parameters p)
                    {
                        try
                        {
                            MessageBox.Show($"Parameters的参数为：{JsonConvert.SerializeObject(p)}");
                        }
                        catch(Exception ex)
                        {

                        }
                        return Parameters.Empty();
                    }
                    ,
                    Action=delegate(Parameters p)
                    {
                        try
                        {
                            MessageBox.Show($"Parameters的参数为：{JsonConvert.SerializeObject(p)}");
                        }
                        catch(Exception ex)
                        {

                        }
                        return Parameters.Empty();
                    }

                }
                #endregion
                
                #region 2.测试输入值、输出值
                ,new InstrumentCommand
                {
                    Name="TestInputOut",
                    ImageLocation="pack://application:,,,/TestTcpIpPort.Driver;component/Images/Icon.png",
                    HelpText="Log in to the nucleic acid extractor, please enter the command",
                    //AllowAsync=false,
                    //入参2个
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new StringVariable("param1")
                            {
                                HelpText="第一个参数"
                            },
                            new StringVariable("param2")
                            {
                                HelpText="第二个参数"
                            }
                        }
                    }, 
                    //出参2个
                    OutputParameters=new Parameters
                    {
                         Variables=new ObservableCollection<VariableBase>
                         {
                                new BooleanVariable("success")
                                {
                                    HelpText="socket是否成功"
                                },
                               new StringVariable("resp")
                                {
                                    HelpText="socket返回值/或 异常信息"
                                }
                         }
                    },
                    SimulatedAction=delegate(Parameters p)
                    {
                        Parameters result=new Parameters();
                        result.Variables=new ObservableCollection<VariableBase>
                        {
                            new BooleanVariable("success"),
                            new StringVariable("resp")
                        };
                        try
                        {
                            string text1=p.GetValue<string>("param1");
                            string text2=p.GetValue<string>("param2");
                            //if(!tcpIpPort.HasBeenInitialized)
                            //{
                            //      tcpIpPort.Initialize();
                            //}
                            //string resp= tcpIpPort.Write(text1+text2);
                            //result.SetValue<bool>("success",true);
                            //result.SetValue<string>("resp",resp);
                        }
                        catch(Exception ex)
                        {
                            result.SetValue<bool>("success",false);
                            result.SetValue<string>("resp",JsonConvert.SerializeObject(ex));
                        }
                        return result;
                    },
                    Action=delegate(Parameters p)
                    {
                        Parameters result=new Parameters();
                        result.Variables=new ObservableCollection<VariableBase>
                        {
                            new BooleanVariable("success"),
                            new StringVariable("resp")
                        };
                        try
                        {
                            string text1=p.GetValue<string>("param1");
                            string text2=p.GetValue<string>("param2");
                            //if(!tcpIpPort.HasBeenInitialized)
                            //{
                            //      tcpIpPort.Initialize();
                            //}
                            //string resp= tcpIpPort.Write(text1+text2);
                            //result.SetValue<bool>("success",true);
                            //result.SetValue<string>("resp",resp);
                        }
                        catch(Exception ex)
                        {
                            result.SetValue<bool>("success",false);
                            result.SetValue<string>("resp",JsonConvert.SerializeObject(ex));
                        }
                        return result;
                    }
                }
                 #endregion

                #region 3.测试获取上一次的输出值，作为本次的输入值--连续2个command操作 
                ,new InstrumentCommand
                {
                    Name="TestCurInputGetFromPrevOut",
                    ImageLocation="pack://application:,,,/TestTcpIpPort.Driver;component/Images/Icon.png",
                    HelpText="Log in to the nucleic acid extractor, please enter the command",
                    //AllowAsync=false,
                    //入参2个-----------------这两个入参  是方法2的返回值参数
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            new BooleanVariable("success"),
                            new StringVariable("resp")
                        }
                    },
                    SimulatedAction=delegate(Parameters p)
                    {
                        try
                        {
                            bool text1=p.GetValue<bool>("success");
                            string text2=p.GetValue<string>("resp");
                            //if(!tcpIpPort.HasBeenInitialized)
                            //{
                            //      tcpIpPort.Initialize();
                            //} 
                            ////string resp=$"本次命令正常执行。输出内容为：上次的succes是{text1},上次的resp是{text2}";
                            //string resp=$"This command is executed normally. The output content is: the prev successes is{text1}, and the prev resp is{text2}";
                            //tcpIpPort.Write(resp);
                        }
                        catch(Exception ex)
                        {
                        }
                        return Parameters.Empty();
                    },
                    Action=delegate(Parameters p)
                    {
                        try
                        {
                            //bool text1=p.GetValue<bool>("success");
                            //string text2=p.GetValue<string>("resp");
                            //if(!tcpIpPort.HasBeenInitialized)
                            //{
                            //      tcpIpPort.Initialize();
                            //} 
                            ////string resp=$"本次命令正常执行。输出内容为：上次的succes是{text1},上次的resp是{text2}";
                            //string resp=$"This command is executed normally. The output content is: the prev successes is{text1}, and the prev resp is{text2}";
                            //tcpIpPort.Write(resp); 

                          
                            //if(!tcpIpPort.HasBeenInitialized)
                            //{
                            //      tcpIpPort.Initialize();
                            //} 
                            ////string resp=$"本次命令正常执行。输出内容为：上次的succes是{text1},上次的resp是{text2}";
                            //string resp=$"This command is executed normally. The output content is: the prev successes is, and the prev resp is";
                            //tcpIpPort.Write(resp);
                        }
                        catch(Exception ex)
                        {
                        }
                        return Parameters.Empty();
                    }
                    #endregion 
                }

                #region 4.测试循环  --1.单纯的输出。 2.

                     ,new InstrumentCommand
                {
                    Name="TestCircle",
                    ImageLocation="pack://application:,,,/TestTcpIpPort.Driver;component/Images/Icon.png",
                    HelpText="Log in to the nucleic acid extractor, please enter the command",
                    //AllowAsync=false,
                    //入参2个-----------------这两个入参  是方法2的返回值参数
                    //InputParameters=new Parameters
                    //{
                    //    Variables=new ObservableCollection<VariableBase>
                    //    {
                    //        new BooleanVariable("success"),
                    //        new StringVariable("resp")
                    //    }
                    //},
                     SimulatedAction=delegate(Parameters p)
                    {
                        try
                        {
                           // if(!tcpIpPort.HasBeenInitialized)
                           // {
                           //       tcpIpPort.Initialize();
                           // }
                           //tcpIpPort.Write($"TestCircle--SimulatedAction:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
                        
                        }
                        catch(Exception ex)
                        {
                        }
                        return Parameters.Empty();
                    },
                    Action=delegate(Parameters p)
                    {
                        try
                        { 
                           // if(!tcpIpPort.HasBeenInitialized)
                           // {
                           //       tcpIpPort.Initialize();
                           // }
                           //tcpIpPort.Write($"TestCircle--Action:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}"); 
                         
                        
                        }
                         catch(Exception ex)
                        {
                        }
                        return Parameters.Empty();
                    }

                     }
                #endregion

                #region 5.延时
                ,new InstrumentCommand
                {
                    Name="TestDelayProcess",
                    ImageLocation="pack://application:,,,/TestTcpIpPort.Driver;component/Images/Icon.png",
                    HelpText="Exit naming, please enter the command",
                    SimulatedAction=delegate(Parameters p)
                    {
                        try
                        {
                           
                            //啥都不干
                            
                            Thread.Sleep(1000*5);

                        }
                        catch(Exception ex)
                        {

                        }
                        return Parameters.Empty();
                    }
                    ,
                    Action=delegate(Parameters p)
                    {
                        try
                        {
                           //啥都不干
                             Thread.Sleep(1000*5);
                        }
                        catch(Exception ex)
                        {

                        }
                        return Parameters.Empty();
                    }

                }
                #endregion

                 #region 6.测试spin
                ,new InstrumentCommand
                {
                    Name="TestSpinProcess",
                    ImageLocation="pack://application:,,,/TestTcpIpPort.Driver;component/Images/Icon.png",
                    HelpText="Exit naming, please enter the command",
                    SimulatedAction=delegate(Parameters p)
                    {
                        try
                        {   if (Driver == null)
            {
                Driver = new HiGDriver(delegate (string t)
                {
                    TraceLog(t);
                });
                Driver.CycleStatusUpdate += Driver_CycleStatusUpdate;
            }

                               Driver.AutoHome();
                        //double value = p.GetValue<double>("Gs");
                        //double value2 = p.GetValue<double>("Acceleration");
                        //double value3 = p.GetValue<double>("Deceleration");
                        //double value4 = p.GetValue<double>("Duration (sec)");
                           double value =0;
                        double value2 = 0;
                        double value3 = 0;
                        double value4 = 0;
                        Driver.Spin(value, value2, value3, TimeSpan.FromSeconds(value4));
                        return Parameters.Empty();
                        }
                        catch(Exception ex)
                        {

                        }
                        return Parameters.Empty();
                    }
                    ,
                    Action=delegate(Parameters p)
                    {
                        try
                        {
                             if (Driver == null)
            {
                Driver = new HiGDriver(delegate (string t)
                {
                    TraceLog(t);
                });
                Driver.CycleStatusUpdate += Driver_CycleStatusUpdate;
            }

                               Driver.AutoHome();
                        //double value = p.GetValue<double>("Gs");
                        //double value2 = p.GetValue<double>("Acceleration");
                        //double value3 = p.GetValue<double>("Deceleration");
                        //double value4 = p.GetValue<double>("Duration (sec)");
                           double value =0;
                        double value2 = 0;
                        double value3 = 0;
                        double value4 = 0;
                        Driver.Spin(value, value2, value3, TimeSpan.FromSeconds(value4));
                        return Parameters.Empty();
                        }
                        catch(Exception ex)
                        {

                        }
                        return Parameters.Empty();
                    }

                }
                #endregion
             };
        }


        /// <summary>
        /// todo--未曾被调用。 调用位置有3个，与advance有关
        /// </summary>

        public override void Initialize()
        {
            base.Initialize();
            //tcpIpPort.Initialize();

            if (Driver == null)
            {
                Driver = new HiGDriver(delegate (string t)
                {
                    TraceLog(t);
                });
                Driver.CycleStatusUpdate += Driver_CycleStatusUpdate;
            }

        }

        public override void Shutdown()
        {
            base.Shutdown();

        }
        private void Driver_CycleStatusUpdate(object sender, CycleStatusUpdateEventArgument e)
        {
            base.Progress = e.PercentCompleteZeroTo100;
        }
    }
}
