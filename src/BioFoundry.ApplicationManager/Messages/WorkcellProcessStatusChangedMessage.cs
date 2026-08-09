using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class WorkcellProcessStatusChangedMessage : Message
    {
        public string ProcessId { get; set; }

        public AssayStatus OldStatus { get; private set; }

        public AssayStatus NewStatus { get; private set; }

        public WorkcellProcessStatusChangedMessage(object sender, string processName, string processId, AssayStatus oldStatus, AssayStatus newStatus)
            : base(sender)
        {
            OldStatus = oldStatus;
            NewStatus = newStatus;
            ProcessId = processId;
        }
    }
}
