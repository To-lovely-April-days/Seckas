using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Controls.Languages;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.ViewModels
{
    public class ConfigureStacksViewModel : BindableBase, ITeachPendantPage
    {
        private IRobot Robot;

        private StackDefinition SelectedStackPrivate;

        private int PositionPrivate = 1;

        private bool UseSafePointPrivate = true;

        private LabwareManager LabwareManagerPrivate;

        public TeachPendantViewModel MasterTeachPendantViewModel { get; set; }

        public string Title => "Stacks";

        public object Content => new ConfigureStacksView
        {
            DataContext = this
        };

        public Stacks Stacks => Robot.Stacks;

        public ObservableCollection<Location> Locations => Robot.Locations;

        public StackDefinition SelectedStack
        {
            get
            {
                return SelectedStackPrivate;
            }
            set
            {
                if (SelectedStackPrivate != value)
                {
                    SelectedStackPrivate = value;
                    OnPropertyChanged("SelectedStack");
                }
            }
        }

        public int Position
        {
            get
            {
                return PositionPrivate;
            }
            set
            {
                if (PositionPrivate != value)
                {
                    PositionPrivate = value;
                    OnPropertyChanged("Position");
                }
            }
        }

        public bool UseSafePoint
        {
            get
            {
                return UseSafePointPrivate;
            }
            set
            {
                if (UseSafePointPrivate != value)
                {
                    UseSafePointPrivate = value;
                    OnPropertyChanged("UseSafePoint");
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

        public XRelayCommand Add { get; private set; }

        public XRelayCommand Delete { get; private set; }

        public XRelayCommand GetPlate { get; private set; }

        public XRelayCommand PutPlate { get; private set; }

        public ConfigureStacksViewModel(IRobot robot)
        {
            Robot = robot;
            Add = new XRelayCommand(delegate
            {
                int index = 1;
                while (Robot.Stacks.StackDefinitions.Any((StackDefinition h) => h.Name.ToLower() == "stack " + index || h.Name == "stack" + index))
                {
                    index++;
                }
                StackDefinition stackDefinition = new StackDefinition
                {
                    Name = "Stack " + index,
                    TopTeachPoint = "Stack " + index + " Top",
                    BottomTeachPoint = "Stack " + index + " Bottom",
                    WayPoint = "Stack " + index + " Safe",
                    StackHeightInMM = 584.19999999999993,
                    LiftHeightInMM = 50.0,
                    TeachPlateGripHeightInMM = 7.0,
                    UseSensorToFindPlate = true,
                    SensorOffsetFromGripInMM = 3.0
                };
                Robot.Stacks.StackDefinitions.Add(stackDefinition);
                SelectedStack = stackDefinition;
            });
            Delete = new XRelayCommand(delegate
            {
                if (Robot.Stacks == null || SelectedStack == null)
                {
                    throw new NullReferenceException("Stacks or Selected Stack is null");
                }
                if (MessageBox.Show("Delete selected stack? This action cannot be undone.", "Delete Stack?", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                {
                    Robot.Stacks.StackDefinitions.Remove(SelectedStack);
                }
            }, ( ) => SelectedStack != null);
            GetPlate = new XRelayCommand(delegate
            {
                try
                {
                    MotionProfile motionProfile2 = MasterTeachPendantViewModel.MotionProfile;
                    if (motionProfile2 == null)
                    {
                        throw new InvalidOperationException("No motion profile named '" + MasterTeachPendantViewModel.MotionProfile?.ToString() + "' was found.");
                    }
                    if (Stacks == null || SelectedStack == null)
                    {
                        throw new NullReferenceException("Stacks or Selected Stack is null");
                    }
                    LabwareDefinition currentLabware2 = MasterTeachPendantViewModel.CurrentLabware;
                    Robot.GetFromStack(SelectedStack, Position, UseSafePoint, motionProfile2, currentLabware2, ignorePaused: true);
                   TeachPendantWindowView.BringBackIntoView();
                }
                catch (Exception ex2)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not get from stack:") + ex2.Message);
                }
            }, delegate
            {
                if (SelectedStack == null || !Robot.HasBeenInitialized)
                {
                    return false;
                }
                double heightInMm2 = MasterTeachPendantViewModel.CurrentLabware.HeightInMm;
                double stackHeightInMm2 = MasterTeachPendantViewModel.CurrentLabware.StackHeightInMm;
                double num2 = Math.Floor((SelectedStack.StackHeightInMM - heightInMm2) / stackHeightInMm2 + 1.0);
                if (Position < 0 || (double)Position > num2)
                {
                    return false;
                }
                return (!MasterTeachPendantViewModel.InFreeMode) ? true : false;
            });
            PutPlate = new XRelayCommand(delegate
            {
                try
                {
                    MotionProfile motionProfile = MasterTeachPendantViewModel.MotionProfile;
                    if (motionProfile == null)
                    {
                        throw new InvalidOperationException("No motion profile named '" + MasterTeachPendantViewModel.MotionProfile?.ToString() + "' was found.");
                    }
                    if (Stacks == null || SelectedStack == null)
                    {
                        throw new NullReferenceException("Stacks or Selected Stack is null");
                    }
                    LabwareDefinition currentLabware = MasterTeachPendantViewModel.CurrentLabware;
                    Robot.PutInStack(SelectedStack, Position, UseSafePoint, motionProfile, currentLabware, ignorePaused: true);
                    TeachPendantWindowView.BringBackIntoView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not put in stack:") + ex.Message);
                }
            }, delegate
            {
                if (SelectedStack == null || !Robot.HasBeenInitialized)
                {
                    return false;
                }
                double heightInMm = MasterTeachPendantViewModel.CurrentLabware.HeightInMm;
                double stackHeightInMm = MasterTeachPendantViewModel.CurrentLabware.StackHeightInMm;
                double num = Math.Floor((SelectedStack.StackHeightInMM - heightInMm) / stackHeightInMm + 1.0);
                if (Position < 0 || (double)Position > num)
                {
                    return false;
                }
                return (!MasterTeachPendantViewModel.InFreeMode) ? true : false;
            });
        }

        protected  void OnPropertyChanged(string propertyName)
        {
            base.RaisePropertyChanged(propertyName);
            if (Delete != null)
            {
                Delete.RaiseCanExecuteChanged();
            }
        }
    }
}
