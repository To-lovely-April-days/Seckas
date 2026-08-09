using BioFoundry.ApplicationManager.Processes;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BioFoundry.ProcessModule.Models
{
    public class ProcessDragContainer
    {
        public DragType DragType { get; set; }

        public IEnumerable<Process> Workflows { get; set; }

        public Action Callback { get; set; }

        public Func<Process, bool> IsValidDropTarget { get; set; }

        public ProcessDragContainer()
        {
            IsValidDropTarget = (Process w) =>
            {
                if (w.Parent == null) return false;

                if (Workflows == null || Workflows.Count() == 0) return false;

                return Workflows.All((Process p) => w.Parent.CanAddToSubProcesses(p));
            };
            Callback = delegate
            {
            };
        }
    }
}
