using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using Sagian.IS.Modules.ServoShuttle;
using ServoShuttle.Driver.Process;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO.Ports;
using System.Reflection;
namespace ServoShuttle.Driver
{
    [Export(typeof(Instrument))]
    public class ServoShuttleInstrument : Instrument
    {
        ServoShuttleCommandHandler servoShuttleCommandHandler = new ServoShuttleCommandHandler(); 

        public string PortName
        {
            get
            {
                return base.Parameters.GetValue<string>("Com Port");
            }
            set
            {
                base.Parameters.SetValue<string>("Com Port", value);
                this.OnPropertyChanged("Com Port");
            }
        }
        public ServoShuttleInstrument()
        {
            servoShuttleCommandHandler.ShuttleDevice=new ServoShuttleDeviceController();
             
            Name = "ServoShuttle";
            base.Manufacturer = "ServoShuttle";
            base.ImageLocation = "pack://application:,,,/ServoShuttle.Driver;component/Images/Icon.png";
            base.TopDownImage = "pack://application:,,,/ServoShuttle.Driver;component/Images/Top.png";
            base.WidthInMillimeters = 800;
            base.HeithInMillimeters = 600;
            base.MinimumSupportedBioFoundryVersion = "1.0";
            base.Category = InstrumentCategory.ServoShuttle;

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

            base.Parameters.Variables.Add(new StringVariable("Com Port", "")
            {
                Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
                HelpText = "Serial port to PortName."
            });

            base.Processes = new ObservableCollection<InstrumentProcess>
            {
                new HomeDevicePorcess
                {
                    Instrument=this
                }
            };
            base.Commands = new List<InstrumentCommand>
            {
                new InstrumentCommand
                {
                    Name="Home Device",
                    ImageLocation="pack://application:,,,/ServoShuttle.Driver;component/Images/Icon.png",
                    HelpText=" please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Time", true, 1.0, 100.0, 1.0)
                            {
                                HelpText = "The Time"
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        try
                        {
                            //Home_CommandParameters home_CommandParameters = new Home_CommandParameters();
                            //home_CommandParameters.Time=p.GetValue<int>("Time");
                            //home_CommandParameters.COMPort=PortName;
                            //GetMethod1("Home",home_CommandParameters);
                            servoShuttleCommandHandler.ShuttleDevice.Home();
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name="Initialize",
                    ImageLocation="pack://application:,,,/ServoShuttle.Driver;component/Images/Icon.png",
                    HelpText=" please enter the command",

                    Action=delegate(Parameters p)
                    {
                        try
                        {
                            servoShuttleCommandHandler.ShuttleDevice.Initialize();
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name="Move To Position",
                    ImageLocation="pack://application:,,,/ServoShuttle.Driver;component/Images/Icon.png",
                    HelpText=" please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Time", true, 1.0, 100.0, 1.0)
                            {
                                HelpText = "The Time"
                            },
                            new StringVariable("Name", "")
                            {
                                 HelpText = "The Name"
                            },
                             new NumberVariable("MaxSpeed", true, 1.0, 100.0, 1.0)
                            {
                                HelpText = "The MaxSpeed"
                            },
                              new NumberVariable("RampSpeed", true, 1.0, 100.0, 1.0)
                            {
                                HelpText = "The RampSpeed"
                            },
                              new BooleanVariable("ReadBarcode", false)
                            {
                                HelpText="Variable containing the ReadBarcode."
                            },
                                new NumberVariable("BarcodeReaderRetries", true, 1.0, 100.0, 1.0)
                            {
                                HelpText = "The BarcodeReaderRetries"
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        try
                        {
                            Move_CommandParameters move_CommandParameters = new Move_CommandParameters();
                            move_CommandParameters.Time = p.GetValue<int>("Time");
                            //move_CommandParameters.Position=new KeeperShuttlePosition(); 
                            //move_CommandParameters.Position.Name = p.GetValue<string>("Name");
                            //move_CommandParameters.Position.DeviceName="";
                            //move_CommandParameters.Position.Distance=0.0;

                            move_CommandParameters.Position=listA.Find(x=>x.Name==p.GetValue<string>("Name"));

                             //servoShuttleCommandHandler.Settings.Configuration.Positions

                            move_CommandParameters.MaxSpeed=p.GetValue<int>("MaxSpeed");
                            move_CommandParameters.RampSpeed=p.GetValue<int>("RampSpeed");
                            move_CommandParameters.ReadBarcode=p.GetValue<bool>("ReadBarcode");
                            move_CommandParameters.BarcodeReaderRetries=p.GetValue<int>("BarcodeReaderRetries");

                            //GetMethod2("Move To Position",move_CommandParameters);

                            //Sagian.SILAS2005.Command command= new Sagian.SILAS2005.Command();
                            //command.CommandName="Move To Position"; 
                            //command.Parameters= move_CommandParameters; 

                            servoShuttleCommandHandler.Move(move_CommandParameters);
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name="Move Distance",
                    ImageLocation="pack://application:,,,/ServoShuttle.Driver;component/Images/Icon.png",
                    HelpText=" please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Time", true, 1.0, 100.0, 1.0)
                            {
                                HelpText = "The Time"
                            },
                            new StringVariable("CMs", "")
                            {
                                 HelpText = "The CMs"
                            },
                             new NumberVariable("AssociatedPosition", true, 1.0, 100.0, 1.0)
                            {
                                HelpText = "The AssociatedPosition"
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        try
                        {
                            AbsoluteMove_CommandParameters absoluteMove_CommandParameters=new AbsoluteMove_CommandParameters();
                            absoluteMove_CommandParameters.Time = p.GetValue<int>("Time");
                            absoluteMove_CommandParameters.CMs = p.GetValue<double>("CMs");
                            absoluteMove_CommandParameters.AssociatedPosition=p.GetValue<string>("MaxSpeed");
                            absoluteMove_CommandParameters.COMPort=PortName;
                           
                            //GetMethod3("Move Distance",absoluteMove_CommandParameters);

                            servoShuttleCommandHandler.AbsoluteMove(absoluteMove_CommandParameters);
                        }
                        catch(Exception ex)
                        {
                            throw new InstrumentException(this, ex.Message, ex);
                        }
                        return Parameters.Empty();
                    }
                }
            };
        }

        public override void Initialize()
        {
            base.Initialize();
            servoShuttleCommandHandler.ShuttleDevice.Open(PortName);
        }

        public override void Shutdown()
        {
            servoShuttleCommandHandler.ShuttleDevice.Close();
        }


        public List<KeeperShuttlePosition> listA = new List<KeeperShuttlePosition>()
        {
            new KeeperShuttlePosition()
            {
                DeviceName="CytomatMPH",
                Distance=61,
                Grip="SelfGrip",
                Index=0,
                Locked=true,
                MovementCorrection=0,
                Name="CytomatMPH",
                Tested=true
            },
            new KeeperShuttlePosition()
            {
                DeviceName="BiomekFXP",
                Distance=0,
                Grip="SelfGrip",
                Index=1,
                Locked=true,
                MovementCorrection=0,
                Name="BiomekFXP",
                Tested=true
            },
            new KeeperShuttlePosition()
            {
                DeviceName="BRT",
                Distance=50.65,
                Grip="SelfGrip",
                Index=2,
                Locked=true,
                MovementCorrection=0,
                Name="BRT",
                Tested=true
            },
            new KeeperShuttlePosition()
            {
                DeviceName="N/A",
                Distance=18,
                Grip="SelfGrip",
                Index=100,
                Locked=true,
                MovementCorrection=0,
                Name="BarcodeReader",
                Tested=true
            }
        };
    }
}
