using ScheduleLib.GanttChart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public class ScheduleGanttChartViewHelper : GanttChartViewHelper
    {
        private TimeSpan DivBy2(TimeSpan timeSpan)
        {
            return TimeSpan.FromTicks(timeSpan.Ticks / 2);
        }

        public ScheduleGanttChartViewHelper(IGanttChart ganttChart)
            : base(ganttChart, null)
        {
            base.MinimumSpan = TimeSpan.FromMinutes(1.0);
            base.ZoomFactor = 2.0;
        }

        public void UpdateStartAndSpan(DateTime chartStart, TimeSpan span)
        {
            UpdateFromIndexOrTime(0, 0, chartStart, span);
        }

        protected override void UpdateFromIndexOrTime(int viewIndex, int foo, DateTime start, TimeSpan span)
        {
            TimeSpan timeSpan = _ganttChart.LatestTaskEndTime - _ganttChart.EarliestTaskStartTime;
            DateTime dateTime = ((base.MinimumSpan < timeSpan) ? _ganttChart.LatestTaskEndTime : (_ganttChart.EarliestTaskStartTime + base.MinimumSpan));
            TimeSpan timeSpan2 = dateTime - _ganttChart.EarliestTaskStartTime;
            if (span < base.MinimumSpan)
            {
                span = base.MinimumSpan;
            }
            else if (span > timeSpan2)
            {
                span = timeSpan2;
            }
            if (start < _ganttChart.EarliestTaskStartTime)
            {
                start = _ganttChart.EarliestTaskStartTime;
            }
            else if (start > dateTime - span)
            {
                start = dateTime - span;
            }
            base.CurrentStart = start;
            base.CurrentSpan = span;
            bool flag = (from r in _ganttChart.GetAllRows()
                         where r.HasTasks
                         select r).Any();
            _backwardToStartCanExecute = flag && base.CurrentStart > _ganttChart.EarliestTaskStartTime;
            _backwardsCanExecute = flag && base.CurrentStart > _ganttChart.EarliestTaskStartTime;
            _forwardCanExecute = flag && base.CurrentStart + base.CurrentSpan < dateTime;
            _forwardToEndCanExecute = flag && base.CurrentStart + base.CurrentSpan < dateTime;
            _zoomInCanExecute = flag && base.CurrentSpan > base.MinimumSpan;
            _zoommOutCanExecute = flag && base.CurrentSpan < timeSpan2;
            _zoomFullCanExecute = flag && base.CurrentSpan < timeSpan2;
            _ganttChart.SetChartStartAndSpan(base.CurrentStart, base.CurrentSpan);
        }
    }
}
