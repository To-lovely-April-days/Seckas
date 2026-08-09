using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Hardware;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using Liquid.Biomek.Fxp.Driver.Processes;
using NPOI.HSSF.Record;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO.Ports;
using System.Linq;
using System.Windows.Forms.VisualStyles;
using static BioFoundry.ApplicationManager.Managers.ProgramManager;

namespace Liquid.Biomek.Fxp.Driver
{
    [Export(typeof(Instrument))]
    public class BiomekFxpInstrument : Instrument
    {
        public BiomekFxpDriver Driver;
        public const string ImageUri = "pack://application:,,,/Odo.007Sealer.Driver;component/Images/a4s.png";
        public const string TopDownImageUri = "pack://application:,,,/Odo.007Sealer.Driver;component/Images/a4s top view.png";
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
                    this.Driver.CloseMethod();
                    this.Driver.CloseWorkspace();//猜测是这样使用的
                    //this.Driver.Stop();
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
                    //没有暂停方法
                    //this.Driver.Pause(value);
                }
            }
        }

        public BiomekFxpInstrument()
        {
            base.Name = "Liquid.Biomek.Fxp.Driver";
            base.Manufacturer = "Fxp";
            base.ImageLocation = ImageUri;
            base.TopDownImage = TopDownImageUri;
            base.WidthInMillimeters = 724.0;
            base.HeithInMillimeters = 230.0;
            base.MinimumSupportedBioFoundryVersion = "1.0";
            base.Category = InstrumentCategory.Sealing_and_Desealing;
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
            //目前怀疑是直接使用COM组件， 不需要使用相关的配置
    
            base.Processes = new ObservableCollection<InstrumentProcess>
            {
                new BiomekFxpExcuteProcess
                {
                    Instrument = this
                } 
            };
            this.Commands = new List<InstrumentCommand>
            {
              
                new InstrumentCommand
                {
                    Name = "Excute",
                    ImageLocation = ImageUri,
                    HelpText = "Sends a Excute command to the instrument.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                           
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                      
                        this.Driver.RunMethod(p);
                        return Parameters.Empty();
                    }
                },
               
                new InstrumentCommand
                {
                    Name = "Stop",
                    IgnoreBusy = true,
                    ImageLocation = ImageUri,
                    HelpText = "Stops the machine.",
                    Action = delegate(Parameters p)
                    {
                       this.Driver.CloseMethod();
                    this.Driver.CloseWorkspace();//猜测是这样使用的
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
                this.Driver = new BiomekFxpDriver(delegate (string t)
                {
                    base.TraceLog(t);
                });
            } 
            this.Driver.OpenMethod("","");
            this.StopIsRequested = false;
        }

        public override void Shutdown()
        {
             
            this.Driver.ShutDown();
        }

        public override void HandleErrorAfterUserNotification(InstrumentCommand commandThatErrored, BioFoundry.ApplicationManager.Managers.ProgramManager.RuntimeExceptionResponse userResponse)
        {
            base.HandleErrorAfterUserNotification(commandThatErrored, userResponse);
            if (commandThatErrored.Name == "System Reset")
            {
                return;
            }
            if (userResponse == RuntimeExceptionResponse.Retry && this.Driver != null)
            {
                try
                {
                    
                }
                catch (Exception ex)
                {
                    Log.InstrumentTrace("Error on System Reset after user selected to retry.  Error Message:" + ex.Message);
                }
            }
        }

    }
}
