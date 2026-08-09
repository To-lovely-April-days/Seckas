using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using static BioFoundry.ApplicationManager.Managers.ProgramManager;
using System.Runtime.InteropServices;
using Iomics.Centrifuge.Driver;
using BioFoundry.Controls.Languages;
using System.IO.Ports;
using System.Linq;
using DocumentFormat.OpenXml;
using System.Windows.Threading;
using Tecan.Infinite200.Driver.Processes;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Iomics.Centrifuge.Driver
{
	[Export(typeof(Instrument))]
	public class IomicsCentrifugeInstrument : Instrument
	{ 
        public IomicsCentrifugeDriver Driver; 
        public const string ImageUri = "pack://application:,,,/Iomics.Centrifuge.Driver;component/Images/a4s.png"; 
        public const string TopDownImageUri = "pack://application:,,,/Iomics.Centrifuge.Driver;component/Images/a4s top view.png";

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


        public IomicsCentrifugeInstrument()
		{
			base.Name = "AIAO";
			base.Manufacturer = "Iomics";
			base.ImageLocation = ImageUri;
			base.TopDownImage = TopDownImageUri;
			base.WidthInMillimeters = 924.0;
			base.HeithInMillimeters = 530.0;
			base.MinimumSupportedBioFoundryVersion = "1.0";
			base.Category =InstrumentCategory.Centrifugation;
            //base.Parameters.Variables.Add(new StringVariable(LanguageManager.Instance.GetLangValue("COM Port"), SerialPort.GetPortNames().FirstOrDefault<string>())
            //{
            //    Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
            //    HelpText = "The COM Port that the instrument is connected to."
            //});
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
                    " for EastWin."
                }),
				RequiredHardware = base.Manufacturer + " " + base.Name + " and a straight through serial cable or USB cable.",
				Supporting3rdPartySoftware = "None."
			};
            base.Processes = new ObservableCollection<InstrumentProcess>
            {
                new OpenPlacementAProcess { Instrument=this },
                new OpenPlacementBProcess { Instrument=this },
                new CloseDoorcoverProcess { Instrument=this },
                new StartProcess { Instrument=this },
            };
            this.Commands = new List<InstrumentCommand>
            {
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Initialization"),
                    ImageLocation =ImageUri,
                    HelpText = "Sends a Initialization command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                       this.Driver.initialization();
                       return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    
                    Name = LanguageManager.Instance.GetLangValue("Start"),
                    ImageLocation =ImageUri,
                    HelpText = "Sends a Start command to the instrument.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            //new  NumberVariable(LanguageManager.Instance.GetLangValue("CentriMode"),true,0,1,0)
                            //{
     
                            //  HelpText = "Mode of operation of centrifuges ",
 
                            //},
                            new  NumberVariable(LanguageManager.Instance.GetLangValue("CentriSec (Sec)"),true,0,int.MaxValue,100)
                            {
                                   HelpText = "Centrifuge execution time ",

                            },
                            new  NumberVariable(LanguageManager.Instance.GetLangValue("CentriSpeed (rpm)"),true,0,4200,1500)
                            {
                                   HelpText = "Centrifuge execution Speed ",

                            },
                             new  NumberVariable(LanguageManager.Instance.GetLangValue("CentriRamp (rpm)"),true,0,150,150)
                            {
                                   HelpText = "Centrifuge execution accelerations ",

                            },
                              new  NumberVariable(LanguageManager.Instance.GetLangValue("CentriTimeout (Min)"),true,60,int.MaxValue,120)
                            {
                                   HelpText = "Centrifuge execution timeout ",

                            },
                        }

                    },
                    OutputParameters = new Parameters
                    {
                       /* Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable(LanguageManager.Instance.GetLangValue("CurrSpeed (rpm)"))
                            {
                                HelpText = "The response ."
                            },
                             new StringVariable(LanguageManager.Instance.GetLangValue("CurrTime (Sec)"))
                            {
                                HelpText = "The response ."
                            },
                             new StringVariable(LanguageManager.Instance.GetLangValue("CurrIncubate (℃)"))
                            {
                                HelpText = "The response ."
                            },
                             new StringVariable(LanguageManager.Instance.GetLangValue("CurrIncubate (℃)"))
                            {
                                HelpText = "The response ."
                            },

                        }*/
                    },
                    Action = delegate(Parameters p)
                    {
                        int CentriSec = p.GetValue<int>(LanguageManager.Instance.GetLangValue("CentriSec (Sec)"));
                        int CentriSpeed = p.GetValue<int>(LanguageManager.Instance.GetLangValue("CentriSpeed (rpm)"));
                        int CentriRamp = p.GetValue<int>(LanguageManager.Instance.GetLangValue("CentriRamp (rpm)"));
                        int CentriTimeout = p.GetValue<int>(LanguageManager.Instance.GetLangValue("CentriTimeout (Min)"));
                        bool baseValue= this.Driver.Start(CentriSec,CentriSpeed,CentriRamp,CentriTimeout);
                        //int CurrSpeed=this.Driver.CurrSpeed();
                        //int CurrTime=this.Driver.CurrTime();
                        //double CurrIncubate=this.Driver.CurrIncubate();
                        /*return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {

                                new StringVariable("CurrSpeed (rpm)")
                                {
                                    BaseValue=CurrSpeed.ToString(),
                                },
                                new StringVariable("CurrTime (Sec)")
                                {
                                    BaseValue=CurrTime.ToString(),
                                },
                                new StringVariable("CurrIncubate (℃)")
                                {
                                    BaseValue=CurrIncubate.ToString(),
                                },
                            }
                        };*/
                         return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Open PlacementA"),
                    ImageLocation =ImageUri,
                    HelpText = "Sends a Open PlacementA command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.OpenA();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name=LanguageManager.Instance.GetLangValue("Open PlacementB"),
                    ImageLocation=ImageUri,
                    HelpText="Sends  Open PlacementB command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                       this.Driver.OpenB();
                       return Parameters.Empty();
                    }

                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Close Cover"),
                    ImageLocation =ImageUri,
                    HelpText = "Sends a Close Door command to the instrument.",
                     Action = delegate(Parameters p)
                    {
                       this.Driver.ClsoeDoor();
                       return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Display Temperature "),
                    ImageLocation = ImageUri,
                    HelpText = "Sends a get temperature command to the instrument.",
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Current Temperature (℃)")
                            {
                                HelpText = "The response."
                            }
                         
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        var baseValue = Driver.CurrIncubate();

                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("Current Temperature (℃)")
                                {
                                    BaseValue = baseValue.ToString()
                                },
                              
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Clear Error"),
                    ImageLocation =ImageUri,
                    HelpText = "Sends a ClearError command to the instrument.",
                     Action = delegate(Parameters p)
                    {
                       this.Driver.ClearEroor();
                       return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Reset State"),
                    ImageLocation =ImageUri,
                    HelpText = "Sends a ResetState command to the instrument.",
                     Action = delegate(Parameters p)
                    {
                       this.Driver.ResetState();
                       return Parameters.Empty();
                    }
                },
            };
		}

        private void refresh()
        {

            try
            {

            }
            catch (Exception ex)
            {

                Log.InstrumentTrace("Error on refresh after user selected to retry.  Error Message:" + ex.Message);
            }
        }

        public override void Initialize()
		{
			base.Initialize();
			if (this.Driver == null)
			{
				this.Driver = new IomicsCentrifugeDriver(delegate(string t)
				{
					base.TraceLog(t);
				});
			}
			//string value = base.Parameters.GetValue<string>(LanguageManager.Instance.GetLangValue("COM Port"));
			this.Driver.Connect("");
			//this.StopIsRequested = false;
		}

		public override void Shutdown()
		{
            //string value = base.Parameters.GetValue<string>(LanguageManager.Instance.GetLangValue("COM Port"));
            this.Driver.Disconnect();
		}

		public override void HandleErrorAfterUserNotification(InstrumentCommand commandThatErrored,  RuntimeExceptionResponse userResponse)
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
					this.Driver.SystemReset();
				}
				catch (Exception ex)
				{
					Log.InstrumentTrace("Error on System Reset after user selected to retry.  Error Message:" + ex.Message);
				}
			}
		}

	}
}
