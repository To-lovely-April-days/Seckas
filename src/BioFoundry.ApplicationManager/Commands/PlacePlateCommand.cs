using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Commands
{
    public class PlacePlateCommand : RobotCommand
    {
        private double LiftHeightPrivate;

        private string LocationNamePrivate;

        private bool BlendOverwritePrivate;

        private bool StraightOverwritePrivate;

        private string ProfileNamePrivate;

        private MotionProfile SelectedMotionProfilePrivate;

        private Location SelectedLocationPrivate;

        private GripMode GripModePrivate;

        private string WaitForInstrumentPrivate = string.Empty;

        private ProgramManager ProgramManagerPrivate;

        [XmlAttribute]
        public double LiftHeight
        {
            get
            {
                return LiftHeightPrivate;
            }
            set
            {
             SetProperty(ref LiftHeightPrivate, value);
            }
        }

        [XmlAttribute]
        public string LocationName
        {
            get
            {
                return LocationNamePrivate;
            }
            set
            {
                if (LocationNamePrivate != value)
                {
                    SetProperty(ref LocationNamePrivate, value);
                    RaisePropertyChanged("");
                }
            }
        }

        [XmlAttribute]
        public bool BlendOverwrite
        {
            get
            {
                return BlendOverwritePrivate;
            }
            set
            {
               SetProperty(ref BlendOverwritePrivate, value);
            }
        }

        [XmlAttribute]
        public bool StraightOverwrite
        {
            get
            {
                return StraightOverwritePrivate;
            }
            set
            {
               SetProperty(ref StraightOverwritePrivate, value);
            }
        }

        [XmlAttribute]
        public string ProfileName
        {
            get
            {
                return ProfileNamePrivate;
            }
            set
            {
                SetProperty(ref ProfileNamePrivate, value);
            }
        }

        [XmlIgnore]
        public ObservableCollection<MotionProfile> Profiles { get; set; }

        [XmlIgnore]
        public MotionProfile SelectedMotionProfile
        {
            get
            {
                return SelectedMotionProfilePrivate;
            }
            set
            {
                if (SelectedMotionProfilePrivate != value)
                {
                    SetProperty(ref SelectedMotionProfilePrivate, value);
                    if (value != null)
                    {
                        ProfileName = value.Name;
                    } 
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<Location> Locations { get; set; }

        [XmlIgnore]
        public Location SelectedLocation
        {
            get
            {
                return SelectedLocationPrivate;
            }
            set
            {
                if (SelectedLocationPrivate != value)
                {
                    SetProperty(ref SelectedLocationPrivate, value);
                    if (value != null)
                    {
                        LocationName = value.Name;
                    } 
                }
            }
        }

        [XmlAttribute]
        public GripMode GripMode
        {
            get
            {
                return GripModePrivate;
            }
            set
            {
              SetProperty(ref GripModePrivate, value);
            }
        }

        [XmlIgnore]
        public ObservableCollection<GripMode> GripModes => new ObservableCollection<GripMode>
        {
            GripMode.Portrait,
            GripMode.Landscape
        };

        [XmlAttribute]
        public string WaitForInstrument
        {
            get
            {
                return WaitForInstrumentPrivate;
            }
            set
            {
          SetProperty(ref WaitForInstrumentPrivate, value);
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> Instruments { get; set; }

        [XmlIgnore]
        public ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public PlacePlateCommand()
        {
            base.Name = "Place Plate";
            LiftHeight = 20.0;
            GripMode = GripMode.Portrait;
            ProfileName = "Default";
        }

        public PlacePlateCommand(IRobot robot, string location)
        {
            LocationName = location;
            ProfileName = "Default";
        }

        public override void RenameTeachPoint(string oldName, string newName)
        {
            if (LocationName == oldName)
            {
                LocationName = newName;
            }
        }

        public override void Execute(IRobot robot, LabwareDefinition labwareDefinition)
        {
            Location location = robot.Locations.FirstOrDefault((Location t) => t.Name == LocationName);
            if (location == null)
            {
                throw new InvalidOperationException("Could not find teach point by the name of " + LocationName + ".");
            }
            SelectedLocationPrivate = location;
            MotionProfile motionProfile = robot.MotionProfiles.FirstOrDefault((MotionProfile t) => t.Name == ProfileName);
            if (motionProfile == null)
            {
                throw new InvalidOperationException("Could not find profile by the name of " + ProfileName + ".");
            }
            SelectedMotionProfile = motionProfile;
            MotionProfileParameters motionProfile2 = new MotionProfileParameters(motionProfile, StraightOverwrite, BlendOverwrite);
            robot.PlacePlate(location, motionProfile2, labwareDefinition, LiftHeight, GripMode, WaitForInstrument);
        }

        public override object GetPropertiesView(IRobot robot)
        {
            Initialize(robot);
            Locations = robot.Locations;
            Profiles = robot.MotionProfiles;
            Location location = (SelectedLocationPrivate = robot.Locations.FirstOrDefault((Location t) => t.Name == LocationName));
            MotionProfile motionProfile2 = (SelectedMotionProfile = robot.MotionProfiles.FirstOrDefault((MotionProfile t) => t.Name == ProfileName));
            Instruments = new ObservableCollection<string>(new string[1] { "" }.Concat(ProgramManager.CurrentProgram.Instruments.Select((Instrument i) => i.InstanceName)));
            return new PickPlacePlateCommandPropertiesView
            {
                DataContext = this
            };
        }

        public override string ToString()
        {
            return "Place Plate on " + LocationName;
        }
    }
}
