using ScheduleLib.GanttChart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public abstract class GanttChartViewHelper
    {
        public class ViewParam
        {
            public string DateFormat { get; set; }

            public string GridLinesDateFormat { get; set; }

            public string SubTitle { get; set; }

            public int GridLinesSpanInHours { get; set; } = 1;


            public int SpanInHours { get; set; }

            public int PanInHours { get; set; }
        }

        protected IGanttChart _ganttChart;

        protected bool _backwardToStartCanExecute;

        protected bool _backwardsCanExecute;

        protected bool _forwardCanExecute;

        protected bool _forwardToEndCanExecute;

        protected bool _zoomInCanExecute;

        protected bool _zoommOutCanExecute;

        protected bool _zoomFullCanExecute;

        public DateTime CurrentStart { get; protected set; }

        public TimeSpan CurrentSpan { get; protected set; }

        public TimeSpan MinimumSpan { get; protected set; }

        public double ZoomFactor { get; protected set; }

        public int ViewIndex { get; protected set; }

        public ViewParam[] CalendarGanttChartViewParams { get; protected set; }

        protected GanttChartViewHelper(IGanttChart ganttChart, ViewParam[] calendarGanttChartViewParams)
        {
            _ganttChart = ganttChart;
            CalendarGanttChartViewParams = calendarGanttChartViewParams?.OrderBy((ViewParam s) => s.SpanInHours).ToArray();
            _ganttChart.SetDelegateCommandBackwardToStart(GanttChartBackwardToStart, (object o) => _backwardToStartCanExecute);
            _ganttChart.SetDelegateCommandBackwards(GanttChartBackwards, (object o) => _backwardsCanExecute);
            _ganttChart.SetDelegateCommandForward(GanttChartForward, (object o) => _forwardCanExecute);
            _ganttChart.SetDelegateCommandForwardToEnd(GanttChartForwardToEnd, (object o) => _forwardToEndCanExecute);
            _ganttChart.SetDelegateCommandZoomIn(GanttChartZoomIn, (object o) => _zoomInCanExecute);
            _ganttChart.SetDelegateCommandZoommOut(GanttChartZoommOut, (object o) => _zoommOutCanExecute);
            _ganttChart.SetDelegateCommandZoomFull(GanttChartZoomFull, (object o) => _zoomFullCanExecute);
        }

        protected abstract void UpdateFromIndexOrTime(int viewIndex, int panDirection, DateTime chartStart, TimeSpan span);

        protected virtual void SetGanttChartCalendarViewCurrent()
        {
            UpdateFromIndexOrTime(ViewIndex, 0, CurrentStart, CurrentSpan);
        }

        protected virtual void GanttChartBackwardToStart(object o)
        {
            UpdateFromIndexOrTime(ViewIndex, 0, _ganttChart.EarliestTaskStartTime, CurrentSpan);
        }

        protected virtual void GanttChartBackwards(object o)
        {
            TimeSpan timeSpan = TimeSpan.FromTicks(CurrentSpan.Ticks / 2);
            UpdateFromIndexOrTime(ViewIndex, -1, CurrentStart - timeSpan, CurrentSpan);
        }

        protected virtual void GanttChartForward(object o)
        {
            TimeSpan timeSpan = TimeSpan.FromTicks(CurrentSpan.Ticks / 2);
            UpdateFromIndexOrTime(ViewIndex, 1, CurrentStart + timeSpan, CurrentSpan);
        }

        protected virtual void GanttChartForwardToEnd(object o)
        {
            UpdateFromIndexOrTime(ViewIndex, 0, _ganttChart.LatestTaskEndTime - CurrentSpan, CurrentSpan);
        }

        protected virtual void GanttChartZoomIn(object o)
        {
            TimeSpan timeSpan = ((ZoomFactor <= 1.0) ? (_ganttChart.LatestTaskEndTime - _ganttChart.EarliestTaskStartTime) : TimeSpan.FromTicks((long)((double)CurrentSpan.Ticks / ZoomFactor)));
            TimeSpan timeSpan2 = TimeSpan.FromTicks((long)((double)(CurrentSpan - timeSpan).Ticks / 2.0));
            UpdateFromIndexOrTime(ViewIndex - 1, 0, CurrentStart + timeSpan2, timeSpan);
        }

        protected virtual void GanttChartZoommOut(object o)
        {
            TimeSpan timeSpan = ((ZoomFactor <= 1.0) ? (_ganttChart.LatestTaskEndTime - _ganttChart.EarliestTaskStartTime) : TimeSpan.FromTicks((long)((double)CurrentSpan.Ticks * ZoomFactor)));
            TimeSpan timeSpan2 = TimeSpan.FromTicks((long)((double)(timeSpan - CurrentSpan).Ticks / 2.0));
            UpdateFromIndexOrTime(ViewIndex + 1, 0, CurrentStart - timeSpan2, timeSpan);
        }

        protected virtual void GanttChartZoomFull(object o)
        {
            int viewIndex = ((CalendarGanttChartViewParams != null) ? (CalendarGanttChartViewParams.Length - 1) : 0);
            UpdateFromIndexOrTime(viewIndex, 0, _ganttChart.EarliestTaskStartTime, _ganttChart.LatestTaskEndTime - _ganttChart.EarliestTaskStartTime);
        }
    }
}
