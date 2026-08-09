using BioFoundry.ApplicationManager.Instruments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class CompositionHelper
    {
        public static string GetPlateProcedureName(Instrument instrument, string nest)
        {
            string text = instrument.InstanceName + ((nest == "Default") ? "" : (" " + nest));
            return "Get Plate From " + text;
        }

        public static string PlateOnNestVariableName(Instrument instrument, string nest)
        {
            string text = instrument.InstanceName + ((nest == "Default" || nest == "Gripper") ? "" : (" " + nest));
            return "Plate On " + text;
        }

        public static string PutPlateProcedureName(Instrument instrument, string nest)
        {
            string text = instrument.InstanceName + ((nest == "Default") ? "" : (" " + nest));
            return "Put Plate On " + text;
        }
    }
}
