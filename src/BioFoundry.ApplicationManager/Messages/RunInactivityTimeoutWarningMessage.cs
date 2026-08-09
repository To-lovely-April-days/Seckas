using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class RunInactivityTimeoutWarningMessage : Message
    {
        public string WorkcellProcessName { get; set; }

        public RunInactivityTimeoutWarningMessage(object sender, string workcellProcessName)
            : base(sender)
        {
            WorkcellProcessName = workcellProcessName;
        }
    }
}
