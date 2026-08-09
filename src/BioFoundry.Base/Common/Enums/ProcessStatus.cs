using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public enum ProcessStatus
    {
        ReadyToTakePlate,
        Busy,
        ReadyToGivePlate,
        Error,
        Locked,
        ReadyToTakeOrGivePlate,
        NotApplicable,
        Disabled
    }
}
