using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Views;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using BioFoundry.Controls.Languages;

namespace BioFoundry.ApplicationManager.ViewModels
{
    public class LocationEditorViewModel : BindableBase, ITeachPendantPage
    {
        private TeachPendantViewModel _MasterTeachPendantViewModel;

        private string NewLocationNamePrivate;

        private IRobot Robot;

        private bool LocationIsCartesianPrivate;

        public TeachPendantViewModel MasterTeachPendantViewModel
        {
            get
            {
                return _MasterTeachPendantViewModel;
            }
            set
            {
                _MasterTeachPendantViewModel = value;
                if (value != null)
                {
                    value.PropertyChanged += Value_PropertyChanged;
                }
            }
        }

        public string Title => LanguageManager.Instance.GetLangValue("Locations");

        public object Content => new LocationEditorView
        {
            DataContext = this
        };

        public ObservableCollection<Location> Locations => Robot.Locations;

        public Location SelectedLocation
        {
            get
            {
                return MasterTeachPendantViewModel.SelectedLocation;
            }
            set
            {
                if (MasterTeachPendantViewModel.SelectedLocation != value)
                {
                    MasterTeachPendantViewModel.SelectedLocation = value;
                    OnPropertyChanged("SelectedLocation");
                }
            }
        }

        public string NewLocationName
        {
            get
            {
                return NewLocationNamePrivate;
            }
            set
            {
                if (NewLocationNamePrivate != value)
                {
                    NewLocationNamePrivate = value;
                    OnPropertyChanged("NewLocationName");
                }
            }
        }

        public bool LocationIsCartesian
        {
            get
            {
                return LocationIsCartesianPrivate;
            }
            set
            {
                if (LocationIsCartesianPrivate != value)
                {
                    LocationIsCartesianPrivate = value;
                    OnPropertyChanged("LocationIsCartesian");
                }
            }
        }

        public string CurrentLocationText
        {
            get
            {
                if (Robot != null)
                {
                    return Robot.GetCurrentLocationText();
                }
                return string.Empty;
            }
        }

        public XRelayCommand Add { get; private set; }

        public XRelayCommand Delete { get; private set; }

        public XRelayCommand UpdateRobotLocations { get; private set; }

        public XRelayCommand SwitchLocationType { get; private set; }

        public XRelayCommand MoveLocationUp { get; private set; }

        public XRelayCommand MoveLocationDown { get; private set; }

        private void Value_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "SelectedLocation")
            {
                OnPropertyChanged(e.PropertyName);
            }
        }

        public LocationEditorViewModel(IRobot robot)
        {
            Robot = robot;
            string newName = default(string);
            Add = new XRelayCommand(delegate
            {
                try
                {
                    int index = Locations.IndexOf(SelectedLocation) + 1;
                    string text = "New Location";
                    int num4 = 2;
                    newName = text;
                    while (Locations.Any((Location t) => t.Name == newName))
                    {
                        newName = text + " " + num4;
                        num4++;
                    }
                    Locations.Insert(index, new JointLocation(newName));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Error adding location. Error message:") + Environment.NewLine + ex.Message);
                }
            }, ( ) => SelectedLocation != null);
            Delete = new XRelayCommand(delegate
            {
                if (Locations.Contains(SelectedLocation))
                {
                    int num3 = Locations.IndexOf(SelectedLocation);
                    Locations.Remove(SelectedLocation);
                    if (num3 >= Locations.Count - 1)
                    {
                        num3 = Locations.Count - 1;
                    }
                    if (Locations.Count > 0)
                    {
                        SelectedLocation = Locations[num3];
                    }
                }
            }, ( ) => SelectedLocation != null);
            MoveLocationUp = new XRelayCommand(delegate
            {
                int num2 = Locations.IndexOf(SelectedLocation);
                Location selectedLocation2 = SelectedLocation;
                Locations.Remove(selectedLocation2);
                if (num2 > 0)
                {
                    num2--;
                }
                Locations.Insert(num2, selectedLocation2);
                SelectedLocation = selectedLocation2;
                _ = string.Empty;
            }, ( ) => SelectedLocation != null);
            MoveLocationDown = new XRelayCommand(delegate
            {
                int num = Locations.IndexOf(SelectedLocation);
                Location selectedLocation = SelectedLocation;
                Locations.Remove(selectedLocation);
                if (num < Locations.Count)
                {
                    num++;
                }
                Locations.Insert(num, selectedLocation);
                SelectedLocation = selectedLocation;
            }, ( ) => SelectedLocation != null);
        }

        protected   void OnPropertyChanged(string propertyName)
        {
            base.RaisePropertyChanged(propertyName);
            if (Delete != null)
            {
                Delete.RaiseCanExecuteChanged();
            }
        }

        private void SwitchLocation()
        {
            if (!Locations.Contains(SelectedLocation))
            {
                MessageBox.Show("Error: the selected location is not contained in the location collection.");
            }
            int index = Locations.IndexOf(SelectedLocation);
            int index2 = SelectedLocation.Index;
            string name = SelectedLocation.Name;
            double zClearance = SelectedLocation.ZClearance;
            bool verticalOffset = SelectedLocation.VerticalOffset;
            if (SelectedLocation is CartesianLocation)
            {
                Locations[index] = new JointLocation(name, index2, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, zClearance, verticalOffset);
                SelectedLocation = Locations[index];
            }
            else if (SelectedLocation is JointLocation)
            {
                Locations[index] = new CartesianLocation(name, index2, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, zClearance, verticalOffset);
                SelectedLocation = Locations[index];
            }
        }

        private bool SeeIfResetWarningNeeded()
        {
            if (SelectedLocation is CartesianLocation)
            {
                CartesianLocation cartesianLocation = SelectedLocation as CartesianLocation;
                if (cartesianLocation.X != 0.0 || cartesianLocation.Y != 0.0 || cartesianLocation.Z != 0.0 || cartesianLocation.Yaw != 0.0 || cartesianLocation.Pitch != 0.0 || cartesianLocation.Roll != 0.0)
                {
                    return true;
                }
                return false;
            }
            JointLocation jointLocation = SelectedLocation as JointLocation;
            if (jointLocation.Joint1 != 0.0 || jointLocation.Joint2 != 0.0 || jointLocation.Joint3 != 0.0 || jointLocation.Joint4 != 0.0 || jointLocation.Joint5 != 0.0)
            {
                return true;
            }
            return false;
        }
    }
}
