using ScheduleLib.GanttChart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public class CalendarGanttChartViewHelper : GanttChartViewHelper
    {
        private static ViewParam[] defaultCalendarGanttChartViewParams = new ViewParam[7]
        {
            new ViewParam
            {
                SpanInHours = 6,
                PanInHours = 1,
                GridLinesSpanInHours = 1
            },
            new ViewParam
            {
                SpanInHours = 12,
                PanInHours = 2,
                GridLinesSpanInHours = 1
            },
            new ViewParam
            {
                SpanInHours = 12,
                PanInHours = 6,
                GridLinesSpanInHours = 1
            },
            new ViewParam
            {
                SpanInHours = 12,
                PanInHours = 12,
                GridLinesSpanInHours = 1
            },
            new ViewParam
            {
                SpanInHours = 24,
                PanInHours = 6,
                GridLinesSpanInHours = 1
            },
            new ViewParam
            {
                SpanInHours = 48,
                PanInHours = 12,
                GridLinesSpanInHours = 1
            },
            new ViewParam
            {
                SpanInHours = 168,
                PanInHours = 24,
                GridLinesSpanInHours = 12
            }
        };

        public CalendarGanttChartViewHelper(IGanttChart ganttChart, ViewParam[] calendarGanttChartViewParams)
            : base(ganttChart, (calendarGanttChartViewParams == null) ? defaultCalendarGanttChartViewParams : calendarGanttChartViewParams)
        {
        }

        public void UpdateViewIndex(int viewIndex)
        {
            UpdateFromIndexOrTime(viewIndex, 0, base.CurrentStart, base.CurrentSpan);
        }

        public void UpdateViewIndex(int viewIndex, int panDirection)
        {
            UpdateFromIndexOrTime(viewIndex, panDirection, base.CurrentStart, base.CurrentSpan);
        }

        protected override void UpdateFromIndexOrTime(int viewIndex, int panDirection, DateTime start, TimeSpan span)
        {
            bool flag = (from r in _ganttChart.GetAllRows()
                         where r.HasTasks
                         select r).Any();
            if (base.CalendarGanttChartViewParams == null || !base.CalendarGanttChartViewParams.Any() || !flag)
            {
                return;
            }
            if (viewIndex < 0 || viewIndex > base.CalendarGanttChartViewParams.Length - 1)
            {
                viewIndex = base.ViewIndex;
            }
            DateTime earliestTaskStartTime = _ganttChart.EarliestTaskStartTime;
            DateTime latestTaskEndTime = _ganttChart.LatestTaskEndTime;
            _ = _ganttChart.LatestTaskEndTime - _ganttChart.EarliestTaskStartTime;
            if (start < earliestTaskStartTime)
            {
                start = earliestTaskStartTime;
            }
            bool flag2 = false;
            double num = ((base.CalendarGanttChartViewParams[viewIndex].PanInHours > 24) ? 24 : base.CalendarGanttChartViewParams[viewIndex].PanInHours);
            int num2 = (int)((double)start.Hour / num);
            DateTime dateTime = new DateTime(start.Year, start.Month, start.Day, (int)((double)num2 * num), 0, 0);
            span = base.CurrentSpan;
            if (panDirection != 0)
            {
                int num3 = ((panDirection > 0) ? 1 : (-1));
                start = base.CurrentStart + TimeSpan.FromHours(base.CalendarGanttChartViewParams[viewIndex].PanInHours * num3);
                flag2 = true;
            }
            else
            {
                if (viewIndex != base.ViewIndex)
                {
                    start = base.CurrentStart;
                    span = TimeSpan.FromHours(base.CalendarGanttChartViewParams[viewIndex].SpanInHours);
                    flag2 = true;
                }
                if (dateTime != base.CurrentStart)
                {
                    start = dateTime;
                    flag2 = true;
                }
            }
            if (!flag2)
            {
                return;
            }
            base.CurrentStart = start;
            base.CurrentSpan = span;
            base.ViewIndex = viewIndex;
            _backwardToStartCanExecute = flag && earliestTaskStartTime < base.CurrentStart;
            _backwardsCanExecute = flag && earliestTaskStartTime < base.CurrentStart;
            _forwardCanExecute = flag && latestTaskEndTime > base.CurrentStart + base.CurrentSpan;
            _forwardToEndCanExecute = flag && latestTaskEndTime > base.CurrentStart + base.CurrentSpan;
            _zoomInCanExecute = flag && base.ViewIndex > 0;
            _zoommOutCanExecute = flag && base.ViewIndex < base.CalendarGanttChartViewParams.Length - 1;
            _zoomFullCanExecute = false;
            if (!string.IsNullOrEmpty(base.CalendarGanttChartViewParams[base.ViewIndex].DateFormat))
            {
                _ganttChart.SetDateTimeFormater((DateTime o) => o.ToString(base.CalendarGanttChartViewParams[base.ViewIndex].DateFormat));
            }
            _ganttChart.SetGridLinesTimeline(base.CalendarGanttChartViewParams[base.ViewIndex].GridLinesSpanInHours * 60 * 60);
            _ganttChart.SetChartStartAndSpan(base.CurrentStart, base.CurrentSpan);
        }

        public int BestSpanParamFitIndex(TimeSpan timespan)
        {
            for (int i = 0; i < base.CalendarGanttChartViewParams.Length; i++)
            {
                if (TimeSpan.FromHours(base.CalendarGanttChartViewParams[i].SpanInHours) >= timespan)
                {
                    return i;
                }
            }
            return base.CalendarGanttChartViewParams.Length - 1;
        }
    }
}
