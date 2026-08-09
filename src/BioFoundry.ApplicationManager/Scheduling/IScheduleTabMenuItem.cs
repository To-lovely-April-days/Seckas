using BioFoundry.Base.Common;
using ScheduleLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public interface IScheduleTabMenuItem : IHelpMarkdownProvider
    {
        string ColorCode { get; }

        int DisplayOrderNumber { get; }

        string Icon { get; }

        Action Initialize { get; }

        Action<ICalendarEventProvider> InitializeWithEventProvider { get; }

        Action RefreshAllViews { get; }

        UserControl MainView { get; set; }

         IScheduleTabMenuItemSupport ViewModel { get; }

        string MenuName { get; }

        ICalendarEventProvider EventProvider { get; }

        bool IsEventProvider { get; }

        bool RequiresJobScheduleTable { get; }

        string[] AllCategories { get; }

        string WarningMessage { get; }
    }
}
