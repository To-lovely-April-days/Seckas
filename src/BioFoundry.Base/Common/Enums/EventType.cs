using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public enum EventType
    {
        Error,
        Warning,
        Operation,
        Trace,
        Debug,
        ProgramChange,
        InstrumentTrace,
        Program,
        Process,
        Workflow
    }
}
