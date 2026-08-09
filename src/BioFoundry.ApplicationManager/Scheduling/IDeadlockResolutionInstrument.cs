using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    internal interface IDeadlockResolutionInstrument
    {
        string ResolutionProcessName { get; set; }

        bool UseForRecovery { get; }

        bool IsAvailableForRecovery { get; set; }
    }
}
