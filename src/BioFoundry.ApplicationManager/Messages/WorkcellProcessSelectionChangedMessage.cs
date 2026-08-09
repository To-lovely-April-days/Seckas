using BioFoundry.ApplicationManager.Processes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class WorkcellProcessSelectionChangedMessage : Message
    {
        public WorkcellProcess WorkcellProcess { get; set; }

        public WorkcellProcessSelectionChangedMessage(object sender, WorkcellProcess workcellProcess)
            : base(sender)
        {
            WorkcellProcess = workcellProcess;
        }
    }
}
