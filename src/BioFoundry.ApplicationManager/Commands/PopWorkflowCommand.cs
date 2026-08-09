using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Commands
{
    public class PopWorkflowCommand : Command
    {
        public WorkFlow WorkflowToPop { get; private set; }

        public PopWorkflowCommand(WorkFlow workflowToPop)
        {
            WorkflowToPop = workflowToPop;
            base.Name = "Pop Workflow";
            base.ImageLocation = "pack://application:,,,/BioFoundry.ApplicationManager;component/Images/EndProcedure.png";
            PaletteIndex = double.MaxValue;
            base.Info = "Pops all workflows off the stack until the specified workflow is reached and popped.";
        }

        public override void Execute()
        {
            Log.WriteLine(EventType.Operation, this, "Popping Workflows");
        }

        public override void SimulateExecution()
        {
            Execute();
        }

        public override Command CreateNewInstance()
        {
            return new PopWorkflowCommand(null);
        }
    }
}
