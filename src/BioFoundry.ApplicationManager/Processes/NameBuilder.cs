using BioFoundry.ApplicationManager.Instruments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Processes
{
    public static class NameBuilder
    {
        public static string GetPlateProcedureName(Instrument instrument, string nest)
        {
            return "Get Plate From " + instrument.InstanceName + ((nest == "Default") ? "" : (" " + nest));
        }

        public static string PutPlateProcedureName(Instrument instrument, string nest)
        {
            return "Put Plate On " + instrument.InstanceName + ((nest == "Default") ? "" : (" " + nest));
        }
    }
}
