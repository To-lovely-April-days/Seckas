using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Gantts;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Views;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Telerik.Windows.Controls.GanttView;
using Telerik.Windows.Controls.Scheduling;

namespace BioFoundry.ApplicationManager.ViewModels
{
    [Export(typeof(IRuntimeDataView))]
    public class InstrumentUtilizationViewModel : BindableBase, IRuntimeDataView, IPartImportsSatisfiedNotification
    {
        [Import]
        private InstrumentUtilizationManager InstrumentUtilizationManager;

        private ObservableCollection<IGanttTask> EventDataPrivate = new ObservableCollection<IGanttTask>();

        private Dictionary<string, RecurrenceTask> InstrumentRecurrences = new Dictionary<string, RecurrenceTask>();

        private ITimeLineVisualizationBehavior timeLineRecurrenceBehavior = new TimeLineRecurrenceBehavior();

        private DateRange GanttVisibleRangePrivate = new DateRange(new DateTime(2012, 1, 1), new DateTime(2012, 5, 1));

        private TimeSpan PixelLengthPrivate = TimeSpan.FromSeconds(1.0);

        private GanttTask SelectedGanttItemPrivate;

        private ObservableCollection<UtilizationRecord> UtilizationRecordsPrivate = new ObservableCollection<UtilizationRecord>();

        private string GanttMessagePrivate;

        private int ZoomVisibilityValue = 1;

        private object BrushLock = new object();

        private Dictionary<string, Brush> InstrumentBushLookup = new Dictionary<string, Brush>();

        private ProgramManager ProgramManager => BootStrapCache.ProgramManager;

        private RuntimeDataManager RuntimeDataManager => BootStrapCache.RuntimeDataManager;

        public ObservableCollection<IGanttTask> EventData
        {
            get
            {
                return EventDataPrivate;
            }
            set
            {
                SetProperty(ref EventDataPrivate, value);
            }
        }

        public ITimeLineVisualizationBehavior TimeLineRecurrenceBehavior
        {
            get
            {
                return timeLineRecurrenceBehavior;
            }
            set
            {
              SetProperty(ref timeLineRecurrenceBehavior, value);
            }
        }

        public DateRange GanttVisibleRange
        {
            get
            {
                return GanttVisibleRangePrivate;
            }
            set
            {
               SetProperty(ref GanttVisibleRangePrivate, value);
            }
        }

        public TimeSpan PixelLength
        {
            get
            {
                return PixelLengthPrivate;
            }
            set
            {
             SetProperty(ref PixelLengthPrivate, value);
            }
        }

        public GanttTask SelectedGanttItem
        {
            get
            {
                return SelectedGanttItemPrivate;
            }
            set
            {
               SetProperty(ref SelectedGanttItemPrivate, value);
            }
        }

        public XRelayCommand ZoomIn { get; private set; }

        public XRelayCommand ZoomOut { get; private set; }

        public ObservableCollection<UtilizationRecord> UtilizationRecords
        {
            get
            {
                return UtilizationRecordsPrivate;
            }
            set
            {
               SetProperty(ref UtilizationRecordsPrivate, value);
            }
        }

        public string GanttMessage
        {
            get
            {
                return GanttMessagePrivate;
            }
            set
            {
               SetProperty(ref GanttMessagePrivate, value);
            }
        }

        public string Name { get; set; }

        public object View { get; set; }

        public InstrumentUtilizationViewModel()
        {
            View = new InstrumentUtilizationView
            {
                DataContext = this
            };
            Name = "Instrument Utilization";
            ZoomOut = new XRelayCommand(delegate
            {
                if (ZoomVisibilityValue > 1)
                {
                    ZoomVisibilityValue--;
                    SetZoom(ZoomVisibilityValue);
                }
            });
            ZoomIn = new XRelayCommand(delegate
            {
                if (ZoomVisibilityValue < 15)
                {
                    ZoomVisibilityValue++;
                    SetZoom(ZoomVisibilityValue);
                }
            });
        }

        public void ClearAssaySchedule()
        {
        }

        private void RebuildInstrumentColorLookup()
        {
            lock (BrushLock)
            {
                Dictionary<string, Brush> dictionary = new Dictionary<string, Brush>();
                foreach (Instrument instrument in ProgramManager.CurrentProgram.Instruments)
                {
                    dictionary.Add(instrument.InstanceName, instrument.ColorBrush);
                }
                InstrumentBushLookup = dictionary;
            }
        }

        public void Refresh()
        {
            if (ProgramManager.CurrentProgram == null)
            {
                return;
            }
            new List<double>();
            try
            {
                EventData.Clear();
                InstrumentRecurrences.Clear();
                IEnumerable<InstrumentUtilizationRecord> records = InstrumentUtilizationManager.GetRecords();
                Dictionary<string, Brush> dictionary = null;
                lock (BrushLock)
                {
                    dictionary = InstrumentBushLookup;
                }
                foreach (string instrument in ProgramManager.CurrentProgram.Instruments.Select((Instrument i) => i.InstanceName))
                {
                    double timeInMinutes = records.Where((InstrumentUtilizationRecord r) => r.InstrumentInstance == instrument).Sum((InstrumentUtilizationRecord r) => (r.End - r.Start).TotalMinutes);
                    UtilizationRecord utilizationRecord = UtilizationRecords.FirstOrDefault((UtilizationRecord r) => r.Instrument == instrument);
                    if (utilizationRecord == null)
                    {
                        if (!dictionary.ContainsKey(instrument))
                        {
                            RebuildInstrumentColorLookup();
                            lock (BrushLock)
                            {
                                dictionary = InstrumentBushLookup;
                            }
                        }
                        utilizationRecord = new UtilizationRecord
                        {
                            Instrument = instrument,
                            TimeInMinutes = timeInMinutes,
                            Color = dictionary[instrument]
                        };
                        UtilizationRecords.Add(utilizationRecord);
                    }
                    else
                    {
                        utilizationRecord.TimeInMinutes = timeInMinutes;
                    }
                }
                int orDefault = ProgramManager.GlobalConfigurationManager.GetOrDefault("MaxEventsOnUtilizationGanttChart", 500);
                int num = records.Count();
                foreach (InstrumentUtilizationRecord item in records.Skip(Math.Max(0, records.Count() - orDefault)))
                {
                    DateTime start = item.Start;
                    DateTime end = item.End;
                    if (end - start < TimeSpan.FromSeconds(2.0))
                    {
                        end = start + TimeSpan.FromSeconds(3.0);
                    }
                    string instrumentInstance = item.InstrumentInstance;
                    if (!InstrumentRecurrences.ContainsKey(instrumentInstance))
                    {
                        InstrumentRecurrences.Add(instrumentInstance, new RecurrenceTask(start, end, instrumentInstance)
                        {
                            Background = dictionary[instrumentInstance]
                        });
                        EventData.Add(InstrumentRecurrences[instrumentInstance]);
                    }
                    if (!InstrumentRecurrences[instrumentInstance].Recurrences.Any((GanttTask t) => t.Start == start && t.End == end))
                    {
                        if (InstrumentRecurrences[instrumentInstance].End < end)
                        {
                            InstrumentRecurrences[instrumentInstance].End = end;
                        }
                        InstrumentRecurrences[instrumentInstance].Recurrences.Add(new GanttTaskWithBackground(start, end, $"{instrumentInstance} {item.Start}-{item.End}")
                        {
                            Background = dictionary[instrumentInstance]
                        });
                    }
                }
                SetZoom(ZoomVisibilityValue);
                if (orDefault < num)
                {
                    GanttMessage = "Showing " + orDefault + " of " + num + " utilization events";
                }
                else
                {
                    GanttMessage = num + " utilization events";
                }
            }
            catch (Exception ex)
            {
                Log.LogException(ex, "Gantt Chart - Error updating: " + ex.Message);
            }
        }

        private void SetZoom(int zoomValue)
        {
            if (!EventData.Any() || EventData.First() == null || EventData.Last() == null)
            {
                return;
            }
            IGanttTask first = EventData.FirstOrDefault((IGanttTask i) => i.Start != DateTime.MinValue && i.End != DateTime.MinValue && i.Start != DateTime.MaxValue && i.End != DateTime.MaxValue);
            if (first != null)
            {
                DateTime start = first.Start;
                IEnumerable<DateTime> source = from e in EventData
                                               where e != null && e.End > first.Start && e.End != DateTime.MaxValue
                                               select e.End;
                if (source.Any())
                {
                    TimeSpan timeSpan = source.Max() - start;
                    DateRange dateRange = new DateRange(start, start + TimeSpan.FromSeconds(timeSpan.TotalSeconds) + TimeSpan.FromMinutes(5.0));
                    SetTickIntervals(dateRange);
                    GanttVisibleRange = dateRange;
                    PixelLength = TimeSpan.FromTicks(TimeSpan.FromSeconds(TimeSpan.FromSeconds(1.0).TotalSeconds * ((timeSpan.TotalMinutes / 8.0 > 1.0) ? (timeSpan.TotalMinutes / 8.0) : 1.0)).Ticks / zoomValue);
                }
            }
        }

        public void SetTickIntervals(DateRange range)
        {
            TimeSpan timeSpan = range.End - range.Start;
            TimeRulerLineCollection timeRulerLines = (View as InstrumentUtilizationView).ganttView.TimeRulerLines;
            if (timeRulerLines != null && timeRulerLines.Count > 2)
            {
                if (timeSpan > TimeSpan.FromDays(30.0))
                {
                    (timeRulerLines[0].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.OneMonth;
                    (timeRulerLines[1].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.OneWeek;
                    (timeRulerLines[2].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.OneDay;
                }
                else if (timeSpan > TimeSpan.FromDays(7.0))
                {
                    (timeRulerLines[0].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.OneWeek;
                    (timeRulerLines[1].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.OneDay;
                    (timeRulerLines[2].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.SixHours;
                }
                else if (timeSpan > TimeSpan.FromDays(3.0))
                {
                    (timeRulerLines[0].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.OneDay;
                    (timeRulerLines[1].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.TwelveHours;
                    (timeRulerLines[2].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.ThreeHours;
                }
                else if (timeSpan > TimeSpan.FromDays(1.0))
                {
                    (timeRulerLines[0].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.OneDay;
                    (timeRulerLines[1].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.SixHours;
                    (timeRulerLines[2].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.OneHour;
                }
                else if (timeSpan > TimeSpan.FromHours(8.0))
                {
                    (timeRulerLines[0].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.SixHours;
                    (timeRulerLines[1].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.TwoHours;
                    (timeRulerLines[2].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.FifteenMinutes;
                }
                else
                {
                    (timeRulerLines[0].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.OneHour;
                    (timeRulerLines[1].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.TenMinutes;
                    (timeRulerLines[2].Intervals[0] as TickInterval).Interval = TimeRulerTickInterval.OneMinute;
                }
            }
        }

        public void UpdateSelectedTable(DataTableDescription dataTableDescription)
        {
        }

        public void OnImportsSatisfied()
        {
            BootStrapCache.MessagingService.Subscribe<ProgramRunMessage>(delegate
            {
                UIHelper.RunOnGuiThread(delegate
                {
                    RebuildInstrumentColorLookup();
                    UtilizationRecords.Clear();
                    EventData.Clear();
                });
            });
        }
    }
}
