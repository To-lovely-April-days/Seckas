using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class PlateGetStartMessage : SchedulerFiredTimingMessage
    {
        public TimeSpan EstimatedDuration { get; set; }

        public PlateGetStartMessage(object sender, string barcode, DateTime time, TimeSpan estimatedDuration, string endingInstrumentProcess, string plateProcess, string workcellProcess, string instrumentInstanceName)
            : base(sender, barcode, time, endingInstrumentProcess, plateProcess, workcellProcess, instrumentInstanceName)
        {
            EstimatedDuration = estimatedDuration;
        }

        public override string ToString()
        {
            return $"Get Plate Start: {base.Barcode}, {base.Time}, {EstimatedDuration}, {base.InstrumentProcess}.{base.PlateProcess}.{base.WorkcellProcess}";
        }
    }
}
