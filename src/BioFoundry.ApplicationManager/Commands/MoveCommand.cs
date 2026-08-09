using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Commands
{
    [Serializable]
    public class MoveCommand : RobotCommand
    {
        private string LocationNamePrivate;

        private string ProfileNamePrivate;

        private bool BlendOverwritePrivate;

        private bool StraightOverwritePrivate;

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
                    LocationNamePrivate = value;
                    RaisePropertyChanged("LocationName");
                    RaisePropertyChanged(string.Empty);
                }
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
                if (ProfileNamePrivate != value)
                {
                    ProfileNamePrivate = value;
                    RaisePropertyChanged("ProfileName");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<MotionProfile> Profiles { get; set; }

        [XmlIgnore]
        public ObservableCollection<Location> Locations { get; set; }

        [XmlAttribute]
        public bool BlendOverwrite
        {
            get
            {
                return BlendOverwritePrivate;
            }
            set
            {
                if (BlendOverwritePrivate != value)
                {
                    BlendOverwritePrivate = value;
                    RaisePropertyChanged("BlendOverwrite");
                }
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
                if (StraightOverwritePrivate != value)
                {
                    StraightOverwritePrivate = value;
                    RaisePropertyChanged("StraightOverwrite");
                }
            }
        }

        public MoveCommand()
        {
            base.Name = "Move Command";
            ProfileName = "Default";
        }

        public MoveCommand(IRobot robot, string location)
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
            MotionProfileParameters motionProfileParameters = new MotionProfileParameters(robot.MotionProfiles.FirstOrDefault((MotionProfile t) => t.Name == ProfileName) ?? throw new InvalidOperationException("Could not find profile by the name of " + ProfileName + "."), StraightOverwrite, BlendOverwrite);
            robot.GotoWithMotionProfileParameters(location, motionProfileParameters, labwareDefinition);
        }

        public override object GetPropertiesView(IRobot robot)
        {
            Initialize(robot);
            Locations = robot.Locations;
            Profiles = robot.MotionProfiles;
            return new MoveCommandPropertiesView
            {
                DataContext = this
            };
        }

        public override string ToString()
        {
            return "Move to " + LocationName;
        }
    }
}
