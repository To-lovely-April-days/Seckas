using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Engine
{
    public class WorkflowDragContainer
    {
        public IEnumerable<WorkFlow> Workflows { get; set; }

        public Action Callback { get; set; }

        public Func<WorkFlow, bool> IsValidDropTarget { get; set; }

        public WorkflowDragContainer()
        {
            IsValidDropTarget = (WorkFlow w) => true;
            Callback = delegate
            {
            };
        }
    }
}
