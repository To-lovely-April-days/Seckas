using BioFoundry.ApplicationManager.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    public class InsertWorkflowOperation : Operation
    {
        public InsertWorkflowOperation(WorkFlow workflow, SequentialWorkflow sequence, int index)
        {
            base.UndoAction = delegate
            {
                workflow.Delete();
            };
            base.DoAction = delegate
            {
                if (index < 0)
                {
                    index = 0;
                }
                sequence.Sequence.Insert(index, workflow);
                if (workflow is WorkflowCommandHandler)
                {
                    (workflow as WorkflowCommandHandler).Command.OnAddedToWorkflow(sequence);
                }
            };
        }
    }
}
