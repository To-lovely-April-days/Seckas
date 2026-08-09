using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class TimingMessage : Message, ITimingMessage
    {
        public DateTime Time { get; set; }

        public string InstrumentProcess { get; set; }

        public string PlateProcess { get; set; }

        public string WorkcellProcess { get; set; }

        public string InstrumentInstanceName { get; set; }

        public TimingMessage(object sender, DateTime time, string instrumentProcess, string plateProcess, string workcellProcess, string instrumentInstanceName)
            : base(sender)
        {
            Time = time;
            InstrumentProcess = instrumentProcess;
            PlateProcess = plateProcess;
            WorkcellProcess = workcellProcess;
            InstrumentInstanceName = instrumentInstanceName;
        }
    }
}
