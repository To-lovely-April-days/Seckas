using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;
using System.Windows;
using System.Xml.Serialization;
using BioFoundry.ApplicationManager.Validates;
using Prism.Mvvm;
using System.Windows.Data;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Datas;
using System.IO;
using BioFoundry.ApplicationManager.Scheduling;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Run;

namespace BioFoundry.ApplicationManager.Processes
{
    [Serializable]
    [XmlInclude(typeof(WorkcellProcess))]
    [XmlInclude(typeof(MultiPlateInstrumentProcess))]
    [XmlInclude(typeof(PlateProcess))]
    [XmlInclude(typeof(InstrumentProcess))]
    [XmlInclude(typeof(EmptyProcess))]
    [XmlInclude(typeof(PoolProcess))]
    [XmlInclude(typeof(StoragePoolProcess))]
    [XmlInclude(typeof(WorkflowProcess))]
    public abstract class Process : BindableBase, ISelectable, IValidatableProcess
    {
        #region 属性字段
        private Popup _instrumentFunctionsPopup;

        private bool _isReadySetGo;

        private string NamePrivate;

        private double PriorityPrivate = 5.0;

        private bool AgePriorityPrivate;

        private double AgeByPrivate;

        private ProcessStatusRecordManager ProcessStatusRecordManagerPrivate;

        private bool OnlyRunOncePrivate;

        private List<string> ProcedureNamesPrivate = new List<string>();

        private ObservableCollection<ValidationResult> ValidationResultsPrivate = new ObservableCollection<ValidationResult>();

        private ProgramManager ProgramManagerPrivate;

        private string ImageSourcePrivate;

        private double RobotGetTimeInSecondsPrivate;

        private double RobotPutTimeInSecondsPrivate;

        private double ExecutionTimeSecondsPrivate = 60.0;

        private string ReadyEvaluationScriptPrivate;

        private string ReadyEvaluationVariablePrivate;

        private string ReadyEvaluationValuePrivate;

        private string SkipEvaluationScriptPrivate;

        private string SkipEvaluationVariablePrivate;

        private string SkipEvaluationValuePrivate;

        private bool IsSelectedPrivate;

        private IMessagingService MessagingServicePrivate;

        private RuntimeConfigurationManager RuntimeConfigurationManagerPrivate;

        private bool AdvancedExpandedPrivate;

        private string ProcessProcedureCompileTextPrivate;

        private bool ProcessProcedureEndTextEnabledPrivate;

        private string ProcessProcedureEndTextPrivate;

        private bool ProcessProcedureGetTextEnabledPrivate;

        private string ProcessProcedureGetTextPrivate;

        private bool ProcessProcedurePresentTextEnabledPrivate;

        private string ProcessProcedurePresentTextPrivate;

        private bool ProcessProcedurePutTextEnabledPrivate;

        private string ProcessProcedurePutTextPrivate;

        private bool ProcessProcedureRunTextEnabledPrivate;

        private string ProcessProcedureRunTextPrivate;

        private string ProcessProcedureTextTooltipPrivate;

        private bool ShowReadyEvaluationBadgePrivate;

        private bool ShowSkipEvaluationBadgePrivate;

        private ProcessStatus LastStatusPrivate;

        private string DeadlockStatusReasonPrivate;

        private string StatusReasonPrivate;

        public string Name
        {
            get
            {
                return NamePrivate;
            }
            set
            {
                if (NamePrivate != value)
                {
                    RenameProcedures(Name, value);
                    NamePrivate = value;
                    OnPropertyChanged("Name");
                }
            }
        }

        [XmlIgnore]
        public bool Loaded { get; set; }

        public double Priority
        {
            get
            {
                return PriorityPrivate;
            }
            set
            {
                if (PriorityPrivate != value)
                {
                    PriorityPrivate = value;
                    OnPropertyChanged("Priority");
                }
            }
        }

        public bool AgePriority
        {
            get
            {
                return AgePriorityPrivate;
            }
            set
            {
                if (AgePriorityPrivate != value)
                {
                    AgePriorityPrivate = value;
                    OnPropertyChanged("AgePriority");
                }
            }
        }

        public double AgeBy
        {
            get
            {
                return AgeByPrivate;
            }
            set
            {
                if (AgeByPrivate != value)
                {
                    AgeByPrivate = value;
                    OnPropertyChanged("AgeBy");
                }
            }
        }

        [XmlIgnore]
        public double AgedPriority { get; set; }

        [XmlIgnore]
        public ProcessStatusRecordManager ProcessStatusRecordManager
        {
            get
            {
                if (ProcessStatusRecordManagerPrivate == null)
                {
                    ProcessStatusRecordManagerPrivate = BootStrapper.GetInstance<ProcessStatusRecordManager>();
                }
                return ProcessStatusRecordManagerPrivate;
            }
        }

        public bool OnlyRunOnce
        {
            get
            {
                return OnlyRunOncePrivate;
            }
            set
            {
                if (OnlyRunOncePrivate != value)
                {
                    OnlyRunOncePrivate = value;
                    OnPropertyChanged("OnlyRunOnce");
                    OnPropertyChanged("ShowSkipEvaluationBadge");
                }
            }
        }

        [XmlArray]
        public List<string> ProcedureNames
        {
            get
            {
                return ProcedureNamesPrivate;
            }
            set
            {
                if (ProcedureNamesPrivate != value)
                {
                    ProcedureNamesPrivate = value;
                    OnPropertyChanged("ProcedureNames");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<ValidationResult> ValidationResults
        {
            get
            {
                return ValidationResultsPrivate;
            }
            set
            {
                if (ValidationResultsPrivate != value)
                {
                    ValidationResultsPrivate = value;
                    OnPropertyChanged("ValidationResults");
                }
            }
        }

        [XmlIgnore]
        public bool HasWarnings => ValidationResults.Any((ValidationResult v) => v.Level == ValidationLevel.Warning);

        [XmlIgnore]
        public bool HasErrors => ValidationResults.Any((ValidationResult v) => v.Level == ValidationLevel.Error);

        [XmlIgnore]
        public ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public string ImageSource
        {
            get
            {
                return ImageSourcePrivate;
            }
            set
            {
                if (ImageSourcePrivate != value)
                {
                    ImageSourcePrivate = value;
                    OnPropertyChanged("ImageSource");
                }
            }
        }

        [XmlIgnore]
        public Process Parent { get; set; }

        public double RobotGetTimeInSeconds
        {
            get
            {
                return RobotGetTimeInSecondsPrivate;
            }
            set
            {
                if (RobotGetTimeInSecondsPrivate != value)
                {
                    RobotGetTimeInSecondsPrivate = value;
                    if (ShouldSync())
                    {
                        UpdateRobotGetTime(RobotGetTimeInSeconds);
                    }
                    OnPropertyChanged("RobotGetTimeInSeconds");
                }
            }
        }

        public double RobotPutTimeInSeconds
        {
            get
            {
                return RobotPutTimeInSecondsPrivate;
            }
            set
            {
                if (RobotPutTimeInSecondsPrivate != value)
                {
                    RobotPutTimeInSecondsPrivate = value;
                    if (ShouldSync())
                    {
                        UpdateRobotPutTime(RobotPutTimeInSeconds);
                    }
                    OnPropertyChanged("RobotPutTimeInSeconds");
                }
            }
        }

        public double ExecutionTimeSeconds
        {
            get
            {
                return ExecutionTimeSecondsPrivate;
            }
            set
            {
                if (ExecutionTimeSecondsPrivate != value)
                {
                    ExecutionTimeSecondsPrivate = value;
                    if (ShouldSync())
                    {
                        UpdateExecutionTime(ExecutionTimeSeconds);
                    }
                    OnPropertyChanged("ExecutionTimeSeconds");
                    OnPropertyChanged("ExecutionTimeMinutes");
                    OnPropertyChanged("ExecutionTimeHours");
                    OnPropertyChanged("ExecutionTime");
                }
            }
        }

        [XmlIgnore]
        public double ExecutionTimeMinutes
        {
            get
            {
                return ExecutionTimeSeconds / 60.0;
            }
            set
            {
                ExecutionTimeSeconds = value * 60.0;
            }
        }

        [XmlIgnore]
        public double ExecutionTimeHours
        {
            get
            {
                return ExecutionTimeMinutes / 60.0;
            }
            set
            {
                ExecutionTimeMinutes = value * 60.0;
            }
        }

        [XmlIgnore]
        public TimeSpan ExecutionTime
        {
            get
            {
                return TimeSpan.FromSeconds(ExecutionTimeSeconds);
            }
            set
            {
                double totalSeconds = value.TotalSeconds;
                if (ExecutionTimeSeconds != totalSeconds)
                {
                    ExecutionTimeSeconds = totalSeconds;
                }
            }
        }

        [XmlIgnore]
        public XRelayCommand DeleteProcess { get; set; }

        [XmlIgnore]
        public XRelayCommand<object> InstrumentFunctionsCommand { get; set; }

        [XmlIgnore]
        public XRelayCommand<object> ProcessProcedureInfoCommand { get; set; }

        [XmlIgnore]
        public XRelayCommand<object> ProcessProcedureLinkCommand { get; set; }

        [XmlIgnore]
        public XRelayCommand<object> SimulationTimesCommand { get; set; }

        [XmlIgnore]
        public XRelayCommand SyncEstimatedTime { get; set; }

        [XmlIgnore]
        public XRelayCommand TimingDataPrompt { get; set; }

        [XmlArrayItem(typeof(WorkcellProcess))]
        [XmlArrayItem(typeof(MultiPlateInstrumentProcess))]
        [XmlArrayItem(typeof(PlateProcess))]
        [XmlArrayItem(typeof(InstrumentProcess))]
        [XmlArrayItem(typeof(EmptyProcess))]
        [XmlArrayItem(typeof(PoolProcess))]
        [XmlArrayItem(typeof(WorkflowProcess))]
        public virtual ObservableCollection<Process> SubProcesses { get; set; }


        private string _ReadyEvaluationScript;
        public string ReadyEvaluationScript
        {
            get
            {
                return _ReadyEvaluationScript;
            }
            set
            {
                if (_ReadyEvaluationScript != value)
                {
                    LogChange("Ready Evaluation Script", _ReadyEvaluationScript, value);
                    SetProperty(ref _ReadyEvaluationScript, value);
                    RaisePropertyChanged("ShowReadyEvaluationBadge");
                }
            }
        }

        private string _ReadyEvaluationVariable;
        public string ReadyEvaluationVariable
        {
            get
            {
                return _ReadyEvaluationVariable;
            }
            set
            {
                if (_ReadyEvaluationVariable != value)
                {
                    LogChange("Ready Evalutaiton Variable", _ReadyEvaluationVariable, value);
                    SetProperty(ref _ReadyEvaluationVariable, value);
                    RaisePropertyChanged("ShowReadyEvaluationBadge");
                }
            }
        }

        private string _ReadyEvaluationValue;
        public string ReadyEvaluationValue
        {
            get
            {
                return _ReadyEvaluationValue ?? string.Empty;
            }
            set
            {
                if (_ReadyEvaluationValue != value)
                {
                    LogChange("Ready Evaluation Value", _ReadyEvaluationValue, value);
                    SetProperty(ref _ReadyEvaluationValue, value);
                    RaisePropertyChanged("ShowReadyEvaluationBadge");
                }
            }
        }

        private string _SkipEvaluationScript;
        public string SkipEvaluationScript
        {
            get
            {
                return _SkipEvaluationScript;
            }
            set
            {
                if (_SkipEvaluationScript != value)
                {
                    LogChange("Skip Evaluation Script", _SkipEvaluationScript, value);
                    SetProperty(ref _SkipEvaluationScript, value);
                    RaisePropertyChanged("ShowSkipEvaluationBadge");
                }
            }
        }

        private string _SkipEvaluationVariable;
        public string SkipEvaluationVariable
        {
            get
            {
                return _SkipEvaluationVariable;
            }
            set
            {
                if (_SkipEvaluationVariable != value)
                {
                    LogChange("Skip Evaluation Variable", _SkipEvaluationVariable, value);
                    SetProperty(ref _SkipEvaluationVariable, value);
                    RaisePropertyChanged("ShowSkipEvaluationBadge");
                }
            }
        }

        private string _SkipEvaluationValue;
        public string SkipEvaluationValue
        {
            get
            {
                return _SkipEvaluationValue ?? string.Empty;
            }
            set
            {
                if (_SkipEvaluationValue != value)
                {
                    LogChange("Skip Evaluation Value", _SkipEvaluationValue, value);
                    SetProperty(ref _SkipEvaluationValue, value);
                    RaisePropertyChanged("ShowSkipEvaluationBadge");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> AllProcedureNames => new ObservableCollection<string>(from p in ProgramManager.CurrentProgram.Procedures
                                                                                                  select p.Title into s
                                                                                                  orderby s
                                                                                                  select s);

        [XmlIgnore]
        public ObservableCollection<string> AllVariableNames => new ObservableCollection<string>(from v in ProgramManager.CurrentProgram.Variables
                                                                                                 orderby v.GetType().ToString() descending, v.Name
                                                                                                 select v into p
                                                                                                 select p.Name);

        //[XmlIgnore]
        //public ObservableCollection<string> AllScriptNames => new ObservableCollection<string>(from s in ProgramManager.CurrentProgram.Scripts
        //                                                                                       select s.Title into s
        //                                                                                       orderby s
        //                                                                                       select s);

        private bool _IsSelected;
        [XmlIgnore]
        public virtual bool IsSelected
        {
            get
            {
                return _IsSelected;
            }
            set
            {
                SetProperty(ref _IsSelected, value);
            }
        }

        [XmlIgnore]
        public virtual object PropertiesView { get; set; }

        private IMessagingService _MessagingService;
        [XmlIgnore]
        public IMessagingService MessagingService
        {
            get
            {
                if (_MessagingService == null)
                {
                    _MessagingService = BootStrapper.GetInstance<IMessagingService>();
                }
                return _MessagingService;
            }
            set
            {
                SetProperty(ref _MessagingService, value);
            }
        }

        private RuntimeConfigurationManager _RuntimeConfigurationManager;
        [XmlIgnore]
        public RuntimeConfigurationManager RuntimeConfigurationManager
        {
            get
            {
                if (_RuntimeConfigurationManager == null)
                {
                    _RuntimeConfigurationManager = BootStrapper.GetInstance<RuntimeConfigurationManager>();
                }
                return _RuntimeConfigurationManager;
            }
        }

        [XmlIgnore]
        public bool MarkedForDeletion { get; set; }

        private bool _AdvancedExpanded;
        [XmlIgnore]
        public bool AdvancedExpanded
        {
            get
            {
                return _AdvancedExpanded;
            }
            set
            {
                SetProperty(ref _AdvancedExpanded, value);
            }
        }

        private string _ProcessProcedureCompileText;
        [XmlIgnore]
        public string ProcessProcedureCompileText
        {
            get
            {
                return _ProcessProcedureCompileText;
            }
            set
            {
                SetProperty(ref _ProcessProcedureCompileText, value);
            }
        }

        private bool _rocessProcedureEndTextEnabled;
        [XmlIgnore]
        public bool ProcessProcedureEndTextEnabled
        {
            get
            {
                return _rocessProcedureEndTextEnabled;
            }
            set
            {
                SetProperty(ref _rocessProcedureEndTextEnabled, value);
            }
        }

        private string _ProcessProcedureEndText;
        [XmlIgnore]
        public string ProcessProcedureEndText
        {
            get
            {
                return _ProcessProcedureEndText;
            }
            set
            {
                SetProperty(ref _ProcessProcedureEndText, value);
            }
        }

        private bool _ProcessProcedureGetTextEnabled;
        [XmlIgnore]
        public bool ProcessProcedureGetTextEnabled
        {
            get
            {
                return _ProcessProcedureGetTextEnabled;
            }
            set
            {
                SetProperty(ref _ProcessProcedureGetTextEnabled, value);
            }
        }

        private string _ProcessProcedureGetText;
        [XmlIgnore]
        public string ProcessProcedureGetText
        {
            get
            {
                return _ProcessProcedureGetText;
            }
            set
            {
                SetProperty(ref _ProcessProcedureGetText, value);
            }
        }

        private bool _ProcessProcedurePresentTextEnabled;
        [XmlIgnore]
        public bool ProcessProcedurePresentTextEnabled
        {
            get
            {
                return _ProcessProcedurePresentTextEnabled;
            }
            set
            {
                SetProperty(ref _ProcessProcedurePresentTextEnabled, value);
            }
        }

        private string _ProcessProcedurePresentText;
        [XmlIgnore]
        public string ProcessProcedurePresentText
        {
            get
            {
                return _ProcessProcedurePresentText;
            }
            set
            {
                SetProperty(ref _ProcessProcedurePresentText, value);
            }
        }

        private bool _ProcessProcedurePutTextEnabled;
        [XmlIgnore]
        public bool ProcessProcedurePutTextEnabled
        {
            get
            {
                return _ProcessProcedurePutTextEnabled;
            }
            set
            {
                SetProperty(ref _ProcessProcedurePutTextEnabled, value);
            }
        }

        private string _ProcessProcedurePutText;
        [XmlIgnore]
        public string ProcessProcedurePutText
        {
            get
            {
                return _ProcessProcedurePutText;
            }
            set
            {
                SetProperty(ref _ProcessProcedurePutText, value);
            }
        }

        private bool _ProcessProcedureRunTextEnabled;
        [XmlIgnore]
        public bool ProcessProcedureRunTextEnabled
        {
            get
            {
                return _ProcessProcedureRunTextEnabled;
            }
            set
            {
                SetProperty(ref _ProcessProcedureRunTextEnabled, value);
            }
        }

        private string _ProcessProcedureRunText;
        [XmlIgnore]
        public string ProcessProcedureRunText
        {
            get
            {
                return _ProcessProcedureRunText;
            }
            set
            {
                SetProperty(ref _ProcessProcedureRunText, value);
            }
        }

        private string _ProcessProcedureTextTooltip;
        [XmlIgnore]
        public string ProcessProcedureTextTooltip
        {
            get
            {
                return _ProcessProcedureTextTooltip;
            }
            set
            {
                SetProperty(ref _ProcessProcedureTextTooltip, value);
            }
        }

        [XmlIgnore]
        public bool ShowDeleteProcessBadge => !(this is EmptyProcess);

        [XmlIgnore]
        public bool ShowInstrumentFunctionsBadge => !(this is EmptyProcess);

        [XmlIgnore]
        public bool ShowProcessProcedureBadge
        {
            get
            {
                if (!(this is EmptyProcess))
                {
                    return !_isReadySetGo;
                }
                return false;
            }
        }

        private bool _ShowReadyEvaluationBadge;
        [XmlIgnore]
        public bool ShowReadyEvaluationBadge
        {
            get
            {
                return _ShowReadyEvaluationBadge;
            }
            set
            {
                SetProperty(ref _ShowReadyEvaluationBadge, value);
            }
        }

        [XmlIgnore]
        public bool ShowSimulationTimesBadge => !(this is EmptyProcess);

        private bool _ShowSkipEvaluationBadge;
        [XmlIgnore]
        public bool ShowSkipEvaluationBadge
        {
            get
            {
                return _ShowSkipEvaluationBadge;
            }
            set
            {
                SetProperty(ref _ShowSkipEvaluationBadge, value);
            }
        }

        private ProcessStatus _LastStatus;
        [XmlIgnore]
        public ProcessStatus LastStatus
        {
            get
            {
                return _LastStatus;
            }
            set
            {
                SetProperty(ref _LastStatus, value);
            }
        }

        private string _DeadlockStatusReason;
        public string DeadlockStatusReason
        {
            get
            {
                return _DeadlockStatusReason;
            }
            set
            {
                SetProperty(ref _DeadlockStatusReason, value);
            }
        }

        private string _StatusReason;
        [XmlIgnore]
        public string StatusReason
        {
            get
            {
                return _StatusReason;
            }
            set
            {
                if (_StatusReason != value)
                {
                    _StatusReason = value;
                }
            }
        }

        public bool IsInInstrumentPool
        {
            get
            {
                if (Parent != null)
                {
                    return Parent is PoolProcess;
                }
                return false;
            }
        }

        public Visibility IsInPoolVisibility
        {
            get
            {
                if (!IsInInstrumentPool)
                {
                    return Visibility.Collapsed;
                }
                return Visibility.Visible;
            }
        }

        public Visibility IsNotInPoolVisibility
        {
            get
            {
                if (IsInInstrumentPool)
                {
                    return Visibility.Collapsed;
                }
                return Visibility.Visible;
            }
        } 
        #endregion

        public Process()
        {
            AgePriority = true;
            AgeBy = 0.1;
            try
            {
                if (ProgramManager.CurrentProgram != null)
                {
                    IRunViewModel instance = BootStrapper.GetInstance<IRunViewModel>();
                    _isReadySetGo = instance.IsReadySetGo;
                }
            }
            catch
            {
            }
            SubProcesses = new ObservableCollection<Process>();
            SubProcesses.CollectionChanged += SubProcesses_CollectionChanged;

            DeleteProcess = new XRelayCommand(delegate
            {
                Delete(confirm: true);
            }); 

            SyncEstimatedTime = new XRelayCommand(delegate
            {
                SyncEstimatedTimeWithIntrumentCommands();
            });

            TimingDataPrompt = new XRelayCommand(delegate
            {
                //bool? flag = new PlateProcessTimingView
                //{
                //    DataContext = new PlateProcessTimingVM(this),
                //    Owner = Application.Current.MainWindow,
                //    WindowStartupLocation = WindowStartupLocation.CenterOwner
                //}.ShowDialog();
                //if (flag.HasValue)
                //{
                //    _ = flag.Value;
                //}
            }, ( ) => SubProcesses.Count != 0 && !(SubProcesses[0] is EmptyProcess));
            SimulationTimesCommand = new XRelayCommand<object>(delegate (object o)
            {
                (o as Popup).IsOpen = true;
            });

            ProcessProcedureInfoCommand = new XRelayCommand<object>(delegate (object o)
            {
                (o as Popup).IsOpen = true;
                ProcessProcedureCompileText = null;
                if (AreInstrumentProcessProceduresEmpty())
                {
                    ProcessProcedureCompileText = "Please compile your program to see the procedure names";
                }
                else
                {
                    ProcessProcedureEndTextEnabled = CheckProcessProcedureEndTextRemoval();
                    ProcessProcedureGetTextEnabled = CheckProcessProcedureGetTextRemoval();
                    ProcessProcedurePresentTextEnabled = CheckProcessProcedurePresentTextRemoval();
                    ProcessProcedurePutTextEnabled = CheckProcessProcedurePutTextRemoval();
                    ProcessProcedureRunTextEnabled = CheckProcessProcedureRunTextRemoval();
                }
            });
            ProcessProcedureLinkCommand = new XRelayCommand<object>(delegate (object o)
            {
                ProgramManager.SetCurrentTab(5);
                DocumentManager instance2 = BootStrapper.GetInstance<DocumentManager>();
                string processProcedureText = GetProcessProcedureText(o.ToString());
                Procedure processProcedure = GetProcessProcedure(processProcedureText);
                if (processProcedure != null && processProcedure != null)
                {
                    instance2.OpenDocument(processProcedure);
                }
            });

            InstrumentFunctionsCommand = new XRelayCommand<object>(delegate (object o)
            {
                _instrumentFunctionsPopup = o as Popup;
                _instrumentFunctionsPopup.IsOpen = true;
            });

            MessagingService.Subscribe<CloseInstrumentFunctionsPopupMessage>(delegate
            {
                if (_instrumentFunctionsPopup != null)
                {
                    _instrumentFunctionsPopup.IsOpen = false;
                }
            });
        }

        public virtual void OnLoaded()
        {
            Loaded = true;
            foreach (Process subProcess in SubProcesses)
            {
                subProcess.OnLoaded();
            }
        }

        public virtual bool CanAddToSubProcesses(Process process)
        {
            return true;
        }

        public virtual bool ShouldBeSkipped(string barcodeOfPlateOnPreviousProcess)
        {
            if (!string.IsNullOrEmpty(SkipEvaluationScript))
            {
                //todo:暂时不考虑脚本
                //ProgramManager.CurrentProgram.RuntimeInfo.BarcodeOfPlateBeingEvaluated = barcodeOfPlateOnPreviousProcess;
                //Script obj = ProgramManager.CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Title == SkipEvaluationScript) ?? throw new InvalidOperationException("Skip Evaluation Script titled " + SkipEvaluationScript + " not found.");
                //ProgramManager.CurrentProgram.RuntimeInfo.ProcessBeingEvaluated = this;
                //obj.Run(ProgramManager.CurrentProgram.Parameters, ProgramManager.CurrentProgram.RuntimeInfo);
                //ProgramManager.CurrentProgram.RuntimeInfo.ProcessBeingEvaluated = null;
                //ProgramManager.CurrentProgram.RuntimeInfo.BarcodeOfPlateBeingEvaluated = string.Empty;
            }
            if (!string.IsNullOrEmpty(SkipEvaluationVariable))
            {
                VariableBase variableBase = ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == SkipEvaluationVariable);
                if (variableBase == null)
                {
                    throw new InvalidOperationException("Skip Evaluation Variable named " + SkipEvaluationVariable + " not found.");
                }
                if (string.IsNullOrEmpty(variableBase.BaseValue) && string.IsNullOrEmpty(SkipEvaluationValue))
                {
                    return true;
                }
                return SkipEvaluationValue.ToLower() == variableBase.BaseValue.ToLower();
            }
            return false;
        }
 
        public virtual ProcessStatus? ScriptAndVariableReadyEvaluation(string barcodeOfPlateOnPreviousProcess)
        {
            if (!string.IsNullOrWhiteSpace(ReadyEvaluationScript))
            {     
                //todo:暂时不考虑脚本
                //ProgramManager.CurrentProgram.RuntimeInfo.BarcodeOfPlateBeingEvaluated = barcodeOfPlateOnPreviousProcess;
                //Script obj = ProgramManager.CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Title == ReadyEvaluationScript) ?? throw new InvalidOperationException("Ready Evaluation Script titled " + ReadyEvaluationScript + " not found.");
                //ProgramManager.CurrentProgram.RuntimeInfo.ProcessBeingEvaluated = this;
                //obj.Run(ProgramManager.CurrentProgram.Parameters, ProgramManager.CurrentProgram.RuntimeInfo);
                //ProgramManager.CurrentProgram.RuntimeInfo.ProcessBeingEvaluated = null;
                //ProgramManager.CurrentProgram.RuntimeInfo.BarcodeOfPlateBeingEvaluated = string.Empty;
            }
            if (!string.IsNullOrWhiteSpace(ReadyEvaluationVariable))
            {
                VariableBase variableBase = ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == ReadyEvaluationVariable);
                if (variableBase == null)
                {
                    throw new InvalidOperationException("Ready Evaluation Variable named " + ReadyEvaluationVariable + " not found.");
                }
                if (string.IsNullOrEmpty(variableBase.BaseValue) && string.IsNullOrEmpty(ReadyEvaluationValue))
                {
                    throw new InvalidOperationException("Could not parse ready evaluation result, variable value is empty. Allowable values are " + string.Join(", ", Enum.GetNames(typeof(ProcessStatus))));
                }
                if (string.IsNullOrWhiteSpace(ReadyEvaluationValue))
                {
                    ProcessStatus result = ProcessStatus.Busy;
                    if (Enum.TryParse<ProcessStatus>(variableBase.BaseValue, out result))
                    {
                        return result;
                    }
                    throw new InvalidOperationException("Could not parse ready evaluation result: '" + variableBase.BaseValue + "' - allowable values are " + string.Join(", ", Enum.GetNames(typeof(ProcessStatus))));
                }
                if (ReadyEvaluationValue.ToLower() == variableBase.BaseValue.ToLower())
                {
                    return ProcessStatus.ReadyToGivePlate;
                }
                if (!string.IsNullOrEmpty(ReadyEvaluationValue))
                {
                    return ProcessStatus.Busy;
                }
            }
            return null;
        }

        internal virtual void RenameProcedures(string oldProcessName, string newProcessName)
        {
            if (ProcedureNames.Count == 0)
            {
                return;
            }
            List<string> list = new List<string>();
            List<string> list2 = new List<string>();
            foreach (Procedure proc in ProgramManager.CurrentProgram.Procedures)
            {
                if (ProcedureNames.Any((string pn) => pn == proc.Title))
                {
                    string title = proc.Title;
                    string newName = proc.Title.Replace(oldProcessName, newProcessName);
                    if (ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == newName))
                    {
                        list2.Add(title);
                        continue;
                    }
                    proc.Rename(newName);
                    list.Add(newName);
                    ProcedureNames.Remove(title);
                    ProcedureNames.Add(newName);
                }
            }
            if (list2.Count <= 0)
            {
                return;
            }
            string text = "Some procedures were not renamed:" + Environment.NewLine + "Renaming a process causes the associated procedures to be renamed." + Environment.NewLine + "This fails if an existing procedure has the desired name." + Environment.NewLine + "Failed names:" + Environment.NewLine;
            foreach (string item in list2)
            {
                text = text + item + Environment.NewLine;
            }
            text = text + Environment.NewLine + "Successful new names:" + Environment.NewLine;
            foreach (string item2 in list)
            {
                text = text + item2 + Environment.NewLine;
            }
            System.Windows.MessageBox.Show(text);
        }

        protected virtual void SubProcesses_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            Unsave();
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (Process process2 in e.NewItems)
                {
                    process2.Parent = this;
                    process2.SubscribeToChanges();
                    Application.Current.Dispatcher.BeginInvoke((Action)delegate
                    {
                        if (ProgramManager.CurrentProgram != null && ProgramManager.CurrentProgram.IsLoaded)
                        {
                            process2.OnAddedToProcess();
                            process2.OnLoaded();
                        }
                        MessagingService.SafePublish(new ProcessChangedMessage(this, this));
                    });
                }
            }
            if (e.Action != NotifyCollectionChangedAction.Remove)
            {
                return;
            }
            foreach (Process process in e.OldItems)
            {
                process.Parent = null;
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    process.OnRemovedFromProcess(this);
                    MessagingService.SafePublish(new ProcessChangedMessage(this, this));
                });
            }
        }

        protected virtual void SubscribeToChanges()
        {
        }

        protected void Unsave()
        {
            if (ProgramManager.CurrentProgram != null)
            {
                ProgramManager.CurrentProgram.HasBeenModified = true;
                if (ProgramManager.CurrentProgram.IsRunning)
                {
                    ProgramManager.CurrentProgram.PromptForSaveAfterRun = true;
                }
            }
        }

        public virtual void OnAddedToProcess()
        {
        }

        public virtual void OnRemovedFromProcess(Process parent)
        {
        }

        public virtual void UpdateProgram(Program program)
        {
            if (!program.AutoGenerateProcesses)
            {
                return;
            }
            OnBeginProgramUpdate(program);
            foreach (Process subProcess in SubProcesses)
            {
                subProcess.UpdateProgram(program);
            }
            OnEndProgramUpdate(program);
        }

        public virtual void OnBeginProgramUpdate(Program program)
        {
        }

        public virtual void OnEndProgramUpdate(Program program)
        {
        }

        public virtual void Delete(bool confirm)
        {
            WorkcellProcess workcellProcess = Parent as WorkcellProcess;
            if (workcellProcess != null)
            {
                string dataTableName = $"{workcellProcess}_{Name}_Runtime".Replace(" ", "_");
                ObservableCollection<DataTableDescription> runtimeDataTables = BootStrapCache.RuntimeDataManager.GetRuntimeDataTables(workcellProcess);
                if (runtimeDataTables != null)
                {
                    DataTableDescription dataTableDescription = runtimeDataTables.FirstOrDefault((DataTableDescription dt) => dt.Name == dataTableName);
                    if (dataTableDescription != null)
                    {
                        BootStrapCache.RuntimeDataManager.DeleteTable(dataTableName);
                        ProgramManager.CurrentProgram.DataTables.Remove(dataTableDescription);
                    }
                }
            }
            Log.LogProgramChange(Log.ProgramChangeLogContext + " Deleted");
            if (Parent != null)
            {
                Parent.SubProcesses.Remove(this);
            }
            SelectionManager instance = BootStrapper.GetInstance<SelectionManager>();
            if (instance.CurrentlySelectedItems.Contains(this))
            {
                instance.ClearSelecedItems();
            }
        }

        public virtual Process Clone(bool isMove)
        {
            throw new InvalidOperationException("Not implemented");
        }

        public ProcessStatus GetStatus(string barcodeOfPlateCommingInToProcess)
        {
            try
            {
                if (PlateBelongsToDifferentInstanceOfProcess())
                {
                    return ProcessStatus.Busy;
                }
                if (IsLockedByAnyAvailabilityManager())
                {
                    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Process is blocked from execution by the Transportation Manager.");
                    return ProcessStatus.Busy;
                }
                ProcessStatus? processStatus = InitialStatusCheck(barcodeOfPlateCommingInToProcess);
                if (processStatus.HasValue)
                {
                    if (processStatus.Value == ProcessStatus.ReadyToGivePlate || processStatus.Value == ProcessStatus.ReadyToTakePlate || processStatus.Value == ProcessStatus.ReadyToTakeOrGivePlate)
                    {
                        LastStatus = GetStatusInternal();
                        return LastStatus;
                    }
                    return processStatus.Value;
                }
                LastStatus = GetStatusInternal();
                return LastStatus;
            }
            catch (Exception ex)
            {
                Log.LogException(ex, "GetStatus");
                ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "GetStatus threw an exception. See exception log for details.");
                if (ex.Data.Contains("RETHROW"))
                {
                    ExceptionDispatchInfo.Capture(ex).Throw();
                }
                return ProcessStatus.Busy;
            }
        }

        public ProcessStatus GetStatus()
        {
            return GetStatus(string.Empty);
        }

        public virtual bool PlateBelongsToDifferentInstanceOfProcess()
        {
            return false;
        }

        public virtual bool IsLockedByAnyAvailabilityManager()
        {
            return false;
        }

        public virtual ProcessStatus? InitialStatusCheck(string barcodeBeingEvaluatedToTransitionIntoThisProcess)
        {
            ProcessStatus? result = ScriptAndVariableReadyEvaluation(barcodeBeingEvaluatedToTransitionIntoThisProcess);
            if (result.HasValue)
            {
                ProcessStatusRecordManager.AddOrSetStatus(this, result.Value, "Ready Script/Variable evaluated to " + result.Value);
            }
            return result;
        }

        protected virtual ProcessStatus GetStatusInternal()
        {
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakeOrGivePlate, "Default response in Process.cs");
            return ProcessStatus.ReadyToTakeOrGivePlate;
        }

        public virtual string GetPresentPlateProcedureName()
        {
            return string.Empty;
        }

        public virtual int GetTotalNumberOfPlates()
        {
            throw new NotImplementedException();
        }

        public virtual string GetGrabPlateProcedureName()
        {
            return string.Empty;
        }

        public virtual string GetNestVariableName()
        {
            return string.Empty;
        }

        public virtual string GetPutPlateProcedureName()
        {
            return string.Empty;
        }

        public virtual List<string> GetRunProcedureNames()
        {
            throw new NotImplementedException("This process does not implement the GetRunProcedureNames() method. Name of this process: " + Name);
        }

        public virtual string GetRunProcedureName()
        {
            throw new NotImplementedException("This process does not implement the GetRunProcedureName() method. Name of this process: " + Name);
        }

        public virtual string GetEndProcedureName()
        {
            return string.Empty;
        }

        public virtual List<string> GetLookAheadProcedureNames()
        {
            return new List<string>();
        }

        public Procedure CreateProcedure(string procedureName)
        {
            if (ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == procedureName))
            {
                return ProgramManager.CurrentProgram.Procedures.Where((Procedure p) => p.Title == procedureName).FirstOrDefault() ?? throw new InvalidOperationException("A procedure named " + procedureName + "exists but was not recovered by the necessary InstrumentProcess");
            }
            string text = ProgramManager.CurrentProgram.RootFilePath + ProgramManager.CurrentProgram.ProceduresFolder + procedureName;
            if (!text.ToLower().EndsWith(".procedure"))
            {
                text += ".procedure";
            }
            if (File.Exists(Path.GetFileName(text)))
            {
                throw new InvalidOperationException("Cannot create a procedure with file name '" + text + "' since that file already exists");
            }
            Procedure.Create(procedureName, ProgramManager.CurrentProgram, open: false);
            return ProgramManager.CurrentProgram.Procedures.Where((Procedure p) => p.Title == procedureName).FirstOrDefault() ?? throw new InvalidOperationException("A procedure named " + procedureName + "was created but was not recovered by the necessary InstrumentProcess");
        }

        public virtual void Initialize(RunType runType)
        {
            AgedPriority = Priority;
            foreach (Process subProcess in SubProcesses)
            {
                subProcess.Initialize(runType);
            }
        }

        public virtual bool Finished()
        {
            return true;
        }

        public virtual string GetBarcodeOfPlate()
        {
            string variableName = GetNestVariableName();
            if (!string.IsNullOrWhiteSpace(variableName))
            {
                VariableBase variableBase = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == variableName).FirstOrDefault();
                if (variableBase == null)
                {
                    return string.Empty;
                }
                return variableBase.BaseValue;
            }
            return string.Empty;
        }

        public virtual string DisplayBarcodeForTile()
        {
            if (ProgramManager.CurrentProgram == null || !ProgramManager.CurrentProgram.IsRunning)
            {
                return string.Empty;
            }
            return GetBarcodeOfPlate();
        }

        protected void LogSchedulerTrace(string logText)
        {
            if (!ProgramManager.IsInDebugMode)
            {
                return;
            }
            string text = "NoSchedulerGUID";
            foreach (Procedure procedure in ProgramManager.CurrentProgram.Procedures)
            {
                WorkFlow workFlow = (from w in procedure.WorkFlow.GetChildrenRecursive().ToList()
                                     where w is RoundRobbinScheduler
                                     select w).FirstOrDefault();
                if (workFlow != null)
                {
                    text = workFlow.Guid;
                    break;
                }
            }
            Log.Trace(text + " - " + Name + " - " + logText);
        }

        public IEnumerable<Process> Descendants()
        {
            Stack<Process> nodes = new Stack<Process>(new Process[1] { this });
            while (nodes.Any())
            {
                Process node = nodes.Pop();
                yield return node;
                foreach (Process subProcess in node.SubProcesses)
                {
                    nodes.Push(subProcess);
                }
            }
        }

        public virtual void SyncEstimatedTimeWithIntrumentCommands()
        {
        }

        private bool ShouldSync()
        {
            Process parent = Parent;
            while (parent != null && !(parent is WorkcellProcess))
            {
                parent = parent.Parent;
            }
            if (parent != null && (parent as WorkcellProcess).ShouldSyncEstimatedTimeWithInstrument)
            {
                return true;
            }
            return false;
        }

        protected virtual void UpdateRobotGetTime(double timeInSeconds)
        {
            if (ProgramManager == null || ProgramManager.CurrentProgram == null)
            {
                return;
            }
            string getProcedureName = GetGrabPlateProcedureName();
            Procedure procedure = ProgramManager.CurrentProgram.Procedures.FirstOrDefault((Procedure p) => p.Title == getProcedureName);
            if (procedure == null)
            {
                return;
            }
            IEnumerable<Command> enumerable = from WorkflowCommandHandler w in from w in (procedure.WorkFlow as SequentialWorkflow).GetChildrenRecursive()
                                                                               where w is WorkflowCommandHandler
                                                                               select w
                                              select w.Command into c
                                              where c is InstrumentCommand
                                              select c;
            foreach (Command item in enumerable)
            {
                item.EstimatedCommandDuration = TimeSpan.Zero;
            }
            Command command = enumerable.FirstOrDefault((Command c) => c.Name == "Execute Sequence");
            if (command != null)
            {
                command.EstimatedCommandDuration = TimeSpan.FromSeconds(timeInSeconds);
            }
        }

        protected virtual void UpdateRobotPutTime(double timeInSeconds)
        {
            if (ProgramManager == null || ProgramManager.CurrentProgram == null)
            {
                return;
            }
            string putProcedureName = GetPutPlateProcedureName();
            Procedure procedure = ProgramManager.CurrentProgram.Procedures.FirstOrDefault((Procedure p) => p.Title == putProcedureName);
            if (procedure == null)
            {
                return;
            }
            IEnumerable<Command> enumerable = from WorkflowCommandHandler w in from w in (procedure.WorkFlow as SequentialWorkflow).GetChildren()
                                                                               where w is WorkflowCommandHandler
                                                                               select w
                                              select w.Command into c
                                              where c is InstrumentCommand
                                              select c;
            foreach (Command item in enumerable)
            {
                item.EstimatedCommandDuration = TimeSpan.Zero;
            }
            Command command = enumerable.FirstOrDefault((Command c) => c.Name == "Execute Sequence");
            if (command != null)
            {
                command.EstimatedCommandDuration = TimeSpan.FromSeconds(timeInSeconds);
            }
        }

        protected virtual void UpdateExecutionTime(double timeInSeconds)
        {
        }

        public string GetNameWithLiniage()
        {
            string result = Name;
            for (Process parent = Parent; parent != null; parent = parent.Parent)
            {
                result = parent.Name + ".";
            }
            return result;
        }

        protected virtual void LogChange(string property, object oldValue, object newValue)
        {
            if (Loaded)
            {
                if (oldValue == null)
                {
                    oldValue = "NULL";
                }
                if (newValue == null)
                {
                    newValue = "NULL";
                }
                Log.LogProgramChangeContext(Name + " - " + property, oldValue.ToString(), newValue.ToString());
            }
        }

        private string GetProcessProcedureText(string key)
        {
            string text = "";
            switch (key)
            {
                case "end":
                    text = ProcessProcedureEndText;
                    break;
                case "get":
                    text = ProcessProcedureGetText;
                    break;
                case "present":
                    text = ProcessProcedurePresentText;
                    break;
                case "put":
                    text = ProcessProcedurePutText;
                    break;
                case "run":
                    text = ProcessProcedureRunText;
                    break;
            }
            return text.Split(":".ToCharArray()).Last();
        }

        protected Procedure GetProcessProcedure(string name)
        {
            Procedure found = null;
            if (ProgramManager.CurrentProgram != null)
            {
                found = ProgramManager.CurrentProgram.Procedures.FirstOrDefault((Procedure p) => p.Title.Trim().ToLower() == name.Trim().ToLower());
                if (found == null)
                {
                    ProgramManager.CurrentProgram.Procedures.ForEach(delegate (Procedure procedure)
                    {
                        if (procedure.Title.ContainsAnyCase(name.Trim()))
                        {
                            found = procedure;
                        }
                    });
                }
            }
            return found;
        }

        private bool AreInstrumentProcessProceduresEmpty()
        {
            if (string.IsNullOrEmpty(ProcessProcedureEndText) && string.IsNullOrEmpty(ProcessProcedureGetText) && string.IsNullOrEmpty(ProcessProcedurePresentText) && string.IsNullOrEmpty(ProcessProcedurePutText))
            {
                return string.IsNullOrEmpty(ProcessProcedureRunText);
            }
            return false;
        }

        private bool CheckProcessProcedureEndTextRemoval()
        {
            if (ProgramManager.CurrentProgram == null)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(ProcessProcedureEndText))
            {
                return ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == ProcessProcedureEndText.Split(":".ToCharArray()).Last().Trim());
            }
            return false;
        }

        private bool CheckProcessProcedureGetTextRemoval()
        {
            if (ProgramManager.CurrentProgram == null)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(ProcessProcedureGetText))
            {
                return ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == ProcessProcedureGetText.Split(":".ToCharArray()).Last().Trim());
            }
            return false;
        }

        private bool CheckProcessProcedurePresentTextRemoval()
        {
            if (ProgramManager.CurrentProgram == null)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(ProcessProcedurePresentText))
            {
                return ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == ProcessProcedurePresentText.Split(":".ToCharArray()).Last().Trim());
            }
            return false;
        }

        private bool CheckProcessProcedurePutTextRemoval()
        {
            if (ProgramManager.CurrentProgram == null)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(ProcessProcedurePutText))
            {
                return ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == ProcessProcedurePutText.Split(":".ToCharArray()).Last().Trim());
            }
            return false;
        }

        private bool CheckProcessProcedureRunTextRemoval()
        {
            if (ProgramManager.CurrentProgram == null)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(ProcessProcedureRunText))
            {
                return ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == ProcessProcedureRunText.Split(":".ToCharArray()).Last().Trim());
            }
            return false;
        }

        public virtual void RefreshRuntime()
        {
        }

        public void OnPropertyChanged(string propertyName)
        {
            RaisePropertyChanged(propertyName);
            if (propertyName == "Name")
            {
                Unsave();
            }
        }

        public override string ToString()
        {
            return Name;
        }

        public static InstrumentProcess FindCurrentInstrumentProcess(string instrumentProcessName, string plateProcessName, string workcellProcessName)
        {
            WorkcellProcess workcellProcess = BootStrapper.GetInstance<ProgramManager>().CurrentProgram.Assays.Where((WorkcellProcess a) => a.Name == workcellProcessName).FirstOrDefault();
            if (workcellProcess == null)
            {
                throw new InvalidOperationException("Variable Name Helper could not find a workcell process named '" + workcellProcessName + "'");
            }
            PlateProcess plateProcess = workcellProcess.SubProcesses.Where((Process s) => s.Name == plateProcessName).FirstOrDefault() as PlateProcess;
            if (plateProcess == null && workcellProcess.StartupProcess.Name == plateProcessName)
            {
                plateProcess = workcellProcess.StartupProcess;
            }
            if (plateProcess == null && workcellProcess.ShutdownProcess.Name == plateProcessName)
            {
                plateProcess = workcellProcess.ShutdownProcess;
            }
            if (plateProcess == null)
            {
                throw new InvalidOperationException("Variable Name Helper could not find a plate process named '" + plateProcessName + "'");
            }
            Process process = null;
            foreach (Process subProcess in plateProcess.SubProcesses)
            {
                if (subProcess.Name == instrumentProcessName)
                {
                    process = subProcess;
                }
                else
                {
                    if (!(subProcess is PoolProcess))
                    {
                        continue;
                    }
                    foreach (Process subProcess2 in subProcess.SubProcesses)
                    {
                        if (subProcess2.Name == instrumentProcessName)
                        {
                            process = subProcess2;
                        }
                    }
                }
            }
            if (process == null)
            {
                throw new InvalidOperationException("Could not find a process matching names specified: workcell process '" + workcellProcessName + "', plate process '" + plateProcessName + "', instrument process '" + instrumentProcessName + "'");
            }
            if (process is InstrumentProcess)
            {
                return process as InstrumentProcess;
            }
            throw new InvalidOperationException("Matching process found, but it was not an instrument process. Names specified: workcell process '" + workcellProcessName + "', plate process '" + plateProcessName + "', instrument process '" + instrumentProcessName + "'");
        }

        public static WorkcellProcess FindCurrentWorkcellProcess()
        {
            Program currentProgram = BootStrapper.GetInstance<ProgramManager>().CurrentProgram;
            if (currentProgram == null)
            {
                throw new InvalidOperationException("Variable Name Helper could not find current process: current program was null");
            }
            VariableBase assayVariable = currentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName).FirstOrDefault();
            if (assayVariable == null)
            {
                throw new InvalidOperationException("Variable Name Helper could not find a variable named " + VariableNameHelper.CurrentWorkcellProcessVariableName);
            }
            if (string.IsNullOrWhiteSpace(assayVariable.BaseValue))
            {
                throw new InvalidOperationException("Variable Name Helper could not find the current workcell process as the Current Workcell Process variable is blank");
            }
            return currentProgram.Assays.Where((WorkcellProcess a) => a.Name == assayVariable.BaseValue).FirstOrDefault() ?? throw new InvalidOperationException("Variable Name Helper could not find a workcell process named '" + assayVariable.BaseValue + "'");
        }

        public static PlateProcess FindCurrentPlateProcess()
        {
            VariableBase variableBase = (BootStrapper.GetInstance<ProgramManager>().CurrentProgram ?? throw new InvalidOperationException("Variable Name Helper could not find current process: current program was null")).Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentPlateProcessVariableName).FirstOrDefault();
            if (variableBase == null)
            {
                throw new InvalidOperationException("Variable Name Helper could not find a variable named " + VariableNameHelper.CurrentPlateProcessVariableName);
            }
            if (string.IsNullOrWhiteSpace(variableBase.BaseValue))
            {
                throw new InvalidOperationException("Variable Name Helper could not find the current plate process as the Current Plate Process variable is blank");
            }
            WorkcellProcess workcellProcess = FindCurrentWorkcellProcess();
            string name = variableBase.BaseValue;
            PlateProcess plateProcess = workcellProcess.SubProcesses.Where((Process s) => s.Name == name).FirstOrDefault() as PlateProcess;
            if (plateProcess == null && workcellProcess.StartupProcess.Name == name)
            {
                plateProcess = workcellProcess.StartupProcess;
            }
            if (plateProcess == null && workcellProcess.ShutdownProcess.Name == name)
            {
                plateProcess = workcellProcess.ShutdownProcess;
            }
            if (plateProcess == null)
            {
                throw new InvalidOperationException("Variable Name Helper could not find a plate process named '" + name + "'");
            }
            return plateProcess;
        }

        public static Process FindCurrentInstrumentProcess()
        {
            VariableBase obj = (BootStrapper.GetInstance<ProgramManager>().CurrentProgram ?? throw new InvalidOperationException("Variable Name Helper could not find current process: current program was null")).Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentInstrumentProcessVariableName).FirstOrDefault() ?? throw new InvalidOperationException("Variable Name Helper could not find a variable named " + VariableNameHelper.CurrentPlateProcessVariableName);
            if (string.IsNullOrWhiteSpace(obj.BaseValue))
            {
                throw new InvalidOperationException("Variable Name Helper could not find the current instrument process as the Current Instrument Process variable is blank");
            }
            string baseValue = obj.BaseValue;
            foreach (Process subProcess in FindCurrentPlateProcess().SubProcesses)
            {
                if (subProcess.Name == baseValue)
                {
                    return subProcess;
                }
                if (!(subProcess is PoolProcess))
                {
                    continue;
                }
                foreach (Process subProcess2 in subProcess.SubProcesses)
                {
                    if (subProcess2.Name == baseValue)
                    {
                        return subProcess2;
                    }
                }
            }
            throw new InvalidOperationException("Variable Name Helper could not find instrument process named: '" + baseValue + "'");
        }

    }
}
