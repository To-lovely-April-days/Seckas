using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public class InstrumentOccupationEventTimeChangedArgs : EventArgs
    {
        public DateTime StartTime { get; set; }

        public TimeSpan Duration { get; set; }
    }
}
