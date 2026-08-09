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
    public class GetFromStackCommand : RobotCommand
    {
        private string StackNamePrivate;

        private string PositionPrivate;

        private bool UseSafePointPrivate;

        private string ProfileNamePrivate;

        private string CurrentLabwarePrivate;

        private LabwareManager LabwareManagerPrivate;

        [XmlAttribute]
        public string StackName
        {
            get
            {
                return StackNamePrivate;
            }
            set
            {
                if (StackNamePrivate != value)
                {
                   SetProperty(ref StackNamePrivate, value);
                    RaisePropertyChanged("");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> StackNames
        {
            get
            {
                if (base.Robot == null)
                {
                    return new ObservableCollection<string>();
                }
                return new ObservableCollection<string>(base.Robot.Stacks.StackDefinitions.Select((StackDefinition sd) => sd.Name));
            }
        }

        [XmlAttribute]
        public string Position
        {
            get
            {
                return PositionPrivate;
            }
            set
            {
                SetProperty (ref PositionPrivate, value);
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

        public GetFromStackCommand()
        {
            Position = "1";
            base.Name = "Get From Stack";
            ProfileName = "Default";
        }

        public override object GetPropertiesView(IRobot robot)
        {
            Initialize(robot);
            Profiles = robot.MotionProfiles;
            return new PutInStackPropertiesView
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
            string stackName = Variable.ReplaceVariablesInText(StackName, variables);
            int result = 0;
            if (!int.TryParse(Variable.ReplaceVariablesInText(Position, variables), out result))
            {
                throw new InvalidOperationException("Stack error: Position did not parse to a number");
            }
            StackDefinition stackDefinition = robot.Stacks.StackDefinitions.Where((StackDefinition sd) => sd.Name == stackName).FirstOrDefault();
            if (stackDefinition == null)
            {
                throw new InvalidOperationException("Robot cannot get from stack as the stack name was not recognized");
            }
            MotionProfile motionProfile = robot.MotionProfiles.Where((MotionProfile prof) => prof.Name == ProfileName).FirstOrDefault();
            if (motionProfile == null)
            {
                throw new InvalidOperationException("Get From Hotel Command could not find a motion profile named: " + ProfileName);
            }
            if (!string.IsNullOrEmpty(CurrentLabware))
            {
                LabwareManager.GetStackHeightInMm(CurrentLabware);
            }
            robot.GetFromStack(stackDefinition, result, UseSafePoint, motionProfile, labwareDefinition, ignorePaused: false);
        }

        public override string ToString()
        {
            return "Get From " + StackName;
        }
    }
}
