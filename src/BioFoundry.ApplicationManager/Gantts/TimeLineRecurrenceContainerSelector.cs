using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls.GanttView;
using Telerik.Windows.Rendering.Virtualization;
using Telerik.Windows.Rendering;

namespace BioFoundry.ApplicationManager.Gantts
{
    public class TimeLineRecurrenceContainerSelector : DefaultTimeLineContainerSelector, IContainerSelector
    {
        protected static readonly ContainerTypeIdentifier RecurrenceContainerType = ContainerTypeIdentifier.FromType<TimeLineRecurrenceContainer>();

        public override ContainerTypeIdentifier GetContainerType(object item)
        {
            if (item is TimeLineRecurrenceEventInfo)
            {
                return RecurrenceContainerType;
            }
            return base.GetContainerType(item);
        }
    }
}
