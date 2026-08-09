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
using Centrifuge.Driver.Processes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centrifuge.Driver
{
    [Export(typeof(Instrument))]
    public class CentrifugeInstrument : Instrument
    {
        public Driver driver;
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
        public override bool StopIsRequested
        {
            get
            {
                return base.StopIsRequested;
            }
            set
            {
                base.StopIsRequested = value;
                if (value && this.driver != null)
                {
                    this.driver.Stop();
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
                if (this.driver != null)
                {
                    this.driver.Pause(value);
                }
            }
        }

        public CentrifugeInstrument()
        {
            base.Category = InstrumentCategory.Centrifuge;
            base.Name = "Centrifuge";
            base.Manufacturer = "Centrifuge";
            base.ImageLocation = "pack://application:,,,/Centrifuge.Driver;component/Images/Icon.png";
            base.TopDownImage = "pack://application:,,,/Centrifuge.Driver;component/Images/Top.png";
            base.MinimumSupportedBioFoundryVersion = "3.0.0.0";
            base.WidthInMillimeters = 1097;
            base.HeightInMillimeters = 680;
            base.Documentation = new InstrumentDocumentation
            {
                Connection = "The Centrifuge must be connected to the computer running Green Button Go (or the Green Button Go Remote Client) via a serial cable.",
                Installation = "For automated installation, use the 'Update' feature from within Green Button Go in the 'About' window.  \r\n\r\nTo manually install the driver, copy the following file(s) to the 'C:\\Program Files (x86)\\Green Button Go\\Drivers' folder:  \r\n```\r\nNucleicAcidExtractor.Driver.dll\r\nJAKARobotControl.dll\r\n```\r\nOmit the '(x86)' in the destination folder on 32-bit operating systems. If the file was downloaded from the Internet, it may be necessary to unblock the file. First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or uncheck the 'Unblock' button if it exists.",
                Introduction = "The " + base.Manufacturer + " " + base.Name + " driver provides an interface to the " + base.Manufacturer + " " + base.Name + " for Green Button Go.",
                RequiredHardware = base.Manufacturer + " " + base.Name + ", Control Box with AC Power Cord, E-Stop with Cable, 44-Pin D-Sub Cable (for Robot to Control Box connection), two ethernet cables (one for Nucleic acid extractor to Control Box connection, and another for Control Box to User PC Connection), and a USB Cable for the option to modify the Controller IP Address. There should also be a memory stick that ships with the JAKA Robot. This memory stick has the parameter file and software setup file.\nIf the arm is purchased with a rail, the only additional hardware items are the rail and a power supply",
                Supporting3rdPartySoftware = "Centrifuge Teach Pendant software. The setup file can be found on the memory stick that shipped with the arm."
            };

            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "Standard Reach",
                ImageUrl = "pack://application:,,,/Centrifuge.Driver;component/Images/Top.png",
                WidthInMilliMeters = 1000,
                HeightInMilliMeters = 1000
            });

            if (base.SelectedConfiguration == null)
            {
                base.SelectedConfiguration = base.Configurations.FirstOrDefault();
            }

            base.Nests.Clear();
            base.Nests.Add("Bucket 1");
            base.Nests.Add("Bucket 2");
            //base.Nests.Add("Bucket 1 Filter");
            //base.Nests.Add("Bucket 2 Filter");

            //串口号
            base.Parameters.Variables.Add(new StringVariable("Com Port", "")
            {
                Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
                HelpText = "Serial port to PortName."
            });

            base.Processes = new ObservableCollection<InstrumentProcess>
            {
                new OpenShieldProcess
                {
                    Instrument=this
                },
                new HiGSpinProcess
                {
                    Instrument=this
                }
            };

            Commands = new List<InstrumentCommand>
            {
                new InstrumentCommand
                {
                    Name="OpenShield",
                    ImageLocation="pack://application:,,,/Centrifuge.Driver;component/Images/Icon.png",
                    HelpText="Centri fuge to the Centrifuge, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                             new StringVariable("Rotateto","")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        try
                        {
                            string str=p.GetValue<string>("Rotateto");
                            //开启一号杯
                            //if (str == "1")
                            //{
                            //    driver.RotatetoNo1();
                            //}
                            //else
                            //{
                            //    driver.RotatetoNo2();
                            //}

                            driver.OpenShield(str);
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
                    Name="CloseShield",
                    ImageLocation="pack://application:,,,/Centrifuge.Driver;component/Images/Icon.png",
                    HelpText="Centri fuge to the Centrifuge, please enter the command",
                    Action=delegate(Parameters p)
                    {
                        Parameters result=null;
                        try
                        {
                            driver.CloseShield();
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
                    Name="RotatetoNo1",
                    ImageLocation="pack://application:,,,/Centrifuge.Driver;component/Images/Icon.png",
                    HelpText="Centri fuge to the Centrifuge, please enter the command",
                    Action=delegate(Parameters p)
                    {
                        Parameters result=null;
                        try
                        {
                            driver.RotatetoNo1();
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
                    Name="RotatetoNo2",
                    ImageLocation="pack://application:,,,/Centrifuge.Driver;component/Images/Icon.png",
                    HelpText="Centri fuge to the Centrifuge, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {

                        }
                    },
                    OutputParameters=new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>
                        {
                            //new StringVariable("text3")
                            //{
                            //    HelpText="Variable containing the SealingFilm."
                            //}
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        Parameters result=null;
                        try
                        {
                            driver.RotatetoNo2();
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
                    Name="Spin",
                    ImageLocation="pack://application:,,,/Centrifuge.Driver;component/Images/Icon.png",
                    HelpText="Centri fuge to the Centrifuge, please enter the command",
                    InputParameters=new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                             new StringVariable("Gs","1200")
                            {
                                HelpText="Variable containing the barcode."
                            },
                              new StringVariable("Duration (sec)","5")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        Parameters result=null;
                        try
                        {
                            string Gs=p.GetValue<string>("Gs");
                            string Duration=p.GetValue<string>("Duration (sec)");

                            //写入设置参数(转速和运行时间)，最大转速为4000，默认转速为1200
                            if (Convert.ToInt32(Gs)>4000)
                            {
                                Gs="4000";
                            }
                            //离心时间介于1分钟到99分钟之间，单位为秒
                            if (Convert.ToInt32(Duration) < 60)
                            {
                                Duration="60";
                            }
                            if (Convert.ToInt32(Duration) >5940)
                            {
                                Duration="5940";
                            }
                            driver.Speed(Gs);
                            driver.Time(Duration);

                            //运行前确保关门到位
                            if (driver.CloseShieldStatus() == 1)
                            {
                                driver.Spin();
                            }
                            else
                            {
                                throw new InstrumentException("离心机未关门到位,请检查！！！");
                            }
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
                    ImageLocation="pack://application:,,,/Centrifuge.Driver;component/Images/Icon.png",
                    HelpText="Centri fuge to the Centrifuge, please enter the command",
                    Action=delegate(Parameters p)
                    {
                        Parameters result=null;
                        try
                        {
                            driver.Stop();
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
            if (driver == null) driver = new Driver(PortName);
            if (!driver.ModBus.serialPort.IsOpen)
            {
                driver.ModBus.serialPort.Open();
            }
        }

        public override void Shutdown()
        {
            base.Shutdown();
            if (driver.ModBus.serialPort.IsOpen)
            {
                driver.ModBus.serialPort.Close();
            }
        }

        public override InstrumentCommand GetExtendNestCommand(string nest)
        {
            InstrumentCommand instrumentCommand = Enumerable.FirstOrDefault<InstrumentCommand>(this.Commands, (InstrumentCommand c) => c.Name == "OpenShield").CreateNewInstance() as InstrumentCommand;
            if (nest.Contains("Bucket 1"))
            {
                Enumerable.First<VariableBase>(instrumentCommand.InputParameters.Variables).BaseValue = "1";
            }
            else
            {
                Enumerable.First<VariableBase>(instrumentCommand.InputParameters.Variables).BaseValue = "2";
            }
            return instrumentCommand;
        }

        public override InstrumentCommand GetRetractNestCommand(string nest)
        {
            return Enumerable.First<InstrumentCommand>(this.Commands, (InstrumentCommand c) => c.Name == "CloseShield").CreateNewInstance() as InstrumentCommand;
        }

        public override IEnumerable<Procedure> BuildProcedures(Program program, IRobotInstrument robotInstrument)
        {
            bool isPlateMover = Enumerable.Any<Instrument>(BootStrapCache.ProgramManager.CurrentProgram.Instruments, (Instrument i) => i is IRobotInstrument && (i as IRobotInstrument).Robot.PlateTransferStyle.Equals(1));
            string title;

            foreach (string nest in base.Nests)
            {
                string nestName = ((Instrument)this).InstanceName + ((nest == "Default") ? "" : (" " + nest));
                string variableName = "Plate On " + nestName;
                title = "Get Plate From " + nestName;

                if (!((IEnumerable<Procedure>)program.Procedures).Any((Procedure p) => p.Title == title) && !isPlateMover)
                {
                    Procedure val = Procedure.Create(title, program, false);
                    InstrumentCommand extendNestCommand = ((Instrument)this).GetExtendNestCommand(nest);
                    if (extendNestCommand != null)
                    {
                        ((Command)extendNestCommand).IsAsyncronous = false;
                        extendNestCommand.WaitForInstrumentToBeReadyBeforeExecution = true;
                        WorkflowCommandHandler val2 = new WorkflowCommandHandler();
                        val2.Command = (((Command)extendNestCommand).CreateNewInstance());
                        ((WorkFlow)val2).IsAsyncronous = false;
                        val.AddWorkflow((WorkFlow)val2);
                    }
                    Command val3 = ((Command)((Instrument)((robotInstrument is Instrument) ? robotInstrument : null)).Commands.First((InstrumentCommand c) => ((Command)c).Name == "Execute Sequence")).CreateNewInstance();
                    val3.InputParameters.SetValue<string>("Sequence", "Get Plate From " + nestName);
                    val3.InputParameters.Variables.First((VariableBase v) => v.Name == "Current Labware")
                        .BaseValue = ("{Current Labware}");
                    val3.EstimatedCommandDuration = TimeSpan.FromSeconds(3.0);
                    WorkflowCommandHandler val4 = new WorkflowCommandHandler();
                    val4.Command = val3;
                    val.AddWorkflow((WorkFlow)val4);
                    WorkflowCommandHandler val5 = new WorkflowCommandHandler();
                    SetVariableCommand val6 = new SetVariableCommand();
                    val6.TargetVariable = ("Plate On " + robotInstrument.InstanceName);
                    val6.Left = variableName;
                    val6.LeftIsVariable = true;
                    val5.Command = ((Command)val6);
                    val.AddWorkflow((WorkFlow)val5);
                    WorkflowCommandHandler val7 = new WorkflowCommandHandler();
                    SetVariableCommand val8 = new SetVariableCommand();
                    val8.TargetVariable = variableName;
                    val8.Left = "";
                    val7.Command = ((Command)val8);
                    val.AddWorkflow((WorkFlow)val7);
                    InstrumentCommand retractNestCommand = ((Instrument)this).GetRetractNestCommand(nest);
                    if (retractNestCommand != null)
                    {
                        retractNestCommand.WaitForInstrumentToBeReadyBeforeExecution = true;
                        ((Command)retractNestCommand).IsAsyncronous = false;
                        WorkflowCommandHandler val9 = new WorkflowCommandHandler();
                        val9.Command = (((Command)retractNestCommand).CreateNewInstance());
                        ((WorkFlow)val9).IsAsyncronous = false;
                        val.AddWorkflow((WorkFlow)val9);
                    }
                    yield return val;
                }
                title = "Put Plate On " + nestName;
                if (!((IEnumerable<Procedure>)program.Procedures).Any((Procedure p) => p.Title == title) && !isPlateMover)
                {
                    Procedure val10 = Procedure.Create(title, program, true);
                    InstrumentCommand extendNestCommand2 = ((Instrument)this).GetExtendNestCommand(nest);
                    if (extendNestCommand2 != null)
                    {
                        extendNestCommand2.WaitForInstrumentToBeReadyBeforeExecution = true;
                        ((Command)extendNestCommand2).IsAsyncronous = false;
                        WorkflowCommandHandler val11 = new WorkflowCommandHandler();
                        val11.Command = (((Command)extendNestCommand2).CreateNewInstance());
                        ((WorkFlow)val11).IsAsyncronous = false;
                        val10.AddWorkflow((WorkFlow)val11);
                    }
                    Command val12 = ((Command)((Instrument)((robotInstrument is Instrument) ? robotInstrument : null)).Commands.First((InstrumentCommand c) => ((Command)c).Name == "Execute Sequence")).CreateNewInstance();
                    val12.InputParameters.SetValue<string>("Sequence", "Put Plate On " + nestName);
                    val12.InputParameters.Variables.First((VariableBase v) => v.Name == "Current Labware")
                        .BaseValue = ("{Current Labware}");
                    val12.EstimatedCommandDuration = TimeSpan.FromSeconds(3.0);
                    WorkflowCommandHandler val13 = new WorkflowCommandHandler();
                    val13.Command = val12;
                    val10.AddWorkflow((WorkFlow)val13);
                    WorkflowCommandHandler val14 = new WorkflowCommandHandler();
                    SetVariableCommand val15 = new SetVariableCommand();
                    val15.TargetVariable = variableName;
                    val15.Left = "Plate On " + robotInstrument.InstanceName;
                    val15.LeftIsVariable = true;
                    val14.Command = ((Command)val15);
                    val10.AddWorkflow((WorkFlow)val14);
                    WorkflowCommandHandler val16 = new WorkflowCommandHandler();
                    SetVariableCommand val17 = new SetVariableCommand();
                    val17.TargetVariable = "Plate On " + robotInstrument.InstanceName;
                    val17.Left = "";
                    val16.Command = ((Command)val17);
                    val10.AddWorkflow((WorkFlow)val16);
                    yield return val10;
                }

            }
        }
    }
}
