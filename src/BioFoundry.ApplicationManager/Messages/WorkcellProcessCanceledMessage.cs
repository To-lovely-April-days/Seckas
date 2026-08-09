using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class WorkcellProcessCanceledMessage : Message
    {
        public string WorkcellProcessName { get; set; }

        public string ProcessId { get; set; }

        public DateTime Time { get; set; }

        public WorkcellProcessCanceledMessage(object sender, string workcellProcessName, string processId, DateTime time)
            : base(sender)
        {
            WorkcellProcessName = workcellProcessName;
            ProcessId = processId;
            Time = time;
        }
    }
}
