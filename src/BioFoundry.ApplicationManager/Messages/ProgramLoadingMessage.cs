using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class ProgramLoadingMessage : Message
    {
        public string ProgramName { get; private set; }

        public bool Cancel { get; set; }

        public string CancelReason { get; set; }

        public ProgramLoadingMessage(object sender, string programName)
            : base(sender)
        {
            ProgramName = programName;
        }
    }
}
