using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Converts;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Documents;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Run;
using BioFoundry.ApplicationManager.Scheduling;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Common.MessageSentEvent;
using BioFoundry.Controls.Languages;
using BioFoundry.RunModule.Views;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel.Composition;
using System.Linq;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WPFMDI;
using WorkcellProcess = BioFoundry.ApplicationManager.Processes.WorkcellProcess;

namespace BioFoundry.RunModule.ViewModels
{
    //[Export(typeof(RunViewModel))] 
    public class RunViewModel : BindableBase, IRunViewModel
    {

        private readonly IRegionManager _regionManager;
        private readonly IEventAggregator _ea;

        #region 折叠左侧栏
        private string title;
        public string Title
        {
            get { return title; }
            set { title = value; RaisePropertyChanged(); }
        }

        private Visibility _ExpanderVisibility = Visibility.Hidden;
        public Visibility ExpanderVisibility
        {
            get { return _ExpanderVisibility; }
            set { SetProperty(ref _ExpanderVisibility, value); }
        }

        private Visibility _PaletteVisibility;
        public Visibility PaletteVisibility
        {
            get { return _PaletteVisibility; }
            set { SetProperty(ref _PaletteVisibility, value); }
        }

        private double _SelfWidth = 208;
        public double SelfWidth
        {
            get { return _SelfWidth; }
            set { SetProperty(ref _SelfWidth, value); }
        }
        #endregion

        // [Import]
        public LogEventViewModel LogEventViewModel { get; } = BootStrapper.GetInstance<LogEventViewModel>();

        private int TimerIndex;
        private Timer Timer = new Timer();
        private bool _isActive;
        private bool EnableLoggingPrivate = true;
        private bool FastSimulationPrivate;
        private bool DisableGanttChartPrivate;
        private bool UpdateGanttAfterStop;
        private bool SimulationModePrivate;
        private bool NotRunningPrivate = true;
        private bool ShowLaunchAdditionalProcessButtonPrivate;
        private bool ShowRunToolbarButtonsPrivate = true;

        private string SimTimeDisplayPrivate;

        private double IntegrationWidthPrivate = 900;
        private double IntegrationHeightPrivate = 500;

        private DataTableDescription SelectedTablePrivate;
        private Instrument SelectedInstrumentPrivate;
        private object InstrumentStatusViewPrivate;
        private ObservableCollection<object> InstrumentStatusViewsPrivate;
        private IDocument WorkflowDocumentPrivate;
        // [Import]
        private IMessagingService MessagingService = BootStrapper.GetInstance<IMessagingService>();
        // [Import]
        private SelectionManager SelectionManager = BootStrapper.GetInstance<SelectionManager>();
        private Process StartupProcessPrivate = PlateProcess.New("Startup");
        private RuntimeDataManager RuntimeDataManagerPrivate;
        private WorkcellProcess SelectedWorkcellProcessPrivate;
        private IRuntimeDataView SelectedRuntimeDataViewPrivate;
        private ObservableCollection<DataTableDescription> TablesPrivate;

        //   private RunLogWindow RunLogWindow;


        public ProgramManager ProgramManager
        {
            get
            {
                return BootStrapper.GetInstance<ProgramManager>();
            }
        }
        public ObservableCollection<WorkcellProcess> WorkcellProcesses
        {
            get
            {
                if (ProgramManager == null || ProgramManager.CurrentProgram == null)
                {
                    return null;
                }
                return ProgramManager.CurrentProgram.Assays;
            }
        }

        public bool EnableLogging
        {
            get
            {
                return EnableLoggingPrivate;
            }
            set
            {
                SetProperty(ref EnableLoggingPrivate, value);
            }
        }

        public bool FastSimulation
        {
            get
            {
                return FastSimulationPrivate;
            }
            set
            {
                if (FastSimulationPrivate != value)
                {
                    SetProperty(ref FastSimulationPrivate, value);
                    OnFastSimulationChanged();
                }
            }
        }

        public bool DisableGanttChart
        {
            get
            {
                return DisableGanttChartPrivate;
            }
            set
            {
                SetProperty(ref DisableGanttChartPrivate, value);
            }
        }

        public IRuntimeDataView SelectedRuntimeDataView
        {
            get
            {
                if (SelectedRuntimeDataViewPrivate == null && ProgramManager != null && RuntimeDataViews != null)
                {
                    string name = ProgramManager.GlobalConfigurationManager.GetOrDefault("Name of last runtime data view", string.Empty);
                    IRuntimeDataView runtimeDataView = RuntimeDataViews.FirstOrDefault((IRuntimeDataView v) => v.Name == name);
                    if (runtimeDataView != null)
                    {
                        SelectedRuntimeDataViewPrivate = runtimeDataView;
                    }
                }
                return SelectedRuntimeDataViewPrivate!;
            }

            set
            {
                if (SelectedRuntimeDataViewPrivate == value)
                {
                    return;
                }
                SetProperty(ref SelectedRuntimeDataViewPrivate!, value);
                if (ProgramManager != null && value != null)
                {
                    ProgramManager.GlobalConfigurationManager.Set("Name of last runtime data view", value.Name);
                    UIHelper.RunOnGuiThread(delegate
                    {
                        UpdateGanttChart();
                    });
                }
            }
        }

        public ObservableCollection<UIElement> ApplicationBarControls => new ObservableCollection<UIElement>
        {
            //new SimulationControl
            //{
            //    DataContext = this
            //},
            //new TextBlock
            //{
            //    Text = "|",
            //    Foreground = Brushes.White,
            //    VerticalAlignment = VerticalAlignment.Center,
            //    Margin = new Thickness(0.0, 0.0, 10.0, 3.0)
            //},
            //new RunLogButtonControl
            //{
            //    DataContext = this
            //}
        };

        public string SimTimeDisplay
        {
            get
            {
                return SimTimeDisplayPrivate;
            }
            set
            {
                SetProperty(ref SimTimeDisplayPrivate, value);
            }
        }

        public Clock Clock => Clock.Get();
        private DateTime _CurJobStartTime;
        public DateTime CurJobStartTime { get { return _CurJobStartTime; } set { SetProperty(ref _CurJobStartTime, value); } }

        private TimeSpan _CurJobRunTime;
        public TimeSpan CurJobRunTime { get { return _CurJobRunTime; } set { SetProperty(ref _CurJobRunTime, value); } }
        public bool SimulationMode
        {
            get
            {
                return SimulationModePrivate;
            }
            set
            {
                if (SimulationModePrivate != value)
                {
                    SetProperty(ref SimulationModePrivate, value);
                    if (ProgramManager != null && ProgramManager.CurrentProgram != null)
                    {
                        ProgramManager.CurrentProgram.IsInSimulationMode = value;
                    }

                    _ea.GetEvent<RunModelSwitchEvent>().Publish(value);
                }
            }
        }


        public bool NotRunning
        {
            get
            {
                return NotRunningPrivate;
            }
            set
            {
                SetProperty(ref NotRunningPrivate, value);
            }
        }

        public double IntegrationWidth
        {
            get
            {
                return IntegrationWidthPrivate;
            }
            set
            {
                SetProperty(ref IntegrationWidthPrivate, value);
            }
        }

        public double IntegrationHeight
        {
            get
            {
                return IntegrationHeightPrivate;
            }
            set
            {
                SetProperty(ref IntegrationHeightPrivate, value);
            }
        }


        public StartupHelper StartupHelper { get; set; }

        public XRelayCommand ResetSimTime { get; set; }

        public Instrument SelectedInstrument
        {
            get
            {
                return SelectedInstrumentPrivate;
            }
            set
            {
                SetProperty(ref SelectedInstrumentPrivate, value);
            }
        }

        public ObservableCollection<object> InstrumentStatusViews
        {
            get
            {
                return InstrumentStatusViewsPrivate;
            }
            set
            {
                SetProperty(ref InstrumentStatusViewsPrivate, value);
            }
        }

        public object InstrumentStatusView
        {
            get
            {
                return InstrumentStatusViewPrivate;
            }
            set
            {
                SetProperty(ref InstrumentStatusViewPrivate, value);
            }
        }

        public IDocument WorkflowDocument
        {
            get
            {
                return WorkflowDocumentPrivate;
            }
            set
            {
                if (WorkflowDocumentPrivate != value)
                {
                    SetProperty(ref WorkflowDocumentPrivate, value);
                    RaisePropertyChanged("WorkflowDocumentView");
                }
            }
        }

        public object WorkflowDocumentView
        {
            get
            {
                object obj = (!(WorkflowDocument is Procedure)) ?
                    ((WorkflowDocument == null) ? null : WorkflowDocument.GetView(ViewContext.Control))
                    : (WorkflowDocument as Procedure).GetView(ViewContext.Control, this);
                if (obj != null && obj is WorkFlowView)
                {
                    (obj as WorkFlowView).IsEditable = false;
                }
                return obj;
            }
        }

        public SortableObservableCollection<Procedure> Procedures
        {
            get
            {
                if (ProgramManager.CurrentProgram == null)
                {
                    return null;
                }
                return ProgramManager.CurrentProgram.Procedures;
            }
        }



        public ObservableCollection<DataTableDescription> Tables
        {
            get
            {
                return TablesPrivate;
            }
            set
            {
                SetProperty(ref TablesPrivate, value);
            }
        }

        public bool RunNewVisible
        {
            get
            {
                if (ProgramManager.CurrentProgram != null && ProgramManager.CurrentProgram.IsRunning && ProgramManager.CurrentProgram.Assays.Count > 1)
                {
                    return true;
                }
                return false;
            }
        }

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

        public DataTableDescription SelectedTable
        {
            get
            {
                return SelectedTablePrivate;
            }
            set
            {
                if (SelectedTablePrivate == value)
                {
                    return;
                }
                UIHelper.RunOnGuiThread(delegate
                {
                    try
                    {
                        if (SelectedRuntimeDataView != null)
                        {
                            SelectedRuntimeDataView.ClearAssaySchedule();
                        }
                        SetProperty(ref SelectedTablePrivate, value);
                        if (EditTable != null)
                        {
                            EditTable.RaiseCanExecuteChanged();
                        }
                        UpdateGanttChart();
                    }
                    catch (Exception exception)
                    {
                        Log.LogException(exception, "RunViewModel - SelectedTable - set");
                    }
                });
            }
        }

        public WorkcellProcess SelectedWorkcellProcess
        {
            get
            {
                if (ProgramManager.CurrentProgram == null || !ProgramManager.CurrentProgram.InstrumentsBuilt)
                {
                    return null;
                }
                if (SelectedWorkcellProcessPrivate == null)
                {
                    SelectedWorkcellProcessPrivate = (WorkcellProcesses != null) ? WorkcellProcesses.FirstOrDefault() : null;
                    if (SelectedWorkcellProcessPrivate != null)
                    {
                        RaisePropertyChanged("SelectedWorkcellProcess");
                    }
                }
                return SelectedWorkcellProcessPrivate;
            }
            set
            {
                if (SelectedWorkcellProcessPrivate != value)
                {
                    if (SelectedWorkcellProcessPrivate != null)
                    {
                        SelectedWorkcellProcessPrivate.IsSelected = false;
                    }
                    if (value != null)
                    {
                        SelectedWorkcellProcessPrivate = value;
                    }
                    else if (SelectedWorkcellProcessPrivate == null && WorkcellProcesses.Count != 0)
                    {
                        SelectedWorkcellProcessPrivate = WorkcellProcesses[0];
                    }
                    if (SelectedWorkcellProcessPrivate != null)
                    {
                        SelectedWorkcellProcessPrivate.IsSelected = true;
                    }
                    UpdateTables();
                    RaisePropertyChanged("SelectedWorkcellProcess");
                    if (!_isActive)
                    {
                        MessagingService.SafePublish(new WorkcellProcessSelectionChangedMessage(this, value));
                    }
                }
            }
        }

        //  [ImportMany(typeof(IRuntimeDataView))]
        public List<IRuntimeDataView> RuntimeDataViews { get; }

        public bool IsReadySetGo => throw new NotImplementedException();

        public bool ShowLaunchAdditionalProcessButton
        {
            get
            {
                return ShowLaunchAdditionalProcessButtonPrivate;
            }
            set
            {
                SetProperty(ref ShowLaunchAdditionalProcessButtonPrivate, value);
            }
        }


        public ICommand CollapseCommand { get; private set; }
        public XRelayCommand<object> Run { get; private set; }

        public XRelayCommand Stop { get; private set; }

        public XRelayCommand Pause { get; private set; }

        public XRelayCommand StepForward { get; private set; }

        public XRelayCommand StepBack { get; private set; }

        public XRelayCommand NextInstrument { get; private set; }

        public XRelayCommand PreviousInstrument { get; private set; }

        public XRelayCommand<object> ShowPutProcedure { get; private set; }

        public XRelayCommand<object> ShowGetProcedure { get; private set; }

        public XRelayCommand<object> LockInstrument { get; private set; }

        public XRelayCommand<object> UnlockInstrument { get; private set; }

        public XRelayCommand SimulateInstrument { get; private set; }

        public XRelayCommand<object> Advanced { get; private set; }

        public XRelayCommand EditTable { get; private set; }

        public XRelayCommand OpenRunLog { get; private set; }

        public XRelayCommand RunNew { get; private set; }

        public XRelayCommand Suspend { get; set; }

        public XRelayCommand Postpone { get; set; }

        public XRelayCommand Cancel { get; set; }

        public XRelayCommand CancelPlate { get; set; }

        public XRelayCommand<object> DisplayLayoutCommand { get; private set; }
        public XRelayCommand<object> DisplayGanttChartCommand { get; private set; }
        public XRelayCommand<object> DisplayProgramCommand { get; private set; }
        public XRelayCommand<object> DisplayLabwareCommand { get; private set; }
        public XRelayCommand<object> DisplayProcessStatusCommand { get; private set; }
        public XRelayCommand<object> DisplayAllViewCommand { get; private set; }


        public RunViewModel(IRegionManager regionManager, IEventAggregator ea)
        {
            _regionManager = regionManager;
            _ea = ea;

            RuntimeDataViews = BootStrapper.GetInstances<IRuntimeDataView>().ToList();

            CollapseCommand = new XRelayCommand<string>(t =>
            {
                switch (t)
                {
                    case "Expand":
                        {
                            ExpanderVisibility = Visibility.Hidden;
                            PaletteVisibility = Visibility.Visible;
                            SelfWidth = 208;
                            break;
                        }
                    case "Collapse":
                        {
                            ExpanderVisibility = Visibility.Visible;
                            PaletteVisibility = Visibility.Hidden;
                            SelfWidth = 22;
                            break;
                        }
                }
            });

            DisplayLayoutCommand = new XRelayCommand<object>(o =>
            {
                var mdiContainer = o as ControlContainer;
                if (mdiContainer == null) return;

                var layoutView = mdiContainer.Children.Where(x => x.Content?.GetType() == typeof(IntegrationCtr)).FirstOrDefault();
                if (layoutView == null)
                {
                    mdiContainer.Children.Add(new ControlChild
                    {
                        //Msg = "台面视图",
                        Msg = LanguageManager.Instance.GetLangValue("Table layout"),
                        Content = new IntegrationCtr(),
                    });
                }
                else
                {
                    mdiContainer.ActiveControlChild = layoutView;
                    mdiContainer.ActiveControlChild.WindowState = WindowState.Maximized;
                }
            });

            DisplayLayoutCommand = new XRelayCommand<object>(o =>
            {
                var mdiContainer = o as ControlContainer;
                if (mdiContainer == null) return;

                var layoutCtr = mdiContainer.Children.Where(x => x.Content?.GetType() == typeof(IntegrationCtr)).FirstOrDefault();
                if (layoutCtr == null)
                {
                    mdiContainer.Children.Add(new ControlChild
                    {
                        //Msg = "台面视图",
                        Msg= LanguageManager.Instance.GetLangValue("Table layout"),
                        Content = new IntegrationCtr(),
                    });
                }
                else
                {
                    mdiContainer.ActiveControlChild = layoutCtr;
                    mdiContainer.ActiveControlChild.WindowState = WindowState.Maximized;
                }
            });

            DisplayGanttChartCommand = new XRelayCommand<object>(o =>
            {
                var mdiContainer = o as ControlContainer;
                if (mdiContainer == null) return;

                var ganttCtr = mdiContainer.Children.Where(x => x.Content?.GetType() == typeof(RuntimeDataView)).FirstOrDefault();
                if (ganttCtr == null)
                {
                    mdiContainer.Children.Add(new ControlChild
                    {
                        //Msg = "甘特图",
                        Msg = LanguageManager.Instance.GetLangValue("Gantt"),
                        Content = new RuntimeDataView(),
                    });
                }
                else
                {
                    mdiContainer.ActiveControlChild = ganttCtr;
                    mdiContainer.ActiveControlChild.WindowState = WindowState.Maximized;
                }
            });

            DisplayProgramCommand = new XRelayCommand<object>(o =>
            {
                var mdiContainer = o as ControlContainer;
                if (mdiContainer == null) return;

                var workflowCtr = mdiContainer.Children.Where(x => x.Content?.GetType() == typeof(WorkflowCtr)).FirstOrDefault();
                if (workflowCtr == null)
                {
                    mdiContainer.Children.Add(new ControlChild
                    {
                        //Msg = "程序视图",
                        Msg = LanguageManager.Instance.GetLangValue("Program View"),
                        Content = new WorkflowCtr(),
                    });
                }
                else
                {
                    mdiContainer.ActiveControlChild = workflowCtr;
                    mdiContainer.ActiveControlChild.WindowState = WindowState.Maximized;
                }
            });

            DisplayProcessStatusCommand = new XRelayCommand<object>(o =>
            {
                var mdiContainer = o as ControlContainer;
                if (mdiContainer == null) return;

                var processCtr = mdiContainer.Children.Where(x => x.Content?.GetType() == typeof(ProcessStatusRecordCtr)).FirstOrDefault();
                if (processCtr == null)
                {
                    mdiContainer.Children.Add(new ControlChild
                    {
                        //Msg = "流程状态",
                        Msg = LanguageManager.Instance.GetLangValue("Process Status"),
                        Content = new ProcessStatusRecordCtr(),
                    });
                }
                else
                {
                    mdiContainer.ActiveControlChild = processCtr;
                    mdiContainer.ActiveControlChild.WindowState = WindowState.Maximized;
                }
            });

            DisplayLabwareCommand = new XRelayCommand<object>(o =>
            {
                var mdiContainer = o as ControlContainer;
                if (mdiContainer == null) return;

                var labwareCtr = mdiContainer.Children.Where(x => x.Content?.GetType() == typeof(LabwareProgressCtr)).FirstOrDefault();
                if (labwareCtr == null)
                {
                    mdiContainer.Children.Add(new ControlChild
                    {
                        //Msg = "日志",
                        Msg = LanguageManager.Instance.GetLangValue("Daily Record"),
                        Content = new LabwareProgressCtr(),
                    });
                }
                else
                {
                    mdiContainer.ActiveControlChild = labwareCtr;
                    mdiContainer.ActiveControlChild.WindowState = WindowState.Maximized;
                }
            });

            DisplayAllViewCommand = new XRelayCommand<object>(o =>
            {
                var mdiContainer = o as ControlContainer;
                if (mdiContainer == null) return;

                mdiContainer.MdiRow = MdiRow.TileVertical;
            });

            StartupHelper = new StartupHelper();
            Suspend = new XRelayCommand(delegate
            {
                ProgramManager.CurrentProgram.ScheduleDataTableManager.SetStatus(SelectedWorkcellProcess, AssayStatus.Suspended);
            }, () => ProgramManager.CurrentProgram != null && (ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused) && SelectedWorkcellProcess != null);

            Postpone = new XRelayCommand(delegate
            {
                ProgramManager.CurrentProgram.ScheduleDataTableManager.SetStatus(SelectedWorkcellProcess, AssayStatus.Postponed);
            }, () => ProgramManager.CurrentProgram != null && (ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused) && SelectedWorkcellProcess != null);

            Cancel = new XRelayCommand(delegate
            {
                ProgramManager.CurrentProgram.ScheduleDataTableManager.SetStatus(SelectedWorkcellProcess, AssayStatus.Canceled);
                ProgramManager.StopProgram();
            }, () => ProgramManager.CurrentProgram != null && (ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused) && SelectedWorkcellProcess != null);

            Dictionary<string, string> parameters = default(Dictionary<string, string>);
            Run = new XRelayCommand<object>(delegate (object o)
            {
                try
                {
                    //ISecurityManager instance = BootStrapper.GetInstance<ISecurityManager>();
                    //if (instance == null || instance.AuthenticateBeforeRun()) { }
                    WorkFlowEngine engine = ProgramManager.Engine;
                    if (engine.IsPaused)
                    {
                        try
                        {
                            engine.UnPause();
                            ProgramManager.ContinueIfRecovery();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error occurred while trying to resume the run: " + ex.Message, "Error Unpausing");
                        }
                    }
                    else
                    {
                        List<string> list = new List<string>();
                        try
                        {
                            bool flag2 = false;
                            ProgramManager.CurrentProgram.CreateDefaultDataTables();
                            foreach (WorkcellProcess assay in ProgramManager.CurrentProgram.Assays)
                            {
                                if (assay.GetAllSubProcesses().Any())
                                {
                                    flag2 = true;
                                }
                            }
                            if (!flag2)
                            {
                                ProgramManager.RunOrContinueCurrentProgram(null);
                            }
                            else
                            {
                                //_ = SelectedTable;
                                //if (WorkcellProcesses.Count <= 1 || ProgramManager.CurrentProgram.IsRunning)
                                //{
                                //    goto IL_01ed;
                                //}
                                //SelectWorkcellProcessToRunWindow selectWorkcellProcessToRunWindow = new SelectWorkcellProcessToRunWindow
                                //{
                                //    Owner = Application.Current.MainWindow,
                                //    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                                //    DataContext = this
                                //};
                                //bool flag3 = false;
                                //if (o is string && !string.IsNullOrWhiteSpace(o.ToString()))
                                //{
                                //    WorkcellProcess workcellProcess2 = WorkcellProcesses.Where((WorkcellProcess w) => w.Name == o.ToString()).FirstOrDefault();
                                //    if (workcellProcess2 != null)
                                //    {
                                //        SelectedWorkcellProcess = workcellProcess2;
                                //        flag3 = true;
                                //    }
                                //}
                                //else if (!_isActive)
                                //{
                                //    SelectedWorkcellProcess = WorkcellProcesses.FirstOrDefault((WorkcellProcess p) => p.IsSelected);
                                //}

                                //if (flag3)
                                //{
                                //    goto IL_01ed;
                                //}
                                //bool? flag4 = selectWorkcellProcessToRunWindow.ShowDialog();
                                //if (flag4.HasValue && flag4.Value)
                                //{
                                //    goto IL_01ed;
                                //}

                                _ = SelectedTable;

                                bool flag3 = false;
                                if (o is string && !string.IsNullOrWhiteSpace(o.ToString()))
                                {
                                    WorkcellProcess workcellProcess2 = WorkcellProcesses.Where((WorkcellProcess w) => w.Name == o.ToString()).FirstOrDefault();
                                    if (workcellProcess2 != null)
                                    {
                                        SelectedWorkcellProcess = workcellProcess2;
                                        flag3 = true;
                                    }
                                }
                                else if (!_isActive)
                                {
                                    SelectedWorkcellProcess = WorkcellProcesses.FirstOrDefault((WorkcellProcess p) => p.IsSelected);
                                }

                            }
                        // goto end_IL_0075;
                        IL_01ed:
                            parameters = SelectedWorkcellProcess.StartupVariableSettings.ToDictionary((StartupVariableSetting x) => x.VariableName, (StartupVariableSetting x) => x.Value);
                            if (SelectedWorkcellProcess.ShowStartupVariableWindow)
                            {
                                List<StartupVariableSetting> startupVariableSettings = SelectedWorkcellProcess.StartupVariableSettings.Select((StartupVariableSetting v) => v.Clone()).ToList();
                                BootStrapper.GetInstance<IStartupVariableManager>().EditStartupVariables(startupVariableSettings, delegate (StartupVariableSetting changedStartupVar)
                                {
                                    parameters[changedStartupVar.VariableName] = changedStartupVar.Value;
                                });
                            }
                            IAssayData assayData = ProgramManager.TryToRunNow(SelectedWorkcellProcess, "RB", parameters, list);
                            if (assayData == null)
                            {
                                string text = string.Join(", ", list.ToArray());
                                BootStrapCache.ProgramManager.AssayProgressLog.LogFailedAssayRun(SelectedWorkcellProcess, "RB", BootStrapCache.ProgramManager.CurrentProgram.CurrentUser?.Name, text);
                                throw new InvalidOperationException("Run '" + SelectedWorkcellProcess.Name + "' failed: " + text);
                            }
                            ProgramManager.AssayProgressLog.LogRun(assayData, "RVM");
                        end_IL_0075:;
                        }
                        catch (Exception exception)
                        {
                            BootStrapCache.ProgramManager.AssayProgressLog.LogFailedAssayRun(SelectedWorkcellProcess, "RB", BootStrapCache.ProgramManager.CurrentProgram.CurrentUser?.Name, "", exception);
                            MessageBoxEx.Show("Error starting run.", "Run Workcell Process", exception);
                        }
                    }

                }
                catch (Exception exception2)
                {
                    MessageBoxEx.Show("Error starting run", "Run Workcell Process", exception2);
                }
            }, delegate
            {
                if (ProgramManager.CurrentProgram != null && (ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused) && ProgramManager.CurrentProgram.Assays.Count > 1)
                {
                    ShowLaunchAdditionalProcessButton = true;
                }
                else
                {
                    ShowLaunchAdditionalProcessButton = false;
                }
                return ProgramManager.CurrentProgram != null && (!ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused) && SelectedWorkcellProcess != null;
            });

            Stop = new XRelayCommand(delegate
            {
                Log.Trace("RunViewModel - Run ViewModel - Stop Requested by user");
                if (string.IsNullOrEmpty(ProgramManager.CurrentErrorText))
                {
                    ProgramManager.StopProgram();
                }
                else
                {
                    System.Windows.MessageBox.Show("The error message window is open." + Environment.NewLine + "Stopping BioFoundry from the main interface is not allowed while the error window is open.", "BioFoundry", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
            }, () => ProgramManager.CurrentProgram != null && (ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused) && SelectedWorkcellProcess != null);

            Pause = new XRelayCommand(delegate
            {
                Log.Trace("Pause Requested by user");
                ProgramManager.Pause();
            }, () => ProgramManager.CurrentProgram != null && ProgramManager.CurrentProgram.IsRunning && !ProgramManager.CurrentProgram.IsPaused && SelectedWorkcellProcess != null);

            StepForward = new XRelayCommand(delegate
            {
                ProgramManager.StepForward();
            }, () => ProgramManager.CurrentProgram != null && ProgramManager.CurrentProgram.IsPaused && SelectedWorkcellProcess != null);

            StepBack = new XRelayCommand(delegate
            {
                ProgramManager.StepBack();
            }, () => ProgramManager.CurrentProgram != null && ProgramManager.CurrentProgram.IsPaused && SelectedWorkcellProcess != null);

            NextInstrument = new XRelayCommand(delegate
            {
                Instrument instrument7 = SelectionManager.CurrentlySelectedItems.Where((object i) => i is Instrument).Cast<Instrument>().FirstOrDefault();
                if (instrument7 != null)
                {
                    int num2 = ProgramManager.CurrentProgram.Instruments.IndexOf(instrument7);
                    num2++;
                    if (num2 >= ProgramManager.CurrentProgram.Instruments.Count)
                    {
                        num2 = 0;
                    }
                    SelectionManager.Select(this, ProgramManager.CurrentProgram.Instruments[num2]);
                }
                else
                {
                    SelectionManager.Select(this, ProgramManager.CurrentProgram.Instruments.FirstOrDefault());
                }
            });

            PreviousInstrument = new XRelayCommand(delegate
            {
                Instrument instrument6 = SelectionManager.CurrentlySelectedItems.Where((object i) => i is Instrument).Cast<Instrument>().FirstOrDefault();
                if (instrument6 != null)
                {
                    int num = ProgramManager.CurrentProgram.Instruments.IndexOf(instrument6);
                    num--;
                    if (num < 0)
                    {
                        num = ProgramManager.CurrentProgram.Instruments.Count() - 1;
                    }
                    SelectionManager.Select(this, ProgramManager.CurrentProgram.Instruments[num]);
                }
                else
                {
                    SelectionManager.Select(this, ProgramManager.CurrentProgram.Instruments.FirstOrDefault());
                }
            });

            ShowPutProcedure = new XRelayCommand<object>(delegate (object o)
            {
                Instrument instrument5 = o as Instrument;
                if (instrument5 != null)
                {
                    string nest2 = instrument5.Nests.First();
                    string procedureName2 = NameBuilder.PutPlateProcedureName(instrument5, nest2);
                    Procedure procedure2 = ProgramManager.CurrentProgram.Procedures.FirstOrDefault((Procedure p) => p.Title == procedureName2);
                    if (procedure2 == null)
                    {
                        UserInteraction.ShowMessageBox("Could not find procedure named " + procedureName2);
                    }
                    else
                    {
                        WorkflowDocument = procedure2;
                    }
                }
            }, (object o) => o != null && !(o is IRobotInstrument) && (o as Instrument).Nests.Any());

            ShowGetProcedure = new XRelayCommand<object>(delegate (object o)
            {
                Instrument instrument4 = o as Instrument;
                if (instrument4 != null)
                {
                    string nest = instrument4.Nests.First();
                    string procedureName = NameBuilder.GetPlateProcedureName(instrument4, nest);
                    Procedure procedure = ProgramManager.CurrentProgram.Procedures.FirstOrDefault((Procedure p) => p.Title == procedureName);
                    if (procedure == null)
                    {
                        UserInteraction.ShowMessageBox("Could not find procedure named " + procedureName);
                    }
                    else
                    {
                        WorkflowDocument = procedure;
                    }
                }
            }, (object o) => o != null && !(o is IRobotInstrument) && (o as Instrument).Nests.Any());

            LockInstrument = new XRelayCommand<object>(delegate (object o)
            {
                Instrument instrument3 = o as Instrument;
                if (instrument3 != null && instrument3.CanLock)
                {
                    instrument3.Status = InstrumentStatus.Locked;
                }
            }, (object o) => o != null && (o as Instrument).Status != InstrumentStatus.Locked && (o as Instrument).CanLock);

            UnlockInstrument = new XRelayCommand<object>(delegate (object o)
            {
                Instrument instrument2 = o as Instrument;
                if (instrument2 != null && instrument2.Status == InstrumentStatus.Locked)
                {
                    instrument2.Status = InstrumentStatus.Ready;
                }
            }, (object o) => o != null && (o as Instrument).Status == InstrumentStatus.Locked);

            Advanced = new XRelayCommand<object>(delegate (object o)
            {
                Instrument instrument = o as Instrument;
                if (instrument != null)
                {
                    AdvancedInstrumentOptionsViewModel dataContext = new AdvancedInstrumentOptionsViewModel(instrument);
                    AdvancedInstrumentOptionsWindow window = new AdvancedInstrumentOptionsWindow
                    {
                        DataContext = dataContext
                    };
                    window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    window.Owner = Application.Current.MainWindow;
                    Application.Current.Dispatcher.BeginInvoke((Action)delegate
                    {
                        window.Show();
                    });
                }
            });

            EditTable = new XRelayCommand(delegate
            {
                if (SelectedTable != null)
                {
                    new DataTableEditor(RuntimeDataManager, SelectedTable.Name).ShowDialog();
                }
            }, () => SelectedTable != null);

            OpenRunLog = new XRelayCommand(delegate
            {
                //bool flag = false;
                //foreach (object window2 in Application.Current.Windows)
                //{
                //    if (window2 == RunLogWindow)
                //    {
                //        flag = true;
                //        break;
                //    }
                //}
                //if (flag)
                //{
                //    RunLogWindow.Activate();
                //}
                //else
                //{
                //    RunLogWindow = new RunLogWindow();
                //    RunLogWindow.Owner = Application.Current.MainWindow;
                //    RunLogWindow.DataContext = LogEventViewModel;
                //    RunLogWindow.Show();
                //}
            });
            ResetSimTime = new XRelayCommand(delegate
            {
                if (ProgramManager.CurrentProgram != null && !ProgramManager.CurrentProgram.IsRunning && !ProgramManager.CurrentProgram.IsPaused)
                {
                    Clock.Reset(!SimulationMode);
                }
            });

            OnImportsSatisfied();



            _ea.GetEvent<RunEvent>().Subscribe((s) =>
            {
                string runMsg = s as string;
                switch (runMsg)
                {
                    case "Run":
                        Run.Execute(s); break;
                    case "Pause":
                        Pause.Execute(); break;
                    case "Stop":
                        Stop.Execute(); break;
                }


            });
        }

        public void OnImportsSatisfied()
        {
            InstrumentStatusViews = new ObservableCollection<object>();
            MessagingService.Subscribe<ProgramLoadedMessage>(delegate
            {
                SelectedWorkcellProcess = WorkcellProcesses.FirstOrDefault();
                CalculateIntegrationSize();
                ProgramManager.CurrentProgram.Instruments.CollectionChanged += Instruments_CollectionChanged;
                SetTablesForGanttChart(SelectedWorkcellProcess);
                if (Tables != null)
                {
                    if (Tables.Any((DataTableDescription t) => t.Name.Contains("Runtime")))
                    {
                        SelectedTable = Tables.Where((DataTableDescription t) => t.Name.Contains("Runtime")).FirstOrDefault()!;
                    }
                    else
                    {
                        SelectedTable = Tables.FirstOrDefault()!;
                    }
                }
                InstrumentStatusViews.Clear();
                foreach (Instrument instrument in ProgramManager.CurrentProgram.Instruments)
                {
                    InstrumentStatusViews.Add(new InstrumentRuntimeStatusView(instrument));
                }
                SimulationMode = ProgramManager.CurrentProgram.IsInSimulationMode;
                FastSimulation = false;
                UpdateButtons();
                RaisePropertyChanged("Procedures");
                UIHelper.RunOnGuiThread(delegate
                {
                    UpdateGanttChart();
                });
            });
            MessagingService.Subscribe(delegate (SelectedItemChangedMessage m)
            {
                if (m.Item is Instrument)
                {
                    SelectedInstrument = m.Item as Instrument;

                    InstrumentStatusView = new InstrumentRuntimeStatusView(m.Item as Instrument);
                }
            });
            MessagingService.Subscribe(delegate (DocumentOpenedMessage m)
            {
                if (m.Document is Procedure)
                {
                    WorkflowDocument = m.Document;
                }
            });
            MessagingService.Subscribe<InsturmentAddOrRemoveMessage>(delegate
            {
                CalculateIntegrationSize();
            });

            MessagingService.Subscribe<SimulationModeChangedMessage>(delegate
            {
                if (ProgramManager.CurrentProgram != null)
                {
                    SimulationMode = ProgramManager.CurrentProgram.IsInSimulationMode;
                }
            });

            MessagingService.Subscribe<ProgramPauseMessage>(delegate
            {
                UpdateButtons();
            });

            MessagingService.Subscribe<ProgramRunMessage>(delegate
            {
                UpdateGanttAfterStop = true;
                NotRunning = false;
                UpdateButtons();
                List<WorkcellProcess> tablesForGanttChart = ProgramManager.CurrentProgram.Assays.Where((WorkcellProcess a) => ProgramManager.CurrentProgram.ScheduleDataTableManager.GetStatus(a) == AssayStatus.Running).ToList();
                SetTablesForGanttChart(tablesForGanttChart);
            });

            MessagingService.Subscribe<ProgramStopMessage>(delegate
            {
                NotRunning = true;
                UpdateButtons();
            });
            MessagingService.Subscribe<ProgramErrorMessage>(delegate
            {
                UpdateButtons();
            });
            Timer.Interval = 1000.0;
            Timer.Elapsed += timer_Elapsed;
            Timer.Start();
        }

        private void timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                Timer.Stop();
                TimerIndex++;
                if (ProgramManager.CurrentProgram == null)
                {
                    return;
                }
                UpdateButtons();
                if (Application.Current == null || ProgramManager.CurrentProgram == null || (!ProgramManager.CurrentProgram.IsRunning && !UpdateGanttAfterStop))
                {
                    return;
                }
                if (!ProgramManager.CurrentProgram.IsRunning && UpdateGanttAfterStop && TimerIndex >= 4)
                {
                    UpdateGanttAfterStop = false;
                }
                UIHelper.QueueOnGuiThread(delegate
                {
                    TimerIndex++;
                    double num = 1.0;
                    if (!Clock.IsRealTime)
                    {
                        double totalSeconds = (DateTime.Now - Clock.RunStartTime).TotalSeconds;
                        num = (Clock.Now - Clock.RunStartTime).TotalSeconds / totalSeconds;
                    }
                    SimTimeDisplay = "Start: " + Clock.RunStartTime.ToString("HH':'mm':'ss") + " - " + Clock.RunTime.ToString("hh':'mm':'ss") + " (" + num.ToString("#.##") + "x)";
                    CurJobRunTime = Clock.RunTime;
                    CurJobStartTime = Clock.RunStartTime;
                    if (TimerIndex >= 5)
                    {
                        TimerIndex = 0;
                        if (!DisableGanttChart)
                        {
                            UpdateGanttChart();
                        }
                    }
                });
            }
            finally
            {
                Timer.Start();
            }
        }

        private void OnFastSimulationChanged()
        {
            ProgramManager.CurrentProgram.FastSimulate = FastSimulation;
            Log.SkipLogging = FastSimulation;
            ProgramManager.CurrentProgram.DisableAutoScroll = FastSimulation;
            if (FastSimulation)
            {
                ProgramManager.CurrentProgram.ShowSchedulerTrace = false;
                if (BootStrapper.HasBeenInitialized)
                {
                    BootStrapCache.ProgramManager.GlobalConfigurationManager.Set("Show Scheduler Trace", value: false);
                }
                RuntimeDataManager.BeginFastSimMode();
            }
            else
            {
                RuntimeDataManager.EndFastSimMode();
            }
            if (!ProgramManager.CurrentProgram.IsRunning && !ProgramManager.CurrentProgram.IsPaused)
            {
                _ = FastSimulation;
            }
        }

        private void UpdateButtons()
        {
            if (Stop != null && Application.Current != null)
            {
                Application.Current.Dispatcher.Invoke(delegate
                {
                    Stop.RaiseCanExecuteChanged();
                    Run.RaiseCanExecuteChanged();
                    Pause.RaiseCanExecuteChanged();
                    StepBack.RaiseCanExecuteChanged();
                    StepForward.RaiseCanExecuteChanged();
                });
            }
        }

        private void Instruments_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            CalculateIntegrationSize();
            InstrumentStatusViews.Clear();
            foreach (Instrument instrument in ProgramManager.CurrentProgram.Instruments)
            {
                InstrumentStatusViews.Add(new InstrumentRuntimeStatusView(instrument));
            }
            MessagingService.Subscribe<InsturmentAddOrRemoveMessage>(delegate
            {
                CalculateIntegrationSize();
            });
        }

        public void ClearNonRecoveryTables()
        {
            //List<AssayDataAdaptor> list = (from grp in (from ada in (from a in ProgramManager.CurrentProgram.ScheduleDataTableManager.GetFromTable()
            //                                                         select new AssayDataAdaptor(a)).ToList()
            //                                            group ada by ada.AssayData.Assay.Name).ToList()
            //                               select grp.OrderByDescending((AssayDataAdaptor item) => item.Start).First()).ToList();
            //List<string> list2 = new List<string>();
            //foreach (AssayDataAdaptor item in list)
            //{
            //    if (!(item.StatusString == "Canceled") && !(item.StatusString == "Running"))
            //    {
            //        continue;
            //    }
            //    string name = item.AssayData.Assay.Name;
            //    foreach (Process subProcess in item.AssayData.Assay.SubProcesses)
            //    {
            //        list2.Add(RuntimeDataManager.CleanName(name + " " + subProcess.Name + " Runtime"));
            //    }
            //}
            //ClearTables(list2);
        }

        public void ClearTables(List<string> tablesNotToClear)
        {
            foreach (string tableName in RuntimeDataManager.GetTableNames().ToList())
            {
                bool flag = tablesNotToClear.Any((string t) => tableName.StartsWith(RuntimeDataManager.CleanName(t)));
                if ((ProgramManager.CurrentProgram.DataTables.Where((DataTableDescription t) => t.Name == tableName).FirstOrDefault() ?? throw new InvalidOperationException("Run View Model could not clear table '" + tableName + "' because it was not found in the program")).ClearAtBeginningOfRun && !flag)
                {
                    RuntimeDataManager.ClearTable(tableName);
                }
            }
        }

        public void CalculateIntegrationSize()
        {
            if (ProgramManager.CurrentProgram == null)
            {
                return;
            }
            if (ProgramManager.CurrentProgram.Instruments.Any())
            {
                IntegrationWidth = ProgramManager.CurrentProgram.Instruments.Max((Instrument i) => DimensionAndScaleConverter.CalculatePixels(i.LayoutPositionLeftInMillimeters + i.WidthInMillimeters, Dimension.mm) + 100.0);
                IntegrationHeight = ProgramManager.CurrentProgram.Instruments.Max((Instrument i) => DimensionAndScaleConverter.CalculatePixels(i.LayoutPositionTopInMillimeters + i.HeithInMillimeters, Dimension.mm) + 100.0);
            }
            else
            {
                IntegrationHeight = 100.0;
                IntegrationWidth = 100.0;
            }
        }

        private void UpdateTables()
        {
            if (ProgramManager.CurrentProgram == null || SelectedWorkcellProcess == null || ProgramManager.CurrentProgram.DataTables == null)
            {
                return;
            }
            DataTableDescription selectedTable = SelectedTable;
            SetTablesForGanttChart(SelectedWorkcellProcess);
            DataTableDescription dataTableDescription = (selectedTable == null) ? null : Tables.FirstOrDefault((DataTableDescription t) => t.Name == selectedTable.Name);
            if (Tables.Contains(dataTableDescription))
            {
                SelectedTable = dataTableDescription;
                if (SelectedRuntimeDataView != null)
                {
                    SelectedRuntimeDataView.UpdateSelectedTable(dataTableDescription);
                }
            }
        }

        private void UpdateGanttChart()
        {
            if (SelectedTable != null)
            {
                if (SelectedRuntimeDataView != null)
                {
                    SelectedRuntimeDataView.ClearAssaySchedule();
                    SelectedRuntimeDataView.UpdateSelectedTable(SelectedTable);
                    SelectedRuntimeDataView.Refresh();
                }
                else if (RuntimeDataViews != null)
                {
                    SelectedRuntimeDataView = RuntimeDataViews.FirstOrDefault()!;
                }
            }
        }

        public void SetTablesForGanttChart()
        {
            List<WorkcellProcess> tablesForGanttChart = ProgramManager.CurrentProgram.Assays.Where((WorkcellProcess a) => ProgramManager.CurrentProgram.ScheduleDataTableManager.GetStatus(a) == AssayStatus.Running).ToList();
            SetTablesForGanttChart(tablesForGanttChart);
        }

        public void SetTablesForGanttChart(WorkcellProcess assay)
        {
            if (assay != null)
            {
                SetTablesForGanttChart(new List<WorkcellProcess> { assay });
            }
        }

        public void SetTablesForGanttChart(List<WorkcellProcess> assays)
        {
            if (assays.Count <= 0)
            {
                return;
            }
            Tables = RuntimeDataManager.GetRuntimeDataTables(assays);
            if (!Tables.Contains(SelectedTable))
            {
                SelectedTable = Tables.FirstOrDefault((DataTableDescription t) => !t.Name.Contains("Startup") && !t.Name.Contains("Shutdown"))!;
            }
        }



    }
}
