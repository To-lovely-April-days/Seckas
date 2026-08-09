using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    public class GroupOperation : Operation
    {
        private List<Operation> Operations = new List<Operation>();

        public GroupOperation()
        {
            base.DoAction = delegate
            {
                foreach (Operation operation in Operations)
                {
                    operation.Do();
                }
            };
            base.UndoAction = delegate
            {
                for (int num = Operations.Count; num > 0; num--)
                {
                    Operations[num - 1].Undo();
                }
            };
        }

        public void Add(Operation operation)
        {
            Operations.Add(operation);
        }
    }
}
