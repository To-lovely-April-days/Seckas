using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls.GanttView;
using Telerik.Windows.Controls.Scheduling;
using Telerik.Windows.Controls;
using Telerik.Windows.Core;

namespace BioFoundry.ApplicationManager.Gantts
{
    public class TimeLineRecurrenceBehavior : DefaultGanttTimeLineVisualizationBehavior
    {
        protected override IEnumerable<IEventInfo> GetEventInfos(TimeLineVisualizationState state, HierarchicalItem hierarchicalItem)
        {
            if (hierarchicalItem.SourceItem is RecurrenceTask)
            {
                if (!hierarchicalItem.IsExpanded)
                {
                    return GetAllChildren(state, hierarchicalItem.Index, hierarchicalItem);
                }
                return Enumerable.Empty<IEventInfo>();
            }
            return GetTasks(state, hierarchicalItem);
        }

        private IEnumerable<IEventInfo> GetTasks(TimeLineVisualizationState state, HierarchicalItem hierarchicalItem)
        {
            foreach (IEventInfo eventInfo in base.GetEventInfos(state, hierarchicalItem))
            {
                yield return eventInfo;
            }
        }

        private IEnumerable<IEventInfo> GetAllChildren(TimeLineVisualizationState state, int index, HierarchicalItem hierarchicalItem)
        {
            RecurrenceTask recurrenceTask = hierarchicalItem.SourceItem as RecurrenceTask;
            if (recurrenceTask == null)
            {
                yield break;
            }
            foreach (GanttTask recurrence in recurrenceTask.Recurrences)
            {
                IDateRange dateRange = state.Rounder.Round(new DateRange(recurrence.Start, recurrence.End));
                Range<long> timeRange = new Range<long>(dateRange.Start.Ticks, dateRange.End.Ticks);
                yield return new TimeLineRecurrenceEventInfo(timeRange, hierarchicalItem.Index)
                {
                    OriginalEvent = recurrence
                };
            }
        }
    }
}
