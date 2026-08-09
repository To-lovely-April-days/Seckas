using BioFoundry.ApplicationManager.Processes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    public class DeleteProcessOperation : Operation
    {
        public DeleteProcessOperation(Process workflow)
        {
            Process sequence = workflow.Parent;
            int index = sequence.SubProcesses.IndexOf(workflow);
            base.DoAction = delegate
            {
                workflow.Delete(confirm: false);
            };
            base.UndoAction = delegate
            {
                workflow.MarkedForDeletion = false;
                sequence.SubProcesses.Insert(index, workflow);
            };
        }
    }
}
