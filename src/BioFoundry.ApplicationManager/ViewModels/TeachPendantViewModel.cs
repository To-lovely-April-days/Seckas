using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using HandyControl.Tools.Extension;
using NPOI.SS.Formula.Functions;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.ViewModels
{ 
    public class TeachPendantViewModel : BindableBase
    {
      
        private MotionProfile MotionProfilePrivate;

        private LabwareDefinition CurrentLabwarePrivate;

        private LabwareManager LabwareManagerPrivate;

        private ObservableCollection<GripMode> GripModesPrivate = new ObservableCollection<GripMode>
        {
            GripMode.Portrait,
            GripMode.Landscape
        };

        private GripMode SelectedGripModePrivate;

        private Location SelectedLocationPrivate;

        private ObservableCollection<double> StepSizesPrivate = new ObservableCollection<double> {0.01,0.02,0.05, 0.1, 0.5, 1.0, 2.0, 5.0, 10.0, 20.0, 50.0, 100.0 };
    
        private double StepSizePrivate = 10.0;

        private string SelectedAxisPrivate;

        private string MotionUnitsPrivate;

        private bool InFreeModePrivate;

        private object Lock = new object();

        private bool IsApproachingPrivate;

        private double ApproachHeightPrivate = 20.0;

        private double GripperDelayPrivate;

        private IRobot RobotPrivate;

        private string TeachPendantCurrentLabwareKey = "TeachPendantCurrentLabware";

        public ObservableCollection<MotionProfile> Profiles => Robot.MotionProfiles;

        public MotionProfile MotionProfile
        {
            get
            {
                return MotionProfilePrivate;
            }
            set
            {
              SetProperty(ref MotionProfilePrivate, value);
            }
        }

        public LabwareDefinition CurrentLabware
        {
            get
            {
                return CurrentLabwarePrivate;
            }
            set
            {
                if (CurrentLabwarePrivate != value)
                {
                    SetProperty(ref CurrentLabwarePrivate, value);
                    SaveCurrentLabwareValue();
                }
            }
        }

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

        public ObservableCollection<GripMode> GripModes
        {
            get
            {
                return GripModesPrivate;
            }
            set
            {
              SetProperty(ref GripModesPrivate, value);
            }
        }

        public GripMode SelectedGripMode
        {
            get
            {
                return SelectedGripModePrivate;
            }
            set
            {
               SetProperty(ref SelectedGripModePrivate, value);
            }
        }

        public ObservableCollection<Sequence> Sequences => Robot.Sequences;

        public ObservableCollection<Location> Locations => Robot.Locations;

        public Location SelectedLocation
        {
            get
            {
                return SelectedLocationPrivate;
            }
            set
            {
              SetProperty(ref SelectedLocationPrivate, value);
            }
        }

        public ObservableCollection<double> StepSizes
        {
            get
            {
                return StepSizesPrivate;
            }
            set
            {
              SetProperty(ref StepSizesPrivate, value);
            }
        }

        public double StepSize
        {
            get
            {
                return StepSizePrivate;
            }
            set
            {
               SetProperty(ref StepSizePrivate, value);
            }
        }
         
        private string _AxisUnit="mm"; 
        public string AxisUnit
        {
            get { return _AxisUnit; }
            set { SetProperty(ref _AxisUnit, value); }
        }


        public string SelectedAxis
        {
            get
            {
                return SelectedAxisPrivate;
            }
            set
            {
                switch (value)
                {
                    case "X轴旋转":
                    case "Tool X":  
                    case "Y轴旋转":
                    case "Tool Y":  
                    case "Z轴旋转":
                    case "Tool Z":
                        {
                            StepSizes = new ObservableCollection<double> { 0.01, 0.02, 0.05, 0.1 };
                            AxisUnit = "弧度";
                           
                            break;
                        }
                    default:
                        {
                            StepSizes = new ObservableCollection<double> { 0.5, 1.0, 2.0, 5.0, 10.0, 20.0, 50.0, 100.0 };
                            AxisUnit = "mm";
                            break;
                        }
                }
                SetProperty(ref SelectedAxisPrivate, value);
            }
        }

        public bool InFreeMode
        {
            get
            {
                return InFreeModePrivate;
            }
            set
            {
                if (Robot.HasBeenInitialized && InFreeModePrivate != value)
                {
                    SetProperty(ref InFreeModePrivate, value);
                    new Thread(FreeModeFunction).Start();
                }
            }
        }

        public bool IsApproaching
        {
            get
            {
                return IsApproachingPrivate;
            }
            set
            {
               SetProperty(ref IsApproachingPrivate, value);
            }
        }

        public double ApproachHeight
        {
            get
            {
                return ApproachHeightPrivate;
            }
            set
            {
               SetProperty(ref ApproachHeightPrivate, value);
            }
        }

        public double GripperDelay
        {
            get
            {
                return GripperDelayPrivate;
            }
            set
            {
              SetProperty(ref GripperDelayPrivate, value);
            }
        } 

        public string MotionUnits
        {
            get 
            {
                return MotionUnitsPrivate; 
            }
            set 
            {
                SetProperty(ref MotionUnitsPrivate, value);
            }
        }

        public XRelayCommand Initialize { get; private set; }

        public XRelayCommand Home { get; private set; }

        public XRelayCommand OpenGripper { get; private set; }

        public XRelayCommand CloseGripper { get; private set; }

        public XRelayCommand GotoLocation { get; private set; }

        public XRelayCommand ApproachLocation { get; private set; }

        public XRelayCommand TeachLocation { get; private set; }

        public XRelayCommand JogMinus { get; private set; }

        public XRelayCommand JogPlus { get; private set; }

        public IRobot Robot
        {
            get
            {
                return RobotPrivate;
            }
            set
            {
                if (RobotPrivate != value)
                {
                    SetProperty(ref RobotPrivate, value);
                    UpdateRobot(); 
                }
            }
        }

        public ObservableCollection<IRobot> Robots { get; set; }

        private void FreeModeFunction()
        {
            lock (Lock)
            {
                Robot.ToggleFreeMode(InFreeModePrivate);
            }
        }

        public TeachPendantViewModel(IRobot robot)
        {
            Robot = robot;
            Robots = new ObservableCollection<IRobot>(from IRobotInstrument r in BootStrapCache.ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument)
                                                      select r.Robot);
            BootStrapCache.MessagingService.Subscribe<RemoteRobotTeachMessage>(delegate
            {
                RemoteTeach();
            });
        }

        public void UpdateMontionUnit()
        {
            //运动单位根据SelectedAxis变化而变化
            try
            {
                if (SelectedAxis == LanguageManager.Instance.GetLangValue("Shoulder") || SelectedAxis == LanguageManager.Instance.GetLangValue("Elbow") || SelectedAxis == LanguageManager.Instance.GetLangValue("Wrist"))
                {
                    MotionUnits = LanguageManager.Instance.GetLangValue("mm");
                }
                if (SelectedAxis == LanguageManager.Instance.GetLangValue("Tool X") || SelectedAxis == LanguageManager.Instance.GetLangValue("Tool Y") || SelectedAxis == LanguageManager.Instance.GetLangValue("Tool Z"))
                {
                    MotionUnits = LanguageManager.Instance.GetLangValue("rad");
                }
            }
            catch { }
        }

        public void UpdateRobot()
        {
            IRobot robot = Robot;
            SelectedLocation = robot.Locations.FirstOrDefault();
            MotionProfile = robot.MotionProfiles.FirstOrDefault();
            CurrentLabware = LoadCurrentLabware();
            robot.PropertyChanged += robot_PropertyChanged;
            SelectedAxis = Robot.Axes.FirstOrDefault();
            foreach (ITeachPendantPage teachPendantPage in Robot.TeachPendantPages)
            {
                teachPendantPage.MasterTeachPendantViewModel = this;
            }
            RaisePropertyChanged("Locations");
            RaisePropertyChanged("Sequences");
            RaisePropertyChanged("");
            Initialize = new XRelayCommand(delegate
            {
                try
                {
                    UIHelper.SetWait();
                    Robot.Initialize();
                }
                catch (Exception ex9)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Error Initializing:") + ex9.Message);
                }
                finally
                {
                    UIHelper.RemoveWait();
                }
            });
            Home = new XRelayCommand(delegate
            {
                try
                {
                    if (InFreeMode)
                    {
                        MessageBox.Show(LanguageManager.Instance.GetLangValue("Please turn off Free Mode"));
                    }
                    else
                    {
                        if(Locations !=null && Locations.Count>0 && Locations.FirstOrDefault(t=>t.Name.Trim().ToUpper() == "HOME") !=null)
                        {
                            var homeLoaction = Locations.FirstOrDefault(t => t.Name.Trim().ToUpper() == "HOME"); 
                            UIHelper.SetWait();
                            Robot.Home(homeLoaction !);
                        }
                        else
                        { 
                            MessageBox.Show("请先在点位表中定义一个名称为 Home 的点位");
                        }

                    }
                }
                catch (Exception ex8)
                {
                    MessageBox.Show("Error executing Home: " + ex8.Message);
                }
                finally
                {
                    UIHelper.RemoveWait();
                }
            }, () => Robot.HasBeenInitialized);
            OpenGripper = new XRelayCommand(delegate
            {
                try
                {
                    Robot.CurrentLabware = CurrentLabware;
                    Thread.Sleep(Convert.ToInt32(GripperDelay * 1000.0));
                    if (InFreeMode)
                    {
                        InFreeMode = false;
                        Robot.OpenGripper(SelectedGripMode);
                        InFreeMode = true;
                    }
                    else
                    {
                        Robot.OpenGripper(SelectedGripMode);
                    }
                }
                catch (Exception ex7)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Error executing Open Gripper:") + ex7.Message);
                }
            }, () => Robot.HasBeenInitialized);
            CloseGripper = new XRelayCommand(delegate
            {
                try
                {
                    Robot.CurrentLabware = CurrentLabware;
                    Thread.Sleep(Convert.ToInt32(GripperDelay * 1000.0));
                    if (InFreeMode)
                    {
                        InFreeMode = false;
                        Robot.CloseGripper(SelectedGripMode);
                        InFreeMode = true;
                    }
                    else
                    {
                        Robot.CloseGripper(SelectedGripMode);
                    }
                }
                catch (Exception ex6)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Error executing Close Gripper:") + ex6.Message);
                }
            }, () => Robot.HasBeenInitialized);
            GotoLocation = new XRelayCommand(delegate
            {
                try
                {
                    if (InFreeMode)
                    {
                        MessageBox.Show("Please turn off Free Mode");
                    }
                    else if (SelectedLocation != null)
                    {
                        LabwareDefinition currentLabware2 = CurrentLabware;
                        Robot.Goto(SelectedLocation, MotionProfile, currentLabware2);
                    }
                    else
                    {
                        MessageBox.Show("To go to a location, ensure one is selected and that velocity and acceleration are set above zero.");
                    }
                }
                catch (Exception ex5)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Error executing Goto Location:") + ex5.Message);
                }
            }, () => Robot.HasBeenInitialized && !InFreeMode);
            ApproachLocation = new XRelayCommand(delegate
            {
                try
                {
                    if (InFreeMode)
                    {
                        MessageBox.Show("Please turn off Free Mode");
                    }
                    else if (SelectedLocation != null)
                    {
                        LabwareDefinition currentLabware = CurrentLabware;
                        Robot.GotoApproaching(SelectedLocation, MotionProfile, currentLabware, ApproachHeight);
                    }
                    else
                    {
                        MessageBox.Show("To approach a location, ensure one is selected and that velocity and acceleration are set above zero.");
                    }
                }
                catch (Exception ex4)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Error executing Goto Location:") + ex4.Message);
                }
            }, () => Robot.HasBeenInitialized && !InFreeMode);
            TeachLocation = new XRelayCommand(delegate
            {
                try
                {
                    if (SelectedLocation != null)
                    {
                        if (MessageBox.Show("Overwrite selected location with new coordinates?", "Overwrite?", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                        {
                            LabwareGripOffset gripOffset = CurrentLabware.GripOffset;
                            Robot.ReTeach(SelectedLocation, gripOffset);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please select a location to re-teach.");
                    }
                }
                catch (Exception ex3)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Error executing Reteach Location:") + ex3.Message);
                }
            }, () => Robot.HasBeenInitialized);
            JogPlus = new XRelayCommand(delegate
            {
                try
                {
                    if (InFreeMode)
                    {
                        MessageBox.Show("Please turn off Free Mode");
                    }
                    else
                    {
                        Robot.Jog(SelectedAxis, StepSize, MotionProfile);
                    }
                }
                catch (Exception ex2)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Error executing Jog:") + ex2.Message);
                }
            }, () => Robot.HasBeenInitialized);// && !InFreeMode);
            JogMinus = new XRelayCommand(delegate
            {
                try
                {
                    if (InFreeMode)
                    {
                        MessageBox.Show("Please turn off Free Mode");
                    }
                    else
                    {
                        Robot.Jog(SelectedAxis, -1.0 * StepSize, MotionProfile);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Error executing Jog:") + ex.Message);
                }
            }, () => Robot.HasBeenInitialized);// && !InFreeMode);
            //if (!base.ErrorCheckFunctions.ContainsKey("StepSize"))
            //{
            //    base.ErrorCheckFunctions.Add("StepSize", () => (!(StepSize > 0.0)) ? "Step Size must be greater than 0." : string.Empty);
            //}
            //if (!base.ErrorCheckFunctions.ContainsKey("MotionProfile"))
            //{
            //    base.ErrorCheckFunctions.Add("MotionProfile", () => (MotionProfile == null) ? "Motion Profile must be created." : string.Empty);
            //}
        }

        private void robot_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            UIHelper.RunOnGuiThread(delegate
            {
                if (Initialize != null)
                {
                    Initialize.RaiseCanExecuteChanged();
                    OpenGripper.RaiseCanExecuteChanged();
                    CloseGripper.RaiseCanExecuteChanged();
                    GotoLocation.RaiseCanExecuteChanged();
                    TeachLocation.RaiseCanExecuteChanged();
                }
            });
        }

        private void SaveCurrentLabwareValue()
        {
            ConfigurationManager localConfigurationManager = BootStrapCache.ProgramManager.CurrentProgram.LocalConfigurationManager;
            if (CurrentLabware != null)
            {
                if (!localConfigurationManager.ContainsKey(TeachPendantCurrentLabwareKey))
                {
                    localConfigurationManager.Create(TeachPendantCurrentLabwareKey, CurrentLabware.Name);
                }
                localConfigurationManager.Set(TeachPendantCurrentLabwareKey, CurrentLabware.Name);
            }
        }

        private LabwareDefinition LoadCurrentLabware()
        {
            ConfigurationManager localConfigurationManager = BootStrapCache.ProgramManager.CurrentProgram.LocalConfigurationManager;
            string name = localConfigurationManager.GetOrDefault(TeachPendantCurrentLabwareKey, "");
            if (LabwareManager.Labware.Any((LabwareDefinition l) => l.Name == name))
            {
                return LabwareManager.Labware.First((LabwareDefinition l) => l.Name == name);
            }
            return LabwareManager.Labware.FirstOrDefault();
        }

        public void RemoteTeach()
        {
            UIHelper.RunOnGuiThread(delegate
            {
                try
                {
                    if (SelectedLocation != null)
                    {
                        LabwareGripOffset gripOffset = CurrentLabware.GripOffset;
                        Robot.ReTeach(SelectedLocation, gripOffset);
                        int num = Locations.IndexOf(SelectedLocation);
                        if (num < Locations.Count - 2)
                        {
                            SelectedLocation = Locations[num + 1];
                        }
                    }
                    else
                    {
                        MessageBox.Show(LanguageManager.Instance.GetLangValue("Please select a location to re-teach."));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Error executing Reteach Location:") + ex.Message);
                }
            });
        }
    }
}
