using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using FilmSealingMachine.Driver.Process;
using NPOI.Util;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmSealingMachine.Driver
{
    [Export(typeof(Instrument))]
    public class FilmSealingMachineInstrument : Instrument
    {
        public SerialPortHelper serialPortHelper;

        public string PortName
        {
            get
            {
                return base.Parameters.GetValue<string>("Com Port");
            }
            set
            {
                base.Parameters.SetValue<string>("Com Port", value);
                //if (base.Parameters.GetValue<string>("Com Port") != value)
                //{
                //    base.Parameters.SetValue<string>("Com Port", value);
                this.OnPropertyChanged("Com Port");
                //}
            }
        }

        public int BaudRate
        {
            get
            {
                return base.Parameters.GetValue<int>("Baud Rate");
            }
            set
            {
                //if (base.Parameters.GetValue<int>("BaudRate") != value)
                //{
                    base.Parameters.SetValue<int>("Baud Rate", value);
                    this.OnPropertyChanged("Baud Rate");
                //}
            }
        }

        public int DataBits
        {
            get
            {
                return base.Parameters.GetValue<int>("Data Bits");
            }
            set
            {
                //if (base.Parameters.GetValue<int>("DataBits") != value)
                //{
                    base.Parameters.SetValue<int>("Data Bits", value);
                    this.OnPropertyChanged("Data Bits");
                //}
            }
        }

        public FilmSealingMachineInstrument()
        {
            //if (serialPortHelper == null) serialPortHelper = new SerialPortHelper(serialPortHelper.GetPortNames().ToString(), BaudRate, DataBits);
            base.Category = InstrumentCategory.FilmSealingMachine;
            base.Name = "FilmSealingMachine";
            base.Manufacturer = "Film";
            base.ImageLocation = "pack://application:,,,/FilmSealingMachine.Driver;component/Images/Icon.png";
            base.TopDownImage = "pack://application:,,,/FilmSealingMachine.Driver;component/Images/Top.png";
            base.MinimumSupportedBioFoundryVersion = "3.0.0.0";
            base.WidthInMillimeters = 1097;
            base.HeightInMillimeters = 680;
            base.Documentation = new InstrumentDocumentation
            {
                Connection = "The Film Sealing Machine must be connected to the computer running Green Button Go (or the Green Button Go Remote Client) via a serial cable.",
                Installation = "For automated installation, use the 'Update' feature from within Green Button Go in the 'About' window.  \r\n\r\nTo manually install the driver, copy the following file(s) to the 'C:\\Program Files (x86)\\Green Button Go\\Drivers' folder:  \r\n```\r\nNucleicAcidExtractor.Driver.dll\r\nJAKARobotControl.dll\r\n```\r\nOmit the '(x86)' in the destination folder on 32-bit operating systems. If the file was downloaded from the Internet, it may be necessary to unblock the file. First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or uncheck the 'Unblock' button if it exists.",
                Introduction = "The " + base.Manufacturer + " " + base.Name + " driver provides an interface to the " + base.Manufacturer + " " + base.Name + " for Green Button Go.",
                RequiredHardware = base.Manufacturer + " " + base.Name + ", Control Box with AC Power Cord, E-Stop with Cable, 44-Pin D-Sub Cable (for Robot to Control Box connection), two ethernet cables (one for Nucleic acid extractor to Control Box connection, and another for Control Box to User PC Connection), and a USB Cable for the option to modify the Controller IP Address. There should also be a memory stick that ships with the JAKA Robot. This memory stick has the parameter file and software setup file.\nIf the arm is purchased with a rail, the only additional hardware items are the rail and a power supply",
                Supporting3rdPartySoftware = "FilmSealingMachine Teach Pendant software. The setup file can be found on the memory stick that shipped with the arm."
            };

            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "Standard Reach",
                ImageUrl = "pack://application:,,,/FilmSealingMachine.Driver;component/Images/Top.png",
                WidthInMilliMeters = 1000,
                HeightInMilliMeters = 1000
            });

            if (base.SelectedConfiguration == null)
            {
                base.SelectedConfiguration = base.Configurations.FirstOrDefault();
            }
            //PortName = SerialPort.GetPortNames().FirstOrDefault().ToString();
            //串口号
            base.Parameters.Variables.Add(new StringVariable("Com Port","")
            {
                Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
                HelpText = "Serial port to PortName."
            });
            //波特率
            base.Parameters.Variables.Add(new NumberVariable("Baud Rate", true, 2400.0, 921600.0, 115200)
            {
                HelpText = "Value holding the Baud Rate, which is the rate of which how much information can be sent in a certain amount of time."
            });
            //校验位
            base.Parameters.Variables.Add(new StringVariable("Parity", "None")
            {
                HelpText = "Value containing the Parity."
            });
            //数据位
            base.Parameters.Variables.Add(new NumberVariable("Data Bits", true, 0.0, 8.0, 8)
            {
                HelpText = "Value containing the Data Bits."
            });
            //停止位
            base.Parameters.Variables.Add(new StringVariable("Stop Bits", "1")
            {
                HelpText = "Value holding the stop bits for use with instrument"
            });

            base.Processes = new ObservableCollection<InstrumentProcess>
            {
                new SealingFilmProcess
                {
                    Instrument=this
                }
            };

            Commands = new List<InstrumentCommand>
            {
                new InstrumentCommand
                {
                    Name="FilmSealing",
                    ImageLocation="pack://application:,,,/FilmSealingMachine.Driver;component/Images/Icon.png",
                    HelpText="Sealing film to the FilmSealingMachine, please enter the command",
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
                            new StringVariable("text3")
                            {
                                HelpText="Variable containing the SealingFilm."
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        Parameters result;
                        try
                        {
                            
                            string data="aa 04 00 00 00 00 00 00 00 00 00 ff";
                            string[] ss=data.Split(' ');
                            byte[] DataBytes=new byte[ss.Length];
                            for (int i = 0; i < data.Split(' ').Length; i++)
                             {
                                DataBytes[i]=Convert.ToByte(ss[i],16);
                             }

                            if (serialPortHelper == null) serialPortHelper = new SerialPortHelper(PortName,BaudRate,DataBits);
                            serialPortHelper.Write(DataBytes,0,DataBytes.Length);


                            //获取响应命令
                            Parameters parameters=new Parameters();
                            parameters.Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("text3")
                            };
                             
                            parameters.SetValue("text3",serialPortHelper.DataReceivedHandler);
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
            if (serialPortHelper == null) serialPortHelper = new SerialPortHelper(PortName, BaudRate, DataBits);
            if (!serialPortHelper.IsOpen)
            {
                serialPortHelper.Open();
            }
        }

        public override void Shutdown()
        {
            base.Shutdown();
            if (serialPortHelper.IsOpen)
            {
                serialPortHelper.Close();
            }
        }
    }
}
