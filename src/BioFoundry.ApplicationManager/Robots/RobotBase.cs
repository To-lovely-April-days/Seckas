using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Robots
{
    public class RobotBase : BindableBase, IRobot
    {
        private GripperInfo GripperInfoPrivate = new GripperInfo();

        private string SequenceFilePrivate;

        private string LocationsFilePrivate;

        private bool DoesNotHaveFreeModePrivate;

        private bool DoesNotHaveHomePrivate;

        private bool DoesNotHaveGripOrientationsPrivate;

        private string SelectedGripperPrivate = "1";

        private LabwareDefinition CurrentLabwarePrivate;

        private ObservableCollection<string> AxesPrivate = new ObservableCollection<string> { LanguageManager.Instance.GetLangValue("Shoulder"), LanguageManager.Instance.GetLangValue("Elbow"), LanguageManager.Instance.GetLangValue("Wrist"), LanguageManager.Instance.GetLangValue("Tool X"), LanguageManager.Instance.GetLangValue("Tool Y"), LanguageManager.Instance.GetLangValue("Tool Z")}; // new ObservableCollection<string> { "Z", "Shoulder", "Elbow", "Wrist", "Tool X", "Tool Y", "Tool Z", "Tool Theta" };

        private ObservableCollection<Location> LocationsPrivate;

        private ObservableCollection<MotionProfile> MotionProfilesPrivate;

        private ObservableCollection<Sequence> SequencesPrivate = new ObservableCollection<Sequence>();

        private Hotels HotelsPrivate;

        private Stacks StacksPrivate;

        private ObservableCollection<RobotCommand> CommandsPrivate = new ObservableCollection<RobotCommand>
        {
            new OpenGripperCommand(),
            new CloseGripperCommand()
        };

        private ObservableCollection<ITeachPendantPage> TeachPendantPagesPrivate;

        private bool HasBeenInitializedPrivate;

        private bool PauseHasBeenRequestedPrivate;

        private bool StopIsRequestedPrivate;

        private bool AllowCartesianPrivate;

        private double MasterVelocityScalePrivate = 100.0;

        private bool IgnoreLocationChanges;

        public GripperInfo GripperInfo
        {
            get
            {
                return GripperInfoPrivate;
            }
            set
            {
              SetProperty(ref GripperInfoPrivate, value);
            }
        }

        public PlateTransferStyle PlateTransferStyle { get; set; }

        public string SequenceFile
        {
            get
            {
                return SequenceFilePrivate;
            }
            set
            {
                if (SequenceFilePrivate != value)
                {
                    SetProperty(ref SequenceFilePrivate, value);
                    LoadSequences();
                }
            }
        }

        public string LocationsFile
        {
            get
            {
                return LocationsFilePrivate;
            }
            set
            {
                if (LocationsFilePrivate != value)
                {
                  SetProperty(ref LocationsFilePrivate, value);
                    LoadLocations();
                }
            }
        }

        public bool DoesNotHaveFreeMode
        {
            get
            {
                return DoesNotHaveFreeModePrivate;
            }
            set
            {
                if (DoesNotHaveFreeModePrivate != value)
                {
                    DoesNotHaveFreeModePrivate = value;
                }
            }
        }

        public bool DoesNotHaveHome
        {
            get
            {
                return DoesNotHaveHomePrivate;
            }
            set
            {
                if (DoesNotHaveHomePrivate != value)
                {
                    DoesNotHaveHomePrivate = value;
                }
            }
        }

        public bool DoesNotHaveGripOrientations
        {
            get
            {
                return DoesNotHaveGripOrientationsPrivate;
            }
            set
            {
                if (DoesNotHaveGripOrientationsPrivate != value)
                {
                    DoesNotHaveGripOrientationsPrivate = value;
                }
            }
        }

        public ObservableCollection<string> Grippers { get; set; } = new ObservableCollection<string> { "1" };


        public string SelectedGripper
        {
            get
            {
                return SelectedGripperPrivate;
            }
            set
            {
                SetProperty(ref SelectedGripperPrivate, value);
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
              SetProperty(ref CurrentLabwarePrivate, value);
            }
        }

        public ObservableCollection<string> Axes
        {
            get
            {
                return AxesPrivate;
            }
            set
            {
                SetProperty(ref AxesPrivate, value);
            }
        }

        public ObservableCollection<Location> Locations
        {
            get
            {
                return LocationsPrivate;
            }
            set
            {
                if (LocationsPrivate != value)
                {
                    if (LocationsPrivate != null)
                    {
                        Locations.CollectionChanged -= Locations_CollectionChanged;
                    }
                    SetProperty(ref LocationsPrivate, value);
                    if (value != null)
                    {
                        Locations.CollectionChanged += Locations_CollectionChanged;
                    }
                     
                }
            }
        }

        public ObservableCollection<MotionProfile> MotionProfiles
        {
            get
            {
                return MotionProfilesPrivate;
            }
            set
            {
               SetProperty(ref MotionProfilesPrivate, value);
            }
        }

        public ObservableCollection<Sequence> Sequences
        {
            get
            {
                return SequencesPrivate;
            }
            set
            {
                if (SequencesPrivate != value)
                {
                    if (SequencesPrivate != null)
                    {
                        Sequences.CollectionChanged -= Sequences_CollectionChanged;
                    }
                    SetProperty(ref SequencesPrivate, value);
                    if (value != null)
                    {
                        Sequences.CollectionChanged += Sequences_CollectionChanged;
                    } 
                }
            }
        }

        public Hotels Hotels
        {
            get
            {
                return HotelsPrivate;
            }
            set
            {
                SetProperty(ref HotelsPrivate, value);
            }
        }

        public Stacks Stacks
        {
            get
            {
                return StacksPrivate;
            }
            set
            {
               SetProperty(ref StacksPrivate, value);
            }
        }

        public ObservableCollection<RobotCommand> Commands
        {
            get
            {
                return CommandsPrivate;
            }
            set
            {
              SetProperty(ref CommandsPrivate, value);
            }
        }

        public ObservableCollection<ITeachPendantPage> TeachPendantPages
        {
            get
            {
                return TeachPendantPagesPrivate;
            }
            set
            {
              SetProperty(ref TeachPendantPagesPrivate, value);
            }
        }

        public bool HasBeenInitialized
        {
            get
            {
                return HasBeenInitializedPrivate;
            }
            protected set
            {
               SetProperty(ref HasBeenInitializedPrivate, value);
            }
        }

        public virtual bool PauseHasBeenRequested
        {
            get
            {
                return PauseHasBeenRequestedPrivate;
            }
            set
            {
               SetProperty(ref PauseHasBeenRequestedPrivate, value);
            }
        }

        public virtual bool StopIsRequested
        {
            get
            {
                return StopIsRequestedPrivate;
            }
            set
            {
              SetProperty(ref StopIsRequestedPrivate, value);
            }
        }

        public bool AllowCartesian
        {
            get
            {
                return AllowCartesianPrivate;
            }
            set
            {
               SetProperty(ref AllowCartesianPrivate, value);
            }
        }

        public double MasterVelocityScale
        {
            get
            {
                return MasterVelocityScalePrivate;
            }
            set
            {
              SetProperty(ref MasterVelocityScalePrivate, value);
            }
        }

        public string Name { get; set; }

        public ObservableCollection<Location> TeachPoints => Locations;

        public bool IgnoreSequenceChanges { get; set; }

        public RobotBase()
        {
            Sequences = new ObservableCollection<Sequence>();
            TeachPendantPages = new ObservableCollection<ITeachPendantPage>
            {
                new SequenceEditorViewModel(this)
            };
            Locations = new ObservableCollection<Location>();
            foreach (Location item in BuildDefaultLocations())
            {
                Locations.Add(item);
            }
        }

        public virtual void Initialize()
        {
            HasBeenInitialized = true;
        }

        public virtual void Home(params Location[] homeLocation)
        {
        }

        public virtual void ToggleFreeMode(bool InFreeMode)
        {
        }

        public virtual void Teach(string name, bool isCartesian)
        {
        }

        public virtual void ReTeach(Location location)
        {
        }

        public virtual void GetFromHotel(HotelDefinition hotel, int shelfNumber, bool useSafePoint, MotionProfile profile, LabwareDefinition labwareDefinition, bool ignorePaused)
        {
        }

        public virtual void PutInHotel(HotelDefinition hotel, int shelfNumber, bool useSafePoint, MotionProfile profile, LabwareDefinition labwareDefinition, bool ignorePaused)
        {
        }

        public virtual void GetFromStack(StackDefinition stack, int position, bool useSafePoint, MotionProfile profile, LabwareDefinition labwareDefinition, bool ignorePaused)
        {
        }

        public virtual void PutInStack(StackDefinition stack, int position, bool useSafePoint, MotionProfile profile, LabwareDefinition labwareDefinition, bool ignorePaused)
        {
        }

        public virtual string GetCurrentLocationText()
        {
            return "Unavailable";
        }

        public virtual void Jog(string Axis, double distance, MotionProfile motionProfile)
        {
        }

        public virtual void StartJog(string Axis, double velocityAsPercent)
        {
        }

        public virtual void EndJog(string Axis)
        {
        }

        public virtual void CloseGripper(GripMode mode, bool checkForPlate = false)
        {
        }

        public virtual void OpenGripper(GripMode mode)
        {
        }

        public virtual void Teach(string name, LabwareGripOffset offset)
        {
        }

        public virtual void ReTeach(Location teachPoint, LabwareGripOffset offset)
        {
        }

        public virtual void Goto(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition)
        {
        }

        public virtual void GotoWithMotionProfileParameters(Location teachPoint, MotionProfileParameters motionProfileParameters, LabwareDefinition labwareDefinition)
        {
        }

        public virtual void GotoApproaching(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition, double approachHeight)
        {
        }

        public virtual void PickPlate(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition, double liftHeight, GripMode gripMode, string WaitForInstrument)
        {
            if (teachPoint is JointLocation)
            {
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation currentJointLocation = GetCurrentJointLocation();
                OpenGripper(gripMode);
                JointLocation jointLocation2 = jointLocation.Clone();
                jointLocation2.Joint1 += liftHeight;
                Goto(jointLocation2, motionProfile, labwareDefinition);
                Goto(jointLocation, motionProfile, labwareDefinition);
                CloseGripper(gripMode, checkForPlate: true);
                Goto(jointLocation2, motionProfile, labwareDefinition);
                Goto(currentJointLocation, motionProfile, labwareDefinition);
                return;
            }
            throw new NotImplementedException("Cartesian locations are not currently programmed for Pick and Place operations.");
        }

        public virtual void PlacePlate(Location teachPoint, MotionProfile motionProfile, LabwareDefinition labwareDefinition, double liftHeight, GripMode gripMode, string WaitForInstrument)
        {
            if (teachPoint is JointLocation)
            {
                JointLocation jointLocation = teachPoint as JointLocation;
                JointLocation currentJointLocation = GetCurrentJointLocation();
                JointLocation jointLocation2 = jointLocation.Clone();
                jointLocation2.Joint1 += liftHeight;
                Goto(jointLocation2, motionProfile, labwareDefinition);
                Goto(jointLocation, motionProfile, labwareDefinition);
                OpenGripper(gripMode);
                Goto(jointLocation2, motionProfile, labwareDefinition);
                Goto(currentJointLocation, motionProfile, labwareDefinition);
                return;
            }
            throw new NotImplementedException("Cartesian locations are not currently programmed for Pick and Place operations.");
        }

        public virtual JointLocation GetCurrentJointLocation()
        {
            throw new NotImplementedException("GetCurrentJointLocation has not been overridden.");
        }

        public MotionProfile LookupProfile(string profileName)
        {
            return MotionProfiles.Where((MotionProfile pro) => pro.Name == profileName).FirstOrDefault() ?? throw new InvalidOperationException(Name + " - failed to find a profile under the name: " + profileName);
        }

        public static IEnumerable<Location> BuildLocations()
        {
            for (int index = 1; index < 100; index++)
            {
                yield return new JointLocation(index.ToString(), index, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0);
            }
        }

        public virtual IEnumerable<Location> BuildDefaultLocations()
        {
            return BuildLocations();
        }

        private void Sequences_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (Sequence newItem in e.NewItems)
                {
                    newItem.PropertyChanged += OnSequencesHaveChanged;
                    newItem.HookupCommands();
                }
            }
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (Sequence oldItem in e.OldItems)
                {
                    oldItem.PropertyChanged -= OnSequencesHaveChanged;
                }
            }
            OnSequencesHaveChanged(null, null);
        }

        protected virtual void OnSequencesHaveChanged(object sender, PropertyChangedEventArgs e)
        {
            if (IgnoreSequenceChanges || string.IsNullOrEmpty(SequenceFile))
            {
                return;
            }
            DateTime dateTime = DateTime.Now + TimeSpan.FromSeconds(3.0);
            bool flag = false;
            try
            {
                int num = 0;
                while (!flag)
                {
                    try
                    {
                        SaveSequences();
                        flag = true;
                    }
                    catch (IOException ex)
                    {
                        num++;
                        Thread.Sleep(10);
                        if (DateTime.Now > dateTime)
                        {
                            throw new InvalidOperationException($"Times tried: {num} Exception message: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex2)
            {
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not save sequence file:") + SequenceFile + " - " + ex2.Message);
            }
        }

        private void SaveSequences()
        {
            Serializer.ExplicitlySerializeToXmlFile(SequenceFile, Sequences, Commands.Select((RobotCommand c) => c.GetType()));
        }

        private void Locations_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (Location newItem in e.NewItems)
                {
                    newItem.PropertyChanged += OnLocationsHaveChanged;
                }
            }
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (Location oldItem in e.OldItems)
                {
                    oldItem.PropertyChanged -= OnLocationsHaveChanged;
                }
            }
            OnLocationsHaveChanged(null, null);
        }

        protected virtual void OnLocationsHaveChanged(object sender, PropertyChangedEventArgs e)
        {
            if (!IgnoreLocationChanges && !string.IsNullOrEmpty(LocationsFile))
            {
                try
                {
                    SaveLocations();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not save locations file:") + SequenceFile + " - " + ex.Message);
                }
            }
        }

        private void SaveLocations()
        {
            Serializer.SerializeToXmlFile(LocationsFile, Locations);
        }

        protected virtual void LoadLocations()
        {
            try
            {
                if (string.IsNullOrEmpty(LocationsFile) || !File.Exists(LocationsFile))
                {
                    return;
                }
                ObservableCollection<Location> observableCollection = Serializer.DeserializeFromXmlFile<ObservableCollection<Location>>(LocationsFile);
                IgnoreLocationChanges = true;
                Locations.Clear();
                foreach (Location item in observableCollection)
                {
                    Locations.Add(item);
                }
                IgnoreLocationChanges = false;
                OnLocationsHaveChanged(null, null);
                if (Locations.Count == 0)
                {
                    LocationsPrivate = new ObservableCollection<Location>(BuildDefaultLocations());
                    OnLocationsHaveChanged(null, null);
                }
            }
            catch (Exception ex)
            {
                IgnoreLocationChanges = false;
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Error loading locations file:") + LocationsFile + " - " + ex.Message);
                if (MessageBox.Show(LanguageManager.Instance.GetLangValue("Rebuild Locations File?  All existing data will be lost"), LanguageManager.Instance.GetLangValue("Rebuild Sequence File?"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    SaveLocations();
                }
            }
        }

        protected virtual void LoadSequences()
        {
            try
            {
                if (File.Exists(SequenceFile))
                {
                    ObservableCollection<Sequence> observableCollection = Serializer.DeserializeFromXmlFile<ObservableCollection<Sequence>>(SequenceFile, Commands.Select((RobotCommand c) => c.GetType()), cache: false);
                    IgnoreSequenceChanges = true;
                    Sequences.Clear();
                    foreach (Sequence item in observableCollection)
                    {
                        Sequences.Add(item);
                    }
                    IgnoreSequenceChanges = false;
                    OnSequencesHaveChanged(null, null);
                }
                else
                {
                    SaveSequences();
                }
            }
            catch (Exception ex)
            {
                IgnoreSequenceChanges = false;
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Error loading sequence file. File may be corrupt:") + SequenceFile + " - " + ex.Message);
                if (MessageBox.Show(LanguageManager.Instance.GetLangValue("Rebuild Sequence File?  All existing data will be lost"), LanguageManager.Instance.GetLangValue("Rebuild Sequence File?"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    SaveSequences();
                }
            }
        }
    }
}
