using BioFoundry.ApplicationManager.Converts;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Scheduling;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.ViewModels.ScheduleViewModels;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using NPOI.SS.Formula.Functions;
using Prism.Mvvm;
using ScheduleCalendar;
using ScheduleCalendar.Calendar;
using ScheduleCalendar.GanttChart;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Telerik.Windows.Controls.GanttView;
using GanttTask = ScheduleCalendar.GanttChart.GanttTask;
using Mode = ScheduleCalendar.Mode;

namespace BioFoundry.ApplicationManager.ViewModels
{
    public abstract class SchedulePluginBaseVM : BindableBase, IScheduleTabMenuItemSupport
    {
        protected const string CHART_TITLE_GENERAL = "Calendar Events";

        protected readonly IScheduleTabMenuItem _scheduleTabMenuItem;

        public const char TableNameSeparator = '|';

        private IEnumerable<Instrument> _availableRobots;

        protected const bool USE_GBG_CLOCK = true;

        private bool _useCalandar;

        private bool _useCalendarGanttChart;

        private bool _useScheduleGanttChart;

        private bool _usePlateProcessTemplate;

        private bool _isSchedulingPanelEnabled;

        protected XRelayCommand _deleteIAssayDataCommand;

        protected XRelayCommand _editIAssayDataCommand;

        protected XRelayCommand _cancelIAssayDataCommand;

        protected XRelayCommand _recoverCommand;

        private ProgramManager _programManager;

        private IMessagingService _messagingService;
          
        private ArchiveDataManager _archiveDataManager;

        protected bool _initialCalendarUpdate;

        private string _notTheTableWeAreUsing;

        private ICalendarEventProvider _calendarEventProvider;

        public bool _isInitialized;

        private WorkcellProcess _selectedWorkcellProcess;

        private ObservableCollection<WorkcellProcess> _workcellProcesses;

        private ObservableCollection<PlateProcess> _plateProcesses;

        private PlateProcess _selectedPlateProcess;

        private bool _isWorkcellAndProcessSelectionEnabled = true;

        private string _showProcessesErrorsToolTip;

        private Visibility _showProcessesErrorsVisibility;

        protected List<PlateProcessProperties> _allPlateProcessProperties;

        private ObservableCollection<TabItem> _tabItems;

        protected TabItem _defaultCalendarCtrl = new TabItem
        {
            Header = "Calendar",
            Name = "Calendar",
            Content = new DefaultCalendarCtrl()
        };

        protected TabItem _defaultCalendarGanttCtrl = new TabItem
        {
            Header = "Calendar Gantt",
            Name = "CalendarGantt",
            Content = new DefaultCalendarGanttCtrl()
        };

        protected TabItem _defaultScheduleGanttCtrl = new TabItem
        {
            Header = "Schedule Tasks",
            Name = "ScheduleTasks",
            Content = new DefaultScheduleGanttCtrl()
        };

        private int _selectedTabIndex;

        private Timer _buildCalendarAndChartTimer;

        private bool _syncCalendarChartWithCalendar;

        private bool _syncScheduleGanttChartWithCalendar;

        private ICalendarCtrl _calendarCtrl;

        private CalendarEventArgs _calendarSelectedEventArgs;

        private string _warningMessage;

        private IGanttChart _calendarGanttChartCtrl;

        protected CalendarGanttChartViewHelper _calendarGanttChartViewHelper;

        private IGanttChart _plateProcessTemplateCtrl;

        private IGanttChart _scheduleGanttChartCtrl;

        protected ScheduleGanttChartViewHelper _scheduleGanttChartViewHelper;

        private CalendarEventsInfoVM _calendarEventsInfoVM;

        private Visibility _calendarEventPropertiesVisibility = Visibility.Collapsed;

        private bool _isShadowCalendarEventsScheduleOK;

        private ObservableCollection<ShadowCalendarEvent> _shadowCalendarEvents;

        protected const string _shadowCalendarEventsConflictColorCode = "#A0FF0000";

        protected const string _shadowCalendarEventsOkColorCode = "#A000FF00";

        protected const string _shadowCalendarEventsGroupingLabel = "_shadow_";

        protected List<string> _filterIdsWhenShadowing;

        private bool _inBuildCalendarGanttChartFromCollection;

        private bool _inBuildCalendarFromTable;

        private bool _inBuildScheduleGanttChartFromCollection;

        public static Dictionary<string, WorkcellProcessScheduleAction> WorkcellProcessScheduleActions = new Dictionary<string, WorkcellProcessScheduleAction>();

        private SchedulePlusViewModel _schedulePlusViewModel;

        protected List<PrimaryPlateProcessUiInfo> _allPlateProcessUiInfo = new List<PrimaryPlateProcessUiInfo>();

        protected IAssayPlannerStaticSchedulingStrategy _selectedSchedulingStrategy;

        protected Schedule _schedule = new Schedule();

        protected string _defaultLabware = "";

        protected static DateTime _scheduleGanttChartRelativeStartTime = new DateTime(100, 10, 1);

        private string _singlePlateTimeMin;

        private string _worklistTableName;

        private Visibility _startScheduleVisibility = Visibility.Collapsed;

        private ObservableCollection<string> _barcodeDisplayItemList;

        protected Action<string> TraceDelegate { get; set; }

        public bool CanRedrawCalandar
        {
            get
            {
                if (CalendarCtrl != null && _calendarEventProvider == null)
                {
                    return CalendarCtrl.IsInitialized;
                }
                return false;
            }
        }

        public bool CanRedrawCalendarGanttChart => CalendarGanttChartCtrl != null;

        public bool CanRedrawScheduleGanttChart => ScheduleGanttChartCtrl != null;

        public string Title { get; protected set; }

        public IEnumerable<Instrument> AvailableRobots
        {
            get
            {
                if (_availableRobots == null)
                {
                    _availableRobots = ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument);
                }
                return _availableRobots;
            }
            set
            {
                _availableRobots = value;
            }
        }

        public string SchedulerIdCode { get; set; }

        public bool IsSchedulingPanelEnabled
        {
            get
            {
                return _isSchedulingPanelEnabled;
            }
            set
            {
               SetProperty(ref _isSchedulingPanelEnabled, value);
            }
        }

        public ProgramManager ProgramManager
        {
            get
            {
                if (_programManager == null)
                {
                    _programManager = BootStrapper.GetInstance<ProgramManager>();
                }
                return _programManager;
            }
        }

        public IMessagingService MessagingService
        {
            get
            {
                if (_messagingService == null)
                {
                    _messagingService = BootStrapper.GetInstance<IMessagingService>();
                }
                return _messagingService;
            }
        }

        public ArchiveDataManager ArchiveDataManager
        {
            get
            {
                if (_archiveDataManager == null)
                {
                    _archiveDataManager = BootStrapper.GetInstance<ArchiveDataManager>();
                }
                return _archiveDataManager;
            }
        }

        protected ScheduleDataTableAccess ScheduleDataTableAccess
        {
            get
            {
                ScheduleDataTableAccess result = null;
                if (ProgramManager.CurrentProgram != null)
                {
                    result = ProgramManager.CurrentProgram.ScheduleDataTableManager;
                    _notTheTableWeAreUsing = (ProgramManager.CurrentProgram.UseJobDataTable ? "Schedule" : "Job_Schedule");
                }
                return result;
            }
        }

        public ICalendarEventProvider AsEventProvider
        {
            get
            {
                if (_calendarEventProvider != null)
                {
                    return null;
                }
                return CalendarCtrl;
            }
        }

        public WorkcellProcess SelectedWorkcellProcess
        {
            get
            {
                return _selectedWorkcellProcess;
            }
            set
            {
                if (_selectedWorkcellProcess != value)
                {
                    SetProperty(ref _selectedWorkcellProcess, value);
                    RefreshSelectedPlateProcess();
                    UpdateViewErrorsButton();
                }
            }
        }

        public bool IsAssaySelected => SelectedWorkcellProcess != null;

        public bool IsPlateProcessSelected => SelectedPlateProcess != null;

        public ObservableCollection<WorkcellProcess> WorkcellProcesses
        {
            get
            {
                return _workcellProcesses;
            }
            set
            {
                SetProperty(ref _workcellProcesses, value);
            }
        }

        public ObservableCollection<PlateProcess> PlateProcesses
        {
            get
            {
                return _plateProcesses;
            }
            set
            {
               SetProperty(ref _plateProcesses, value);
            }
        }

        public PlateProcess SelectedPlateProcess
        {
            get
            {
                return _selectedPlateProcess;
            }
            set
            {
                if (_selectedPlateProcess != value)
                {
                   SetProperty(ref _selectedPlateProcess, value);
                    OnSelectedPlateProcessChanged();
                    UpdateViewErrorsButton();
                }
            }
        }

        public bool IsWorkcellAndProcessSelectionEnabled
        {
            get
            {
                return _isWorkcellAndProcessSelectionEnabled;
            }
            set
            {
              SetProperty(ref _isWorkcellAndProcessSelectionEnabled, value);
            }
        }

        public string ShowProcessesErrorsToolTip
        {
            get
            {
                return _showProcessesErrorsToolTip;
            }
            set
            {
             SetProperty(ref _showProcessesErrorsToolTip, value);
            }
        }

        public XRelayCommand ShowProcessesErrors { get; set; }

        public Visibility ShowProcessesErrorsVisibility
        {
            get
            {
                return _showProcessesErrorsVisibility;
            }
            set
            {
               SetProperty(ref _showProcessesErrorsVisibility, value);
            }
        }

        protected List<string> ProcessErrors { get; private set; } = new List<string>();


        public ObservableCollection<TabItem> TabItems
        {
            get
            {
                return _tabItems;
            }
            set
            {
              SetProperty(ref _tabItems, value);
            }
        }

        public int SelectedTabIndex
        {
            get
            {
                return _selectedTabIndex;
            }
            set
            {
                if (_selectedTabIndex != value)
                {
                    SetProperty(ref _selectedTabIndex, value);
                    OnCalendarOrChartTabChanged(_selectedTabIndex == 0);
                }
            }
        }

        public bool SyncCalendarChartWithCalendar
        {
            get
            {
                return _syncCalendarChartWithCalendar;
            }
            set
            {
                if (_syncCalendarChartWithCalendar != value)
                {
                    _syncCalendarChartWithCalendar = value;
                    if (_syncCalendarChartWithCalendar)
                    {
                        RefreshCalendar();
                    }
                }
            }
        }

        public bool SyncScheduleGanttChartWithCalendar
        {
            get
            {
                return _syncScheduleGanttChartWithCalendar;
            }
            set
            {
                if (_syncScheduleGanttChartWithCalendar != value)
                {
                    _syncScheduleGanttChartWithCalendar = value;
                    if (_syncScheduleGanttChartWithCalendar)
                    {
                        RefreshCalendar();
                    }
                }
            }
        }

        public ICalendarCtrl CalendarCtrl
        {
            get
            {
                return _calendarCtrl;
            }
            set
            {
               SetProperty(ref _calendarCtrl, value);
            }
        }

        public IAssayData CalendarSelectedEvent { get; private set; }

        public IEnumerable<JobData> SelectedCalendarRelatedEvents { get; private set; }

        public CalendarEventArgs CalendarSelectedEventArgs
        {
            get
            {
                return _calendarSelectedEventArgs;
            }
            private set
            {
                if (_calendarSelectedEventArgs == value)
                {
                    return;
                }
                _calendarSelectedEventArgs = value;
                CalendarSelectedEvent = ((_calendarSelectedEventArgs == null) ? null : (_calendarSelectedEventArgs.Tag as IAssayData));
                WarningMessage = null;
                if (CalendarSelectedEvent != null)
                {
                    JobData jobData = CalendarSelectedEvent as JobData;
                    if (jobData != null)
                    {
                        SelectedCalendarRelatedEvents = GetRelatedCalendarEvents(ProgramManager.CurrentProgram.ScheduleDataTableManager.GetFromTable(), jobData);
                        if (SchedulePlusViewModel != null && !_scheduleTabMenuItem.AllCategories.Contains(jobData.Category))
                        {
                            IScheduleTabMenuItem tabByCategory = SchedulePlusViewModel.GetTabByCategory(jobData.Category);
                            if (tabByCategory != null)
                            {
                                WarningMessage = tabByCategory.WarningMessage;
                            }
                        }
                        goto IL_00bd;
                    }
                }
                SelectedCalendarRelatedEvents = null;
                goto IL_00bd;
            IL_00bd:
                RaisePropertyChanged("CalendarSelectedEventArgs");
                RaisePropertyChanged("CalendarSelectedEvent");
                OnSelectedCalendarEventChanged();
            }
        }

        public string WarningMessage
        {
            get
            {
                return _warningMessage;
            }
            set
            {
               SetProperty(ref _warningMessage, value);
            }
        }

        public IGanttChart CalendarGanttChartCtrl
        {
            get
            {
                return _calendarGanttChartCtrl;
            }
            set
            {
               SetProperty(ref _calendarGanttChartCtrl, value);
            }
        }

        public IGanttChart PlateProcessTemplateCtrl
        {
            get
            {
                return _plateProcessTemplateCtrl;
            }
            set
            {
               SetProperty(ref _plateProcessTemplateCtrl, value);
            }
        }

        public Visibility PlateProcessTemplateVisibility
        {
            get
            {
                if (!_usePlateProcessTemplate)
                {
                    return Visibility.Collapsed;
                }
                return Visibility.Visible;
            }
        }

        public IGanttChart ScheduleGanttChartCtrl
        {
            get
            {
                return _scheduleGanttChartCtrl;
            }
            set
            {
              SetProperty(ref _scheduleGanttChartCtrl, value);
            }
        }

        public CalendarEventsInfoVM CalendarEventsInfoVM
        {
            get
            {
                return _calendarEventsInfoVM;
            }
            set
            {
               SetProperty(ref _calendarEventsInfoVM, value);
            }
        }

        public Visibility CalendarEventPropertiesVisibility
        {
            get
            {
                return _calendarEventPropertiesVisibility;
            }
            set
            {
               SetProperty(ref _calendarEventPropertiesVisibility, value);
            }
        }

        public ObservableCollection<ShadowCalendarEvent> ShadowCalendarEvents
        {
            get
            {
                return _shadowCalendarEvents;
            }
            set
            {
                if (_shadowCalendarEvents != value)
                {
                    SetProperty(ref _shadowCalendarEvents, value);
                    RefreshCalendar();
                }
            }
        }

        public SchedulePlusViewModel SchedulePlusViewModel
        {
            get
            {
                if (_schedulePlusViewModel == null)
                {
                    _schedulePlusViewModel = BootStrapper.GetInstance<SchedulePlusViewModel>();
                }
                return _schedulePlusViewModel;
            }
        }

        public string SinglePlateTimeMin
        {
            get
            {
                return _singlePlateTimeMin;
            }
            set
            {
                SetProperty(ref _singlePlateTimeMin, value);
            }
        }

        public string WorklistTableName
        {
            get
            {
                return _worklistTableName;
            }
            set
            {
             SetProperty(ref _worklistTableName, value);
            }
        }

        public Visibility StartScheduleVisibility
        {
            get
            {
                return _startScheduleVisibility;
            }
            set
            {
              SetProperty(ref _startScheduleVisibility, value);
            }
        }

        public ObservableCollection<string> BarcodeDisplayItemList
        {
            get
            {
                return _barcodeDisplayItemList;
            }
            set
            {
               SetProperty(ref _barcodeDisplayItemList, value);
            }
        }

        public XRelayCommand SpecifyBarCodes { get; protected set; }

        public XRelayCommand EditBarcodesCommand { get; protected set; }

        protected void Trace(string msg)
        {
            TraceDelegate?.Invoke(msg);
        }

        protected DateTime GetCurrentTime()
        {
            return Clock.Get().Now;
        }

        public bool IsProgramLoaded()
        {
            if (ProgramManager != null && ProgramManager.CurrentProgram != null)
            {
                return ProgramManager.CurrentProgram.IsLoaded;
            }
            return false;
        }

        protected SchedulePluginBaseVM(IScheduleTabMenuItem scheduleTabMenuItem, string title, string schedulerIdCode, bool useCalandar, bool useCalendarGanttChart, bool useScheduleGanttChart, bool usePlateProcessTemplate)
        {
            _scheduleTabMenuItem = scheduleTabMenuItem;
            Title = title;
            SchedulerIdCode = schedulerIdCode;
            if (WorkcellProcessScheduleActions.ContainsKey(SchedulerIdCode))
            {
                throw new InvalidOperationException("WorkcellProcessScheduleActions already contains the Key '" + SchedulerIdCode + "'. Current Keys: " + string.Join(", ", WorkcellProcessScheduleActions.Keys));
            }
            _useCalandar = useCalandar;
            _useCalendarGanttChart = useCalendarGanttChart;
            _useScheduleGanttChart = useScheduleGanttChart;
            _usePlateProcessTemplate = usePlateProcessTemplate;
            TraceDelegate = delegate (string o)
            {
                System.Diagnostics.Trace.WriteLine(SchedulerIdCode + ":" + o);
            };
            MessagingService.Subscribe<ProgramLoadedMessage>(delegate
            {
                OnProgramLoadedWrapper();
            });
            MessagingService.Subscribe<ScheduleTableNameChangedMessage>(delegate
            {
                RefreshCalendar();
            });
            MessagingService.Subscribe(delegate (UserChangedMessage m)
            {
                OnUserChangedMessage(m);
            });
            MessagingService.Subscribe(delegate (DataTableModifiedMessage m)
            {
                OnDataTableModifiedMessage(m);
            });
            MessagingService.Subscribe(delegate (WorkcellProcessCanceledMessage m)
            {
                OnWorkcellProcessCanceledMessage(m);
            });
            MessagingService.Subscribe(delegate (WorkcellProcessStatusChangedMessage m)
            {
                OnWorkcellProcessStatusChangedMessage(m);
            });
            MessagingService.Subscribe(delegate (WorkcellProcessStartMessage m)
            {
                OnWorkcellProcessStartMessage(m);
            });
            MessagingService.Subscribe(delegate (WorkcellProcessCompleteMessage m)
            {
                OnWorkcellProcessCompleteMessage(m);
            });
            MessagingService.Subscribe(delegate (OnMainViewTabChanged m)
            {
                OnMainViewTabChangedMessage(m);
            });
            MessagingService.Subscribe(delegate (ScheduleTabViewChangedMessage m)
            {
                OnScheduleTabViewChanged(m);
            });
            ShowProcessesErrors = new XRelayCommand(delegate
            {
                MessageBoxEx.Show(string.Join("\n", ProcessErrors.ToArray()), "Assay Planner - Plate Process Errors", showClipboard: true);
            }, () => ProcessErrors.Any());
            _deleteIAssayDataCommand = new XRelayCommand(delegate
            {
                try
                {
                    IAssayData assayData4 = null;
                    if ((assayData4 = CalendarSelectedEvent) != null && assayData4.Status != AssayStatus.Running)
                    {
                        string text3 = ((assayData4 is JobData) ? "Job" : "Assay");
                        if (MessageBoxEx.Show("Are you sure you want to delete this " + text3.ToLower() + "?", "Delete " + text3, MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                        {
                            ScheduleDataTableAccess.Delete(assayData4);
                            ProgramManager.AssayProgressLog.LogDeleted(assayData4, "User in PreSchedule");
                        }
                    }
                }
                catch (Exception ex2)
                {
                    MessageBoxEx.Show("Could not delete record: " + ex2.Message, "Delete Assay");
                }
            }, delegate
            {
                if (!IsProgramLoaded())
                {
                    return false;
                }
                IAssayData assayData3 = SelectedIAssayData();
                return !IsSchedulingPanelEnabled && assayData3 != null && assayData3.Status != AssayStatus.Running;
            });
            _editIAssayDataCommand = new XRelayCommand(delegate
            {
                EditIAssayDataPrompt(CalendarSelectedEvent);
            }, delegate
            {
                if (!IsProgramLoaded())
                {
                    return false;
                }
                IAssayData assayData2 = SelectedIAssayData();
                JobData jobData = assayData2 as JobData;
                return !IsSchedulingPanelEnabled && assayData2 != null && (assayData2.Status == AssayStatus.Scheduled || assayData2.Status == AssayStatus.Canceled) && (jobData == null || jobData.Category == "PS");
            });
            _cancelIAssayDataCommand = new XRelayCommand(delegate
            {
                IAssayData calendarSelectedEvent3 = CalendarSelectedEvent;
                if ((calendarSelectedEvent3 != null && calendarSelectedEvent3.Status == AssayStatus.Scheduled) || calendarSelectedEvent3.Status == AssayStatus.Running)
                {
                    string text2 = ((calendarSelectedEvent3 is JobData) ? "Job" : "Assay");
                    if (MessageBoxEx.Show("Are you sure you want to cancel the currently " + ((calendarSelectedEvent3.Status == AssayStatus.Scheduled) ? "scheduled" : "running") + " " + text2.ToLower() + "?", "Cancel " + text2, MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        ScheduleDataTableAccess.SetStatus(calendarSelectedEvent3.RunId, AssayStatus.Canceled);
                        ScheduleDataTableAccess.Cancel(calendarSelectedEvent3);
                        ProgramManager.AssayProgressLog.LogGeneral(calendarSelectedEvent3, "Canceled");
                    }
                }
            }, delegate
            {
                if (!IsProgramLoaded())
                {
                    return false;
                }
                IAssayData assayData = SelectedIAssayData();
                return !IsSchedulingPanelEnabled && assayData != null && (assayData.Status == AssayStatus.Scheduled || assayData.Status == AssayStatus.Running);
            });
            _recoverCommand = new XRelayCommand(delegate
            {
                IAssayData calendarSelectedEvent2 = CalendarSelectedEvent;
                try
                {
                    new StartupHelper();
                    if (calendarSelectedEvent2 != null)
                    {
                        if (RecoveryHelper.GetLastWorkcellProcessState(calendarSelectedEvent2.Assay, ProgramManager.CurrentProgram) == WorkcellProcessRunState.Startup)
                        {
                            MessageBoxEx.Show("You cannot recover a job when the ending state was Started.", "Recover");
                        }
                        else
                        {
                            if (calendarSelectedEvent2.Assay.CurrentRunID == null)
                            {
                                string runId = calendarSelectedEvent2.RunId;
                                calendarSelectedEvent2.Assay.CurrentRunID = runId;
                                calendarSelectedEvent2.Assay.RunState = GetSelectedAssayRunState(runId);
                            }
                            ScheduleDataTableAccess.RecoverAllInclusive(calendarSelectedEvent2);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ProgramManager.Engine.Pause();
                    string text = ((calendarSelectedEvent2 != null) ? (" '" + calendarSelectedEvent2.RunId + "'") : "");
                    MessageBoxEx.Show("Error recovering RunId" + text + ". Integration paused, please verify state before proceeding: " + ex.Message, "Recover", showClipboard: true);
                }
            }, delegate
            {
                if (!IsProgramLoaded())
                {
                    return false;
                }
                IAssayData calendarSelectedEvent = CalendarSelectedEvent;
                return !IsSchedulingPanelEnabled && ProgramManager.CurrentProgram != null && !ProgramManager.Engine.IsOperating && calendarSelectedEvent != null && (calendarSelectedEvent.Status == AssayStatus.Suspended || calendarSelectedEvent.Status == AssayStatus.Canceled || calendarSelectedEvent.Status == AssayStatus.Postponed);
            });
            CalendarEventsInfoVM = new CalendarEventsInfoVM(showWorklistName: false, showBatches: true, showCycle: false, null, _deleteIAssayDataCommand, _cancelIAssayDataCommand, _editIAssayDataCommand, _recoverCommand, null, "SchedulePluginBaseVM");
        }

        public WorkcellProcessRunState GetSelectedAssayRunState(string runId)
        {
            string value = ScheduleDataTableAccess.GetValue(runId, "RunState");
            if (!string.IsNullOrEmpty(value))
            {
                return (WorkcellProcessRunState)Enum.Parse(typeof(WorkcellProcessRunState), value);
            }
            throw new InvalidOperationException("Recovery could not identify run state of selected run");
        }

        public IAssayData SelectedIAssayData()
        {
            if (ProgramManager != null && ProgramManager.CurrentProgram != null && CalendarSelectedEvent != null)
            {
                return CalendarSelectedEvent;
            }
            return null;
        }

        private void EditIAssayDataPrompt(IAssayData iAssayData)
        {
            Window mainWindow = Application.Current.MainWindow;
            ScheduleWorkcellProcessView scheduleWorkcellProcessView = new ScheduleWorkcellProcessView();
            scheduleWorkcellProcessView.Owner = mainWindow;
            WindowManager.UseSavedState(scheduleWorkcellProcessView);
            IEnumerable<IAssayData> fromTable = ProgramManager.CurrentProgram.ScheduleDataTableManager.GetFromTable();
            _ = iAssayData.StartTime.Value;
            TimeSequence<TimeBlock> timeSequence = new TimeSequence<TimeBlock>();
            foreach (IAssayData item in iAssayData.Assay.AllowSimultaneousExecution ? fromTable.Where((IAssayData w) => (!w.Assay.AllowSimultaneousExecution || w.AssayName == iAssayData.AssayName) && w.RunId != iAssayData.RunId) : fromTable.Where((IAssayData w) => w.RunId != iAssayData.RunId))
            {
                timeSequence.OR(new TimeBlock
                {
                    Tag = item,
                    Start = item.StartTime.Value,
                    End = item.EndTime.Value
                });
            }
            Dictionary<string, TimeBlock> dictionary = new Dictionary<string, TimeBlock>();
            IEnumerable<string> runIdsValidForRunAfter = GetRunIdsValidForRunAfter(fromTable);
            foreach (IAssayData item2 in fromTable.Where((IAssayData a) => runIdsValidForRunAfter.Contains(a.RunId)))
            {
                dictionary.Add(item2.RunId, new TimeBlock
                {
                    Tag = item2,
                    Start = item2.StartTime.Value,
                    End = item2.EndTime.Value
                });
            }
            iAssayData.IsChanged = false;
            scheduleWorkcellProcessView.DataContext = new ScheduleWorkcellProcessVM("Edit " + ((iAssayData is JobData) ? "Job" : "Assay"), isNewPrompt: false, dictionary, timeSequence, iAssayData, DateTime.Now, UpdateShadowCalendarEvents);
            bool? flag = scheduleWorkcellProcessView.ShowDialog();
            if (flag.HasValue && flag.Value)
            {
                Dictionary<string, string> changed = iAssayData.Changed;
                ProgramManager.CurrentProgram.ScheduleDataTableManager.UpdateRow(iAssayData.RunId, changed);
            }
        }

        private void UpdateAllInfo()
        {
            if (ProgramManager.CurrentProgram != null)
            {
                AvailableRobots = ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument);
                List<PlateProcessProperties> differentTableNames = new List<PlateProcessProperties>();
                Dictionary<string, List<PlateProcessProperties>> duplicateTableNameOwners = new Dictionary<string, List<PlateProcessProperties>>();
                UpdateAllPlateProcessInfo(differentTableNames, duplicateTableNameOwners);
                _allPlateProcessUiInfo.Clear();
                GenerateAllPlateProcessUIInfo();
                UpdateProcessErrors(differentTableNames, duplicateTableNameOwners);
                UpdateViewErrorsButton();
                RefreshSelectedWorkcellProcess(null, null);
                LocalRefreshCommandEnables();
                PrimaryPlateProcessUiInfo selectedPlateProcessUiInfo = GetSelectedPlateProcessUiInfo();
                if (selectedPlateProcessUiInfo != null)
                {
                    UpdatePlateProcessTemplateGanttChart(selectedPlateProcessUiInfo);
                }
            }
        }

        private void OnProgramLoadedWrapper()
        {
            UpdateAllInfo();
            if (ProgramManager.CurrentProgram != null)
            {
                OnProgramLoaded();
                RefreshCalendar();
            }
        }

        protected abstract void OnProgramLoaded();

        private void OnUserChangedMessage(UserChangedMessage m)
        {
            OnUserChanged();
        }

        protected abstract void OnUserChanged();

        private void LocalRefreshCommandEnables()
        {
            RefreshCommandEnables();
        }

        protected virtual void RefreshCommandEnables()
        {
            RunOnGuiThread(delegate
            {
                _recoverCommand.RaiseCanExecuteChanged();
                _cancelIAssayDataCommand.RaiseCanExecuteChanged();
                _deleteIAssayDataCommand.RaiseCanExecuteChanged();
                _editIAssayDataCommand.RaiseCanExecuteChanged();
                CalendarEventsInfoVM.RaiseCanExecuteChanged();
            });
        }

        private void OnDataTableModifiedMessage(DataTableModifiedMessage m)
        {
            string text = null;
            if (m.Sender is RuntimeDataManager)
            {
                text = "RuntimeDataManager";
            }
            else if (m.Sender is AssayDataTableManager)
            {
                text = "AssayDataTableManager";
            }
            else if (m.Sender is JobDataTableManager)
            {
                text = "JobDataTableManager";
            }
            if (text != null)
            {
                if (m.TableName == ScheduleDataTableAccess.ScheduleTableName)
                {
                    RefreshCalendar();
                    LocalRefreshCommandEnables();
                    OnDataTableModified();
                }
                else if (m.TableName == _notTheTableWeAreUsing)
                {
                    string msg = "********** ERROR OnDataTableModifiedMessage sender='" + text + "' is using the wrong table table name = '" + m.TableName + "' **********";
                    Trace(msg);
                }
            }
        }

        protected abstract void OnDataTableModified();

        protected virtual void OnWorkcellProcessStatusChangedMessage(WorkcellProcessStatusChangedMessage m)
        {
        }

        protected virtual void OnWorkcellProcessStartMessage(WorkcellProcessStartMessage m)
        {
        }

        protected virtual void OnWorkcellProcessCompleteMessage(WorkcellProcessCompleteMessage m)
        {
        }

        protected virtual void OnWorkcellProcessCanceledMessage(WorkcellProcessCanceledMessage m)
        {
        }

        private void OnMainViewTabChangedMessage(OnMainViewTabChanged m)
        {
            if (m.TabHeader == "Schedule")
            {
                UpdateAllInfo();
                OnMainViewTabChanged();
                UpdateShadowCalendarEvents(null, null, isScheduleOK: false);
            }
        }

        protected abstract void OnMainViewTabChanged();

        private void OnScheduleTabViewChanged(ScheduleTabViewChangedMessage m)
        {
            if (m.TabMenuItem == _scheduleTabMenuItem && !_initialCalendarUpdate)
            {
                RefreshCalendar();
            }
        }

        protected abstract void OnInitialize();

        public void SetScheduleGanttChartFormat(bool setToTimespan)
        {
            if (setToTimespan)
            {
                ScheduleGanttChartCtrl.SetDateTimeFormater((DateTime d) => (d - _scheduleGanttChartRelativeStartTime).ToString("dd\\.hh\\:mm\\:ss"));
            }
            else
            {
                ScheduleGanttChartCtrl.SetDateTimeFormater((DateTime d) => d.ToString());
            }
        }

        public void Initialize(ICalendarEventProvider calendarEventProvider)
        {
            if (_isInitialized)
            {
                return;
            }
            _calendarEventProvider = calendarEventProvider;
            if (_useCalendarGanttChart)
            {
                CalendarGanttChartCtrl = GanttChartVM.CreateGanttChart("Scheduled Assays", isChartLimitedToMakespan: false, isAnchoredZoomControls: false, Colors.Black, 1);
                CalendarGanttChartCtrl.MouseChartTimeUpdate += CalendarGanttChartCtrl_MouseChartTimeUpdate ;
                CalendarGanttChartCtrl.RowHeaderClickedEvent += CalendarGanttChartCtrl_RowHeaderClickedEvent;
                _calendarGanttChartViewHelper = new CalendarGanttChartViewHelper(CalendarGanttChartCtrl, null);
            }
            if (_usePlateProcessTemplate)
            {
                PlateProcessTemplateCtrl = GanttChartVM.CreateGanttChart("Plate Process Timing", isChartLimitedToMakespan: true, isAnchoredZoomControls: false, Colors.Gray, 1);
                PlateProcessTemplateCtrl.TemplateTaskEditEvent += PlateProcessTemplateCtrl_TemplateTaskEditEvent;
                PlateProcessTemplateCtrl.MouseChartTimeUpdate += PlateProcessTemplateCtrl_MouseChartTimeUpdate;
                PlateProcessTemplateCtrl.RowHeaderClickedEvent += PlateProcessTemplateCtrl_RowHeaderClickedEvent;
                PlateProcessTemplateCtrl.SetDateTimeFormater((DateTime d) => (d - _scheduleGanttChartRelativeStartTime).ToString("dd\\.hh\\:mm\\:ss\\.f"));
            }
            if (_useScheduleGanttChart)
            {
                ScheduleGanttChartCtrl = GanttChartVM.CreateGanttChart("Scheduling Tasks", isChartLimitedToMakespan: false, isAnchoredZoomControls: false, Colors.Black, 1);
                ScheduleGanttChartCtrl.MouseChartTimeUpdate += ScheduleGanttChartCtrl_MouseChartTimeUpdate;
                ScheduleGanttChartCtrl.RowHeaderClickedEvent += ScheduleGanttChartCtrl_RowHeaderClickedEvent;
                ScheduleGanttChartCtrl.SetDateTimeFormater((DateTime d) => (d - _scheduleGanttChartRelativeStartTime).ToString("dd\\.hh\\:mm\\:ss\\.f"));
                _scheduleGanttChartViewHelper = new ScheduleGanttChartViewHelper(ScheduleGanttChartCtrl);
            }
            if (_useCalandar)
            {
                CalendarCtrl = ((_calendarEventProvider == null) ? CalendarCtrlVM.CreateCalendarCtrl(useButtons: true, "Schedule Calendar") : CalendarCtrlVM.CreateCalendarCtrl(useButtons: true, "Schedule Calendar", _calendarEventProvider));
                CalendarCtrl.OnEventDoubleClick += CalendarCtrl_OnEventDoubleClick;
                CalendarCtrl.OnSelectedCalendarEventChanged += CalendarCtrl_OnSelectedCalendarEventChanged;
                CalendarCtrl.OnEventRightClick += CalendarCtrl_OnEventRightClick;
                CalendarCtrl.OnMakespanDoubleClick += CalendarCtrl_OnMakespanDoubleClick;
                CalendarCtrl.OnMakespanLeftClick += CalendarCtrl_OnMakespanLeftClick;
                CalendarCtrl.OnMakespanRightClick += CalendarCtrl_OnMakespanRightClick;
                CalendarCtrl.OnScheduleDoubleClick += CalendarCtrl_OnScheduleDoubleClick;
                CalendarCtrl.OnViewModeChange += CalendarCtrl_OnViewModeChange;
            }
            RefreshSelectedWorkcellProcess(null, null);
            SelectedTabIndex = 0;
            _buildCalendarAndChartTimer = new Timer();
            _buildCalendarAndChartTimer.AutoReset = false;
            _buildCalendarAndChartTimer.Elapsed += _buildCalendarAndChartTimer_Elapsed;
            _isInitialized = true;
            OnInitialize();
        }

        public void Initialize()
        {
            Initialize(null);
        }

        public virtual void RefreshAllViews()
        {
        }

        protected virtual void OnSelectedPlateProcessChanged()
        {
            if (SelectedPlateProcess != null)
            {
                PlateProcessProperties selectedPlateProcessProperties = GetSelectedPlateProcessProperties();
                PrimaryPlateProcessUiInfo selectedPlateProcessUiInfo = GetSelectedPlateProcessUiInfo();
                if (selectedPlateProcessProperties == null)
                {
                    throw new InvalidOperationException("'plateProcessProperties' data should never be invalid for WCP '" + SelectedWorkcellProcess.Name + "' and Plate Process '" + SelectedPlateProcess.Name + "'.");
                }
                if (selectedPlateProcessUiInfo == null && selectedPlateProcessProperties != null)
                {
                    GenerateAllPlateProcessUIInfo();
                    selectedPlateProcessUiInfo = GetSelectedPlateProcessUiInfo();
                }
                if (selectedPlateProcessUiInfo == null)
                {
                    throw new InvalidOperationException("'plateProcessUiInfo' data should never be invalid for WCP '" + SelectedWorkcellProcess.Name + "' and Plate Process '" + SelectedPlateProcess.Name + "'.");
                }
                WorklistTableName = "";
                SinglePlateTimeMin = "";
                if (BarcodeDisplayItemList != null)
                {
                    BarcodeDisplayItemList.Clear();
                }
                if (selectedPlateProcessUiInfo == null)
                {
                    throw new InvalidOperationException($"Missing UI info for {SelectedWorkcellProcess} / {SelectedPlateProcess}");
                }
                if (selectedPlateProcessProperties == null)
                {
                    throw new InvalidOperationException($"Missing process properties info for {SelectedWorkcellProcess} / {SelectedPlateProcess}");
                }
                UpdatePendingBarcodeDisplay(selectedPlateProcessUiInfo);
                WorklistTableName = selectedPlateProcessUiInfo.WorklistTableName;
                SinglePlateTimeMin = selectedPlateProcessUiInfo.SinglePlateTimeMin;
                UpdatePlateProcessTemplateGanttChart(selectedPlateProcessUiInfo);
                IsSchedulingPanelEnabled = selectedPlateProcessProperties.IsReadyToSchedule && selectedPlateProcessUiInfo.Barcodes != null && selectedPlateProcessUiInfo.Barcodes.Any();
            }
        }

        protected void UpdatePlateProcessTemplateGanttChart(PrimaryPlateProcessUiInfo plateProcessUiInfo)
        {
            if (PlateProcessTemplateCtrl != null)
            {
                PlateProcessTemplateCtrl.ClearRows();
                if (plateProcessUiInfo != null && plateProcessUiInfo.TemplateGanttRow != null)
                {
                    PlateProcessTemplateCtrl.SetGanttChartData(new List<GanttRow> { plateProcessUiInfo.TemplateGanttRow });
                    PlateProcessTemplateCtrl.SetChartStartAndSpan(plateProcessUiInfo.TemplateGanttRow.StartTime, plateProcessUiInfo.TemplateGanttRow.EndTime - plateProcessUiInfo.TemplateGanttRow.StartTime);
                }
            }
        }

        private void RefreshSelectedPlateProcess()
        {
            PlateProcess selectedPlateProcess = SelectedPlateProcess;
            if (SelectedWorkcellProcess == null || SelectedWorkcellProcess.SubProcesses == null || !SelectedWorkcellProcess.SubProcesses.Any())
            {
                PlateProcesses = null;
                SelectedPlateProcess = null;
                return;
            }
            PlateProcesses = null;
            PlateProcesses = new ObservableCollection<PlateProcess>(_selectedWorkcellProcess.SubProcesses.Select((Process p) => (PlateProcess)p));
            if (selectedPlateProcess == null || !PlateProcesses.Contains(selectedPlateProcess))
            {
                SelectedPlateProcess = PlateProcesses[0];
                return;
            }
            SelectedPlateProcess = null;
            SelectedPlateProcess = selectedPlateProcess;
        }

        private void RefreshSelectedWorkcellProcess(object sender, NotifyCollectionChangedEventArgs e)
        {
            WorkcellProcess selectedWorkcellProcess = SelectedWorkcellProcess;
            if (ProgramManager.CurrentProgram == null || ProgramManager.CurrentProgram.Assays == null || !ProgramManager.CurrentProgram.Assays.Any())
            {
                SelectedWorkcellProcess = null;
                WorkcellProcesses = null;
                return;
            }
            WorkcellProcesses = null;
            WorkcellProcesses = new ObservableCollection<WorkcellProcess>(ProgramManager.CurrentProgram.Assays);
            if (selectedWorkcellProcess == null || !WorkcellProcesses.Contains(selectedWorkcellProcess))
            {
                SelectedWorkcellProcess = WorkcellProcesses[0];
            }
            else
            {
                SelectedWorkcellProcess = null;
                SelectedWorkcellProcess = selectedWorkcellProcess;
            }
            RefreshSelectedPlateProcess();
        }

        public abstract void UpdateViewErrorsButton();

        protected PlateProcessProperties GetSelectedPlateProcessProperties()
        {
            if (SelectedWorkcellProcess == null || SelectedPlateProcess == null || _allPlateProcessProperties == null || !_allPlateProcessProperties.Any())
            {
                return null;
            }
            return _allPlateProcessProperties.FirstOrDefault((PlateProcessProperties p) => SelectedWorkcellProcess.Name == p.WorkcellProcessName && SelectedPlateProcess.Name == p.PlateProcessName);
        }

        protected void UpdateAllPlateProcessInfo(List<PlateProcessProperties> differentTableNames, Dictionary<string, List<PlateProcessProperties>> duplicateTableNameOwners)
        {
            _allPlateProcessProperties = ((ProgramManager.CurrentProgram != null) ? PlateProcessProperties.AssemblePlateProcessProperties(ProgramManager.CurrentProgram, differentTableNames, duplicateTableNameOwners) : null);
        }

        protected abstract void UpdateProcessErrors(List<PlateProcessProperties> differentTableNames, Dictionary<string, List<PlateProcessProperties>> duplicateTableNameOwners);

        protected virtual void OnCalendarOrChartTabChanged(bool isNowCalendarTab)
        {
        }

        private void _buildCalendarAndChartTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (ProgramManager.CurrentProgram == null || !ProgramManager.CurrentProgram.IsLoaded || _buildCalendarAndChartTimer == null)
            {
                return;
            }
            _buildCalendarAndChartTimer.Stop();
            Trace("_buildCalendarAndChartTimer_Elapsed " + _scheduleTabMenuItem.Name);
            RunOnGuiThread(delegate
            {
                IEnumerable<IAssayData> enumerable = BuildCalendarFromTable();
                if (SyncCalendarChartWithCalendar && enumerable != null)
                {
                    BuildCalendarGanttChartFromCollection(enumerable);
                }
                if (SyncScheduleGanttChartWithCalendar && enumerable != null)
                {
                    BuildScheduleGanttChartFromCollection(enumerable);
                }
            });
        }

        protected void RefreshCalendar()
        {
            Trace("RefreshCalendar " + _scheduleTabMenuItem.Name);
            if (_buildCalendarAndChartTimer != null && ProgramManager.CurrentProgram != null)
            {
                _buildCalendarAndChartTimer.Interval = 100.0;
                if (!_buildCalendarAndChartTimer.Enabled)
                {
                    _buildCalendarAndChartTimer.Start();
                }
            }
        }

        protected virtual void OnSelectedCalendarEventChanged()
        {
            IAssayData assayData = null;
            if (CalendarSelectedEvent != null && (assayData = CalendarSelectedEvent) != null)
            {
                UpdateSelectedCalendarEventInfo(assayData);
            }
            else
            {
                UpdateSelectedCalendarEventInfo(null);
            }
            LocalRefreshCommandEnables();
        }

        protected virtual void CalendarCtrl_OnMakespanRightClick(object sender, MakespanEventArgs e)
        {
        }

        protected virtual void CalendarCtrl_OnMakespanLeftClick(object sender, MakespanEventArgs e)
        {
        }

        protected virtual void CalendarCtrl_OnMakespanDoubleClick(object sender, MakespanEventArgs e)
        {
        }

        protected virtual void CalendarCtrl_OnScheduleDoubleClick(object sender, DateTime e)
        {
        }

        protected virtual void CalendarCtrl_OnEventRightClick(object sender, CalendarEventArgs e)
        {
        }

        private void CalendarCtrl_OnSelectedCalendarEventChanged(object sender, CalendarEventArgs e)
        {
            CalendarSelectedEventArgs = e;
        }

        protected virtual void CalendarCtrl_OnEventDoubleClick(object sender, CalendarEventArgs e)
        {
        }

        protected virtual void CalendarGanttChartCtrl_RowHeaderClickedEvent(object sender, RowHeaderClickedArgs e)
        {
            if (_calendarGanttChartViewHelper != null && e != null && !e.IsRightButtonPressed && e.IsDoubleClick && e.GanttRow != null)
            {
                _ = e.GanttRow.HasTasks;
            }
        }

        protected virtual void CalendarGanttChartCtrl_MouseChartTimeUpdate(object sender, DateTime e)
        {
        }

        protected virtual void PlateProcessTemplateCtrl_RowHeaderClickedEvent(object sender, RowHeaderClickedArgs e)
        {
        }

        protected virtual void PlateProcessTemplateCtrl_MouseChartTimeUpdate(object sender, DateTime e)
        {
        }

        protected virtual void PlateProcessTemplateCtrl_TemplateTaskEditEvent(object sender, TaskSelectedArgs e)
        {
        }

        protected virtual void ScheduleGanttChartCtrl_RowHeaderClickedEvent(object sender, RowHeaderClickedArgs e)
        {
            int num = 1;
            if (_scheduleGanttChartViewHelper != null && e != null && !e.IsRightButtonPressed && e.IsDoubleClick && e.GanttRow != null && e.GanttRow.HasTasks)
            {
                _scheduleGanttChartViewHelper.UpdateStartAndSpan(e.GanttRow.StartTime - TimeSpan.FromMinutes(num), e.GanttRow.EndTime - e.GanttRow.StartTime + TimeSpan.FromMinutes(num * 2));
            }
        }

        protected virtual void ScheduleGanttChartCtrl_MouseChartTimeUpdate(object sender, DateTime e)
        {
        }

        protected ListboxFormatConverter.ListboxFormat MakeText(string text)
        {
            return new ListboxFormatConverter.ListboxFormat
            {
                Content = text
            };
        }

        protected void AddBasicCalendarEventInfo(IAssayData assayData, List<ListboxFormatConverter.ListboxFormat> eventInfo)
        {
            if (assayData != null)
            {
                JobData jobData = assayData as JobData;
                if (jobData != null)
                {
                    eventInfo.Add(new ListboxFormatConverter.ListboxFormat
                    {
                        Content = "Category: " + jobData.Category,
                        Styles = ListboxFormatConverter.ListboxConverterStyles.Bold
                    });
                }
                eventInfo.Add(MakeText("RunId: " + assayData.RunId));
                eventInfo.Add(MakeText("WorkcellProcess: " + assayData.AssayName));
                eventInfo.Add(MakeText("StartTime: " + assayData.StartTime.Value.ToString()));
                eventInfo.Add(MakeText("Duration: " + assayData.Duration.ToString()));
                eventInfo.Add(MakeText("Status: " + assayData.Status));
                eventInfo.Add(MakeText("Parameters: " + assayData.Parameters.Count()));
                eventInfo.Add(MakeText("ScheduledBy: " + assayData.ScheduledBy));
                if (jobData != null)
                {
                    eventInfo.Add(MakeText("CreationDate: " + jobData.CreationDate.ToString()));
                }
            }
        }

        protected virtual void UpdateSelectedCalendarEventInfo(IAssayData assayData)
        {
            if (assayData != null)
            {
                List<ListboxFormatConverter.ListboxFormat> list = new List<ListboxFormatConverter.ListboxFormat>();
                AddBasicCalendarEventInfo(assayData, list);
                CalendarEventsInfoVM.BatchesItemList = new ObservableCollection<ListboxFormatConverter.ListboxFormat>(list);
            }
        }

        protected void UpdateShadowCalendarEvents(TimeSequence<TimeBlock> timeSequence, List<string> filterIdsWhenShadowing, bool isScheduleOK)
        {
            _isShadowCalendarEventsScheduleOK = isScheduleOK;
            _filterIdsWhenShadowing = null;
            if (filterIdsWhenShadowing != null)
            {
                _filterIdsWhenShadowing = filterIdsWhenShadowing.Where((string f) => !string.IsNullOrEmpty(f)).ToList();
            }
            List<ShadowCalendarEvent> list = new List<ShadowCalendarEvent>();
            if (timeSequence != null && timeSequence.Count != 0)
            {
                for (int i = 0; i < timeSequence.Count; i++)
                {
                    TimeBlock timeBlock = timeSequence[i];
                    JobData jobData = timeBlock.Tag as JobData;
                    string description = ((jobData != null) ? jobData.RunId : "");
                    list.Add(new ShadowCalendarEvent(description, timeBlock.Start, timeBlock.End));
                }
            }
            ShadowCalendarEvents = new ObservableCollection<ShadowCalendarEvent>(list);
        }

        private IEnumerable<IAssayData> BuildCalendarFromTable()
        {
            return BuildCalendarFromTable(redrawRequested: false);
        }

        private IEnumerable<IAssayData> BuildCalendarFromTable(bool redrawRequested)
        {
            Trace($"BuildCalendarFromTable({redrawRequested}) for '{Title}', {_scheduleTabMenuItem.Name}");
            IEnumerable<IAssayData> enumerable = null;
            if (!CanRedrawCalandar)
            {
                return null;
            }
            if (ScheduleDataTableAccess == null || !ScheduleDataTableAccess.IsConnected)
            {
                return null;
            }
            if (_inBuildCalendarFromTable)
            {
                return null;
            }
            _inBuildCalendarFromTable = true;
            _initialCalendarUpdate = true;
            try
            {
                _ = DateTime.MinValue;
                _ = DateTime.MinValue;
                CalendarCtrl.ClearEventGroupings();
                List<string> list = new List<string>();
                enumerable = ScheduleDataTableAccess.GetFromTable();
                Dictionary<IEventGroup, List<CalendarEvent>> dictionary = new Dictionary<IEventGroup, List<CalendarEvent>>();
                string parentId;
                string eventGroupLabel;
                foreach (IAssayData item in enumerable)
                {
                    try
                    {
                        JobData jobData = item as JobData;
                        string text = ((jobData != null) ? jobData.ColorCode : "#FFA0A0A0");
                        Color color = Colorz.FromArgbText(text);
                        parentId = ((jobData != null) ? jobData.ParentId : "");
                        string runId = item.RunId;
                        if (string.IsNullOrEmpty(parentId))
                        {
                            parentId = runId;
                        }
                        string text2 = ((jobData != null) ? jobData.Category : "UK");
                        DateTime value = item.StartTime.Value;
                        DateTime dateTime = value + item.Duration;
                        if (value >= dateTime)
                        {
                            System.Diagnostics.Trace.WriteLine("Start and End times out of order for '" + item.RunId + "'!!!");
                            dateTime = value + TimeSpan.FromMinutes(1.0);
                        }
                        eventGroupLabel = parentId + text + text2;
                        IEventGroup eventGroup = dictionary.Keys.FirstOrDefault((IEventGroup g) => g.Label == eventGroupLabel && g.Description == parentId);
                        if (eventGroup == null)
                        {
                            eventGroup = CalendarCtrl.CreateEventGrouping(eventGroupLabel, parentId, color);
                            dictionary.Add(eventGroup, new List<CalendarEvent>());
                        }
                        CalendarEvent calendarEvent = new CalendarEvent(runId, value, dateTime, item);
                        if (jobData != null && WorkcellProcessScheduleActions.ContainsKey(jobData.Category))
                        {
                            if (WorkcellProcessScheduleActions[jobData.Category].CalendarToolTip != null)
                            {
                                calendarEvent.ToolTipOverride = WorkcellProcessScheduleActions[jobData.Category].CalendarToolTip(jobData, enumerable);
                            }
                            if (WorkcellProcessScheduleActions[jobData.Category].CalendarAnnotation != null)
                            {
                                calendarEvent.EventLabelOverride = WorkcellProcessScheduleActions[jobData.Category].CalendarAnnotation(jobData, enumerable);
                            }
                        }
                        dictionary[eventGroup].Add(calendarEvent);
                    }
                    catch (Exception ex)
                    {
                        string text3 = ex.Message;
                        if (ex.InnerException != null)
                        {
                            text3 = text3 + " Inner: " + ex.InnerException.Message;
                        }
                        list.Add(text3);
                    }
                }
                if (_shadowCalendarEvents != null && _shadowCalendarEvents.Any())
                {
                    IEventGroup eventGroup2 = dictionary.Keys.FirstOrDefault((IEventGroup g) => g.Label == "_shadow_");
                    if (eventGroup2 == null)
                    {
                        Color color2 = Colorz.FromArgbText(_isShadowCalendarEventsScheduleOK ? "#A000FF00" : "#A0FF0000");
                        eventGroup2 = CalendarCtrl.CreateEventGrouping("_shadow_", "", color2);
                        dictionary.Add(eventGroup2, new List<CalendarEvent>());
                    }
                    else
                    {
                        dictionary[eventGroup2].Clear();
                    }
                    foreach (ShadowCalendarEvent shadowCalendarEvent in _shadowCalendarEvents)
                    {
                        try
                        {
                            dictionary[eventGroup2].Add(shadowCalendarEvent);
                        }
                        catch (Exception ex2)
                        {
                            string text4 = ex2.Message;
                            if (ex2.InnerException != null)
                            {
                                text4 = text4 + " Inner: " + ex2.InnerException.Message;
                            }
                            list.Add(text4);
                        }
                    }
                    if (_filterIdsWhenShadowing != null && _filterIdsWhenShadowing.Any())
                    {
                        foreach (string item2 in _filterIdsWhenShadowing)
                        {
                            foreach (KeyValuePair<IEventGroup, List<CalendarEvent>> item3 in dictionary)
                            {
                                if (item3.Key.Label.StartsWith(item2))
                                {
                                    item3.Value.Clear();
                                }
                            }
                        }
                    }
                }
                if (dictionary.Any() || enumerable.Any() || (_shadowCalendarEvents != null && _shadowCalendarEvents.Any()))
                {
                    CalendarCtrl.AddEvents(dictionary, performScheduleTest: false);
                    while (CalendarCtrl.IsUpdateCalendarOngoing)
                    {
                    }
                    EnsureEarliestCalendarEventIsShown();
                }
                if (list.Any())
                {
                    Trace("Errors: " + string.Join(", ", list.ToArray()));
                    return enumerable;
                }
                return enumerable;
            }
            catch
            {
                return enumerable;
            }
            finally
            {
                _inBuildCalendarFromTable = false;
            }
        }

        private void BuildCalendarGanttChartFromCollection(IEnumerable<IAssayData> data, bool redrawRequested = false)
        {
            Trace($"BuildCalendarGanttChartFromCollection({redrawRequested}) for '{Title}', {_scheduleTabMenuItem.Name}");
            if (data == null || !CanRedrawCalendarGanttChart || _inBuildCalendarGanttChartFromCollection)
            {
                return;
            }
            _inBuildCalendarGanttChartFromCollection = true;
            try
            {
                Trace($"BuildCalendarGanttChartFromCollection({redrawRequested}) for '{Title}'");
                bool flag = !CalendarGanttChartCtrl.GetAllRows().Any();
                _ = DateTime.MinValue;
                _ = DateTime.MinValue;
                CalendarGanttChartCtrl.ClearRows();
                List<string> list = new List<string>();
                foreach (IAssayData datum in data)
                {
                    try
                    {
                        JobData jobData = datum as JobData;
                        string text = ((jobData != null) ? jobData.ColorCode : "#FFA0A0A0");
                        Color color = Colorz.FromArgbText(text);
                        string runId = datum.RunId;
                        _ = datum.Notes;
                        DateTime value = datum.StartTime.Value;
                        DateTime dateTime = value + datum.Duration;
                        string text2 = "RunId: " + datum.RunId;
                        if (jobData != null)
                        {
                            text2 = ((!WorkcellProcessScheduleActions.ContainsKey(jobData.Category) || WorkcellProcessScheduleActions[jobData.Category].CalendarToolTip == null) ? ("User Label: " + jobData.UserLabel) : WorkcellProcessScheduleActions[jobData.Category].CalendarToolTip(jobData, data));
                        }
                        GanttRow row = new GanttRow(runId, text2, null, datum)
                        {
                            RowTitleColor = text
                        };
                        CalendarGanttChartCtrl.AddRow(row);
                        CalendarGanttChartCtrl.AddTask(row, new GanttTask(runId, value, dateTime - value, color)
                        {
                            Tag = datum,
                            ExtraToolTipInfo = text2
                        });
                    }
                    catch (Exception ex)
                    {
                        string text3 = ex.Message;
                        if (ex.InnerException != null)
                        {
                            text3 = text3 + " Inner: " + ex.InnerException.Message;
                        }
                        list.Add(text3);
                    }
                }
                if (data.Any())
                {
                    _calendarGanttChartViewHelper.UpdateViewIndex((!flag) ? _calendarGanttChartViewHelper.ViewIndex : 0);
                }
                if (list.Any())
                {
                    Trace("Errors: " + string.Join(", ", list.ToArray()));
                }
            }
            catch
            {
            }
            finally
            {
                _inBuildCalendarGanttChartFromCollection = false;
            }
        }

        private void BuildScheduleGanttChartFromCollection(IEnumerable<IAssayData> data, bool redrawRequested = false)
        {
            Trace($"BuildScheduleGanttChartFromCollection({redrawRequested}) for '{Title}', {_scheduleTabMenuItem.Name}");
            if (ScheduleGanttChartCtrl == null || !CanRedrawScheduleGanttChart || _inBuildScheduleGanttChartFromCollection)
            {
                return;
            }
            _inBuildScheduleGanttChartFromCollection = true;
            try
            {
                Trace($"BuildScheduleGanttChartFromCollection({redrawRequested}) for '{Title}'");
                bool flag = !ScheduleGanttChartCtrl.GetAllRows().Any();
                _ = DateTime.MinValue;
                _ = DateTime.MinValue;
                ScheduleGanttChartCtrl.ClearRows();
                List<string> list = new List<string>();
                foreach (IAssayData datum in data)
                {
                    try
                    {
                        JobData jobData = datum as JobData;
                        if (jobData != null)
                        {
                            string colorCode = jobData.ColorCode;
                            Color color = Colorz.FromArgbText(colorCode);
                            int cycleIndex;
                            string error;
                            List<ScheduledEventsInfo> scheduledEventsInfo = JobData.GetScheduledEventsInfo(jobData, out cycleIndex, out error);
                            if (scheduledEventsInfo != null)
                            {
                                foreach (ScheduledEventsInfo item in scheduledEventsInfo)
                                {
                                    foreach (GanttRow item2 in CreateTaskRowsFromEvents(item.Events, AvailableRobots, jobData.RunId, TimeSpan.Zero, jobData))
                                    {
                                        item2.RowTitleColor = colorCode;
                                        ScheduleGanttChartCtrl.AddRow(item2);
                                    }
                                }
                                continue;
                            }
                            string toolTip = "User Label: " + jobData.UserLabel + Environment.NewLine + "User: " + datum.ScheduledBy + Environment.NewLine + "WCP: " + datum.AssayName + Environment.NewLine + "RunId: " + datum.RunId;
                            color = Colorz.FromArgbText(colorCode);
                            string runId = datum.RunId;
                            DateTime value = datum.StartTime.Value;
                            DateTime dateTime = value + datum.Duration;
                            GanttRow ganttRow = new GanttRow(runId, toolTip, null, datum)
                            {
                                RowTitleColor = colorCode
                            };
                            ganttRow.AddTask(new GanttTask(runId, value, dateTime - value, color)
                            {
                                Tag = datum
                            });
                            ScheduleGanttChartCtrl.AddRow(ganttRow);
                        }
                        else
                        {
                            _ = "RunId: " + datum.RunId + "User: " + datum.ScheduledBy + Environment.NewLine + "WCP: " + datum.AssayName + Environment.NewLine;
                            string colorCode = "#FFA0A0A0";
                            Color color = Colorz.FromArgbText(colorCode);
                            string runId2 = datum.RunId;
                            _ = datum.Notes;
                            DateTime value2 = datum.StartTime.Value;
                            DateTime dateTime2 = value2 + datum.Duration;
                            GanttRow ganttRow2 = new GanttRow(runId2, runId2, null, datum);
                            ganttRow2.AddTask(new GanttTask(runId2, value2, dateTime2 - value2, color)
                            {
                                Tag = datum
                            });
                            ScheduleGanttChartCtrl.AddRow(ganttRow2);
                        }
                    }
                    catch (Exception ex)
                    {
                        string text = ex.Message;
                        if (ex.InnerException != null)
                        {
                            text = text + " Inner: " + ex.InnerException.Message;
                        }
                        list.Add(text);
                    }
                }
                if (data.Any())
                {
                    if (flag)
                    {
                        _scheduleGanttChartViewHelper.UpdateStartAndSpan(ScheduleGanttChartCtrl.EarliestTaskStartTime, ScheduleGanttChartCtrl.TasksMakespan);
                    }
                    else
                    {
                        _scheduleGanttChartViewHelper.UpdateStartAndSpan(_scheduleGanttChartViewHelper.CurrentStart, _scheduleGanttChartViewHelper.CurrentSpan);
                    }
                }
                if (list.Any())
                {
                    Trace("Errors: " + string.Join(", ", list.ToArray()));
                }
            }
            catch
            {
            }
            finally
            {
                _inBuildScheduleGanttChartFromCollection = false;
            }
        }

        protected static void RunOnGuiThread(Action action)
        {
            if (Application.Current == null || Application.Current.Dispatcher.CheckAccess())
            {
                action();
                return;
            }
            Application.Current.Dispatcher.Invoke(delegate
            {
                action();
            });
        }

        protected Dictionary<DayOfWeek, List<Event>> GetEarliestEventPerDay(DateTime date, bool justDay)
        {
            Dictionary<DayOfWeek, List<Event>> dictionary = new Dictionary<DayOfWeek, List<Event>>();
            DateTime testDate = date.Date;
            for (int i = 0; i < 7; i++)
            {
                List<Event> list = (from e in CalendarCtrl.Events
                                    where e.Start.Date == testDate && !e.IsMakespanEvent && !e.IsShadowEvent
                                    select e into o
                                    orderby o.Start
                                    select o).ToList();
                if (list.Any())
                {
                    dictionary[testDate.DayOfWeek] = list;
                }
                if (justDay || testDate > DateTime.MaxValue - TimeSpan.FromDays(1.0))
                {
                    break;
                }
                testDate += TimeSpan.FromDays(1.0);
            }
            return dictionary;
        }

        private void CalendarCtrl_OnViewModeChange(object sender, ViewModeChangeEventArgs e)
        {
            EnsureEarliestCalendarEventIsShown();
        }

        protected void EnsureEarliestCalendarEventIsShown()
        {
            if (!_useCalandar || CalendarCtrl == null || !CalendarCtrl.Events.Any() || CalendarCtrl.Mode == Mode.Month)
            {
                return;
            }
            CalendarCtrl.GetDayAndWeekScroll(out var earliestViewHour, out var latestViewHour, out var firstDay, out var _);
            _ = latestViewHour;
            _ = earliestViewHour;
            Dictionary<DayOfWeek, List<Event>> earliestEventPerDay = GetEarliestEventPerDay(firstDay, CalendarCtrl.Mode == Mode.Day);
            if (!earliestEventPerDay.Any())
            {
                return;
            }
            List<Event> list = new List<Event>();
            foreach (List<Event> value in earliestEventPerDay.Values)
            {
                list.AddRange(value);
            }
            list = list.OrderBy((Event e) => e.Start).ToList();
            if (!list.Where((Event e) => (e.Start - e.Start.Date).TotalHours > earliestViewHour && (e.End - e.End.Date).TotalHours < latestViewHour).Any())
            {
                int topHour = (int)(list[0].Start - list[0].Start.Date).TotalHours;
                CalendarCtrl.DayAndWeekScroll(topHour);
            }
        }

        protected void GeneratePlateProcessTemplate(PrimaryPlateProcessUiInfo plateProcessUiInfo, Dictionary<string, string> variableAssignments = null)
        {
            if (_selectedSchedulingStrategy == null)
            {
                return;
            }
            Program currentProgram = ProgramManager.CurrentProgram;
            WorkcellProcess workcellProcess = currentProgram.Assays.First((WorkcellProcess w) => w.Name == plateProcessUiInfo.WorkcellProcessName);
            if (workcellProcess == null)
            {
                throw new InvalidOperationException("No WorkcellProcess '" + plateProcessUiInfo.WorkcellProcessName + "'.");
            }
            if (workcellProcess.SubProcesses == null || !workcellProcess.SubProcesses.Any())
            {
                throw new InvalidOperationException("WorkcellProcess '" + plateProcessUiInfo.WorkcellProcessName + "' has no subprocesses.");
            }
            PlateProcess plateProcess = workcellProcess.SubProcesses.First((Process p) => p.Name == plateProcessUiInfo.PlateProcessName) as PlateProcess;
            if (plateProcess == null)
            {
                throw new InvalidOperationException("No PlateProcess named '" + plateProcessUiInfo.PlateProcessName + "'");
            }
            ObservableCollection<InstrumentOccupationEvent> events = _selectedSchedulingStrategy.BuildEvents(plateProcessUiInfo.WorkcellProcessName, plateProcess, _scheduleGanttChartRelativeStartTime, 0, variableAssignments, currentProgram).Events;
            List<GanttTask> list = new List<GanttTask>();
            foreach (InstrumentOccupationEvent item in (IEnumerable<InstrumentOccupationEvent>)events)
            {
                if (AvailableRobots != null)
                {
                    InstrumentOccupationEvent.UpdateBrushColor(item, AvailableRobots);
                }
                list.Add(new GanttTask(item));
            }
            plateProcessUiInfo.TemplateGanttRow = new GanttRow(plateProcessUiInfo.PlateProcessName, "", list);
            plateProcessUiInfo.SinglePlateTimeMin = (plateProcessUiInfo.TemplateGanttRow.EndTime - plateProcessUiInfo.TemplateGanttRow.StartTime).TotalMinutes.ToString("F2") + " min.";
        }

        protected void GenerateAllPlateProcessUIInfo()
        {
            _allPlateProcessUiInfo.Clear();
            GetCurrentTime();
            new List<string>();
            foreach (PlateProcessProperties allPlateProcessProperty in _allPlateProcessProperties)
            {
                PrimaryPlateProcessUiInfo primaryPlateProcessUiInfo = new PrimaryPlateProcessUiInfo
                {
                    WorkcellProcessName = allPlateProcessProperty.WorkcellProcessName,
                    PlateProcessName = allPlateProcessProperty.PlateProcessName
                };
                _allPlateProcessUiInfo.Add(primaryPlateProcessUiInfo);
                primaryPlateProcessUiInfo.ScheduleGanttRows = null;
                primaryPlateProcessUiInfo.ScheduleEvents = null;
                if (allPlateProcessProperty.IsEmptyProcess)
                {
                    primaryPlateProcessUiInfo.WorklistTableName = "";
                    primaryPlateProcessUiInfo.TemplateGanttRow = null;
                    primaryPlateProcessUiInfo.SinglePlateTimeMin = "";
                    continue;
                }
                try
                {
                    GeneratePlateProcessTemplate(primaryPlateProcessUiInfo);
                    if (!allPlateProcessProperty.GetFromStorage_InstrumentProcesses.Any())
                    {
                        primaryPlateProcessUiInfo.WorklistTableName = "<No storage access>";
                    }
                    else if (allPlateProcessProperty.IsValidStrategySelected)
                    {
                        primaryPlateProcessUiInfo.WorklistTableName = allPlateProcessProperty.GetFromStorage_InstrumentProcesses.ElementAt(0).Value;
                    }
                    else
                    {
                        primaryPlateProcessUiInfo.WorklistTableName = "<'From Worklist' not selected>";
                    }
                }
                catch (Exception)
                {
                    primaryPlateProcessUiInfo.WorklistTableName = "Failed to parse events for " + allPlateProcessProperty.WorkcellProcessName + " / " + allPlateProcessProperty.PlateProcessName;
                    primaryPlateProcessUiInfo.TemplateGanttRow = null;
                    primaryPlateProcessUiInfo.SinglePlateTimeMin = "";
                }
            }
        }

        protected PrimaryPlateProcessUiInfo GetPlateProcessUiInfo(string workcellProcessName, string plateProcessName)
        {
            if (ProgramManager == null || ProgramManager.CurrentProgram == null || SelectedWorkcellProcess == null || SelectedPlateProcess == null)
            {
                return null;
            }
            if (_allPlateProcessUiInfo == null || !_allPlateProcessUiInfo.Any())
            {
                GenerateAllPlateProcessUIInfo();
            }
            return _allPlateProcessUiInfo.FirstOrDefault((PrimaryPlateProcessUiInfo p) => workcellProcessName == p.WorkcellProcessName && plateProcessName == p.PlateProcessName);
        }

        protected PrimaryPlateProcessUiInfo GetSelectedPlateProcessUiInfo()
        {
            if (ProgramManager == null || ProgramManager.CurrentProgram == null || SelectedWorkcellProcess == null || SelectedPlateProcess == null)
            {
                return null;
            }
            return GetPlateProcessUiInfo(SelectedWorkcellProcess.Name, SelectedPlateProcess.Name);
        }

        protected void UpdatePendingBarcodeDisplay(PrimaryPlateProcessUiInfo plateProcessUiInfo)
        {
            if (plateProcessUiInfo != null && plateProcessUiInfo.Barcodes != null && plateProcessUiInfo.Barcodes.Any())
            {
                BarcodeDisplayItemList = new ObservableCollection<string>(plateProcessUiInfo.Barcodes);
            }
            else
            {
                BarcodeDisplayItemList = new ObservableCollection<string>();
            }
        }

        protected List<InstrumentOccupationEvent> ScheduleNewBarcodes(List<ReschedulePendingRecord> reschedulePendingRecords, IAssayPlannerStaticSchedulingStrategy staticSchedulingStrategy, List<InstrumentOccupationEvent> preExistingEvents, DateTime timeOfScheduleStart, Dictionary<string, string> variableValues)
        {
            _schedule.Events = ((preExistingEvents == null) ? new ObservableCollection<InstrumentOccupationEvent>() : new ObservableCollection<InstrumentOccupationEvent>(preExistingEvents));
            List<string> list = new List<string>();
            List<InstrumentOccupationEvent> list2 = new List<InstrumentOccupationEvent>();
            foreach (ReschedulePendingRecord parameter in reschedulePendingRecords)
            {
                WorkcellProcess workcellProcess = ProgramManager.CurrentProgram.Assays.FirstOrDefault((WorkcellProcess a) => a.Name == parameter.WorkcellProcessName);
                if (workcellProcess == null)
                {
                    Trace("Error: Unable to locate Workcell Process '" + parameter.WorkcellProcessName + "'.");
                    continue;
                }
                if (parameter.Barcodes.Count != 0)
                {
                    list.AddRange(parameter.Barcodes);
                    PlateProcess plateProcess = workcellProcess.SubProcesses.FirstOrDefault((Process p) => p.Name == parameter.PlateProcessName) as PlateProcess;
                    if (workcellProcess == null)
                    {
                        Trace("Error: Unable to locate Plate Process '" + parameter.PlateProcessName + "' in Workcell Process '" + parameter.WorkcellProcessName + "'.");
                    }
                    staticSchedulingStrategy.AddToSchedule(parameter.WorkcellProcessName, plateProcess, parameter.Barcodes.Count, _schedule, timeOfScheduleStart, variableValues, ProgramManager.CurrentProgram);
                }
                foreach (InstrumentOccupationEvent item in _schedule.Events.Where((InstrumentOccupationEvent e) => e.PlateIndex != 0))
                {
                    item.Barcode = list[item.PlateIndex - 1];
                    list2.Add(item);
                }
            }
            return list2;
        }

        protected void ScheduleTasksFromBarcodes(PrimaryPlateProcessUiInfo plateProcessUiInfo, DateTime? requesteStartTime = null, Dictionary<string, List<ScheduledEventsInfo>> allExistingEvents = null, TimeSequence<TimeBlock> exclusionBlocks = null, Dictionary<string, string> variableValues = null)
        {
            plateProcessUiInfo.ScheduleGanttRows = null;
            plateProcessUiInfo.ScheduleEvents = null;
            if (!requesteStartTime.HasValue || !requesteStartTime.HasValue)
            {
                requesteStartTime = _scheduleGanttChartRelativeStartTime;
            }
            if (plateProcessUiInfo.TemplateGanttRow == null || plateProcessUiInfo.Barcodes == null || !plateProcessUiInfo.Barcodes.Any())
            {
                return;
            }
            List<InstrumentOccupationEvent> list = new List<InstrumentOccupationEvent>();
            if (allExistingEvents != null)
            {
                foreach (KeyValuePair<string, List<ScheduledEventsInfo>> allExistingEvent in allExistingEvents)
                {
                    foreach (ScheduledEventsInfo item2 in allExistingEvent.Value)
                    {
                        list.AddRange(item2.Events);
                    }
                }
            }
            if (exclusionBlocks != null)
            {
                for (int i = 0; i < exclusionBlocks.Count; i++)
                {
                    TimeBlock timeBlock = exclusionBlocks[i];
                    list.Add(new InstrumentExclusionEvent(timeBlock.Start, timeBlock.End - timeBlock.Start, Colors.DarkGray));
                }
            }
            ReschedulePendingRecord item = new ReschedulePendingRecord
            {
                WorkcellProcessName = plateProcessUiInfo.WorkcellProcessName,
                PlateProcessName = plateProcessUiInfo.PlateProcessName,
                Barcodes = plateProcessUiInfo.Barcodes
            };
            List<InstrumentOccupationEvent> list2 = ScheduleNewBarcodes(new List<ReschedulePendingRecord> { item }, _selectedSchedulingStrategy, list, requesteStartTime.Value, variableValues);
            if (list2.Count() != 0)
            {
                Trace("BuildGanttChartFromScheduledEvents " + _schedule.Events.Count);
                _schedule.Events.Min((InstrumentOccupationEvent e) => e.StartTime);
                plateProcessUiInfo.ScheduleGanttRows = CreateTaskRowsFromEvents(list2, AvailableRobots, "new", TimeSpan.Zero, null);
                plateProcessUiInfo.ScheduleEvents = list2.ToList();
            }
        }

        protected virtual void UpdateScheduleGanttChart(PrimaryPlateProcessUiInfo plateProcessUiInfo, bool showTimeAsSpan = false, List<List<GanttRow>> allExistingGanttRows = null)
        {
            List<GanttRow> list = null;
            ScheduleGanttChartCtrl.ClearRows();
            if (plateProcessUiInfo == null || plateProcessUiInfo.Barcodes == null || !plateProcessUiInfo.Barcodes.Any())
            {
                return;
            }
            DateTime dateTime = plateProcessUiInfo.ScheduleGanttRows.Min((GanttRow r) => r.StartTime);
            DateTime dateTime2 = plateProcessUiInfo.ScheduleGanttRows.Max((GanttRow r) => r.EndTime);
            if (allExistingGanttRows != null && allExistingGanttRows.Any())
            {
                list = new List<GanttRow>();
                foreach (GanttRow scheduleGanttRow in plateProcessUiInfo.ScheduleGanttRows)
                {
                    list.Add(scheduleGanttRow);
                }
                foreach (List<GanttRow> allExistingGanttRow in allExistingGanttRows)
                {
                    list.AddRange(allExistingGanttRow);
                }
            }
            else
            {
                list = plateProcessUiInfo.ScheduleGanttRows;
            }
            ScheduleGanttChartCtrl.SetGridLinesTimeline();
            ScheduleGanttChartCtrl.SetGanttChartData(list);
            TimeSpan timeSpan = TimeSpan.FromMinutes(2.0);
            _scheduleGanttChartViewHelper.UpdateStartAndSpan(dateTime - timeSpan, dateTime2 - dateTime + timeSpan + timeSpan);
        }

        protected void MarshalExistingJobDataAndCalendarConflicts(WorkcellProcess selectedWorkcellProcess, IEnumerable<IAssayData> table, Dictionary<string, List<ScheduledEventsInfo>> allExistingEventInfo, TimeSequence<TimeBlock> allConflictingCalendarEvents)
        {
            allExistingEventInfo.Clear();
            foreach (IAssayData item in table)
            {
                int cycleIndex;
                string error;
                List<ScheduledEventsInfo> scheduledEventsInfo = JobData.GetScheduledEventsInfo(item as JobData, out cycleIndex, out error);
                if (scheduledEventsInfo != null && scheduledEventsInfo.Any())
                {
                    allExistingEventInfo.Add(item.RunId, scheduledEventsInfo);
                }
            }
            if (allConflictingCalendarEvents == null)
            {
                return;
            }
            allConflictingCalendarEvents.Clear();
            foreach (IAssayData item2 in selectedWorkcellProcess.AllowSimultaneousExecution ? table.Where((IAssayData a) => (a.Assay != null && !a.Assay.AllowSimultaneousExecution) || a.AssayName == selectedWorkcellProcess.Name) : table)
            {
                allConflictingCalendarEvents.OR(new TimeBlock
                {
                    Tag = item2,
                    Start = item2.StartTime.Value,
                    End = item2.EndTime.Value
                });
            }
        }

        protected void MarshalExistingJobDataAndCalendarConflictsForMultipleWCPs(IEnumerable<WorkcellProcess> selectedWorkcellProcesses, IEnumerable<IAssayData> table, Dictionary<string, List<ScheduledEventsInfo>> allExistingEventInfo, Dictionary<string, TimeSequence<TimeBlock>> allConflictingCalendarEventsByWCP)
        {
            if (allExistingEventInfo != null)
            {
                allExistingEventInfo.Clear();
                foreach (IAssayData item in table)
                {
                    int cycleIndex;
                    string error;
                    List<ScheduledEventsInfo> scheduledEventsInfo = JobData.GetScheduledEventsInfo(item as JobData, out cycleIndex, out error);
                    if (scheduledEventsInfo != null && scheduledEventsInfo.Any())
                    {
                        allExistingEventInfo.Add(item.RunId, scheduledEventsInfo);
                    }
                }
            }
            if (allConflictingCalendarEventsByWCP == null)
            {
                return;
            }
            allConflictingCalendarEventsByWCP.Clear();
            foreach (WorkcellProcess selectedWorkcellProcess in selectedWorkcellProcesses)
            {
                string name = selectedWorkcellProcess.Name;
                if (allConflictingCalendarEventsByWCP.ContainsKey(name))
                {
                    continue;
                }
                allConflictingCalendarEventsByWCP.Add(selectedWorkcellProcess.Name, new TimeSequence<TimeBlock>());
                foreach (IAssayData item2 in selectedWorkcellProcess.AllowSimultaneousExecution ? table.Where((IAssayData a) => (a.Assay != null && !a.Assay.AllowSimultaneousExecution) || a.AssayName == selectedWorkcellProcess.Name) : table)
                {
                    allConflictingCalendarEventsByWCP[selectedWorkcellProcess.Name].OR(new TimeBlock
                    {
                        Tag = item2,
                        Start = item2.StartTime.Value,
                        End = item2.EndTime.Value
                    });
                }
            }
        }

        public static DateTime FindNextWorkday9AM(DateTime earliest, int amHour = 9)
        {
            DateTime result = earliest;
            TimeSpan timeSpan = TimeSpan.FromHours(amHour) - result.TimeOfDay;
            if (timeSpan < TimeSpan.Zero)
            {
                timeSpan += TimeSpan.FromDays(1.0);
            }
            result += timeSpan;
            if (result.DayOfWeek == DayOfWeek.Saturday)
            {
                result += TimeSpan.FromDays(2.0);
            }
            else if (result.DayOfWeek == DayOfWeek.Sunday)
            {
                result += TimeSpan.FromDays(1.0);
            }
            return result;
        }

        public static IEnumerable<string> GetRunIdsValidForRunAfter(IEnumerable<IAssayData> table, string runId, out string error)
        {
            IEnumerable<string> source = from w in table
                                         where w.Status == AssayStatus.Scheduled || w.Status == AssayStatus.Running
                                         select w into s
                                         select s.RunId;
            IEnumerable<string> alreadySelectedForRunAfter = from w in table
                                                             where w.Status == AssayStatus.Scheduled && !string.IsNullOrEmpty(w.RunAfter)
                                                             select w into s
                                                             select s.RunAfter;
            IEnumerable<string> result = source.Where((string s) => !alreadySelectedForRunAfter.Contains(s));
            error = "";
            if (!string.IsNullOrEmpty(runId))
            {
                if (!table.Where((IAssayData t) => t.RunId == runId).Any())
                {
                    error = "It does not exist";
                    return result;
                }
                if (!source.Where((string t) => t == runId).Any())
                {
                    error = "It is not currently scheduled or running";
                    return result;
                }
                if (alreadySelectedForRunAfter.Contains(runId))
                {
                    error = "It is already selected as RunAfter on another job";
                }
            }
            return result;
        }

        public static IEnumerable<string> GetRunIdsValidForRunAfter(IEnumerable<IAssayData> table)
        {
            string error;
            return GetRunIdsValidForRunAfter(table, null, out error);
        }

        public static IEnumerable<JobData> GetRelatedCalendarEvents(IEnumerable<IAssayData> table, JobData jobData)
        {
            List<JobData> list = new List<JobData>();
            if (jobData != null && (jobData.Category == "AP" || jobData.Category == "BP"))
            {
                if (string.IsNullOrEmpty(jobData.ParentId))
                {
                    list.Add(jobData);
                }
                else if (table != null && table.Any())
                {
                    list = (from s in table
                            select s as JobData into e
                            where e.ParentId == jobData.ParentId
                            select e).ToList();
                }
            }
            return list;
        }

        public static List<GanttRow> CreateTaskRowsFromEvents(IEnumerable<InstrumentOccupationEvent> events, IEnumerable<Instrument> availableRobots, string runId, TimeSpan shiftStartTime, JobData jobData)
        {
            List<GanttRow> list = new List<GanttRow>();
            foreach (InstrumentOccupationEvent @event in events)
            {
                if (availableRobots != null)
                {
                    InstrumentOccupationEvent.UpdateBrushColor(@event, availableRobots);
                }
                GanttRowTag ganttRowTag = new GanttRowTag(@event.Barcode, @event.PlateProcess, @event.WorkcellProcess, runId);
                GanttRowTag testTag = null;
                GanttRow ganttRow = list.FirstOrDefault((GanttRow r) => (testTag = r.Tag as GanttRowTag) != null && ganttRowTag.Equals(testTag));
                if (ganttRow == null)
                {
                    string text = ganttRowTag.ToString();
                    string toolTip = text;
                    list.Add(ganttRow = new GanttRow(@event.Barcode, text, toolTip, null, ganttRowTag));
                }
                GanttTask ganttTask = new GanttTask(@event);
                if (shiftStartTime != TimeSpan.Zero)
                {
                    ganttTask.ShiftStartTime(shiftStartTime);
                }
                ganttRow.AddTask(ganttTask);
            }
            return list;
        }

        public static Dictionary<string, TimeBlock> GetBarcodesAndTiming(IEnumerable<InstrumentOccupationEvent> events)
        {
            Dictionary<string, TimeBlock> dictionary = new Dictionary<string, TimeBlock>();
            Dictionary<string, List<InstrumentOccupationEvent>> dictionary2 = new Dictionary<string, List<InstrumentOccupationEvent>>();
            foreach (InstrumentOccupationEvent @event in events)
            {
                if (!dictionary2.ContainsKey(@event.Barcode))
                {
                    dictionary2.Add(@event.Barcode, new List<InstrumentOccupationEvent>());
                }
                dictionary2[@event.Barcode].Add(@event);
            }
            foreach (KeyValuePair<string, List<InstrumentOccupationEvent>> item in dictionary2)
            {
                DateTime start = item.Value.Min((InstrumentOccupationEvent e) => e.StartTime);
                DateTime end = item.Value.Max((InstrumentOccupationEvent e) => e.EndTime);
                dictionary.Add(item.Key, new TimeBlock
                {
                    Start = start,
                    End = end
                });
            }
            return dictionary;
        }

        public static void DefaultGetJobDataGanttRows(JobData jobData, IEnumerable<Instrument> availableRobots, List<List<GanttRow>> listOfGanttRows, out string error)
        {
            listOfGanttRows.Clear();
            int cycleIndex;
            foreach (ScheduledEventsInfo item in JobData.GetScheduledEventsInfo(jobData, out cycleIndex, out error))
            {
                listOfGanttRows.Add(CreateTaskRowsFromEvents(item.Events, availableRobots, jobData.RunId, TimeSpan.Zero, jobData));
            }
        }

        protected void DefaultStartWorklistBasedWorkcellProcess(JobData jobData, List<string> errors)
        {
            errors.Clear();
            List<PlateProcessProperties> differentTableNames = new List<PlateProcessProperties>();
            Dictionary<string, List<PlateProcessProperties>> duplicateTableNameOwners = new Dictionary<string, List<PlateProcessProperties>>();
            List<PlateProcessProperties> source = PlateProcessProperties.AssemblePlateProcessProperties(ProgramManager.CurrentProgram, differentTableNames, duplicateTableNameOwners);
            int cycleIndex;
            string error;
            List<ScheduledEventsAndWorklistInfo> scheduledEventsAndWorklistInfo = JobData.GetScheduledEventsAndWorklistInfo(jobData, out cycleIndex, out error);
            if (scheduledEventsAndWorklistInfo == null || !scheduledEventsAndWorklistInfo.Any())
            {
                errors.Add("Unable To Resolve ScheduledEventsAndWorklistInfo");
                return;
            }
            foreach (ScheduledEventsAndWorklistInfo info in scheduledEventsAndWorklistInfo)
            {
                PlateProcessProperties plateProcessProperties = source.FirstOrDefault((PlateProcessProperties p) => p.PlateProcessName == info.PrimaryPlateProcessName && p.WorkcellProcessName == jobData.AssayName);
                if (!plateProcessProperties.IsReadyToSchedule)
                {
                    if (plateProcessProperties.IsTableNameDuplicated)
                    {
                        errors.Add("The table name is duplicated accross multiple plate processes.");
                    }
                    if (plateProcessProperties.IsMultipleGetsWithDifferentTables)
                    {
                        errors.Add("There are multiple get-plate operations in a storage pool with different worklist names.");
                    }
                    if (!plateProcessProperties.IsValidStrategySelected)
                    {
                        errors.Add("A valid get-plate strategy is not selected.");
                    }
                    if (plateProcessProperties.IsWorkcellDeadlockDetectionEnabled)
                    {
                        errors.Add("The Workcell 'Show Timeout Warning' option is not disabled.");
                    }
                    if (plateProcessProperties.IsEmptyProcess)
                    {
                        errors.Add("This is an empty plate process.");
                    }
                    break;
                }
                if (!ProgramManager.CurrentProgram.ScheduleDataTableManager.ContainsTable(info.PlateProcessWorklistName) || info.ClearWorklist)
                {
                    ProgramManager.CurrentProgram.ScheduleDataTableManager.CreateOrClearTable(info.PlateProcessWorklistName, new string[5] { "Barcode", "Time", "Data", "EstimatedDuration", "Batch" });
                }
                Dictionary<string, TimeBlock> barcodesAndTiming = GetBarcodesAndTiming(info.Events);
                ObservableDataTableCollection<TimePointWorklistItem> observableDataTableCollection = ProgramManager.CurrentProgram.ScheduleDataTableManager.LoadCollectionFromTable<TimePointWorklistItem>(info.PlateProcessWorklistName);
                foreach (KeyValuePair<string, TimeBlock> item in barcodesAndTiming)
                {
                    observableDataTableCollection.Add(new TimePointWorklistItem
                    {
                        Barcode = item.Key,
                        Time = item.Value.Start.ToString(Clock.Get().DateTimeFormat),
                        Data = info.EventData,
                        EstimatedDuration = (item.Value.End - item.Value.Start).ToString(),
                        Batch = jobData.ParentId + " Cycle " + cycleIndex
                    });
                }
            }
        }

        public static string DefaultCalendarToolTip(IAssayData assayData, IEnumerable<IAssayData> allAssayData)
        {
            string text = "";
            JobData jobData = assayData as JobData;
            text = ((jobData == null) ? ("RunId: " + assayData.RunId + Environment.NewLine + "User: " + assayData.ScheduledBy) : ("User Label: " + jobData.UserLabel + Environment.NewLine + "User: " + assayData.ScheduledBy + Environment.NewLine + "WCP: " + assayData.AssayName + Environment.NewLine + "RunId: " + assayData.RunId));
            text = text + Environment.NewLine + "Status: " + assayData.Status;
            if (!string.IsNullOrEmpty(assayData.Notes))
            {
                text = text + Environment.NewLine + assayData.Notes;
            }
            return text;
        }

        public static string DefaultCalendarAnnotation(IAssayData assayData, IEnumerable<IAssayData> allAssayData)
        {
            string text = "";
            JobData jobData = assayData as JobData;
            if (jobData != null)
            {
                return "User Label: " + jobData.UserLabel + Environment.NewLine + "User: " + assayData.ScheduledBy + Environment.NewLine + "RunId: " + assayData.RunId;
            }
            return "RunId: " + assayData.RunId + Environment.NewLine + "User: " + assayData.ScheduledBy;
        }

        public static string DefaultPlateLabelGanttTooltip(IAssayData assayData, string barcode, string workcellProcess, string runId)
        {
            string text = "Barcode: " + barcode + Environment.NewLine;
            JobData jobData = assayData as JobData;
            if (jobData != null)
            {
                return text + "User Label: " + jobData.UserLabel + Environment.NewLine + "User: " + assayData.ScheduledBy + Environment.NewLine + "WCP: " + assayData.AssayName + Environment.NewLine + "RunId: " + assayData.RunId;
            }
            return text + "RunId: " + assayData.RunId + Environment.NewLine + "User: " + assayData.ScheduledBy + Environment.NewLine + "WCP: " + assayData.AssayName;
        }
    }
}
