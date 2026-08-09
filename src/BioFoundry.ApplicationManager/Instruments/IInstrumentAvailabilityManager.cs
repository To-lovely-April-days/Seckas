using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Instruments
{
    public interface IInstrumentAvailabilityManager
    {
        bool IsLocked(Instrument instrument);
    }
}
