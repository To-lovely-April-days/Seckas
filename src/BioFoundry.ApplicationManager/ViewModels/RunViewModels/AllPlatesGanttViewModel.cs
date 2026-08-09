using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Gantts;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls.GanttView;
using Telerik.Windows.Controls.Scheduling;

namespace BioFoundry.ApplicationManager.ViewModels
{
    [Export(typeof(IRuntimeDataView))]
    public class AllPlatesGanttViewModel : BindableBase, IRuntimeDataView
    {
        private DataTableDescription SelectedTable;

        private DateRange GanttVisibleRangePrivate = new DateRange(new DateTime(2012, 1, 1), new DateTime(2012, 5, 1));

        private TimeSpan PixelLengthPrivate = TimeSpan.FromSeconds(1.0);

        private RuntimeDataManager RuntimeDataManagerPrivate;

        private ObservableCollection<IGanttTask> AssaySchedulePrivate = new ObservableCollection<IGanttTask>();

        private GanttTask SelectedGanttItemPrivate;

        private GanttChart ViewPrivate;

        private int ZoomVisibilityValue = 1;

        private DateTime startTime;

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

        [Import]
        public ProgramManager ProgramManager { get; set; }

        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (RuntimeDataManagerPrivate == null)
                {
                    RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                }
                return RuntimeDataManagerPrivate;
            }
        }

        public ObservableCollection<IGanttTask> AssaySchedule
        {
            get
            {
                return AssaySchedulePrivate;
            }
            set
            {
               SetProperty(ref AssaySchedulePrivate, value);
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

        public XRelayCommand CancelPlate { get; set; }

        public XRelayCommand ZoomIn { get; private set; }

        public XRelayCommand ZoomOut { get; private set; }

        public object View => ViewPrivate;

        public string Name => "Gantt Chart (All Plates)";

        public AllPlatesGanttViewModel()
        {
            IMessagingService MessagingService = BootStrapper.GetInstance<IMessagingService>();
            MessagingService.Subscribe<ProgramClosedMessage>(delegate
            {
                if (AssaySchedule != null)
                {
                    AssaySchedule.Clear();
                }
            });
            startTime = Clock.Get().Now;
            GanttVisibleRange = new DateRange(startTime, startTime.AddHours(ZoomVisibilityValue));
            ViewPrivate = new GanttChart
            {
                DataContext = this
            };
            CancelPlate = new XRelayCommand(delegate
            {
                GanttPlateRecord ganttPlateRecord = null;
                GanttTask item = SelectedGanttItem;
                if (item is GanttPlateRecord)
                {
                    ganttPlateRecord = item as GanttPlateRecord;
                }
                else
                {
                    foreach (GanttTask item2 in AssaySchedule)
                    {
                        if (item2.Children.Any((IGanttTask c) => c == item))
                        {
                            ganttPlateRecord = item2 as GanttPlateRecord;
                        }
                    }
                }
                if (ganttPlateRecord != null && MessageBox.Show("Cancel plate '" + ganttPlateRecord.Title + "'? This will clear the barcode from any instruments and require that the plate be physically removed from the integration. It cannot be undone.", "Cancel Plate?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    string name = SelectedTable.Name;
                    RuntimeDataManager.UpdateRow(name, "Barcode", ganttPlateRecord.Title, "Canceled", "True");
                    ClearPlateFromDeck(ganttPlateRecord.Title);
                    MessagingService.SafePublish(new CancelPlateMessage(this, ganttPlateRecord.Title));
                    DataViewHelper.InvokeCancelPlateMessage(ProgramManager.CurrentProgram.Instruments.ToList(), ganttPlateRecord.Title);
                }
            }, () => SelectedGanttItem != null && (!ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused));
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
                if (ZoomVisibilityValue < 10)
                {
                    ZoomVisibilityValue++;
                    SetZoom(ZoomVisibilityValue);
                }
            });
        }

        private void SetZoom(int zoomValue)
        {
            if (!AssaySchedule.Any() || AssaySchedule.First() == null || AssaySchedule.Last() == null)
            {
                return;
            }
            IGanttTask first = AssaySchedule.FirstOrDefault((IGanttTask i) => i.Start != DateTime.MinValue && i.End != DateTime.MinValue && i.Start != DateTime.MaxValue && i.End != DateTime.MaxValue);
            if (first != null)
            {
                DateTime start = first.Start;
                IEnumerable<DateTime> source = from e in AssaySchedule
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
            TimeRulerLineCollection timeRulerLines = (View as GanttChart).ganttView.TimeRulerLines;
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

        public void ClearPlateFromDeck(string barcode)
        {
            bool flag = false;
            foreach (WorkcellProcess assay in ProgramManager.CurrentProgram.Assays)
            {
                foreach (InstrumentProcess allInstrumentSubProcess in assay.GetAllInstrumentSubProcesses())
                {
                    string variableName = allInstrumentSubProcess.GetNestVariableName();
                    VariableBase variableBase = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == variableName).FirstOrDefault();
                    if (variableBase == null)
                    {
                        flag = true;
                    }
                    else if (variableBase.BaseValue == barcode)
                    {
                        variableBase.BaseValue = string.Empty;
                    }
                }
            }
            string text = "Please remove plate '" + barcode + "' from the deck.";
            if (flag)
            {
                text = text + Environment.NewLine + "Some variables could not be verified; please ensure the barcode '" + barcode + "' has been erased from the instrument on which it was located (see Advanced Tab => Program Explorer => Variables, look for a variable named 'Plate On [Instrument]'";
            }
            MessageBox.Show(text, "Remove Plate");
        }

        public void UpdateSelectedTable(DataTableDescription dataTableDescription)
        {
            SelectedTable = dataTableDescription;
        }

        public void ClearAssaySchedule()
        {
            AssaySchedule.Clear();
        }

        public void Refresh()
        {
            if (SelectedTable == null)
            {
                return;
            }
            List<double> list = new List<double>();
            try
            {
                List<GanttTask> list2 = new List<GanttTask>();
                List<GanttTask> foundParents = new List<GanttTask>();
                List<GanttTask> foundChildren = new List<GanttTask>();
                WorkcellProcess workcellProcess = FindWorkcellProcessForTable(SelectedTable);
                if (workcellProcess == null)
                {
                    return;
                }
                Dictionary<string, Color> dictionary = new Dictionary<string, Color>();
                foreach (Instrument instrument in ProgramManager.CurrentProgram.Instruments)
                {
                    dictionary.Add(instrument.InstanceName, (instrument.ColorBrush as SolidColorBrush).Color);
                }
                IGanttTask[] array;
                foreach (PlateProcess item3 in workcellProcess.SubProcesses.Where((Process p) => p is PlateProcess).Cast<PlateProcess>())
                {
                    string tableName = RuntimeDataManager.CleanName(workcellProcess.Name + " " + item3.Name + " Runtime");
                    if (item3 == null || ProgramManager.CurrentProgram == null)
                    {
                        return;
                    }
                    List<InstrumentProcess> allInstrumentProcesses = item3.GetAllInstrumentProcesses();
                    List<string> list3 = (from c in RuntimeDataManager.GetColumnInfo(tableName).ToList()
                                          select c.Name).ToList();
                    foreach (string[] row in RuntimeDataManager.GetAllRows(tableName, list3.ToArray()).ToList())
                    {
                        if (row.Length < 1 || string.IsNullOrEmpty(row[0]))
                        {
                            continue;
                        }
                        GanttPlateRecord ganttPlateRecord = AssaySchedule.FirstOrDefault((IGanttTask s) => s.Title == row[0]) as GanttPlateRecord;
                        if (ganttPlateRecord == null)
                        {
                            ganttPlateRecord = new GanttPlateRecord();
                            ganttPlateRecord.Title = row[0];
                            list2.Add(ganttPlateRecord);
                        }
                        foundParents.Add(ganttPlateRecord);
                        foundChildren.Clear();
                        Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
                        int num = 0;
                        foreach (string item4 in list3)
                        {
                            dictionary2.Add(item4, row[num]);
                            num++;
                        }
                        foreach (string key in dictionary2.Keys)
                        {
                            if (!key.Trim().EndsWith("Start"))
                            {
                                continue;
                            }
                            InstrumentProcess instrumentProcess = RecoveryHelper.FindProcessFromColumn(key, allInstrumentProcesses);
                            if (instrumentProcess == null)
                            {
                                continue;
                            }
                            double num2 = instrumentProcess.ExecutionTimeSeconds + instrumentProcess.RobotGetTimeInSeconds + instrumentProcess.RobotPutTimeInSeconds;
                            string text = dictionary2[key];
                            if (string.IsNullOrWhiteSpace(text) || !Clock.Get().TryParse(text, out var time))
                            {
                                continue;
                            }
                            string rootWord = key.Trim().Substring(0, key.Trim().Length - "Start".Length);
                            string text2 = dictionary2.Keys.Where((string k) => k == rootWord + "End").FirstOrDefault();
                            string title = rootWord.Trim("_".ToCharArray());
                            GanttIndividualProcessRecord ganttIndividualProcessRecord = ganttPlateRecord.Children.FirstOrDefault((IGanttTask t) => t.Title == title) as GanttIndividualProcessRecord;
                            if (ganttIndividualProcessRecord == null)
                            {
                                ganttIndividualProcessRecord = new GanttIndividualProcessRecord(time, time.AddSeconds(1.0));
                                ganttIndividualProcessRecord.Title = title;
                                ganttPlateRecord.Children.Add(ganttIndividualProcessRecord);
                            }
                            else
                            {
                                ganttIndividualProcessRecord.Start = time;
                            }
                            foundChildren.Add(ganttIndividualProcessRecord);
                            Color color = dictionary[instrumentProcess.Instrument.InstanceName];
                            if (string.IsNullOrWhiteSpace(text2))
                            {
                                continue;
                            }
                            DateTime time2 = Clock.Get().Now;
                            if (!string.IsNullOrWhiteSpace(dictionary2[text2]) && Clock.Get().TryParse(dictionary2[text2], out time2))
                            {
                                if (time2 < time + TimeSpan.FromSeconds(1.0))
                                {
                                    time2 = time + TimeSpan.FromSeconds(1.0);
                                }
                                ganttIndividualProcessRecord.Background = new SolidColorBrush(color);
                                if (ganttIndividualProcessRecord.End != time2)
                                {
                                    ganttIndividualProcessRecord.End = time2;
                                }
                            }
                            else if (ProgramManager.Engine.IsOperating)
                            {
                                if (num2 <= 0.0)
                                {
                                    num2 = 1.0;
                                }
                                if (Clock.Get().Now > ganttIndividualProcessRecord.Start + TimeSpan.FromSeconds(num2))
                                {
                                    ganttIndividualProcessRecord.End = Clock.Get().Now;
                                    double num3 = num2 / (Clock.Get().Now - ganttIndividualProcessRecord.Start).TotalSeconds;
                                    if (num3 > 1.0)
                                    {
                                        num3 = 1.0;
                                    }
                                    LinearGradientBrush linearGradientBrush = new LinearGradientBrush();
                                    linearGradientBrush.StartPoint = new Point(0.0, 0.5);
                                    linearGradientBrush.EndPoint = new Point(1.0, 0.5);
                                    linearGradientBrush.GradientStops.Add(new GradientStop(color, 0.0));
                                    linearGradientBrush.GradientStops.Add(new GradientStop(color, num3));
                                    linearGradientBrush.GradientStops.Add(new GradientStop(Colors.LightGray, 1.0));
                                    ganttIndividualProcessRecord.Background = linearGradientBrush;
                                    continue;
                                }
                                ganttIndividualProcessRecord.End = ganttIndividualProcessRecord.Start + TimeSpan.FromSeconds(num2);
                                double num4 = (Clock.Get().Now - ganttIndividualProcessRecord.Start).TotalSeconds / num2;
                                if (num4 > 1.0)
                                {
                                    num4 = 1.0;
                                }
                                LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush();
                                linearGradientBrush2.StartPoint = new Point(0.0, 0.5);
                                linearGradientBrush2.EndPoint = new Point(1.0, 0.5);
                                linearGradientBrush2.GradientStops.Add(new GradientStop(color, 0.0));
                                linearGradientBrush2.GradientStops.Add(new GradientStop(color, num4));
                                linearGradientBrush2.GradientStops.Add(new GradientStop(Colors.LightGray, num4));
                                linearGradientBrush2.GradientStops.Add(new GradientStop(Colors.LightGray, 1.0));
                                ganttIndividualProcessRecord.Background = linearGradientBrush2;
                            }
                            else
                            {
                                ganttIndividualProcessRecord.End = ganttIndividualProcessRecord.Start + TimeSpan.FromSeconds(num2);
                                ganttIndividualProcessRecord.Background = new SolidColorBrush(Colors.Red);
                            }
                        }
                        array = ganttPlateRecord.Children.Where((IGanttTask c) => !foundChildren.Contains(c)).ToArray();
                        foreach (IGanttTask item in array)
                        {
                            ganttPlateRecord.Children.Remove(item);
                        }
                        if (ganttPlateRecord.Children.Count > 0)
                        {
                            if (ganttPlateRecord.Start != ganttPlateRecord.Children[0].Start)
                            {
                                ganttPlateRecord.Start = ganttPlateRecord.Children[0].Start;
                            }
                            if (ganttPlateRecord.End != ganttPlateRecord.Children[0].End)
                            {
                                ganttPlateRecord.End = ganttPlateRecord.Children[0].End;
                            }
                        }
                        foreach (IGanttTask child in ganttPlateRecord.Children)
                        {
                            if (child.Start < ganttPlateRecord.Start)
                            {
                                ganttPlateRecord.Start = child.Start;
                            }
                            if (child.End > ganttPlateRecord.End)
                            {
                                ganttPlateRecord.End = child.End;
                            }
                        }
                        list.Add((ganttPlateRecord.End - ganttPlateRecord.Start).TotalSeconds);
                    }
                }
                array = AssaySchedule.Where((IGanttTask c) => !foundParents.Contains(c)).ToArray();
                foreach (IGanttTask item2 in array)
                {
                    AssaySchedule.Remove(item2);
                }
                foreach (GanttTask item5 in list2)
                {
                    AssaySchedule.Add(item5);
                }
                SetZoom(ZoomVisibilityValue);
            }
            catch (Exception ex)
            {
                Log.WriteLine("Gantt Chart - Error updating: " + ex.Message);
            }
        }

        private bool PlateProcessMatchesTableName(WorkcellProcess assay, PlateProcess plateProcessToMatch, DataTableDescription table)
        {
            if (table == null)
            {
                throw new InvalidOperationException("Could not match plate process to table as selected table was null");
            }
            string text = RuntimeDataManager.CleanName(assay.Name + " " + plateProcessToMatch.Name + " Runtime");
            if (table.Name == text)
            {
                return true;
            }
            return false;
        }

        private PlateProcess FindPlateProcessFromSelectedTable()
        {
            return FindPlateProcessFromTable(SelectedTable);
        }

        private PlateProcess FindPlateProcessFromTable(DataTableDescription datatable)
        {
            if (datatable == null)
            {
                throw new InvalidOperationException("Could not match plate process to table as selected table was null");
            }
            foreach (WorkcellProcess assay in ProgramManager.CurrentProgram.Assays)
            {
                if (PlateProcessMatchesTableName(assay, assay.StartupProcess, datatable))
                {
                    return assay.StartupProcess;
                }
                if (PlateProcessMatchesTableName(assay, assay.ShutdownProcess, datatable))
                {
                    return assay.ShutdownProcess;
                }
                foreach (Process subProcess in assay.SubProcesses)
                {
                    if (subProcess is PlateProcess && PlateProcessMatchesTableName(assay, subProcess as PlateProcess, datatable))
                    {
                        return subProcess as PlateProcess;
                    }
                }
            }
            return null;
        }

        private WorkcellProcess FindWorkcellProcessForTable(DataTableDescription datatable)
        {
            if (datatable == null)
            {
                throw new InvalidOperationException("Could not match workcell process to table as selected table was null");
            }
            foreach (WorkcellProcess assay in ProgramManager.CurrentProgram.Assays)
            {
                if (PlateProcessMatchesTableName(assay, assay.StartupProcess, datatable))
                {
                    return assay;
                }
                if (PlateProcessMatchesTableName(assay, assay.ShutdownProcess, datatable))
                {
                    return assay;
                }
                foreach (Process subProcess in assay.SubProcesses)
                {
                    if (subProcess is PlateProcess && PlateProcessMatchesTableName(assay, subProcess as PlateProcess, datatable))
                    {
                        return assay;
                    }
                }
            }
            return null;
        }
    }
}
