using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class PlateGetEndMessage : SchedulerFiredTimingMessage
    {
        public PlateGetEndMessage(object sender, string barcode, DateTime time, string endingInstrumentProcess, string plateProcess, string workcellProcess, string instrumentInstanceName)
            : base(sender, barcode, time, endingInstrumentProcess, plateProcess, workcellProcess, instrumentInstanceName)
        {
        }

        public override string ToString()
        {
            return $"Get Plate End: {base.Barcode}, {base.Time}, {base.InstrumentProcess}.{base.PlateProcess}.{base.WorkcellProcess}";
        }
    }
}
