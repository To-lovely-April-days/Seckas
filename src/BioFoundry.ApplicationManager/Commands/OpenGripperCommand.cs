using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Messages;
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
    [Serializable]
    public class OpenGripperCommand : RobotCommand
    {
        private GripMode GripModePrivate;

        private ObservableCollection<GripMode> ModesPrivate = new ObservableCollection<GripMode>
        {
            GripMode.Portrait,
            GripMode.Landscape
        };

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
        public ObservableCollection<GripMode> Modes
        {
            get
            {
                return ModesPrivate;
            }
            set
            {
               SetProperty(ref ModesPrivate, value);
            }
        }

        public OpenGripperCommand()
        {
            base.Name = "Open Gripper";
        }

        public override void Execute(IRobot robot, LabwareDefinition labwareDefinition)
        {
            robot.OpenGripper(GripMode);
        }

        public override object GetPropertiesView(IRobot robot)
        {
            Initialize(robot);
            return new OpenGripperCommandPropertiesView
            {
                DataContext = this
            };
        }

        public override string ToString()
        {
            return "Open Gripper";
        }
    }
}
