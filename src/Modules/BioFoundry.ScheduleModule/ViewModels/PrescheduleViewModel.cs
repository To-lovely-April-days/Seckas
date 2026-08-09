using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Scheduling;
using BioFoundry.ApplicationManager;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using Prism.Mvvm;
using BioFoundry.ApplicationManager.Converts;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.ViewModels.ScheduleViewModels;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.ApplicationManager.Views;
using System.Windows;
using ScheduleLib;
using ScheduleLib.GanttChart;
using Prism.Regions;

namespace BioFoundry.ScheduleModule.ViewModels
{
    public class PrescheduleViewModel : SchedulePluginBaseVM,  INavigationAware
    {
        private PreScheduleIAssayDataVM _preScheduleIAssayDataVM;

        protected bool TRACE = true;

        private object _scheduleJobDataDataContext;

        private bool _scheduleNewJobVisibility;

        private JobData _currentSchedulingJobData;

        public XRelayCommand EditParameters { get; private set; }

        public XRelayCommand Postpone { get; private set; }

        public XRelayCommand Refresh { get; private set; }

        public XRelayCommand StartScheduling { get; private set; }

        public Visibility CommandsVisibility => Visibility.Hidden;

        public object ScheduleJobDataDataContext
        {
            get
            {
                return _scheduleJobDataDataContext;
            }
            set
            {
                SetProperty(ref _scheduleJobDataDataContext, value);
            }
        }

        public bool ScheduleNewJobVisibility
        {
            get
            {
                return _scheduleNewJobVisibility;
            }
            set
            {
                SetProperty(ref _scheduleNewJobVisibility, value);
            }
        }
 
        protected override void OnSelectedPlateProcessChanged()
        {
        }
 
        protected override void OnDataTableModified()
        {
        }

       

        protected override void OnSelectedCalendarEventChanged()
        {
            base.OnSelectedCalendarEventChanged();
        }

        protected override void CalendarCtrl_OnMakespanRightClick(object sender, MakespanEventArgs e)
        {
            base.CalendarCtrl_OnMakespanRightClick(sender, e);
        }

        protected override void CalendarCtrl_OnMakespanDoubleClick(object sender, MakespanEventArgs e)
        {
            base.CalendarCtrl_OnMakespanDoubleClick(sender, e);
        }

        protected override void CalendarCtrl_OnScheduleDoubleClick(object sender, DateTime e)
        {
            base.CalendarCtrl_OnScheduleDoubleClick(sender, e);
        }

        protected override void CalendarCtrl_OnEventRightClick(object sender, CalendarEventArgs e)
        {
            base.CalendarCtrl_OnEventRightClick(sender, e);
        }

        protected override void CalendarCtrl_OnMakespanLeftClick(object sender, MakespanEventArgs e)
        {
            base.CalendarCtrl_OnMakespanLeftClick(sender, e);
        }

        protected override void CalendarCtrl_OnEventDoubleClick(object sender, CalendarEventArgs e)
        {
            base.CalendarCtrl_OnEventDoubleClick(sender, e);
        }

        protected override void CalendarGanttChartCtrl_RowHeaderClickedEvent(object sender, RowHeaderClickedArgs e)
        {
            base.CalendarGanttChartCtrl_RowHeaderClickedEvent(sender, e);
        }

        protected override void CalendarGanttChartCtrl_MouseChartTimeUpdate(object sender, DateTime e)
        {
            base.CalendarGanttChartCtrl_MouseChartTimeUpdate(sender, e);
        }

        protected override void UpdateProcessErrors(List<PlateProcessProperties> differentTableNames, Dictionary<string, List<PlateProcessProperties>> duplicateTableNameOwners)
        {
        }

        public override void UpdateViewErrorsButton()
        {
            base.ShowProcessesErrorsVisibility = Visibility.Collapsed;
            base.ShowProcessesErrorsToolTip = "";
        }
        public PrescheduleViewModel()
            : base( "Default Schedule", "PS", useCalandar: true, useCalendarGanttChart: true, useScheduleGanttChart: false, usePlateProcessTemplate: false)
        {
            base.TabItems = new ObservableCollection<TabItem> { _defaultCalendarCtrl, _defaultCalendarGanttCtrl };
            base.SyncCalendarChartWithCalendar = true;
            AddCommandDelegates();
            SchedulePluginBaseVM.WorkcellProcessScheduleActions.Add(base.SchedulerIdCode, new WorkcellProcessScheduleAction
            {
                OnStartWorkcellProcess = null,
                GetJobDataGanttRows = SchedulePluginBaseVM.DefaultGetJobDataGanttRows
            });
            base.TraceDelegate = null;


            //todo:强制刷新
            Initialize(null); 
        }

        protected override void RefreshCommandEnables()
        {
            base.RefreshCommandEnables();
            SchedulePluginBaseVM.RunOnGuiThread(delegate
            {
                EditParameters.RaiseCanExecuteChanged();
                Postpone.RaiseCanExecuteChanged();
                Refresh.RaiseCanExecuteChanged();
                StartScheduling.RaiseCanExecuteChanged();
                base.CalendarEventPropertiesVisibility = ((base.CalendarSelectedEvent == null) ? Visibility.Collapsed : Visibility.Visible);
            });
        }

        private void AddCommandDelegates()
        {
            Postpone = new XRelayCommand(delegate
            {
                try
                {
                    IAssayData calendarSelectedEvent2 = base.CalendarSelectedEvent;
                    if (calendarSelectedEvent2 != null)
                    {
                        base.ScheduleDataTableAccess.SetStatus(calendarSelectedEvent2.RunId, AssayStatus.Postponed);
                    }
                }
                catch (Exception ex4)
                {
                    MessageBox.Show("Could not postpone run: " + ex4.Message);
                }
            }, delegate
            {
                if (!IsProgramLoaded())
                {
                    return false;
                }
                IAssayData assayData2 = SelectedIAssayData();
                return !base.IsSchedulingPanelEnabled && assayData2 != null && (base.ProgramManager.CurrentProgram.IsRunning || base.ProgramManager.CurrentProgram.IsPaused) && assayData2.Status == AssayStatus.Scheduled;
            });
            IEnumerable<string> runIdsValidForRunAfter = default(IEnumerable<string>);
            StartScheduling = new XRelayCommand(delegate
            {
                try
                {
                    if (base.SelectedWorkcellProcess != null)
                    {
                        if (base.ProgramManager.CurrentProgram.UseJobDataTable)
                        {
                            _currentSchedulingJobData = JobData.New(base.SelectedWorkcellProcess, base.SchedulerIdCode);
                            _currentSchedulingJobData.Duration = TimeSpan.FromMinutes(360.0);
                            IEnumerable<IAssayData> fromTable = base.ProgramManager.CurrentProgram.ScheduleDataTableManager.GetFromTable();
                            TimeSequence<TimeBlock> timeSequence = new TimeSequence<TimeBlock>();
                            foreach (IAssayData item in _currentSchedulingJobData.Assay.AllowSimultaneousExecution ? fromTable.Where((IAssayData w) => !w.Assay.AllowSimultaneousExecution || w.AssayName == _currentSchedulingJobData.AssayName) : fromTable)
                            {
                                timeSequence.OR(new TimeBlock
                                {
                                    Tag = item,
                                    Start = item.StartTime.Value,
                                    End = item.EndTime.Value
                                });
                            }
                            Dictionary<string, TimeBlock> dictionary = new Dictionary<string, TimeBlock>();
                            runIdsValidForRunAfter = SchedulePluginBaseVM.GetRunIdsValidForRunAfter(fromTable);
                            foreach (IAssayData item2 in fromTable.Where((IAssayData a) => runIdsValidForRunAfter.Contains(a.RunId)))
                            {
                                dictionary.Add(item2.RunId, new TimeBlock
                                {
                                    Tag = item2,
                                    Start = item2.StartTime.Value,
                                    End = item2.EndTime.Value
                                });
                            }
                            Dictionary<string, bool> scriptsAndScreens = base.ProgramManager.MarshalScriptsAndScreens(_currentSchedulingJobData);
                            List<string> list2 = new List<string>();
                            base.ProgramManager.InitParametersAndProcessAllOnScheduleScreensAndScripts(_currentSchedulingJobData, scriptsAndScreens, list2);
                            if (list2.Any())
                            {
                                MessageBoxEx.Show("There were errors running the on-schedule scripts and screens:\n" + string.Join("\n", list2.ToArray()), "Start Scheduling", showClipboard: true);
                                OnEndScheduling();
                            }
                            else
                            {
                                _preScheduleIAssayDataVM = new PreScheduleIAssayDataVM(dictionary, timeSequence, _currentSchedulingJobData, DateTime.Now, base.UpdateShadowCalendarEvents, OnAddToJobSchedule, OnEndScheduling);
                                ScheduleNewJobVisibility = true;
                                base.CalendarEventPropertiesVisibility = Visibility.Collapsed;
                                base.IsSchedulingPanelEnabled = true;
                                base.IsWorkcellAndProcessSelectionEnabled = false;
                                _preScheduleIAssayDataVM.LegacyVisibility = base.ProgramManager.CurrentProgram.UseJobDataTable;
                                ScheduleJobDataDataContext = _preScheduleIAssayDataVM;
                            }
                        }
                        else
                        {
                            LegacyNewAssayDataPrompt();
                        }
                    }
                }
                catch (Exception ex3)
                {
                    MessageBox.Show("Error trying to schedule workcell process: " + ex3.Message);
                }
            }, delegate
            {
                if (!IsProgramLoaded())
                {
                    return false;
                }
                GetSelectedPlateProcessProperties();
                return !base.IsSchedulingPanelEnabled && base.ProgramManager.CurrentProgram != null;
            });
            Refresh = new XRelayCommand(delegate
            {
                try
                {
                    if (base.ProgramManager.CurrentProgram != null)
                    {
                        RefreshCalendar();
                    }
                }
                catch (Exception ex2)
                {
                    Trace("Refresh exception: " + ex2.Message);
                }
            }, () => IsProgramLoaded() && !base.IsSchedulingPanelEnabled);
            string runId = default(string);
            EditParameters = new XRelayCommand(delegate
            {
                try
                {
                    if (base.CalendarSelectedEvent != null)
                    {
                        IAssayData calendarSelectedEvent = base.CalendarSelectedEvent;
                        if (calendarSelectedEvent == null)
                        {
                            MessageBox.Show("Failed to find the event that was selected in the calendar.");
                        }
                        runId = calendarSelectedEvent.RunId;
                        IAssayData assayData = base.ScheduleDataTableAccess.GetFromTable().FirstOrDefault((IAssayData data) => data.RunId == runId);
                        if (assayData == null)
                        {
                            MessageBox.Show("Failed to find runId '" + runId + "' that was selected in the calendar.");
                        }
                        Dictionary<string, bool> legacyOnScheduleScript = base.ProgramManager.GetLegacyOnScheduleScript(assayData);
                        List<string> list = new List<string>();
                        base.ProgramManager.InitParametersAndProcessAllOnScheduleScreensAndScripts(_currentSchedulingJobData, legacyOnScheduleScript, list);
                        if (list.Any())
                        {
                            MessageBoxEx.Show("There was an errors running the on-schedule script:\n" + string.Join("\n", list.ToArray()), "Start Scheduling", showClipboard: true);
                        }
                        else
                        {
                            base.ProgramManager.CurrentProgram.ScheduleDataTableManager.SetParameters(assayData.RunId, assayData.GetParametersAsString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error trying to edit parameters: " + ex.Message);
                }
            }, delegate
            {
                if (!IsProgramLoaded())
                {
                    return false;
                }
                return !base.IsSchedulingPanelEnabled && base.ProgramManager.CurrentProgram != null;
            });
        }

        private void OnAddToJobSchedule()
        {
            try
            {
                _currentSchedulingJobData.UserLabel = (_preScheduleIAssayDataVM != null) ? _preScheduleIAssayDataVM.UserLabel : _currentSchedulingJobData.RunId;
                (base.ScheduleDataTableAccess as JobDataTableManager).AddToDataTable(_currentSchedulingJobData);
                string text = (!string.IsNullOrEmpty(_currentSchedulingJobData.RunAfter)) ? ("Run after '" + _currentSchedulingJobData.RunAfter + "', ") : "";
                text = text + "Start time " + _currentSchedulingJobData.StartTime.Value.ToString();
                base.ProgramManager.AssayProgressLog.LogScheduled(_currentSchedulingJobData, text);
            }
            catch (Exception ex)
            {
                MessageBoxEx.Show("Could not add to schedule: " + ex.Message, "AddToSchedule");
            }
            finally
            {
                OnEndScheduling();
            }
        }

        private void OnEndScheduling()
        {
            System.Diagnostics.Trace.WriteLine(" -- OnEndScheduling()");
            _currentSchedulingJobData = null;
            _preScheduleIAssayDataVM = null;
            ScheduleNewJobVisibility = false;
            base.IsSchedulingPanelEnabled = false;
            base.IsWorkcellAndProcessSelectionEnabled = true;
            ScheduleIAssayDataVM scheduleIAssayDataVM = ScheduleJobDataDataContext as ScheduleIAssayDataVM;
            if (scheduleIAssayDataVM != null)
            {
                scheduleIAssayDataVM.IsAdvancedExpanded = false;
            }
            ScheduleJobDataDataContext = null;
            RefreshCommandEnables();
        }

        private void LegacyNewAssayDataPrompt()
        {
            Window mainWindow = Application.Current.MainWindow;
            AssayData assayData = AssayData.New(base.SelectedWorkcellProcess);
            Dictionary<string, bool> legacyOnScheduleScript = base.ProgramManager.GetLegacyOnScheduleScript(assayData);
            List<string> list = new List<string>();
            base.ProgramManager.InitParametersAndProcessAllOnScheduleScreensAndScripts(assayData, legacyOnScheduleScript, list);
            if (list.Any())
            {
                MessageBoxEx.Show("There was an error performing on-schedule variable initialization:\n" + string.Join("\n", list.ToArray()), "Start Scheduling", showClipboard: true);
                return;
            }
            ScheduleWorkcellProcessView scheduleWorkcellProcessView = new ScheduleWorkcellProcessView();
            scheduleWorkcellProcessView.Owner = mainWindow;
            WindowManager.UseSavedState(scheduleWorkcellProcessView);
            IEnumerable<IAssayData> fromTable = base.ProgramManager.CurrentProgram.ScheduleDataTableManager.GetFromTable();
            TimeSequence<TimeBlock> timeSequence = new TimeSequence<TimeBlock>();
            foreach (IAssayData item in fromTable)
            {
                timeSequence.OR(new TimeBlock
                {
                    Tag = item,
                    Start = item.StartTime.Value,
                    End = item.EndTime.Value
                });
            }
            Dictionary<string, TimeBlock> dictionary = new Dictionary<string, TimeBlock>();
            IEnumerable<string> runIdsValidForRunAfter = SchedulePluginBaseVM.GetRunIdsValidForRunAfter(fromTable);
            foreach (IAssayData item2 in fromTable.Where((IAssayData a) => runIdsValidForRunAfter.Contains(a.RunId)))
            {
                dictionary.Add(item2.RunId, new TimeBlock
                {
                    Tag = item2,
                    Start = item2.StartTime.Value,
                    End = item2.EndTime.Value
                });
            }
            ScheduleWorkcellProcessVM scheduleWorkcellProcessVM2 = (ScheduleWorkcellProcessVM)(scheduleWorkcellProcessView.DataContext = new ScheduleWorkcellProcessVM("Assay Data", isNewPrompt: true, dictionary, timeSequence, assayData, DateTime.Now, base.UpdateShadowCalendarEvents));
            bool? flag = scheduleWorkcellProcessView.ShowDialog();
            if (flag.HasValue && flag.Value)
            {
                (base.ScheduleDataTableAccess as AssayDataTableManager).AddToDataTable(assayData);
                base.ProgramManager.AssayProgressLog.LogScheduled(assayData, "");
            }
        }

        protected override void UpdateSelectedCalendarEventInfo(IAssayData assayData)
        {
            List<ListboxFormatConverter.ListboxFormat> list = new List<ListboxFormatConverter.ListboxFormat>();
            AddBasicCalendarEventInfo(assayData, list);
            if (assayData != null)
            {
                list.Add(MakeText("RunAfter: " + assayData.RunAfter));
            }
            base.CalendarEventsInfoVM.BatchesItemList = new ObservableCollection<ListboxFormatConverter.ListboxFormat>(list);
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
            UpdateAllInfo();
            OnEndScheduling();
            UpdateShadowCalendarEvents(null, null, isScheduleOK: false);
        }
    }
}
