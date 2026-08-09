using BioFoundry.ApplicationManager.Processes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class PlateTransition
    {
        public InstrumentProcess SourceProcess { get; set; }

        public InstrumentProcess DestinationProcess { get; set; }

        public string Barcode { get; set; }
    }
}
