using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BioFoundry.ApplicationManager.Managers.ProgramManager;
using BioFoundry.ApplicationManager.Loggers;
using System.IO.Ports;
using Conveyor.Driver.Process;

namespace Conveyor.Driver
{
    [Export(typeof(Instrument))]
    public class ConveyorInstrument : Instrument
    {
        public ConveyorDriver Driver;
        public const string ImageUri = "pack://application:,,,/Conveyor.Driver;component/Images/Icon.png";
        public const string TopDownImageUri = "pack://application:,,,/Conveyor.Driver;component/Images/Top.png";

        public override bool StopIsRequested
        {
            get
            {
                return base.StopIsRequested;
            }
            set
            {
                base.StopIsRequested = value;
                if (value && this.Driver != null)
                {
                    this.Driver.Stop();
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
                if (this.Driver != null)
                {
                    this.Driver.Pause(value);
                }
            }
        }

        public ConveyorInstrument()
        {
            base.Name = "Conveyor";
            base.Manufacturer = "BioHandler";
            base.ImageLocation = ImageUri;
            base.TopDownImage = TopDownImageUri;
            base.WidthInMillimeters = 724.0;
            base.HeithInMillimeters = 230.0;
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
            base.Parameters.Variables.Add(new StringVariable(LanguageManager.Instance.GetLangValue("COM Port"), SerialPort.GetPortNames().FirstOrDefault<string>())
            {
                Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
                HelpText = "The COM Port that the instrument is connected to."
            });
            base.Processes = new ObservableCollection<InstrumentProcess>
            {
                new InnerProcess
                {
                    Instrument = this
                },
                new OuterProcess
                {
                    Instrument = this
                }
            };
            this.Commands = new List<InstrumentCommand>
            {
                new InstrumentCommand
                {
                    Name = "Inner",
                    ImageLocation =ImageUri,
                    HelpText = "",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.InnerAct();
                        return Parameters.Empty();
                    }
                }, new InstrumentCommand
                {
                    Name = "Outer",
                    ImageLocation =ImageUri,
                    HelpText = "",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.OuterAct();
                        return Parameters.Empty();
                    }
                }
            };
        }

        public override void Initialize()
        {
            base.Initialize();
            if (this.Driver == null)
            {
                this.Driver = new ConveyorDriver(delegate (string t)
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
            this.Driver.Disconnect();
        }

        public override void HandleErrorAfterUserNotification(InstrumentCommand commandThatErrored, RuntimeExceptionResponse userResponse)
        {
            base.HandleErrorAfterUserNotification(commandThatErrored, userResponse);

        }

    }
}
