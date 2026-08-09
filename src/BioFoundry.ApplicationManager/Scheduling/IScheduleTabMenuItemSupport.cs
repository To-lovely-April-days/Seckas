using ScheduleLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public interface IScheduleTabMenuItemSupport
    {
        ICalendarEventProvider AsEventProvider { get; }

        void Initialize();

        void Initialize(ICalendarEventProvider calendarEventProvider);

        void RefreshAllViews();
    }
}
