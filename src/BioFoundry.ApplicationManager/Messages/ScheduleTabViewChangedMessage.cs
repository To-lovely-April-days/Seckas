using BioFoundry.ApplicationManager.Scheduling;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class ScheduleTabViewChangedMessage : Message
    {
        public IScheduleTabMenuItem TabMenuItem { get; set; }

        public ScheduleTabViewChangedMessage(object sender, IScheduleTabMenuItem tabMenuItem)
            : base(sender)
        {
            TabMenuItem = tabMenuItem;
        }
    }
}
