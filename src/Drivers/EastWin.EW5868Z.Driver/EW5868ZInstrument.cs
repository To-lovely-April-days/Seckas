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
using East.WinEW5868Z.Driver;
using BioFoundry.Controls.Languages;
using System.IO.Ports;
using System.Linq;
using DocumentFormat.OpenXml;
using EastWin.EW5868Z.Driver.Processes;

namespace EastWin.EW5868Z.Driver
{
	[Export(typeof(Instrument))]
	public class EW5868ZInstrument : Instrument
	{ 
        public EW5868ZDriver Driver; 
        public const string ImageUri = "pack://application:,,,/EastWin.EW5868Z.Driver;component/Images/a4s.png"; 
        public const string TopDownImageUri = "pack://application:,,,/EastWin.EW5868Z.Driver;component/Images/a4s top view.png";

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
                    this.Driver.StopRun();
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


        public EW5868ZInstrument()
		{
			base.Name = "EW5868Z";
			base.Manufacturer = "EastWin";
			base.ImageLocation = ImageUri;
			base.TopDownImage = TopDownImageUri;
			base.WidthInMillimeters = 724.0;
			base.HeithInMillimeters = 230.0;
			base.MinimumSupportedBioFoundryVersion = "1.0";
			base.Category =InstrumentCategory.Thermocyclers;
            base.Parameters.Variables.Add(new StringVariable(LanguageManager.Instance.GetLangValue("COM Port"), SerialPort.GetPortNames().FirstOrDefault<string>())
            {
                Options = new ObservableCollection<string>(SerialPort.GetPortNames()),
                HelpText = "The COM Port that the instrument is connected to."
            });
        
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
                new EW5868ZOperationPCR { Instrument=this },
                new EW5868ZOpenHotCover { Instrument=this },
                new EW5868ZCloseHotCover { Instrument=this },
            };
            this.Commands = new List<InstrumentCommand>
            {
               
                new InstrumentCommand
                {
                    
                    Name = LanguageManager.Instance.GetLangValue("Operation PCR"),
                    ImageLocation =ImageUri,
                    HelpText = "Sends a Run command to the instrument.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable(LanguageManager.Instance.GetLangValue("FilePath"),"D:\\ProgramFiles\\eATC-S\\Config\\Config",false)
                            {
                                   HelpText = "The FilePath that the instrument is connected to.",
                                   IsFile = true,

                            },
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("运行结果")
                            {
                                HelpText = "The response."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        string value = p.GetValue<string>(LanguageManager.Instance.GetLangValue("FilePath"));
                        bool baseValue= this.Driver.Run(value);
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                               
                                new StringVariable("运行结果")
                                {
                                    BaseValue=baseValue.ToString(),
                                },
                              
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Stop Running"),
                    ImageLocation =ImageUri,
                    HelpText = "Sends a Stop command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.StopRun();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Open HotCover"),
                    ImageLocation =ImageUri,
                    HelpText = "Sends a Open HotCover command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.Opencover();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name=LanguageManager.Instance.GetLangValue("Close HotCover"),
                    ImageLocation=ImageUri,
                    HelpText="Sends a Close HotCover command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                       this.Driver.Closecover();
                       return Parameters.Empty();
                    }

                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Instrument Inspection"),
                    ImageLocation =ImageUri,
                    HelpText = "Sends a Instrument Inspection command to the instrument.",
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("是否故障")
                            {
                                HelpText = "The response.",
                            },
                            new StringVariable("故障数量")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("故障详情")
                            {
                                HelpText = "The response."
                            }
                           
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        var baseValue=this.Driver.InstrumentCheck();
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("是否故障")
                                {
                                    BaseValue=baseValue.Item1==true?"是":"无",
                                },
                                new StringVariable("故障数量")
                                {
                                     BaseValue=baseValue.Item2.ToString(),
                                },
                                new StringVariable("故障详情")
                                {
                                    BaseValue=baseValue.Item3,
                                }
                               
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = LanguageManager.Instance.GetLangValue("Instrument Details"),
                    ImageLocation =ImageUri,
                    HelpText = "Sends a Instrument Details command to the instrument. Execute the setup script",
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("制冷片运行次数")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("制冷片运行时间(Min)")
                            {
                                HelpText = "The response."
                            },
                            new StringVariable("维保指数")
                            {
                                HelpText = "The response."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        var baseValue= this.Driver.ParameterQury();
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("制冷片运行次数")
                                {
                                    BaseValue = baseValue.Item1.ToString(),
                                },
                                new StringVariable("制冷片运行时间(Min)")
                                {
                                    BaseValue = baseValue.Item2.ToString(),
                                },
                                 new StringVariable("维保指数")
                                {
                                    BaseValue = baseValue.Item3.ToString(),
                                }
                            }
                        };
                    }
                },

            };
		}

		public override void Initialize()
		{
			base.Initialize();
			if (this.Driver == null)
			{
				this.Driver = new EW5868ZDriver(delegate(string t)
				{
					base.TraceLog(t);
				});
			}
			string value = base.Parameters.GetValue<string>(LanguageManager.Instance.GetLangValue("COM Port"));
			this.Driver.Connect(value);
			//this.StopIsRequested = false;
		}

		public override void Shutdown()
		{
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
