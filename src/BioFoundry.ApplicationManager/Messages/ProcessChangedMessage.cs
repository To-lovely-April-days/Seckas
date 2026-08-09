using BioFoundry.ApplicationManager.Processes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class ProcessChangedMessage : Message
    {
        public Process Process { get; private set; }

        public ProcessChangedMessage(object sender, Process process)
            : base(sender)
        {
            Process = process;
        }
    }
}
