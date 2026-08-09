using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.Base.Common;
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
    public class EndLoopWorkflow : WorkFlow, ISelectable, IViewable
    {
        private bool IsSelectedPrivate;

        [XmlIgnore]
        public bool IsSelected
        {
            get
            {
                return IsSelectedPrivate;
            }
            set
            {
                if (IsSelectedPrivate != value)
                {
                    IsSelectedPrivate = value;
                    OnPropertyChanged("IsSelected");
                }
            }
        }

        public EndLoopWorkflow()
        {
            ImageLocation = "pack://application:,,,/BioFoundry.ApplicationManager;component/images/EndLoop64.png";
            Name = "End Loop";
            PaletteIndex = 20.0;
        }

        public object GetView(ViewContext context)
        {
            _ = 4;
            return Name;
        }

        public override WorkFlow Create()
        {
            return new EndLoopWorkflow();
        }

        public override bool Operate(WorkFlowEngine engine)
        {
            Log.WriteLine(EventType.Operation, this, "Executing End Loop.");
            WorkFlow parent = base.Parent;
            while (!(parent is IWorkFlowLoop))
            {
                parent = parent.Parent;
                if (parent == null)
                {
                    throw new InvalidOperationException("End Loop was placed in a procedure rather than a loop.");
                }
            }
            WorkFlow workflow;
            do
            {
                if (!engine.StackTryPop(out workflow))
                {
                    throw new InvalidOperationException("End Loop was placed outside of any loop and has therefore ended the program.");
                }
                workflow.Initialize();
            }
            while (!(workflow is IWorkFlowLoop));
            Log.WriteLine(EventType.Operation, this, "End Loop: Breaking out of loop: " + workflow.Name + ".");
            return true;
        }

        public override IEnumerable<WorkFlow> GetChildren()
        {
            return new WorkFlow[0];
        }
    }
}
