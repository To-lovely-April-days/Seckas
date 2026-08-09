using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls.Scheduling;
using Telerik.Windows.Core;

namespace BioFoundry.ApplicationManager.Gantts
{
    public class TimeLineRecurrenceEventInfo : EventInfo
    {
        public TimeLineRecurrenceEventInfo(Range<long> timeRange, int index)
            : base(timeRange, index, 0, null)
        {
        }
    }
}
