using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;
using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Views;
using Prism.Commands;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.Controls.Languages;

namespace JAKA.Zu.Driver
{
    [Export(typeof(Instrument))]
    [Description("Robots")]
    public class JAKAInstrument : Instrument, IRobotInstrument
    {
        private JAKADriver DriverPrivate;

       // private BarcodeScannerDriver ScannerDriver = new BarcodeScannerDriver();

        private ProgramManager ProgramManager;

        private LabwareManager LabwareManagerPrivate;

        private ConfigurationManager GlobalConfigurationManagerBackingField;

        public const string MoveToViewKey = "JAKA Robot.Instrument.MoveTo";

        public const string CompareToViewKey = "JAKA Robot.Instrument.CompareTo";

        public const string ExecuteSequenceViewKey = "JAKA Robot.Instrument.RunSequence";

        public const string PutInHotelViewKey = "JAKA Robot.Instrument.PutInHotel";

        public const string GetFromHotelViewKey = "JAKA Robot.Instrument.GetFromHotel";

        public const string PutInStackViewKey = "JAKA Robot.Instrument.PutInStack";

        public const string GetFromStackViewKey = "JAKA Robot.Instrument.GetFromStack";

        public const string ScanPlateOnShelfViewKey = "JAKA Robot.Instrument.ScanPlateOnShelf";

        public const string LocationFileKey = "Teach Point File";

        public const string SequenceFileKey = "Sequence File";

        public const string PickPlateViewKey = "JAKA Robot.Instrument.Pick Plate";

        public const string PlacePlateViewKey = "JAKA Robot.Instrument.Place Plate";

        public const string SetDefaultProfileViewKey = "JAKA Robot.Instrument.Set Default Profile";

        public const string MeasureStackViewKey = "JAKA Robot.Instrument.Measure Stack";

        public const string GlobalMotionProfilesKey = "JAKA Robot.Instrument.MotionProfiles";

        private ViewProvider ViewProvider;

        public ObservableCollection<string> VariablesList = new ObservableCollection<string>();

        public const string ImageUri = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png";

        public const string TopDownImageUri = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Top.png";

        private object _advancedSettingsFileLock = new object();

        public JAKADriver Driver
        {
            get
            {
                if (DriverPrivate == null)
                {
                    DriverPrivate = new JAKADriver(delegate (string t)
                    {
                        TraceLog(t);
                    }, this);
                    ConfigureJAKAArm();
                }
                DriverPrivate.Name = base.InstanceName;
                return DriverPrivate;
            }
            set
            {
                if (DriverPrivate != value)
                {
                    DriverPrivate = value;
                    OnPropertyChanged("JAKA Robot");
                }
            }
        }

        [XmlIgnore]
        public IRobot Robot => Driver;

        [XmlIgnore]
        public LabwareManager LabwareManager
        {
            get
            {
                if (LabwareManagerPrivate == null)
                {
                    LabwareManagerPrivate = BootStrapper.GetInstance<LabwareManager>();
                }
                return LabwareManagerPrivate;
            }
        }

        private ConfigurationManager GlobalConfigurationManager
        {
            get
            {
                if (GlobalConfigurationManagerBackingField == null)
                {
                    ConfigurationManager configurationManager = (GlobalConfigurationManagerBackingField = BootStrapper.GetInstance<ProgramManager>().GlobalConfigurationManager);
                }
                return GlobalConfigurationManagerBackingField;
            }
        }

        [XmlIgnore]
        public override bool StopIsRequested
        {
            get
            {
                return base.StopIsRequested;
            }
            set
            {
                base.StopIsRequested = value;
                if (!base.IsSelectivelySimulated)
                {
                    Driver.StopIsRequested = value;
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
                if (Driver != null)
                {
                    Driver.PauseHasBeenRequested = value;
                }
                base.PauseHasBeenRequested = value;
            }
        }

        [XmlIgnore]
        public XRelayCommand LoadTeachPendant { get; set; }

        [XmlIgnore]
        public ObservableCollection<Location> Locations => Driver.Locations;

        [XmlIgnore]
        public ObservableCollection<MotionProfile> MotionProfiles => Driver.MotionProfiles;

        [XmlIgnore]
        public ObservableCollection<string> Sequences { get; private set; }

        //[XmlIgnore]
        //public string RobotSerialNumber
        //{
        //    get
        //    {
        //        if (!base.Parameters.Variables.Any((VariableBase v) => v.Name == "Serial Number"))
        //        {
        //            base.Parameters.Variables.Add(new StringVariable("Serial Number"));
        //        }
        //        return (base.Parameters.Variables.First((VariableBase v) => v.Name == "Serial Number") as StringVariable).Value;
        //    }
        //    set
        //    {
        //        if (!base.Parameters.Variables.Any((VariableBase v) => v.Name == "Serial Number"))
        //        {
        //            base.Parameters.Variables.Add(new StringVariable("Serial Number"));
        //        }
        //        (base.Parameters.Variables.First((VariableBase v) => v.Name == "Serial Number") as StringVariable).Value = value;
        //        base.SerialNumber = value;
        //    }
        //}
        [XmlIgnore]
        public string IPAddress
        {
            get
            {
              //  return "10.5.5.100";
               return base.Parameters.GetValue<string>("IP Address");
            }
            set
            {
                if (base.Parameters.GetValue<string>("IP Address") != value)
                {
                    base.Parameters.SetValue<string>("IP Address", value); 
                    this.OnPropertyChanged("IPAddress");
                }
            }
        }

        [XmlIgnore]
        public bool IgnorePlateSensor
        {
            get
            {
                if (!base.Parameters.Variables.Any((VariableBase v) => v.Name == "Ignore Plate Sensor"))
                {
                    base.Parameters.Variables.Add(new BooleanVariable("Ignore Plate Sensor", initialValue: false));
                }
                return (base.Parameters.Variables.First((VariableBase v) => v.Name == "Ignore Plate Sensor") as BooleanVariable).Value;
            }
            set
            {
                if (!base.Parameters.Variables.Any((VariableBase v) => v.Name == "Ignore plate Sensor"))
                {
                    base.Parameters.Variables.Add(new BooleanVariable("Ignore Plate Sensor", initialValue: false));
                }
                (base.Parameters.Variables.First((VariableBase v) => v.Name == "Ignore Plate Sensor") as BooleanVariable).Value = value;
            }
        }

        public string MotionProfileFileName
        {
            get
            {
                string appDataFolder = ConfigurationManager.AppDataFolder;
                string text = Path.Combine(appDataFolder, base.InstanceName + " Motion Profiles.xml");
                if (!File.Exists(text))
                {
                    string text2 = Path.Combine(ConfigurationManager.AppDataFolder, base.InstanceName + " Motion Profiles.xml");
                    if (File.Exists(text2))
                    {
                        if (!Directory.Exists(appDataFolder))
                        {
                            Directory.CreateDirectory(appDataFolder);
                        }
                        File.Copy(text2, text);
                        File.Delete(text2);
                    }
                }
                return text;
            }
        }

        public string LocationFileName
        {
            get
            {
                string appDataFolder = ConfigurationManager.AppDataFolder;
                string text = Path.Combine(appDataFolder, base.InstanceName + " Locations.xml");
                if (!File.Exists(text))
                {
                    string text2 = Path.Combine(ConfigurationManager.AppDataFolder, base.InstanceName + " Locations.xml");
                    if (File.Exists(text2))
                    {
                        if (!Directory.Exists(appDataFolder))
                        {
                            Directory.CreateDirectory(appDataFolder);
                        }
                        File.Copy(text2, text);
                        File.Delete(text2);
                    }
                }
                return text;
            }
        }

        public string SequenceFileName
        {
            get
            {
                string appDataFolder = ConfigurationManager.AppDataFolder;
                string text = Path.Combine(appDataFolder, base.InstanceName + " Sequences.xml");
                if (!File.Exists(text))
                {
                    string text2 = Path.Combine(ConfigurationManager.AppDataFolder, base.InstanceName + " Sequences.xml");
                    if (File.Exists(text2))
                    {
                        if (!Directory.Exists(appDataFolder))
                        {
                            Directory.CreateDirectory(appDataFolder);
                        }
                        File.Copy(text2, text);
                        File.Delete(text2);
                    }
                }
                return text;
            }
        }

        public JAKAInstrument()
        {
            ViewProvider = BootStrapper.GetInstance<ViewProvider>();
            ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            base.Name = "JAKA Robot";
            base.Manufacturer = "Zu5";
            base.MinimumSupportedBioFoundryVersion = "1.0.0.0";
            base.ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png";
            base.TopDownImage = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Top.png";
            base.Documentation = new InstrumentDocumentation
            {
                Connection = "The JAKA Robot must be connected to the computer running Green Button Go (or the Green Button Go Remote Client) via a serial cable.",
                Installation = "For automated installation, use the 'Update' feature from within Green Button Go in the 'About' window.  \r\n\r\nTo manually install the driver, copy the following file(s) to the 'C:\\Program Files (x86)\\Green Button Go\\Drivers' folder:  \r\n```\r\nJAKA.Zu.Driver.dll\r\nJAKARobotControl.dll\r\n```\r\nOmit the '(x86)' in the destination folder on 32-bit operating systems. If the file was downloaded from the Internet, it may be necessary to unblock the file. First copy it to a location where you have write privileges (such as the Desktop or My Documents folder), then right click on the dll, select Properties and click or uncheck the 'Unblock' button if it exists.",
                Introduction = "The " + base.Manufacturer + " " + base.Name + " driver provides an interface to the " + base.Manufacturer + " " + base.Name + " for Green Button Go.",
                RequiredHardware = base.Manufacturer + " " + base.Name + ", Control Box with AC Power Cord, E-Stop with Cable, 44-Pin D-Sub Cable (for Robot to Control Box connection), two ethernet cables (one for Robot to Control Box connection, and another for Control Box to User PC Connection), and a USB Cable for the option to modify the Controller IP Address. There should also be a memory stick that ships with the JAKA Robot. This memory stick has the parameter file and software setup file.\nIf the arm is purchased with a rail, the only additional hardware items are the rail and a power supply",
                Supporting3rdPartySoftware = "JAKA Teach Pendant software. The setup file can be found on the memory stick that shipped with the arm."
            };
            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "Standard Reach",
                ImageUrl = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Top.png",
                WidthInMilliMeters = 1574.8,
                HeightInMilliMeters = 1574.8
            });
            base.Configurations.Add(new InstrumentConfiguration
            {
                Name = "Standard Reach 2m Rail",
                ImageUrl = "pack://application:,,,/JAKA.Zu.Driver;component/Images/TopOnRail.png",
                WidthInMilliMeters = 2547.62,
                HeightInMilliMeters = 1574.8
            });
            if (base.SelectedConfiguration == null)
            {
                base.SelectedConfiguration = base.Configurations.FirstOrDefault();
            }
            base.Parameters.Variables.Add(new StringVariable(LanguageManager.Instance.GetLangValue("IP Address"), "192.168.1.100", canBeEmpty: false)
            {
                HelpText = "The IP of the rotot to connect to."
            });
            base.PropertiesButtons.Add(new PropertiesButton
            {
                Name = LanguageManager.Instance.GetLangValue("Teach Pendant"),
                ToolTip = "Opens the Robot Teach Pendant for teaching.",
                Command = new XRelayCommand<object>(delegate
                {
                    LoadTeachPendant.Execute();
                })
            });
            Commands = new List<InstrumentCommand>
            {
                new InstrumentCommand
                {
                    Name = "Initialize",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "Initializes the robot. Enables power to the robot's motors.",
                    Action = delegate
                    {
                        Driver.Initialize();
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Open Gripper",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "Opens the grippers at the velocity set by the user.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Velocity", isInteger: false, 0.0, 255, 255)
                            {
                                HelpText = "Sets the velocity at which the grippers open."
                            },
                            new NumberVariable("Force", isInteger: false, 0.0, 255, 255)
                            {
                                HelpText = "Sets the Force at which the grippers open."
                            },
                            new NumberVariable("Postion", isInteger: false, 0.0, 255, 0)
                            {
                                HelpText = "Sets the Postion at which the grippers open."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        CheckIfInitialized();
                        Driver.OpenGripper(p.GetValue<int>("Velocity"), p.GetValue<int>("Force"),p.GetValue<int>("Postion"), waitForDone: true);
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Close Gripper",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "Closes the grippers at the velocity set by the user.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Velocity", isInteger: false, 0.0, 100.0, 30.0)
                            {
                                HelpText = "Sets the velocity at which the grippers close."
                            },
                             new NumberVariable("Force", isInteger: false, 0.0, 255, 255)
                            {
                                HelpText = "Sets the Force at which the grippers close."
                            },
                            new NumberVariable("Postion", isInteger: false, 0.0, 255, 255)
                            {
                                HelpText = "Sets the Postion at which the grippers close."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        CheckIfInitialized();
                        bool isPlateInGripper = false; 
                        Driver.CloseGripper( p.GetValue<int>("Velocity"), p.GetValue<int>("Force"), p.GetValue<int>("Postion"), out isPlateInGripper);
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Home",
                    HelpText = "Homes the gripper. If the arm is attached to a rail, the rail will home as well.",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    Action = delegate
                    {
                        Driver.Home();
                        return Parameters.Empty();
                    }
                },
         
                new InstrumentCommand
                {
                    Name = "Is Plate in Gripper",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "Checks for the presence of a plate in the gripper.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Grip Mode", "Portrait")
                            {
                                Options = { "Portait", "Landscape" },
                                ConstrainToOptions = true,
                                HelpText = "Set to \"Portrait\" to check for a plate in a portrait grip orientation, and \"Landscape\" to check for a plate in a landscape grip orientation."
                            }
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new BooleanVariable("Plate in Gripper?")
                            {
                                HelpText = "Returns \"True\" if there is a plate in the gripper using the selected Grip Mode."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        CheckIfInitialized();
                        string value13 = p.GetValue<string>("Grip Mode");
                        GripMode gripMode = GripMode.Portrait;
                        if (value13 == "Landscape")
                        {
                            gripMode = GripMode.Landscape;
                        }
                        Driver.CloseGripper(gripMode, checkForPlate: false);
                        bool initialValue2 = Driver.IsPlateInGripper(gripMode);
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new BooleanVariable("Plate in Gripper?", initialValue2)
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = "Ignore Plate Sensor",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "If set to \"True\", the JAKA robot driver will ignore the Plate Present Sensor.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new BooleanVariable("Ignore", initialValue: true)
                            {
                                HelpText = "Select \"True\" to ignore the Plate Present Sensor, otherwise select \"False\"."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        CheckIfInitialized();
                        bool value12 = p.GetValue<bool>("Ignore");
                        Driver.IgnorePlateSensor(value12);
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Move To Teach Point",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    ViewKey = "JAKA Robot.Instrument.MoveTo",
                    HelpText = "Moves the robot to the selected teach point.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Teach Point")
                            {
                                HelpText = "The Selected teach point to move the arm to."
                            },
                            new StringVariable("Current Labware", "{Current Labware}")
                            {
                                HelpText = "This important for \"Move To\" commands where the arm is approaching a nest. A z-axis offset will be used for the selected teach point depending on the grip height for the current labware type."
                            },
                            new StringVariable("Motion Profile", "Default")
                            {
                                HelpText = "The selected motion profile."
                            },
                            new BooleanVariable("Straight", initialValue: false)
                            {
                                HelpText = "If set to \"True\", this \"Move To\" command will be linear."
                            },
                            new NumberVariable("Timeout (sec)", isInteger: false, 0.0, double.MaxValue, 60.0)
                            {
                                HelpText = "Number of seconds within which to complete this operation before raising a timeout error."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        CheckIfInitialized();
                        string name2 = p.GetValue<string>("Teach Point");
                        Location location2 = Locations.Where((Location o) => o.Name == name2).FirstOrDefault();
                        if (!(location2 is JointLocation))
                        {
                            throw new InvalidOperationException("JAKA Robot currently uses only Joint locations. Move Command received a non joint location: " + location2.ToString());
                        }
                        new LabwareGripOffset();
                        string currentLabware8 = p.GetValue<string>("Current Labware");
                        LabwareDefinition labwareDefinition8 = LabwareManager.Labware.Where((LabwareDefinition l) => l.Name == currentLabware8).FirstOrDefault();
                        if (labwareDefinition8 == null)
                        {
                            throw new InvalidOperationException("Could not find selected labware.");
                        }
                        string value10 = p.GetValue<string>("Motion Profile");
                        MotionProfile profile7 = Driver.LookupProfile(value10);
                        bool blend = false;
                        bool value11 = p.GetValue<bool>("Straight");
                        MotionProfileParameters parameters = new MotionProfileParameters(profile7, value11, blend);
                        ExecuteWithTimeout(TimeSpan.FromSeconds(p.GetOrDefault("Timeout (sec)", 60.0)), delegate
                        {
                            Driver.GotoWithMotionProfileParameters(location2, parameters, labwareDefinition8);
                        });
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Compare Motors to Current Location",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "Compares the joint locations of the selected teach point with the joint locations of the robot's current location",
                    ViewKey = "JAKA Robot.Instrument.CompareTo",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Teach Point")
                            {
                                HelpText = "The teach point to compare with the robot's current location."
                            }
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new BooleanVariable("Correct Location")
                            {
                                HelpText = "Returns \"True\" if the locations are the same, and \"False\" if they are not."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        CheckIfInitialized();
                        Thread.Sleep(1000);
                        string name = p.GetValue<string>("Teach Point");
                        Location location = Locations.Where((Location o) => o.Name == name).FirstOrDefault();
                        if (!(location is JointLocation))
                        {
                            throw new InvalidOperationException("JAKA Robot currently uses only Joint locations. Move Command received a non joint location: " + location.ToString());
                        }
                        bool initialValue = Driver.CompareCurrentLocationWithBioFoundryLocation(location as JointLocation);
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new BooleanVariable("Correct Location", initialValue)
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = "Execute Sequence",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "Executes the selected sequence of movements/operations.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Sequence")
                            {
                                HelpText = "The selected sequence to execute."
                            },
                            new StringVariable("Current Labware", "{Current Labware}")
                            {
                                HelpText = "The labware type in use for the selected sequence."
                            },
                            new NumberVariable("Timeout (sec)", isInteger: false, 0.0, double.MaxValue, 60.0)
                            {
                                HelpText = "Number of seconds within which to complete this operation before raising a timeout error."
                            }
                        }
                    },
                    ViewKey = "JAKA Robot.Instrument.RunSequence",
                    Action = delegate(Parameters p)
                    { 
                        CheckIfInitialized();
                        string currentLabware7 = p.GetValue<string>("Current Labware");
                        LabwareDefinition labwareDefinition7 = LabwareManager.Labware.Where((LabwareDefinition l) => l.Name == currentLabware7).FirstOrDefault();
                        if (labwareDefinition7 == null)
                        {
                            throw new InvalidOperationException("Can not find selected labware.");
                        }
                        Driver.CurrentSequenceName = p.GetValue<string>("Sequence");
                        Sequence sequence = Driver.Sequences.Where((Sequence o) => o.Name == p.GetValue<string>("Sequence")).FirstOrDefault();
                        if (sequence == null)
                        {
                            throw new InvalidOperationException("JAKA Robot - Execute Sequence could not find the specified sequence.");
                        }
                        ExecuteWithTimeout(TimeSpan.FromSeconds(p.GetOrDefault("Timeout (sec)", 60.0)), delegate
                        {
                            sequence.Execute(Driver, labwareDefinition7);
                        });
                        Driver.CurrentSequenceName = string.Empty;
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Get From Hotel",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "The robot grabs a plate from the selected hotel at the selected position/shelf.",
                    ViewKey = "JAKA Robot.Instrument.GetFromHotel",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Hotel", string.Empty, canBeEmpty: false)
                            {
                                HelpText = "The selected hotel to grab a plate from."
                            },
                            new NumberVariable("Position", isInteger: true, 1.0, 2147483647.0, 1.0)
                            {
                                HelpText = "The selected position in the hotel to grab the plate from."
                            },
                            new BooleanVariable("Use Safe Point", initialValue: true)
                            {
                                HelpText = "If set to \"True\", the arm will move to the Safe location for the selected hotel before and after grabbing the plate."
                            },
                            new StringVariable("Current Labware", "{Current Labware}")
                            {
                                HelpText = "The labware type contained in the position/shelf that the arm will be grabbing a plate from"
                            },
                            new StringVariable("Motion Profile", "Default")
                            {
                                HelpText = "The selected motion profile."
                            },
                            new NumberVariable("Timeout (sec)", isInteger: false, 0.0, double.MaxValue, 60.0)
                            {
                                HelpText = "Number of seconds within which to complete this operation before raising a timeout error."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        CheckIfInitialized();
                        string hotel2 = p.GetValue<string>("Hotel");
                        int position4 = p.GetValue<int>("Position");
                        bool useSafePoint4 = p.GetValue<bool>("Use Safe Point");
                        HotelDefinition selectedHotel2 = Driver.Hotels.HotelDefinitions.Where((HotelDefinition hd) => hd.Name == hotel2).FirstOrDefault();
                        if (selectedHotel2 == null)
                        {
                            throw new InvalidOperationException("JAKA Robot - Cannot get from hotel, as the hotel name '" + hotel2 + "' was not found.");
                        }
                        string currentLabware6 = p.GetValue<string>("Current Labware");
                        LabwareDefinition labwareDefinition6 = LabwareManager.Labware.Where((LabwareDefinition l) => l.Name == currentLabware6).FirstOrDefault();
                        if (labwareDefinition6 == null)
                        {
                            throw new InvalidOperationException("Can not find selected labware.");
                        }
                        string value9 = p.GetValue<string>("Motion Profile");
                        MotionProfile profile6 = Driver.LookupProfile(value9);
                        ExecuteWithTimeout(TimeSpan.FromSeconds(p.GetOrDefault("Timeout (sec)", 60.0)), delegate
                        {
                            Driver.GetFromHotel(selectedHotel2, position4, useSafePoint4, profile6, labwareDefinition6, ignorePaused: false);
                        });
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Put In Hotel",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "The robot places a plate in the selected hotel on the selected position/shelf.",
                    ViewKey = "JAKA Robot.Instrument.PutInHotel",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Hotel", string.Empty, canBeEmpty: false)
                            {
                                HelpText = "The selected hotel to place a plate in."
                            },
                            new NumberVariable("Position", isInteger: true, 1.0, 2147483647.0, 1.0)
                            {
                                HelpText = "The selected position/shelf in the hotel to place the plate."
                            },
                            new BooleanVariable("Use Safe Point", initialValue: true)
                            {
                                HelpText = "If set to \"True\", the arm will move to the Safe location for the selected hotel before and after placing the plate on the selected position/shelf."
                            },
                            new StringVariable("Current Labware", "{Current Labware}")
                            {
                                HelpText = "The labware type contained in the arm gripper."
                            },
                            new StringVariable("Motion Profile", "Default")
                            {
                                HelpText = "The selected motion profile."
                            },
                            new NumberVariable("Timeout (sec)", isInteger: false, 0.0, double.MaxValue, 60.0)
                            {
                                HelpText = "Number of seconds within which to complete this operation before raising a timeout error."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        CheckIfInitialized();
                        string hotel = p.GetValue<string>("Hotel");
                        int position3 = p.GetValue<int>("Position");
                        bool useSafePoint3 = p.GetValue<bool>("Use Safe Point");
                        HotelDefinition selectedHotel = Driver.Hotels.HotelDefinitions.Where((HotelDefinition hd) => hd.Name == hotel).FirstOrDefault();
                        if (selectedHotel == null)
                        {
                            throw new InvalidOperationException("JAKA Robot - Cannot put in hotel, as the hotel name '" + hotel + "' was not found.");
                        }
                        string currentLabware5 = p.GetValue<string>("Current Labware");
                        LabwareDefinition labwareDefinition5 = LabwareManager.Labware.Where((LabwareDefinition l) => l.Name == currentLabware5).FirstOrDefault();
                        if (labwareDefinition5 == null)
                        {
                            throw new InvalidOperationException("Can not find selected labware.");
                        }
                        string value8 = p.GetValue<string>("Motion Profile");
                        MotionProfile profile5 = Driver.LookupProfile(value8);
                        ExecuteWithTimeout(TimeSpan.FromSeconds(p.GetOrDefault("Timeout (sec)", 60.0)), delegate
                        {
                            Driver.PutInHotel(selectedHotel, position3, useSafePoint3, profile5, labwareDefinition5, ignorePaused: false);
                        });
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Get From Stack",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "The robot grabs a plate from the selected stack at the selected position. The selected position should always be the topmost plate in the stack.",
                    ViewKey = "JAKA Robot.Instrument.GetFromStack",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Stack", string.Empty, canBeEmpty: false)
                            {
                                HelpText = "The selected stack to remove the plate from"
                            },
                            new NumberVariable("Position", isInteger: true, 1.0, 2147483647.0, 1.0)
                            {
                                HelpText = "The selected position in the stack to remove the plate from."
                            },
                            new BooleanVariable("Use Safe Point", initialValue: true)
                            {
                                HelpText = "If set to \"True\", the arm will move to the Safe location for the selected stack before and after removing the plate from the stack."
                            },
                            new StringVariable("Current Labware", "{Current Labware}")
                            {
                                HelpText = "The labware type contained in the selected stack."
                            },
                            new StringVariable("Motion Profile", "Default")
                            {
                                HelpText = "The selected motion profile."
                            },
                            new NumberVariable("Timeout (sec)", isInteger: false, 0.0, double.MaxValue, 60.0)
                            {
                                HelpText = "Number of seconds within which to complete this operation before raising a timeout error."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        Log.Trace("Checking Initialization");
                        CheckIfInitialized();
                        Log.Trace("Robot is Initialized");
                        string stack4 = p.GetValue<string>("Stack");
                        int position2 = p.GetValue<int>("Position");
                        bool useSafePoint2 = p.GetValue<bool>("Use Safe Point");
                        StackDefinition selectedStack4 = Driver.Stacks.StackDefinitions.Where((StackDefinition sd) => sd.Name == stack4).FirstOrDefault();
                        if (selectedStack4 == null)
                        {
                            throw new InvalidOperationException("JAKA Robot - Cannot get from stack, as the stack name '" + stack4 + "' was not found.");
                        }
                        string currentLabware4 = p.GetValue<string>("Current Labware");
                        LabwareDefinition labwareDefinition4 = LabwareManager.Labware.Where((LabwareDefinition l) => l.Name == currentLabware4).FirstOrDefault();
                        if (labwareDefinition4 == null)
                        {
                            labwareDefinition4 = LabwareManager.Labware.FirstOrDefault();
                        }
                        string value7 = p.GetValue<string>("Motion Profile");
                        MotionProfile profile4 = Driver.LookupProfile(value7);
                        Log.Trace("Executing Get From Stack");
                        ExecuteWithTimeout(TimeSpan.FromSeconds(p.GetOrDefault("Timeout (sec)", 60.0)), delegate
                        {
                            Driver.GetFromStack(selectedStack4, position2, useSafePoint2, profile4, labwareDefinition4, ignorePaused: false);
                        });
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Put In Stack",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "The robot places a plate on the selected stack at the selected position. The selected position should always be one above the current top plate in the stack.",
                    ViewKey = "JAKA Robot.Instrument.PutInStack",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Stack", string.Empty, canBeEmpty: false)
                            {
                                HelpText = "The selected stack to place a plate in."
                            },
                            new NumberVariable("Position", isInteger: true, 1.0, 2147483647.0, 1.0)
                            {
                                HelpText = "The selected position in the stack to place the plate."
                            },
                            new BooleanVariable("Use Safe Point", initialValue: true)
                            {
                                HelpText = "If set to \"True\", the arm will move to the Safe location for the selected stack before and after placing the plate in the stack."
                            },
                            new StringVariable("Current Labware", "{Current Labware}")
                            {
                                HelpText = "The labware type contained in the selected stack."
                            },
                            new StringVariable("Motion Profile", "Default")
                            {
                                HelpText = "The selected motion profile."
                            },
                            new NumberVariable("Timeout (sec)", isInteger: false, 0.0, double.MaxValue, 60.0)
                            {
                                HelpText = "Number of seconds within which to complete this operation before raising a timeout error."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        CheckIfInitialized();
                        string stack3 = p.GetValue<string>("Stack");
                        int position = p.GetValue<int>("Position");
                        bool useSafePoint = p.GetValue<bool>("Use Safe Point");
                        StackDefinition selectedStack3 = Driver.Stacks.StackDefinitions.Where((StackDefinition sd) => sd.Name == stack3).FirstOrDefault();
                        if (selectedStack3 == null)
                        {
                            throw new InvalidOperationException("JAKA Robot - Cannot put in stack, as the stack name '" + stack3 + "' was not found.");
                        }
                        string currentLabware3 = p.GetValue<string>("Current Labware");
                        LabwareDefinition labwareDefinition3 = LabwareManager.Labware.Where((LabwareDefinition l) => l.Name == currentLabware3).FirstOrDefault();
                        if (labwareDefinition3 == null)
                        {
                            throw new InvalidOperationException("Could not find selected labware.");
                        }
                        string value6 = p.GetValue<string>("Motion Profile");
                        MotionProfile profile3 = Driver.LookupProfile(value6);
                        ExecuteWithTimeout(TimeSpan.FromSeconds(p.GetOrDefault("Timeout (sec)", 60.0)), delegate
                        {
                            Driver.PutInStack(selectedStack3, position, useSafePoint, profile3, labwareDefinition3, ignorePaused: false);
                        });
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Count Plates In Stack",
                    DescriptionBuilder = (Parameters ip, Parameters op) => base.InstanceName + " - Count Plates In " + ip.GetValue<string>("Stack"),
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "The robot's arm moves from the top of the selected stack to its bottom until the gripper sensor detects the presence of the top plate in the stack. The location of the top plate in the stack is used to calculate and output the number of plates in the stack. (To ensure count accuracy, make sure the \"Sensor Offset (mm)\" parameter is set properly for the selected stack in the Green Button Go Teach Pendant.)",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Stack", "Stack 1")
                            {
                                HelpText = "The stack to count."
                            },
                            new StringVariable("Motion Profile", "Default")
                            {
                                HelpText = "The selected motion profile. This only affects the moves to the Safe and Top locations for the stacks."
                            },
                            new StringVariable("Current Labware", "{Current Labware}")
                            {
                                HelpText = "The labware type contained in the selected stack."
                            },
                            new NumberVariable("Search Velocity", isInteger: true, 0.0, 15.0, 12.0)
                            {
                                HelpText = "The arm searches the stack from the top down until it detects the top plate. This sets the velocity for that search motion. A lower search velocity is recommended for lower profile plates because higher velocities result in lower precision."
                            },
                            new NumberVariable("Timeout (sec)", isInteger: false, 0.0, double.MaxValue, 60.0)
                            {
                                HelpText = "Number of seconds within which to complete this operation before raising a timeout error."
                            }
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Plates", isInteger: true)
                            {
                                HelpText = "The number of plates in the selected stack."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        CheckIfInitialized();
                        string stack2 = p.GetValue<string>("Stack");
                        StackDefinition selectedStack2 = Driver.Stacks.StackDefinitions.Where((StackDefinition sd) => sd.Name == stack2).FirstOrDefault();
                        if (stack2 == null)
                        {
                            throw new InstrumentException(this, "Could not find stack definition named " + p.GetValue<string>("Stack"));
                        }
                        string currentLabware2 = p.GetValue<string>("Current Labware");
                        LabwareDefinition labwareDefinition2 = LabwareManager.Labware.Where((LabwareDefinition l) => l.Name == currentLabware2).FirstOrDefault();
                        if (labwareDefinition2 == null)
                        {
                            throw new InvalidOperationException("Could not find selected labware.");
                        }
                        string value5 = p.GetValue<string>("Motion Profile");
                        MotionProfile profile2 = Driver.LookupProfile(value5);
                        int count2 = 0;
                        ExecuteWithTimeout(TimeSpan.FromSeconds(p.GetOrDefault("Timeout (sec)", 60.0)), delegate
                        {
                            count2 = Driver.CountPlatesInStack(selectedStack2, profile2, labwareDefinition2, p.GetValue<int>("Search Velocity"), pickup: false);
                        });
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new NumberVariable("Plates", isInteger: true, 0.0, 1000.0, count2)
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = "Count Plates And Pick Up Top",
                    DescriptionBuilder = (Parameters ip, Parameters op) => base.InstanceName + " - Count Plates In " + ip.GetValue<string>("Stack"),
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "This command executes the \"Count Plates In Stack\" command, and then proceeds to pick up the selected stack's topmost plate.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Stack", "Stack 1")
                            {
                                HelpText = "The stack to count."
                            },
                            new StringVariable("Motion Profile", "Default")
                            {
                                HelpText = "The selected motion profile. This only affects the moves to the Safe and Top locations for the stacks."
                            },
                            new StringVariable("Current Labware", "{Current Labware}")
                            {
                                HelpText = "The labware type contained in the selected stack."
                            },
                            new NumberVariable("Search Velocity", isInteger: true, 0.0, 15.0, 12.0)
                            {
                                HelpText = "The arm searches the stack from the top down until it detects the top plate. This sets the velocity for that search motion. A lower search velocity is recommended for lower profile plates because higher velocities result in lower precision."
                            },
                            new NumberVariable("Timeout (sec)", isInteger: false, 0.0, double.MaxValue, 60.0)
                            {
                                HelpText = "Number of seconds within which to complete this operation before raising a timeout error."
                            }
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Plates", isInteger: true)
                            {
                                HelpText = "The number of plates in the selected stack."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        CheckIfInitialized();
                        string stack = p.GetValue<string>("Stack");
                        StackDefinition selectedStack = Driver.Stacks.StackDefinitions.Where((StackDefinition sd) => sd.Name == stack).FirstOrDefault();
                        if (stack == null)
                        {
                            throw new InstrumentException(this, "Could not find stack definition named " + p.GetValue<string>("Stack"));
                        }
                        string currentLabware = p.GetValue<string>("Current Labware");
                        LabwareDefinition labwareDefinition = LabwareManager.Labware.Where((LabwareDefinition l) => l.Name == currentLabware).FirstOrDefault();
                        if (labwareDefinition == null)
                        {
                            throw new InvalidOperationException("Could not find selected labware.");
                        }
                        string value4 = p.GetValue<string>("Motion Profile");
                        MotionProfile profile = Driver.LookupProfile(value4);
                        int count = 0;
                        ExecuteWithTimeout(TimeSpan.FromSeconds(p.GetOrDefault("Timeout (sec)", 60.0)), delegate
                        {
                            count = Driver.CountPlatesInStack(selectedStack, profile, labwareDefinition, p.GetValue<int>("Search Velocity"), pickup: true);
                        });
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new NumberVariable("Plates", isInteger: true, 0.0, 1000.0, count)
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = "Execute PAA Sequence",
                    HelpText = "Runs a sequence generated by the PeakRobotics JAKA Teach Pendant",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Sequence")
                            {
                                HelpText = "The name of the sequence to run. Located in the default folder for the PeakRobotics JAKA Teach Pendant"
                            },
                            new NumberVariable("Timeout (sec)", isInteger: false, 0.0, double.MaxValue, 60.0)
                            {
                                HelpText = "Number of seconds within which to complete this operation before raising a timeout error."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        CheckIfInitialized();
                        string sequenceToRun = p.GetValue<string>("Sequence");
                        ExecuteWithTimeout(TimeSpan.FromSeconds(p.GetOrDefault("Timeout (sec)", 60.0)), delegate
                        {
                            Driver.RunSequence(sequenceToRun, waitForCompletionOfScript: true);
                        });
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Set PAA Script Value",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Variable Name")
                            {
                                Options = VariablesList,
                                HelpText = "The name of the variable to set the value for."
                            },
                            new StringVariable("Variable Value")
                            {
                                HelpText = "The new value for the selected variable."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        CheckIfInitialized();
                        string value2 = p.GetValue<string>("Variable Name");
                        string value3 = p.GetValue<string>("Variable Value");
                        Driver.SetScriptValue(value2, value3);
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Get PAA Script Value",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Variable Name")
                            {
                                Options = VariablesList,
                                HelpText = "The name of the variable to return the value of."
                            }
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Variable Value")
                            {
                                HelpText = "The current value for the selected variable."
                            }
                        }
                    },
                    Action = delegate(Parameters p)
                    {
                        string value = p.GetValue<string>("Variable Name");
                        string scriptValue = Driver.GetScriptValue(value);
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("Variable Value")
                                {
                                    BaseValue = scriptValue
                                }
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = "Get PAA Script Variables List",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Variables List")
                            {
                                HelpText = "The list of script variable names"
                            }
                        }
                    },
                    Action = delegate
                    {
                        string[] scriptVariableNames = Driver.GetScriptVariableNames();
                        string text = "";
                        VariablesList.Clear();
                        string[] array = scriptVariableNames;
                        foreach (string text2 in array)
                        {
                            VariablesList.Add(text2);
                            text = text + text2 + "\n";
                        }
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("Variables List")
                                {
                                    BaseValue = text
                                }
                            }
                        };
                    }
                },
                //new InstrumentCommand
                //{
                //    Name = "Clear CAN Device",
                //    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                //    HelpText = "Clears the specified CAN Device ID for the JAKA. This may help resolve connection issues where the software indicates that no robots are connected to the computer, but there actually are.",
                //    Action = delegate
                //    {
                //        Driver.ClearCANDevice();
                //        return Parameters.Empty();
                //    }
                //},
                new InstrumentCommand
                {
                    Name = "Scan Barcode",
                    ImageLocation = "pack://application:,,,/JAKA.Zu.Driver;component/Images/Icon.png",
                    HelpText = "Scans the barcode of the plate being held by the robot.",
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Barcode", "", canBeEmpty: true)
                        }
                    },
                    Action = delegate
                    {
                        string baseValue = Driver.ScanBarcode();
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("Barcode")
                                {
                                    BaseValue = baseValue
                                }
                            }
                        };
                    }
                }
            };
            LoadTeachPendant = new XRelayCommand(delegate
            {
                try
                {
                    UIHelper.SetWait();
                    if (Driver.MotionProfiles == null)
                    {
                        LoadMotionProfiles();
                    }
                    if (!Driver.MotionProfiles.Any((MotionProfile p) => p.Name == "Default"))
                    {
                        MotionProfile item = new MotionProfile
                        {
                            Name = "Default",
                            Acceleration = 50.0,
                            Velocity = 50.0
                        };
                        Driver.MotionProfiles.Add(item);
                    }
                    TeachPendantViewModel teachPendantViewModel = new TeachPendantViewModel(Driver);
                    Driver.ViewModel = teachPendantViewModel;
                    TeachPendantWindowView teachPendantWindowView = new TeachPendantWindowView();
                    ((FrameworkElement)(object)teachPendantWindowView).DataContext = teachPendantViewModel;
                    ((Window)(object)teachPendantWindowView).Owner = Application.Current.MainWindow;
                    ((Window)(object)teachPendantWindowView).WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    ((Window)(object)teachPendantWindowView).Closing += window_Closing;
                    ((Window)(object)teachPendantWindowView).Activated += window_Activated;
                    ((Window)(object)teachPendantWindowView).ShowDialog();
                    teachPendantViewModel.InFreeMode = false;
                }
                catch (Exception ex)
                {
                    UIHelper.RemoveWait();
                    System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("Error loading teach pendant.  Please check that the settings are correct and everything is connected properly.  Error message:") + Environment.NewLine + ex.Message);
                }
            });
            ViewProvider.RegisterViewBuilder("JAKA Robot.Instrument.Measure Stack", delegate (ViewContext v, object c)
            {
                switch (v)
                {
                    case ViewContext.Properties:
                        {
                            StringVariable stringVariable25 = (c as Command).InputParameters.Get("Stack") as StringVariable;
                            if (stringVariable25 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection25 = new ObservableCollection<string>(Driver.Stacks.StackDefinitions.Select((StackDefinition o) => o.Name));
                                stringVariable25.Options.Clear();
                                foreach (string item2 in observableCollection25)
                                {
                                    stringVariable25.Options.Add(item2);
                                }
                            }
                            StringVariable stringVariable26 = (c as Command).InputParameters.Get("Current Labware") as StringVariable;
                            if (stringVariable26 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection26 = new ObservableCollection<string>(LabwareManager.Labware.Select((LabwareDefinition o) => o.Name));
                                stringVariable26.Options.Clear();
                                foreach (string item3 in observableCollection26)
                                {
                                    stringVariable26.Options.Add(item3);
                                }
                            }
                            StringVariable stringVariable27 = (c as Command).InputParameters.Get("Motion Profile") as StringVariable;
                            if (stringVariable27 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection27 = new ObservableCollection<string>(Driver.MotionProfiles.Select((MotionProfile o) => o.Name));
                                stringVariable27.Options.Clear();
                                foreach (string item4 in observableCollection27)
                                {
                                    stringVariable27.Options.Add(item4);
                                }
                            }
                            return new CommandPropertiesTabControlView(new DefaultCommandPropertiesView
                            {
                                DataContext = (c as Command)
                            }, c as Command);
                        }
                    case ViewContext.Description:
                        return base.InstanceName + " - Count Plates In Stack " + (c as Command).InputParameters.Variables.First((VariableBase n) => n.Name == "Stack").BaseValue;
                    default:
                        return (c as Command).Name;
                }
            });
            ViewProvider.RegisterViewBuilder("JAKA Robot.Instrument.MoveTo", delegate (ViewContext v, object c)
            {
                switch (v)
                {
                    case ViewContext.Properties:
                        {
                            StringVariable stringVariable22 = (c as Command).InputParameters.Get("Teach Point") as StringVariable;
                            if (stringVariable22 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection22 = new ObservableCollection<string>(Driver.Locations.Select((Location o) => o.Name));
                                stringVariable22.Options.Clear();
                                foreach (string item5 in observableCollection22)
                                {
                                    stringVariable22.Options.Add(item5);
                                }
                            }
                            StringVariable stringVariable23 = (c as Command).InputParameters.Get("Current Labware") as StringVariable;
                            if (stringVariable23 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection23 = new ObservableCollection<string>(LabwareManager.Labware.Select((LabwareDefinition o) => o.Name));
                                stringVariable23.Options.Clear();
                                foreach (string item6 in observableCollection23)
                                {
                                    stringVariable23.Options.Add(item6);
                                }
                            }
                            StringVariable stringVariable24 = (c as Command).InputParameters.Get("Motion Profile") as StringVariable;
                            if (stringVariable24 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection24 = new ObservableCollection<string>(Driver.MotionProfiles.Select((MotionProfile o) => o.Name));
                                stringVariable24.Options.Clear();
                                foreach (string item7 in observableCollection24)
                                {
                                    stringVariable24.Options.Add(item7);
                                }
                            }
                            return new CommandPropertiesTabControlView(new DefaultCommandPropertiesView
                            {
                                DataContext = (c as Command)
                            }, c as Command);
                        }
                    case ViewContext.Description:
                        return (c as InstrumentCommand).InstrumentInstanceName + " - Move To " + (c as Command).InputParameters.GetValue<string>("Teach Point");
                    default:
                        return (c as Command).Name;
                }
            });
            ViewProvider.RegisterViewBuilder("JAKA Robot.Instrument.CompareTo", delegate (ViewContext v, object c)
            {
                switch (v)
                {
                    case ViewContext.Properties:
                        {
                            StringVariable stringVariable21 = (c as Command).InputParameters.Get("Teach Point") as StringVariable;
                            if (stringVariable21 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection21 = new ObservableCollection<string>(Driver.Locations.Select((Location o) => o.Name));
                                stringVariable21.Options.Clear();
                                foreach (string item8 in observableCollection21)
                                {
                                    stringVariable21.Options.Add(item8);
                                }
                            }
                            return new CommandPropertiesTabControlView(new DefaultCommandPropertiesView
                            {
                                DataContext = (c as Command)
                            }, c as Command);
                        }
                    case ViewContext.Description:
                        return (c as InstrumentCommand).InstrumentInstanceName + " - Compare To " + (c as Command).InputParameters.GetValue<string>("Teach Point");
                    default:
                        return (c as Command).Name;
                }
            });
            ViewProvider.RegisterViewBuilder("JAKA Robot.Instrument.Pick Plate", delegate (ViewContext v, object c)
            {
                switch (v)
                {
                    case ViewContext.Properties:
                        {
                            StringVariable stringVariable18 = (c as Command).InputParameters.Get("Teach Point") as StringVariable;
                            if (stringVariable18 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection18 = new ObservableCollection<string>(Driver.Locations.Select((Location o) => o.Name));
                                stringVariable18.Options.Clear();
                                foreach (string item9 in observableCollection18)
                                {
                                    stringVariable18.Options.Add(item9);
                                }
                            }
                            StringVariable stringVariable19 = (c as Command).InputParameters.Get("Current Labware") as StringVariable;
                            if (stringVariable19 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection19 = new ObservableCollection<string>(LabwareManager.Labware.Select((LabwareDefinition o) => o.Name));
                                stringVariable19.Options.Clear();
                                foreach (string item10 in observableCollection19)
                                {
                                    stringVariable19.Options.Add(item10);
                                }
                            }
                            StringVariable stringVariable20 = (c as Command).InputParameters.Get("Motion Profile") as StringVariable;
                            if (stringVariable20 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection20 = new ObservableCollection<string>(Driver.MotionProfiles.Select((MotionProfile o) => o.Name));
                                stringVariable20.Options.Clear();
                                foreach (string item11 in observableCollection20)
                                {
                                    stringVariable20.Options.Add(item11);
                                }
                            }
                            return new CommandPropertiesTabControlView(new DefaultCommandPropertiesView
                            {
                                DataContext = (c as Command)
                            }, c as Command);
                        }
                    case ViewContext.Description:
                        return (c as InstrumentCommand).InstrumentInstanceName + " - Pick Plate " + (c as Command).InputParameters.GetValue<string>("Teach Point");
                    default:
                        return (c as Command).Name;
                }
            });
            ViewProvider.RegisterViewBuilder("JAKA Robot.Instrument.Place Plate", delegate (ViewContext v, object c)
            {
                switch (v)
                {
                    case ViewContext.Properties:
                        {
                            StringVariable stringVariable15 = (c as Command).InputParameters.Get("Teach Point") as StringVariable;
                            if (stringVariable15 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection15 = new ObservableCollection<string>(Driver.Locations.Select((Location o) => o.Name));
                                stringVariable15.Options.Clear();
                                foreach (string item12 in observableCollection15)
                                {
                                    stringVariable15.Options.Add(item12);
                                }
                            }
                            StringVariable stringVariable16 = (c as Command).InputParameters.Get("Current Labware") as StringVariable;
                            if (stringVariable16 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection16 = new ObservableCollection<string>(LabwareManager.Labware.Select((LabwareDefinition o) => o.Name));
                                stringVariable16.Options.Clear();
                                foreach (string item13 in observableCollection16)
                                {
                                    stringVariable16.Options.Add(item13);
                                }
                            }
                            StringVariable stringVariable17 = (c as Command).InputParameters.Get("Motion Profile") as StringVariable;
                            if (stringVariable17 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection17 = new ObservableCollection<string>(Driver.MotionProfiles.Select((MotionProfile o) => o.Name));
                                stringVariable17.Options.Clear();
                                foreach (string item14 in observableCollection17)
                                {
                                    stringVariable17.Options.Add(item14);
                                }
                            }
                            return new CommandPropertiesTabControlView(new DefaultCommandPropertiesView
                            {
                                DataContext = (c as Command)
                            }, c as Command);
                        }
                    case ViewContext.Description:
                        return (c as InstrumentCommand).InstrumentInstanceName + " - Place Plate " + (c as Command).InputParameters.GetValue<string>("Teach Point");
                    default:
                        return (c as Command).Name;
                }
            });
            ViewProvider.RegisterViewBuilder("JAKA Robot.Instrument.RunSequence", delegate (ViewContext v, object c)
            {
                switch (v)
                {
                    case ViewContext.Properties:
                        {
                            StringVariable stringVariable13 = (c as Command).InputParameters.Get("Sequence") as StringVariable;
                            if (stringVariable13 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection13 = new ObservableCollection<string>(Driver.Sequences.Select((Sequence o) => o.Name));
                                stringVariable13.Options.Clear();
                                foreach (string item15 in observableCollection13)
                                {
                                    stringVariable13.Options.Add(item15);
                                }
                            }
                            StringVariable stringVariable14 = (c as Command).InputParameters.Get("Current Labware") as StringVariable;
                            if (stringVariable14 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection14 = new ObservableCollection<string>(LabwareManager.Labware.Select((LabwareDefinition o) => o.Name));
                                stringVariable14.Options.Clear();
                                foreach (string item16 in observableCollection14)
                                {
                                    stringVariable14.Options.Add(item16);
                                }
                            }
                            return new CommandPropertiesTabControlView(new DefaultCommandPropertiesView
                            {
                                DataContext = (c as Command)
                            }, c as Command);
                        }
                    case ViewContext.Description:
                        return (c as InstrumentCommand).InstrumentInstanceName + " - Execute Sequence " + (c as Command).InputParameters.GetValue<string>("Sequence");
                    default:
                        return (c as Command).Name;
                }
            });
            ViewProvider.RegisterViewBuilder("JAKA Robot.Instrument.GetFromHotel", delegate (ViewContext v, object c)
            {
                switch (v)
                {
                    case ViewContext.Properties:
                        {
                            StringVariable stringVariable10 = (c as Command).InputParameters.Get("Hotel") as StringVariable;
                            if (stringVariable10 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection10 = new ObservableCollection<string>(Driver.Hotels.HotelDefinitions.Select((HotelDefinition o) => o.Name));
                                stringVariable10.Options.Clear();
                                foreach (string item17 in observableCollection10)
                                {
                                    stringVariable10.Options.Add(item17);
                                }
                            }
                            StringVariable stringVariable11 = (c as Command).InputParameters.Get("Current Labware") as StringVariable;
                            if (stringVariable11 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection11 = new ObservableCollection<string>(LabwareManager.Labware.Select((LabwareDefinition o) => o.Name));
                                stringVariable11.Options.Clear();
                                foreach (string item18 in observableCollection11)
                                {
                                    stringVariable11.Options.Add(item18);
                                }
                            }
                            StringVariable stringVariable12 = (c as Command).InputParameters.Get("Motion Profile") as StringVariable;
                            if (stringVariable12 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection12 = new ObservableCollection<string>(Driver.MotionProfiles.Select((MotionProfile o) => o.Name));
                                stringVariable12.Options.Clear();
                                foreach (string item19 in observableCollection12)
                                {
                                    stringVariable12.Options.Add(item19);
                                }
                            }
                            return new CommandPropertiesTabControlView(new DefaultCommandPropertiesView
                            {
                                DataContext = (c as Command)
                            }, c as Command);
                        }
                    case ViewContext.Description:
                        return (c as InstrumentCommand).InstrumentInstanceName + " - Get From Hotel " + (c as Command).InputParameters.GetValue<string>("Hotel") + " Position: " + (c as Command).InputParameters.GetValue<string>("Position");
                    default:
                        return (c as Command).Name;
                }
            });
            ViewProvider.RegisterViewBuilder("JAKA Robot.Instrument.PutInHotel", delegate (ViewContext v, object c)
            {
                switch (v)
                {
                    case ViewContext.Properties:
                        {
                            StringVariable stringVariable7 = (c as Command).InputParameters.Get("Hotel") as StringVariable;
                            if (stringVariable7 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection7 = new ObservableCollection<string>(Driver.Hotels.HotelDefinitions.Select((HotelDefinition o) => o.Name));
                                stringVariable7.Options.Clear();
                                foreach (string item20 in observableCollection7)
                                {
                                    stringVariable7.Options.Add(item20);
                                }
                            }
                            StringVariable stringVariable8 = (c as Command).InputParameters.Get("Current Labware") as StringVariable;
                            if (stringVariable8 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection8 = new ObservableCollection<string>(LabwareManager.Labware.Select((LabwareDefinition o) => o.Name));
                                stringVariable8.Options.Clear();
                                foreach (string item21 in observableCollection8)
                                {
                                    stringVariable8.Options.Add(item21);
                                }
                            }
                            StringVariable stringVariable9 = (c as Command).InputParameters.Get("Motion Profile") as StringVariable;
                            if (stringVariable9 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection9 = new ObservableCollection<string>(Driver.MotionProfiles.Select((MotionProfile o) => o.Name));
                                stringVariable9.Options.Clear();
                                foreach (string item22 in observableCollection9)
                                {
                                    stringVariable9.Options.Add(item22);
                                }
                            }
                            return new CommandPropertiesTabControlView(new DefaultCommandPropertiesView
                            {
                                DataContext = (c as Command)
                            }, c as Command);
                        }
                    case ViewContext.Description:
                        return (c as InstrumentCommand).InstrumentInstanceName + " - Put In Hotel " + (c as Command).InputParameters.GetValue<string>("Hotel") + " Position: " + (c as Command).InputParameters.GetValue<string>("Position");
                    default:
                        return (c as Command).Name;
                }
            });
            ViewProvider.RegisterViewBuilder("JAKA Robot.Instrument.GetFromStack", delegate (ViewContext v, object c)
            {
                switch (v)
                {
                    case ViewContext.Properties:
                        {
                            StringVariable stringVariable4 = (c as Command).InputParameters.Get("Stack") as StringVariable;
                            if (stringVariable4 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection4 = new ObservableCollection<string>(Driver.Stacks.StackDefinitions.Select((StackDefinition o) => o.Name));
                                stringVariable4.Options.Clear();
                                foreach (string item23 in observableCollection4)
                                {
                                    stringVariable4.Options.Add(item23);
                                }
                            }
                            StringVariable stringVariable5 = (c as Command).InputParameters.Get("Current Labware") as StringVariable;
                            if (stringVariable5 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection5 = new ObservableCollection<string>(LabwareManager.Labware.Select((LabwareDefinition o) => o.Name));
                                stringVariable5.Options.Clear();
                                foreach (string item24 in observableCollection5)
                                {
                                    stringVariable5.Options.Add(item24);
                                }
                            }
                            StringVariable stringVariable6 = (c as Command).InputParameters.Get("Motion Profile") as StringVariable;
                            if (stringVariable6 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection6 = new ObservableCollection<string>(Driver.MotionProfiles.Select((MotionProfile o) => o.Name));
                                stringVariable6.Options.Clear();
                                foreach (string item25 in observableCollection6)
                                {
                                    stringVariable6.Options.Add(item25);
                                }
                            }
                            return new CommandPropertiesTabControlView(new DefaultCommandPropertiesView
                            {
                                DataContext = (c as Command)
                            }, c as Command);
                        }
                    case ViewContext.Description:
                        return (c as InstrumentCommand).InstrumentInstanceName + " - Get From Stack " + (c as Command).InputParameters.GetValue<string>("Stack") + " Position: " + (c as Command).InputParameters.GetValue<string>("Position");
                    default:
                        return (c as Command).Name;
                }
            });
            ViewProvider.RegisterViewBuilder("JAKA Robot.Instrument.PutInStack", delegate (ViewContext v, object c)
            {
                switch (v)
                {
                    case ViewContext.Properties:
                        {
                            StringVariable stringVariable = (c as Command).InputParameters.Get("Stack") as StringVariable;
                            if (stringVariable != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection = new ObservableCollection<string>(Driver.Stacks.StackDefinitions.Select((StackDefinition o) => o.Name));
                                stringVariable.Options.Clear();
                                foreach (string item26 in observableCollection)
                                {
                                    stringVariable.Options.Add(item26);
                                }
                            }
                            StringVariable stringVariable2 = (c as Command).InputParameters.Get("Current Labware") as StringVariable;
                            if (stringVariable2 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection2 = new ObservableCollection<string>(LabwareManager.Labware.Select((LabwareDefinition o) => o.Name));
                                stringVariable2.Options.Clear();
                                foreach (string item27 in observableCollection2)
                                {
                                    stringVariable2.Options.Add(item27);
                                }
                            }
                            StringVariable stringVariable3 = (c as Command).InputParameters.Get("Motion Profile") as StringVariable;
                            if (stringVariable3 != null && Driver != null)
                            {
                                ObservableCollection<string> observableCollection3 = new ObservableCollection<string>(Driver.MotionProfiles.Select((MotionProfile o) => o.Name));
                                stringVariable3.Options.Clear();
                                foreach (string item28 in observableCollection3)
                                {
                                    stringVariable3.Options.Add(item28);
                                }
                            }
                            return new CommandPropertiesTabControlView(new DefaultCommandPropertiesView
                            {
                                DataContext = (c as Command)
                            }, c as Command);
                        }
                    case ViewContext.Description:
                        return (c as InstrumentCommand).InstrumentInstanceName + " - Put In Stack " + (c as Command).InputParameters.GetValue<string>("Stack") + " Position: " + (c as Command).InputParameters.GetValue<string>("Position");
                    default:
                        return (c as Command).Name;
                }
            });
        }

        private void ConfigureJAKAArm()
        {
            Application.Current.Dispatcher.Invoke(delegate
            {
                UIHelper.SetWait();
            });
            try
            {
                Driver.LocationsFile = LocationFileName;
                Driver.SequenceFile = SequenceFileName;
                if (MotionProfiles != null)
                {
                    MotionProfiles.CollectionChanged -= MotionProfiles_ProfilesModified;
                }
                LoadMotionProfiles();
                MotionProfiles.CollectionChanged += MotionProfiles_ProfilesModified;
                foreach (MotionProfile motionProfile in MotionProfiles)
                {
                    motionProfile.PropertyChanged -= profile_PropertyChanged;
                    motionProfile.PropertyChanged += profile_PropertyChanged;
                }
                if (Driver.Stacks != null)
                {
                    Driver.Stacks.StacksModified -= Stacks_StacksModified;
                }
                Driver.Stacks = Stacks.LoadFromFile(this);
                Driver.Stacks.StacksModified += Stacks_StacksModified;
                if (Driver.Hotels != null)
                {
                    Driver.Hotels.HotelsModified -= Hotels_HotelsModified;
                }
                Driver.Hotels = Hotels.LoadFromFile(this);
                Driver.Hotels.HotelsModified += Hotels_HotelsModified;
                if (DriverPrivate.GripperInfo != null)
                {
                    Driver.GripperInfo.PropertyChanged -= GripperInfo_PropertyChanged;
                }
                DriverPrivate.GripperInfo = LoadGripperInfo();
                DriverPrivate.GripperInfo.PropertyChanged += GripperInfo_PropertyChanged;
                LoadAdvancedSettings();
                Driver.AdvancedSettings.PropertyChanged += Driver_AdvancedSettings_PropertyChanged;
            }
            finally
            {
                Application.Current.Dispatcher.Invoke(delegate
                {
                    UIHelper.RemoveWait();
                });
            }
        }

        private void Driver_AdvancedSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "UseWarningAlarm":
                case "LastSettingsSaveTime":
                case "SaveOperationalData":
                    SaveAdvancedSettings();
                    break;
            }
        }

        private void SaveAdvancedSettings()
        {
            lock (_advancedSettingsFileLock)
            {
                string path = ConfigurationManager.AppDataFolder + "\\" + base.InstanceName + " Advanced Settings.xml";
                if (!File.Exists(path))
                {
                    File.Create(path);
                }
                try
                {
                    Serializer.SerializeToXmlFile(path, Driver.AdvancedSettings);
                }
                catch (Exception)
                {
                }
            }
        }

        private void LoadAdvancedSettings()
        {
            lock (_advancedSettingsFileLock)
            {
                string path = ConfigurationManager.AppDataFolder + "\\" + base.InstanceName + " Advanced Settings.xml";
                if (File.Exists(path))
                {
                    try
                    {
                        JAKAAdvancedSettings kX2AdvancedSettings = Serializer.DeserializeFromXmlFile<JAKAAdvancedSettings>(path);
                        Driver.AdvancedSettings.UseWarningAlarm = kX2AdvancedSettings.UseWarningAlarm;
                        Driver.AdvancedSettings.LastSettingsSaveTime = kX2AdvancedSettings.LastSettingsSaveTime;
                        Driver.AdvancedSettings.SaveOperationalData = kX2AdvancedSettings.SaveOperationalData;
                    }
                    catch (Exception)
                    {
                    }
                }
            }
        }

        private void GripperInfo_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            SaveGripperInfo();
        }

        private void SaveGripperInfo()
        {
            File.WriteAllText(ConfigurationManager.AppDataFolder + "\\" + base.InstanceName + " Gripper Settings.xml", Driver.GripperInfo.SaveToString());
        }

        private GripperInfo LoadGripperInfo()
        {
            string path = ConfigurationManager.AppDataFolder + "\\" + base.InstanceName + " Gripper Settings.xml";
            if (File.Exists(path))
            {
                try
                {
                    return GripperInfo.LoadFromString(File.ReadAllText(path));
                }
                catch (Exception)
                {
                }
            }
            return new GripperInfo
            {
                PortraitOpenPosition = 9.0,
                PortraitClosedPosition = 0.0,
                LandscapeOpenPosition = 25.0,
                LandscapeClosedPosition = 0.0
            };
        }

        private void Hotels_HotelsModified(object sender, EventArgs e)
        {
            Driver.Hotels.SaveToFile(this);
        }

        private void Stacks_StacksModified(object sender, EventArgs e)
        {
            Driver.Stacks.SaveToFile(this);
        }

        private void MotionProfiles_ProfilesModified(object sender, EventArgs e)
        {
            ObservableCollection<MotionProfile> observableCollection = new ObservableCollection<MotionProfile>();
            foreach (MotionProfile motionProfile in MotionProfiles)
            {
                observableCollection.Add(motionProfile);
                motionProfile.PropertyChanged += profile_PropertyChanged;
            }
            Serializer.SerializeToXmlFile(MotionProfileFileName, MotionProfiles);
        }

        private void profile_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            ObservableCollection<MotionProfile> observableCollection = new ObservableCollection<MotionProfile>();
            foreach (MotionProfile motionProfile in MotionProfiles)
            {
                observableCollection.Add(motionProfile);
            }
            Serializer.SerializeToXmlFile(MotionProfileFileName, MotionProfiles);
        }

        private void window_Activated(object sender, EventArgs e)
        {
            UIHelper.RemoveWait();
        }

        private void window_Closing(object sender, CancelEventArgs e)
        {
            try
            {
                if (Driver.HasBeenInitialized)
                {
                    Task.Factory.StartNew(delegate
                    {
                    });
                }
            }
            catch
            {
            }
        }

        public override string GetAssemblyVersion()
        {
            return Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }

        private void LoadMotionProfiles()
        {
            if (File.Exists(MotionProfileFileName))
            {
                ObservableCollection<MotionProfile> collection = Serializer.DeserializeFromXmlFile<ObservableCollection<MotionProfile>>(MotionProfileFileName);
                Driver.MotionProfiles = new ObservableCollection<MotionProfile>(collection);
            }
            else
            {
                string orDefault = GlobalConfigurationManager.GetOrDefault("JAKA Robot.Instrument.MotionProfiles", string.Empty);
                if (string.IsNullOrEmpty(orDefault))
                {
                    Driver.MotionProfiles = new ObservableCollection<MotionProfile>();
                }
                else
                {
                    ObservableCollection<MotionProfile> collection2 = Serializer.DeserializeFromXmlString<ObservableCollection<MotionProfile>>(orDefault);
                    Driver.MotionProfiles = new ObservableCollection<MotionProfile>(collection2);
                }
            }
            ObservableCollection<MotionProfile> observableCollection = new ObservableCollection<MotionProfile>();
            foreach (MotionProfile motionProfile in MotionProfiles)
            {
                observableCollection.Add(motionProfile);
                motionProfile.PropertyChanged += profile_PropertyChanged;
            }
            Serializer.SerializeToXmlFile(MotionProfileFileName, MotionProfiles);
        }

        public override void Initialize()
        {
            StopIsRequested = false;
            if (!Driver.HasBeenInitialized || !Driver.IsRobotControlInitialized())
            {
                Driver.Initialize();
            }
        }

        public override void Shutdown()
        {
            if (DriverPrivate != null)
            {
                Driver.Stop();
                Driver.Cleanup();
                Driver = null;
            }
        }

        public void CheckIfInitialized()
        {
            if ((!Driver.HasBeenInitialized || !Driver.IsRobotControlInitialized()) && !StopIsRequested)
            {
                Driver.Initialize();
            }
        }

        private void ExecuteWithTimeout(TimeSpan maxDuration, Action action)
        {
            DateTime dateTime = DateTime.Now + maxDuration;
            Exception exception = null;
            Task task = Task.Factory.StartNew(delegate
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    exception = ex;
                }
            });
            bool flag = false;
            TimeSpan timeSpan = default(TimeSpan);
            while (!task.IsCompleted && !StopIsRequested)
            {
                if (PauseHasBeenRequested && !flag)
                {
                    timeSpan = dateTime - DateTime.Now;
                    dateTime = default(DateTime);
                    flag = true;
                }
                if (!PauseHasBeenRequested && flag)
                {
                    dateTime = DateTime.Now + timeSpan;
                    flag = false;
                }
                Thread.Sleep(100);
                if (dateTime != default(DateTime) && DateTime.Now > dateTime)
                {
                    throw new TimeoutException("Timeout waiting for the robot to complete. Timeout wait was set to " + maxDuration.TotalSeconds + " seconds.");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
        }

        //[SpecialName]
        //string IRobotInstrument.get_InstanceName()
        //{
        //    return base.InstanceName;
        //}
    }
}
