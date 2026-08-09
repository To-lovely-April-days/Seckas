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
    public class ConfigureHotelsViewModel : BindableBase, ITeachPendantPage
    {
        private HotelDefinition SelectedHotelPrivate;

        private int PositionPrivate = 1;

        private bool UseSafePointPrivate = true;

        private LabwareManager LabwareManagerPrivate;

        private IRobot Robot;

        public TeachPendantViewModel MasterTeachPendantViewModel { get; set; }

        public string Title => "Hotels";

        public object Content => new ConfigureHotelsView
        {
            DataContext = this
        };

        public Hotels Hotels => Robot.Hotels;

        public HotelDefinition SelectedHotel
        {
            get
            {
                return SelectedHotelPrivate;
            }
            set
            {
                if (SelectedHotelPrivate != value)
                {
                    SelectedHotelPrivate = value;
                    OnPropertyChanged("SelectedHotel");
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

        public ObservableCollection<Location> Locations => Robot.Locations;

        public ConfigureHotelsViewModel(IRobot robot)
        {
            Robot = robot;
            Add = new XRelayCommand(delegate
            {
                int index = 1;
                while (Robot.Hotels.HotelDefinitions.Any((HotelDefinition h) => h.Name.ToLower() == "hotel " + index || h.Name == "hotel" + index))
                {
                    index++;
                }
                HotelDefinition hotelDefinition = new HotelDefinition
                {
                    Name = "Hotel " + index,
                    TopTeachPoint = "Hotel " + index + " Top",
                    BottomTeachPoint = "Hotel " + index + " Bottom",
                    RetractTeachPoint = "Hotel " + index + " Retracted",
                    WayPoint = "Hotel " + index + " Safe",
                    ScanTeachPoint = "Hotel " + index + " Scan",
                    HotelCapacity = 22,
                    LiftHeightInMM = 6.0
                };
                Robot.Hotels.HotelDefinitions.Add(hotelDefinition);
                SelectedHotel = hotelDefinition;
            });
            Delete = new XRelayCommand(delegate
            {
                if (Hotels == null || SelectedHotel == null)
                {
                    throw new NullReferenceException("Hotels or Selected Hotel is null");
                }
                if (MessageBox.Show("Delete selected hotel? This action cannot be undone.", "Delete Hotel?", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                {
                    Hotels.HotelDefinitions.Remove(SelectedHotel);
                }
            }, ( ) => SelectedHotel != null);
            GetPlate = new XRelayCommand(delegate
            {
                try
                {
                    MotionProfile motionProfile2 = MasterTeachPendantViewModel.MotionProfile;
                    if (motionProfile2 == null)
                    {
                        throw new InvalidOperationException("No motion profile named '" + MasterTeachPendantViewModel.MotionProfile?.ToString() + "' was found.");
                    }
                    LabwareDefinition currentLabware2 = MasterTeachPendantViewModel.CurrentLabware;
                    if (Hotels == null || SelectedHotel == null)
                    {
                        throw new NullReferenceException("Hotels or Selected Hotel is null");
                    }
                    Robot.GetFromHotel(SelectedHotel, Position, UseSafePoint, motionProfile2, currentLabware2, ignorePaused: true);
                    //TeachPendantWindowView.BringBackIntoView();
                }
                catch (Exception ex2)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not get from hotel:") + ex2.Message);
                }
            }, delegate
            {
                if (SelectedHotel == null || !Robot.HasBeenInitialized)
                {
                    return false;
                }
                if (Position < 0 || Position > SelectedHotel.HotelCapacity)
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
                    LabwareDefinition currentLabware = MasterTeachPendantViewModel.CurrentLabware;
                    if (Hotels == null || SelectedHotel == null)
                    {
                        throw new NullReferenceException("Hotels or Selected Hotel is null");
                    }
                    Robot.PutInHotel(SelectedHotel, Position, UseSafePoint, motionProfile, currentLabware, ignorePaused: true);
                   // TeachPendantWindowView.BringBackIntoView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not put in hotel:") + ex.Message);
                }
            }, delegate
            {
                if (SelectedHotel == null || !Robot.HasBeenInitialized)
                {
                    return false;
                }
                if (Position < 0 || Position > SelectedHotel.HotelCapacity)
                {
                    return false;
                }
                return (!MasterTeachPendantViewModel.InFreeMode) ? true : false;
            });
        }

        protected    void OnPropertyChanged(string propertyName)
        {
            base.RaisePropertyChanged(propertyName);
            if (Delete != null)
            {
                Delete.RaiseCanExecuteChanged();
            }
        }
    }
}
