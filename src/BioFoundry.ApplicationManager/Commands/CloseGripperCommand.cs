using BioFoundry.ApplicationManager.Labwares;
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
    public class CloseGripperCommand : RobotCommand
    {
        private bool CheckForPlatePrivate;

        private GripMode GripModePrivate;

        private ObservableCollection<GripMode> ModesPrivate = new ObservableCollection<GripMode>
        {
            GripMode.Portrait,
            GripMode.Landscape
        };

        [XmlAttribute]
        public bool CheckForPlate
        {
            get
            {
                return CheckForPlatePrivate;
            }
            set
            {
                SetProperty(ref CheckForPlatePrivate, value);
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

        public CloseGripperCommand()
        {
            base.Name = "Close Gripper";
        }

        public override void Execute(IRobot robot, LabwareDefinition labwareDefinition)
        {
            robot.CloseGripper(GripMode, CheckForPlate);
        }

        public override object GetPropertiesView(IRobot robot)
        {
            Initialize(robot);
            return new CloseGripperCommandPropertiesView
            {
                DataContext = this
            };
        }

        public override string ToString()
        {
            return "Close Gripper";
        }
    }
}
