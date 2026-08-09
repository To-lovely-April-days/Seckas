using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.RemoteExecution
{
    public class RemoteInstrumentInfo
    {
        public string InstanceName { get; set; }

        public string InstrumentName { get; set; }

        public double X { get; set; }

        public double Y { get; set; }

        public double Rotation { get; set; }

        public InstrumentStatus Status { get; set; }

        public InstrumentConfiguration Configuration { get; set; }
    }
}
