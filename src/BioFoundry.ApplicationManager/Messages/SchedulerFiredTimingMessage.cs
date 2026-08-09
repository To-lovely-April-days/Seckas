using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class SchedulerFiredTimingMessage : TimingMessage, ISchedulerFiredTimingMessage, ITimingMessage
    {
        public string Barcode { get; set; }

        public SchedulerFiredTimingMessage(object sender, string barcode, DateTime time, string instrumentProcess, string plateProcess, string workcellProcess, string instrumentInstanceName)
            : base(sender, time, instrumentProcess, plateProcess, workcellProcess, instrumentInstanceName)
        {
            Barcode = barcode;
        }
    }

    public interface ISchedulerFiredTimingMessage : ITimingMessage
    {
        string Barcode { get; set; }
    }


}
