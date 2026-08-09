using BioFoundry.ApplicationManager.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.RemoteExecution
{
    public class RemoteCommand
    {
        public string InstanceName { get; set; }

        public InstrumentCommand Command { get; set; }

        public string Id { get; set; }
    }
}
