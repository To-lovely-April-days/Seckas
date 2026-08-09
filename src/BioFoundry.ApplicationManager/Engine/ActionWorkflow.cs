using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Engine
{
    [Serializable]
    [Export(typeof(WorkFlow))]
    public class ActionWorkflow : WorkFlow
    { 
        public ActionWorkflow() : base(ignoreChange: true)
        {
            Name = "Scheduled Action";
            ImageLocation = "pack://application:,,,/BioFoundry.Controls;component/Images/schedule.png";
        }

        private Action<object> OperateAction;

        public string DescriptionText { get; set; }

        [XmlIgnore]
        public object Argument { get; set; }

        public ActionWorkflow(Action<object> action, object argument)
            : this()
        {
            OperateAction = action;
            Argument = argument;
        }

        public override bool Operate(WorkFlowEngine engine)
        {
            OperateAction(Argument);
            return false;
        }

        public override IEnumerable<WorkFlow> GetChildren()
        {
            return new List<WorkFlow>();
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(DescriptionText))
            {
                return base.ToString();
            }
            return Name + " - " + DescriptionText;
        }
    }
}
 
