using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Loggers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    public class AddWorkflowOperation : Operation
    {
        public AddWorkflowOperation(WorkFlow workflow, SequentialWorkflow sequence)
        {
            base.DoAction = delegate
            {
                sequence.Sequence.Add(workflow);
                if (workflow is WorkflowCommandHandler)
                {
                    (workflow as WorkflowCommandHandler).Command.OnAddedToWorkflow(sequence);
                }
                Log.LogProgramChange("Added workflow " + workflow?.ToString() + " to " + sequence.GetNameWithLineage());
                workflow.OnLoaded();
            };
            base.UndoAction = delegate
            {
                workflow.Delete();
                Log.LogProgramChange("Deleted workflow " + workflow?.ToString() + " from " + sequence.GetNameWithLineage());
            };
        }
    }
}
