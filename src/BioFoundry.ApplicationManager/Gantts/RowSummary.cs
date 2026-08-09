using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Gantts
{
    public class RowSummary
    {
        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public bool Complete { get; set; }

        public TimeSpan Duration => EndTime - StartTime;
    }
}
