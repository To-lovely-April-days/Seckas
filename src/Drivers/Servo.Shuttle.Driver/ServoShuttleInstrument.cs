using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servo.Shuttle.Driver
{
    [Export(typeof(Instrument))]
    public class ServoShuttleInstrument: Instrument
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

        public ServoShuttleInstrument()
        {
            driver = new Driver();
            Name = "ServoShuttle";
            base.Manufacturer = "ServoShuttle";
            base.ImageLocation = "pack://application:,,,/Servo.Shuttle.Driver;component/Images/Icon.png";
            base.TopDownImage = "pack://application:,,,/Servo.Shuttle.Driver;component/Images/Top.png";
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
                //new HomeDevicePorcess
                //{
                //    Instrument=this
                //}
            };
            base.Commands = new List<InstrumentCommand>
            {
                new InstrumentCommand
                {
                    Name="Home Device",
                    ImageLocation="pack://application:,,,/Servo.Shuttle.Driver;component/Images/Icon.png",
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
                            driver.HoemDevice();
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
                    ImageLocation="pack://application:,,,/Servo.Shuttle.Driver;component/Images/Icon.png",
                    HelpText=" please enter the command",

                    Action=delegate(Parameters p)
                    {
                        try
                        {
                            driver.Initialize();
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
                    Name="MoveToPositon",
                    ImageLocation="pack://application:,,,/Servo.Shuttle.Driver;component/Images/Icon.png",
                    HelpText=" please enter the command",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Positon", true)
                            {
                                HelpText = "If true, will not throw errors when status returns warning messages."
                            }
                        }
                    },
                    Action=delegate(Parameters p)
                    {
                        try
                        {
                            var cc=p.GetValue<int>("Positon");
                            driver.MoveToPosition(cc);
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
            driver.Connec(PortName);
        }

        public override void Shutdown()
        {
            driver.Shutdown();
        }
    }
}
