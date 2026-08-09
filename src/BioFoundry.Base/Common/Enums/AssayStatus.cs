using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public enum AssayStatus
    {
        Scheduled,
        Running,
        Complete,
        Suspended,
        Canceled,
        Postponed
    }
}
