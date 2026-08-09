using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Robots
{
    [Serializable]
    [XmlInclude(typeof(OpenGripperCommand))]
    [XmlInclude(typeof(CloseGripperCommand))]
    public class RobotCommand : BindableBase
    {
        private string NamePrivate; 
        public string Name
        {
            get
            {
                return NamePrivate;
            }
            set
            {
                SetProperty(ref NamePrivate, value);
            }
        }

        protected IRobot Robot { get; set; }

        [XmlIgnore]
        public object PropertiesView => GetPropertiesView(Robot);

        [XmlIgnore]
        public string DisplayName => ToString();

        public virtual void Execute(IRobot robot, LabwareDefinition labwareDefinition)
        {
        }

        public virtual void Initialize(IRobot robot)
        {
            Robot = robot;
        }

        public virtual object GetPropertiesView(IRobot robot)
        {
            return ToString();
        }

        public virtual RobotCommand CreateNew()
        {
            return (RobotCommand)Activator.CreateInstance(GetType());
        }

        public virtual RobotCommand Clone()
        {
            return Serializer.DeserializeFromXmlString<RobotCommand>(Serializer.SerializeToXmlString(this), GetType());
        }

        public virtual void RenameTeachPoint(string oldName, string newName)
        {
        }
    }
}
