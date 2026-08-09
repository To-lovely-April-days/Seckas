using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Instruments
{
    public class InstrumentUtilizationRecord
    {
        public string InstrumentInstance { get; set; }

        public DateTime Start { get; set; }

        public DateTime End { get; set; }
    }
}
