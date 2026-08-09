using BioFoundry.ApplicationManager.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    public class DeleteWorkflowOperation : Operation
    {
        public DeleteWorkflowOperation(WorkFlow workflow)
        {
            SequentialWorkflow sequence = workflow.Parent as SequentialWorkflow;
            int index = sequence.Sequence.IndexOf(workflow);
            base.DoAction = delegate
            {
                workflow.Delete();
            };
            base.UndoAction = delegate
            {
                sequence.Sequence.Insert(index, workflow);
            };
        }
    }
}
