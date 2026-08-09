using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Variables;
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
    public class GetFromHotelCommand : RobotCommand
    {
        private string HotelNamePrivate;

        private string ProfileNamePrivate;

        private string CurrentLabwarePrivate;

        private LabwareManager LabwareManagerPrivate;

        private string ShelfNumberPrivate;

        private bool UseSafePointPrivate;

        [XmlAttribute]
        public string HotelName
        {
            get
            {
                return HotelNamePrivate;
            }
            set
            {
                if (HotelNamePrivate != value)
                {
                    SetProperty(ref HotelNamePrivate, value);
                    RaisePropertyChanged("");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> HotelNames
        {
            get
            {
                if (base.Robot == null)
                {
                    return new ObservableCollection<string>();
                }
                return new ObservableCollection<string>(base.Robot.Hotels.HotelDefinitions.Select((HotelDefinition hd) => hd.Name));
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

        [XmlAttribute]
        public string CurrentLabware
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

        [XmlAttribute]
        public string ShelfNumber
        {
            get
            {
                return ShelfNumberPrivate;
            }
            set
            {
               SetProperty(ref ShelfNumberPrivate, value);
            }
        }

        [XmlAttribute]
        public bool UseSafePoint
        {
            get
            {
                return UseSafePointPrivate;
            }
            set
            {
               SetProperty(ref UseSafePointPrivate, value);
            }
        }

        public GetFromHotelCommand()
        {
            ShelfNumber = "1";
            base.Name = "Get From Hotel";
            ProfileName = "Default";
        }

        public override object GetPropertiesView(IRobot robot)
        {
            Initialize(robot);
            Profiles = robot.MotionProfiles;
            return new PutInHotelPropertiesView
            {
                DataContext = this
            };
        }

        public override void Initialize(IRobot robot)
        {
            base.Initialize(robot);
        }

        public override void Execute(IRobot robot, LabwareDefinition labwareDefinition)
        {
            ObservableCollection<VariableBase> variables = BootStrapper.GetInstance<ProgramManager>().CurrentProgram.Variables;
            string hotelName = Variable.ReplaceVariablesInText(HotelName, variables);
            int result = 0;
            if (!int.TryParse(Variable.ReplaceVariablesInText(ShelfNumber, variables), out result))
            {
                throw new InvalidOperationException("Hotel error: Shelf did not parse to a number");
            }
            HotelDefinition hotelDefinition = robot.Hotels.HotelDefinitions.Where((HotelDefinition hd) => hd.Name == hotelName).FirstOrDefault();
            if (hotelDefinition == null)
            {
                throw new InvalidOperationException("Robot cannot get from hotel as the hotel name was not recognized");
            }
            MotionProfile motionProfile = robot.MotionProfiles.Where((MotionProfile prof) => prof.Name == ProfileName).FirstOrDefault();
            if (motionProfile == null)
            {
                throw new InvalidOperationException("Get From Hotel Command could not find a motion profile named: " + ProfileName);
            }
            _ = labwareDefinition.GripOffset;
            robot.GetFromHotel(hotelDefinition, result, UseSafePoint, motionProfile, labwareDefinition, ignorePaused: false);
        }

        public override string ToString()
        {
            return "Get From " + HotelName;
        }
    }
}
