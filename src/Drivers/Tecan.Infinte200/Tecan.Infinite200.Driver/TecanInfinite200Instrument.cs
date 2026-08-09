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
using Tecan.Infinite200.Driver.Processes;
using System.Runtime.InteropServices;

namespace Tecan.Infinite200.Driver
{
	[Export(typeof(Instrument))]
	public class TecanInfinite200Instrument : Instrument
	{ 
        public TecanInfinite200Driver Driver; 
        public const string ImageUri = "pack://application:,,,/Tecan.Infinite200.Driver;component/Images/a4s.png"; 
        public const string TopDownImageUri = "pack://application:,,,/Tecan.Infinite200.Driver;component/Images/a4s top view.png";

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
                    this.Driver.StopMeasurement();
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


        public TecanInfinite200Instrument()
		{
			base.Name = "TecanInfinite200";
			base.Manufacturer = "Tecan";
			base.ImageLocation = ImageUri;
			base.TopDownImage = TopDownImageUri;
			base.WidthInMillimeters = 724.0;
			base.HeithInMillimeters = 230.0;
			base.MinimumSupportedBioFoundryVersion = "1.0";
			base.Category =InstrumentCategory.ELIASA;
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
                    " for Tecan."
                }),
				RequiredHardware = base.Manufacturer + " " + base.Name + " and a straight through serial cable or USB cable.",
				Supporting3rdPartySoftware = "None."
			};
            base.Processes = new ObservableCollection<InstrumentProcess>
            { 
               
                new PlateOutProcess{Instrument=this },
                new PlateInProcess {Instrument=this },
                new StartMeasurementProcess { Instrument=this },
                //new SetTemperatureProcess   { Instrument=this },
                 
			};
            this.Commands = new List<InstrumentCommand>
            {
                new InstrumentCommand
                {
                    Name = "PlateIn",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a PlateIn command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.PlateIn();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "PlateOut",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a PlateIn command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.PlateOut();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "SetTemperature",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a SettingTemperature command to the instrument.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {

                            new NumberVariable("Temperature (℃)", false, 18.0, 42.0,22.2)
                            {
                                HelpText = "Setting the temperature in degrees Celsius."
                            },
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        double douTemperature =p.GetValue<double>("Temperature (℃)");
                        this.Driver.SetTemperatureTarget(douTemperature);
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "TemperatureOn",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a TemperatureOn command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.TemperatureOn();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name="GetTemperatureTarget",
                    ImageLocation=ImageUri,
                    HelpText="Sends a GetTemperatureTarget command to the instrument.",
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("CurrentTemperature (℃)")
                            {
                                HelpText = "The response."
                            }
                        }
                    },

                    Action = delegate(Parameters p)
                    {

                        decimal? baseValue= this.Driver.GetTemperatureTarget();
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new NumberVariable("CurrentTemperature (℃)")
                                {
                                    BaseValue = baseValue.ToString()
                                }
                            }
                        };
                    }

                },
                new InstrumentCommand
                {
                    Name = "TemperatureOff",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a TemperatureOff command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.TemperatureOff();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "StartMeasurement",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a Run command to the instrument. Execute the setup script",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("FilePath","C:\\Users\\Public\\Documents\\Tecan\\i-control\\2.0\\Scripts\\ScriptTest.mdfx",false)
                            {
                                HelpText = "Measurement Script FilePath. ",
                                IsFile = true,
                              
                            },
                            new BooleanVariable("Whether To ExportExcel",true)
                            {
                                HelpText = "If true,Output as an excel file. "
                            },
                            new StringVariable("Excel WorkingMode","New Worksheet",false)
                            {
                                 Options=new ObservableCollection<string>{ "New Worksheet", "New Workbook" },
                                 HelpText = "Supports both New Worksheet and off New Workbook. "
                            },
                            new NumberVariable("Number Of Measurements",true,int.MinValue,int.MaxValue,1)
                            {
                                HelpText="The number of tests required per execution.",
                            },
                            new NumberVariable("Measurement Interval    (Sec)",true,int.MinValue,int.MaxValue,15)
                            {
                                 HelpText="Setting the interval in seconds.",
                            },
                            new NumberVariable("Measurement TimeoutThreshold    (Min)",true,int.MinValue,int.MaxValue,3)
                            {
                                 HelpText="Setting the timeout in minutes.",
                            }  
                            //MeasurementTimeoutThreshold

                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Result")
                            {
                                HelpText = "The response."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        string value = p.GetValue<string>("FilePath");
                        bool value2 = p.GetValue<bool>("Whether To ExportExcel");
                        string value3 = p.GetValue<string>("Excel WorkingMode");
                        int value4 = p.GetValue<int>("Number Of Measurements");
                        int value5 = p.GetValue<int>("Measurement Interval    (Sec)");
                        int value6 = p.GetValue<int>("Measurement TimeoutThreshold    (Min)");
                        string baseValue= this.Driver.StartMeasurement(value,value2,value3,value4,value5,value6);
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("Result")
                                {
                                    BaseValue = baseValue
                                }
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = "StopMeasurement",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a Stop command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.StopMeasurement();
                        return Parameters.Empty();
                    }
                },
                #region 弃用

                /*
                  new InstrumentCommand
                {
                    Name = "CuvetteIn",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a CuvetteIn command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.CuvetteIn();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "CuvetteOut",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a CuvetteOut command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.CuvetteOut();
                        return Parameters.Empty();
                    }
                },
                
                new InstrumentCommand
                {
                    Name = "ExFilterOut",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a ExFilterOut command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.ExFilterOut();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "EmSlideOut",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a EmSlideOut command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.EmSlideOut();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MagellanConnect",
                    ImageLocation =ImageUri,
                    HelpText = "Connecting Instruments with Magellan.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("LoginName","",false)
                            {
                                HelpText = "UserName "
                            },
                            new StringVariable("Password","",false)
                            {
                                HelpText = "Password "
                            },
                            new StringVariable("DevicName","Infinite Series",false)
                            {

                                Options=new ObservableCollection<string>{ "Sunrise", "Infinite Series", "Infinite Series:BIO:BIO_SIM_10000" },
                                HelpText = "Name of the device to be connected. "
                            },
                            new NumberVariable("CommType",true,1,3,1)
                            {
                                HelpText="1 == Simulate",
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        string value = p.GetValue<string>("LoginName");
                        string value2 = p.GetValue<string>("Password");
                        string value3 = p.GetValue<string>("DevicName");
                        int value4 = p.GetValue<int>("CommType");
                        this.Driver.MagellanConnect(value,value2,value3,value4);
                        return Parameters.Empty();

                    }
                },
                new InstrumentCommand
                {
                    Name = "MagellanDisConnect",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a DisConnect command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.MagellanDisConnect();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MagellanGetLastError",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MagellanGetLastError command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.MagellanGetLastError();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MagellanRestLastError",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MagellanRestLastError command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.MagellanRestLastError();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MallanPlateOut",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MallanPlateOut command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.MallanPlateOut();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MallanPlateIn",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MallanPlateIn command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.MallanPlateIn();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MallanSetEmpty",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MallanSetEmpty command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.MallanSetEmpty();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MallanSetFileName",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a FileName command to the instrument.",
                    InputParameters = new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>()
                        {
                            new StringVariable("FileNameC","C:\\Temp\\MyWorkspace",false)
                            {
                                //Options=new ObservableCollection<string>(this.Driver.MallanGetMethodNames()),
                                HelpText="MallanSetFileName FileName.",
                            },

                        }
                    },
                    Action = delegate(Parameters p)
                    {   string value = p.GetValue<string>("FileNameC");
                        this.Driver.MallanSetFileName(value);
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MallanStartRun",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MallanStartRun command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.MallanStartRun();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MallanStopRun",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MallanStopRun command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.MallanStopRun();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MallanDataExport",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MallanDataExport command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.MallanDataExport();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MallanSaveWorkspace",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MallanSaveWorkspace command to the instrument.",
                    Action = delegate(Parameters p)
                    {
                        this.Driver.MallanSaveWorkspace();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MallanSaveStandards",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MallanSaveStandards command to the instrument.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("FilePath1","",false)
                            {
                                HelpText = "File Path. "
                            },
                            new StringVariable("FileRemark","",false)
                            {
                                HelpText = "File Remark "
                            },
                            new StringVariable("AuditTrailComment")
                            {
                                HelpText = "AuditTrailComment "
                            },
                            new NumberVariable("ExpGrp",true,0,int.MaxValue,0)
                            {
                                HelpText="ExpGrp",
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        string value = p.GetValue<string>("FilePath1");
                        string value2 = p.GetValue<string>("FileRemark");
                        string value3 = p.GetValue<string>("AuditTrailComment");
                        int value4 = p.GetValue<int>("ExpGrp");
                        this.Driver.MallanSaveStandards(value,value2,value3,value4);
                        return Parameters.Empty();

                    }
                },
                new InstrumentCommand
                {
                    Name = "MallanModifyLayout",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MallanModifyLayout command to the instrument.",
                    InputParameters = new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>()
                        {
                            new StringVariable("FilePath2","Layout.txt",false)
                            {

                                HelpText="MallanModifyLayout FilePath.",
                            },

                        }
                    },
                    Action = delegate(Parameters p)
                    {   string value = p.GetValue<string>("FilePath2");
                        this.Driver.MallanModifyLayout(value);
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MallanInsertSamples",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MallanInsertSamples command to the instrument.",
                    InputParameters = new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>()
                        {
                            new StringVariable("FilePath3","D:\\Temp\\Test.tpl",false)
                            {

                                HelpText="MallanInsertSamples FilePath.",
                            },

                        }
                    },
                    Action = delegate(Parameters p)
                    {   string value = p.GetValue<string>("FilePath3");
                        this.Driver.MallanInsertSamples(value);
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MallanInsertMethods",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MallanInsertMethods command to the instrument.",
                    InputParameters = new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>()
                        {
                            new StringVariable("MethodName","Normal",false)
                            {
                                //Options=new ObservableCollection<string>(this.Driver.MallanGetMethodNames()),
                                HelpText="MallanInsertMethod MethodName.",
                            },

                        }
                    },
                    Action = delegate(Parameters p)
                    {   string value = p.GetValue<string>("MethodName");
                        this.Driver.MallanInsertMethods(value);
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "MallanDataAsTable",
                    ImageLocation =ImageUri,
                    HelpText = "Sends a MallanDataAsTable command to the instrument.",
                    InputParameters = new Parameters
                    {
                        Variables=new ObservableCollection<VariableBase>()
                        {
                            new StringVariable("DataName","Normal",false)
                            {
                                //Options=new ObservableCollection<string>(this.Driver.MallanGetDataNames()),
                                HelpText="MallanSetFileName FileName.",
                            },

                        }
                    },
                    Action = delegate(Parameters p)
                    {   string value = p.GetValue<string>("DataName");
                        this.Driver.MallanDataAsTable(value);
                        return Parameters.Empty();
                    }
                }
                */

                #endregion
            };
		}

		public override void Initialize()
		{
			base.Initialize();
			if (this.Driver == null)
			{
				this.Driver = new TecanInfinite200Driver(delegate(string t)
				{
					base.TraceLog(t);
				});
			}
			//string value = base.Parameters.GetValue<string>(LanguageManager.Instance.GetLangValue("COM Port"));
			this.Driver.CreateConnect();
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
