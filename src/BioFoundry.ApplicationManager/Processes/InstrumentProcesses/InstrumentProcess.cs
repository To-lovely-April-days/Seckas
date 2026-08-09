using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Scheduling;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Processes
{
    public class InstrumentProcess : Process, IPartImportsSatisfiedNotification
    {
        public enum NestVariableNameRequestContex
        {
            LogProcessStart,
            LogProcessEnd,
            StatusCheck,
            MoveFrom,
            MoveTo,
            Unknown
        }

        #region 属性字段
        private int TriggerQueue;
        private bool UpdatingPropertiesView;
        private IInstrumentAvailabilityManager[] InstrumentAvailabilityManagers;
        private DateTime PauseTimeUTC = DateTime.MinValue;
        private bool hasBeenPaused;
        private List<string> _tags = new List<string>();
        public static string BATCH_PLANNER_PREFERED_TAG = "BP";
        public static Dictionary<string, string> CommonTagsAndDescriptions = new Dictionary<string, string> { { BATCH_PLANNER_PREFERED_TAG, "Show this instrument as an option for BatchPlanner" } };
        private new IMessagingService MessagingService => BootStrapCache.MessagingService;

        private DeadlockResolution _DeadlockResolutionToRelease;
        [XmlIgnore]
        public DeadlockResolution DeadlockResolutionToRelease
        {
            get
            {
                return _DeadlockResolutionToRelease;
            }
            set
            {
                SetProperty(ref _DeadlockResolutionToRelease, value);
            }
        }

        private DeadlockResolution _BlockingDeadlockResolution;
        [XmlIgnore]
        public DeadlockResolution BlockingDeadlockResolution
        {
            get
            {
                return _BlockingDeadlockResolution;
            }
            set
            {
                SetProperty(ref _BlockingDeadlockResolution, value);
            }
        }

        private DateTime _MostRecentInstrumentCompletion;
        [XmlIgnore]
        public DateTime MostRecentInstrumentCompletion
        {
            get
            {
                return _MostRecentInstrumentCompletion;
            }
            set
            {
                SetProperty(ref _MostRecentInstrumentCompletion, value);
            }
        }

        private string _TriggerMessage;
        public string TriggerMessage
        {
            get
            {
                return _TriggerMessage;
            }
            set
            {
                SetProperty(ref _TriggerMessage, value);
            }
        }

        [XmlIgnore]
        public bool IsWaitingForTrigger
        {
            get
            {
                if (!string.IsNullOrEmpty(TriggerMessage))
                {
                    return TriggerQueue <= 0;
                }

                return false;
            }
        }

        public bool DoNotClearPlateVariableOnEndOfReturnPlateProcess { get; set; }

        private RuntimeDataManager _RuntimeDataManager;
        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (_RuntimeDataManager == null)
                {
                    _RuntimeDataManager = BootStrapper.GetInstance<RuntimeDataManager>();
                }

                return _RuntimeDataManager;
            }
        }


        private bool _WaitToTakePlateUntilNextProcessIsReadyForPlate;
        public bool WaitToTakePlateUntilNextProcessIsReadyForPlate
        {
            get
            {
                return _WaitToTakePlateUntilNextProcessIsReadyForPlate;
            }
            set
            {
                if (_WaitToTakePlateUntilNextProcessIsReadyForPlate != value)
                {
                    SetProperty(ref _WaitToTakePlateUntilNextProcessIsReadyForPlate, value);
                    RaisePropertyChanged("ShowReadyEvaluationBadge");
                }
            }
        }


        private bool _WaitToGiveUntilEstimatedTimeHasExpired;
        public bool WaitToGiveUntilEstimatedTimeHasExpired
        {
            get
            {
                return _WaitToGiveUntilEstimatedTimeHasExpired;
            }
            set
            {
                if (_WaitToGiveUntilEstimatedTimeHasExpired != value)
                {
                    SetProperty(ref _WaitToGiveUntilEstimatedTimeHasExpired, value);
                    RaisePropertyChanged("ShowReadyEvaluationBadge");
                }
            }
        }

        [XmlIgnore]
        public DateTime ProcessStartTime { get; set; } = DateTime.MinValue;


        public ProcessCategory Category { get; set; }


        private Clock _Clock;
        [XmlIgnore]
        public Clock Clock
        {
            get
            {
                if (_Clock == null)
                {
                    _Clock = Clock.Get();
                }

                return _Clock;
            }
        }

        private bool _StaticallyScheduled;
        public bool StaticallyScheduled
        {
            get
            {
                return _StaticallyScheduled;
            }
            set
            {
                SetProperty(ref _StaticallyScheduled, value);
            }
        }

        [XmlIgnore]
        public virtual string BarcodeOnNest
        {
            get
            {
                try
                {
                    return DisplayBarcodeForTile();
                }
                catch (Exception)
                {
                    return string.Empty;
                }
            }
        }

        [XmlIgnore]
        public bool HasRunGetPreparation { get; set; }

        [XmlIgnore]
        public bool HasRunPutPreparation { get; set; }

        [XmlIgnore]
        public bool HasGetPreparation
        {
            get
            {
                string name = GetPreparationProcedureName;
                return base.ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == name);
            }
        }

        [XmlIgnore]
        public bool HasPutPreparation
        {
            get
            {
                string name = PutPreparationProcedureName;
                return base.ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == name);
            }
        }

        [XmlIgnore]
        public string GetPreparationProcedureName => InstrumentInstanceName + "." + base.Name + ".Pre Get";

        [XmlIgnore]
        public string PutPreparationProcedureName => InstrumentInstanceName + "." + base.Name + ".Pre Put";

        public string AssayName
        {
            get
            {
                Process parent = base.Parent;
                while (parent is PoolProcess)
                {
                    parent = parent.Parent;
                }

                return parent.Parent.Name;
            }
        }

        public string PlateProcessName
        {
            get
            {
                Process parent = base.Parent;
                while (parent is PoolProcess)
                {
                    parent = parent.Parent;
                }

                return parent.Name;
            }
        }

        public virtual bool ProvidesBarcode => false;

        [XmlIgnore]
        public new XRelayCommand DeleteProcess { get; set; }

        [XmlIgnore]
        public XRelayCommand RenameInstrumentProcess { get; set; }

        protected ObservableCollection<ProcessExecutionStrategy> _Strategies;
        [XmlIgnore]
        public virtual ObservableCollection<ProcessExecutionStrategy> Strategies
        {
            get
            {
                return _Strategies;
            }
            set
            {
                SetProperty(ref _Strategies, value);
            }
        }

        private ProcessExecutionStrategy _SelectedStrategy;
        public virtual ProcessExecutionStrategy SelectedStrategy
        {
            get
            {
                if (_SelectedStrategy == null && Strategies != null)
                {
                    _SelectedStrategy = Strategies.FirstOrDefault();
                }

                return _SelectedStrategy;
            }
            set
            {
                if (_SelectedStrategy != value)
                {
                    LogChange("Selected Strategy", _SelectedStrategy?.Name, value?.Name);
                    _SelectedStrategy = value;
                    OnPropertyChanged();
                }
            }
        }

        private object _PropertiesView;
        [XmlIgnore]
        public override object PropertiesView
        {
            get
            {
                ProcessExecutionStrategy selectedStrategy = SelectedStrategy;
                UpdatingPropertiesView = true;
                ProcessExecutionStrategy[] array = Strategies.ToArray();
                Strategies.Clear();
                ProcessExecutionStrategy[] array2 = array;
                foreach (ProcessExecutionStrategy strategy in array2)
                {
                    if (!Strategies.Any((ProcessExecutionStrategy s) => s.Name == strategy.Name))
                    {
                        Strategies.Add(strategy);
                    }
                }

                if (Strategies.Contains(selectedStrategy))
                {
                    SelectedStrategy = selectedStrategy;
                }
                else
                {
                    ProcessExecutionStrategy processExecutionStrategy = Strategies.FirstOrDefault((ProcessExecutionStrategy s) => s.Name == selectedStrategy.Name);
                    if (processExecutionStrategy == null)
                    {
                        Strategies.Add(selectedStrategy);
                    }
                    else
                    {
                        int index = Strategies.IndexOf(processExecutionStrategy);
                        Strategies.Remove(processExecutionStrategy);
                        Strategies.Insert(index, selectedStrategy);
                    }
                }

                UpdatingPropertiesView = false;
                _PropertiesView = new DefaultProcessPropertiesView
                {
                    DataContext = this
                };
                RaisePropertyChanged("AllProcedureNames");
                RaisePropertyChanged("AllVariableNames");
                RaisePropertyChanged("AllScriptNames");
                return _PropertiesView;
            }
            set
            {
                _PropertiesView = value;
            }
        }

        private string _InstrumentInstanceName;
        public string InstrumentInstanceName
        {
            get
            {
                return _InstrumentInstanceName;
            }
            set
            {
                if (!(_InstrumentInstanceName != value))
                {
                    return;
                }
                SetProperty(ref _InstrumentInstanceName, value);
                if (Instrument == null && !string.IsNullOrEmpty(value))
                {
                    ProgramManager instance = BootStrapper.GetInstance<ProgramManager>();
                    Instrument = ((instance.CurrentProgram != null) ? instance.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == value) : null);
                }
                RaisePropertyChanged("Instrument");
            }
        }

        private Instrument _Instrument;
        [XmlIgnore]
        public Instrument Instrument
        {
            get
            {
                if (_Instrument == null && !string.IsNullOrEmpty(InstrumentInstanceName))
                {
                    FindInstrument();
                }

                return _Instrument;
            }
            set
            {
                if (_Instrument != value)
                {
                    SetProperty(ref _Instrument, value);
                    InstrumentInstanceName = (Instrument != null) ? Instrument.InstanceName : string.Empty;
                }
            }
        }

        [XmlElement]
        public string[] Tags
        {
            get
            {
                return _tags.ToArray();
            }
            set
            {
                AssignTags(string.Join(" ", (value == null) ? new string[0] : value));
            }
        }

        private Visibility _LeftLineVisibility = Visibility.Visible;
        private Visibility _LeftArrowVisibility = Visibility.Visible;
        private Visibility _RightLineVisibility = Visibility.Visible;
        private Visibility _RightArrowVisibility = Visibility.Hidden;
        private Visibility _BottomArrowVisibility = Visibility.Hidden;

        [XmlIgnore]
        public Visibility LeftLineVisibility
        {
            get { return _LeftLineVisibility; }
            set { SetProperty(ref _LeftLineVisibility, value); }
        }
        [XmlIgnore]
        public Visibility LeftArrowVisibility
        {
            get { return _LeftArrowVisibility; }
            set { SetProperty(ref _LeftArrowVisibility, value); }
        }

        [XmlIgnore]
        public Visibility RightLineVisibility
        {
            get { return _RightLineVisibility; }
            set { SetProperty(ref _RightLineVisibility, value); }
        }
        [XmlIgnore]
        public Visibility RightArrowVisibility
        {
            get { return _RightArrowVisibility; }
            set { SetProperty(ref _RightArrowVisibility, value); }
        }
        [XmlIgnore]
        public Visibility BottomArrowVisibility
        {
            get { return _BottomArrowVisibility; }
            set { SetProperty(ref _BottomArrowVisibility, value); }
        }

        private bool  isFinished=false;

        public bool IsFinished
        {
            get { return isFinished; }
            set { SetProperty(ref isFinished, value); }
        }

        private bool isRunning = false;

        public bool IsRunning
        {
            get { return isRunning; }
            set { SetProperty(ref isRunning, value); }
        }
        #endregion

        public void ResetTrigger()
        {
            if (TriggerQueue > 0)
            {
                TriggerQueue--;
            }
        }

        public void CheckTrigger(string triggerText)
        {
            if (!string.IsNullOrWhiteSpace(TriggerMessage) && TriggerMessage == triggerText)
            {
                TriggerQueue++;
            }
        }

        public void CheckDeadlockRelease(string barcode)
        {
            if (DeadlockResolutionToRelease != null && DeadlockResolutionToRelease.BarcodeOfPlate == barcode)
            {
                BootStrapCache.DeadlockResolutionManager.Unfreeze(DeadlockResolutionToRelease);
            }
        }

        public InstrumentProcess()
        {
            OnImportsSatisfied();
            Strategies = new ObservableCollection<ProcessExecutionStrategy>();
            base.ExecutionTimeMinutes = 1.5;
            DeleteProcess = new XRelayCommand(delegate
            {
                Delete(confirm: true);
                BootStrapper.GetInstance<SelectionManager>().ClearSelecedItems();
            });
            RenameInstrumentProcess = new XRelayCommand(delegate
            {
                List<Process> source = (base.Parent as PlateProcess).SubProcesses.Where((Process p) => p != this).ToList();
                GenericPromptWithFilterVM genericPromptWithFilterVM = new GenericPromptWithFilterVM("Rename '" + base.Name + "'", base.Name, source.Select((Process s) => s.Name).ToArray(), dontAllowEmptyInput: true, filterInvalidCharInput: false);
                bool? flag = new GenericRenameMetroView
                {
                    DataContext = genericPromptWithFilterVM,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Owner = Application.Current.MainWindow
                }.ShowDialog();
                if (flag.HasValue && flag.Value)
                {
                    base.Name = genericPromptWithFilterVM.UserInput.Trim();
                }
            });
        }

        protected override void SubscribeToChanges()
        {
            foreach (ProcessExecutionStrategy strategy in Strategies)
            {
                strategy.SubscribeToChanges();
                strategy.Changed -= strategy_Changed;
                strategy.Changed += strategy_Changed;
            }
        }

        protected   void OnPropertyChanged([CallerMemberName]string propertyName="")
        {
            base.RaisePropertyChanged(propertyName);
            if (propertyName == "SelectedStrategy" && !UpdatingPropertiesView)
            {
                Unsave();
            }
        }

        private void strategy_Changed(object sender, EventArgs e)
        {
            Unsave();
        }

        public virtual TimeSpan GetIncubationTime()
        {
            if (Category != ProcessCategory.Incubate)
            {
                throw new InvalidOperationException("Not an incubation process.  Can not call GetIncubationTime.");
            }

            return TimeSpan.FromMinutes(SelectedStrategy.Parameters.GetValue<double>("Time (min)"));
        }

        private void FindInstrument()
        {
            ProgramManager programManager = BootStrapCache.ProgramManager;
            _Instrument = ((programManager.CurrentProgram != null) ? programManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == InstrumentInstanceName) : null);
            if (_Instrument == null)
            {
                Log.LogException(new InvalidOperationException("Could not find instrument with an instance name of " + InstrumentInstanceName), "InstrumentProcess.FindInstrument()");
            }
        }

        public override Process Clone(bool isMove)
        {
            InstrumentProcess instrumentProcess = (InstrumentProcess)Activator.CreateInstance(GetType());
            instrumentProcess.Name = base.Name;
            instrumentProcess.ImageSource = base.ImageSource;
            instrumentProcess.Instrument = Instrument;
            foreach (Process subProcess in SubProcesses)
            {
                instrumentProcess.SubProcesses.Add(subProcess.Clone(isMove));
            }

            foreach (ProcessExecutionStrategy s in Strategies)
            {
                if (!instrumentProcess.Strategies.Any((ProcessExecutionStrategy strategy) => strategy.Name == s.Name))
                {
                    instrumentProcess.Strategies.Add(s.Clone());
                }
            }

            if (SelectedStrategy != null)
            {
                instrumentProcess.SelectedStrategy = SelectedStrategy.Clone();
            }
            else
            {
                instrumentProcess.SelectedStrategy = Strategies.FirstOrDefault();
            }

            instrumentProcess.SkipEvaluationScript = base.SkipEvaluationScript;
            instrumentProcess.SkipEvaluationValue = base.SkipEvaluationValue;
            instrumentProcess.SkipEvaluationVariable = base.SkipEvaluationVariable;
            instrumentProcess.ReadyEvaluationScript = base.ReadyEvaluationScript;
            instrumentProcess.ReadyEvaluationValue = base.ReadyEvaluationValue;
            instrumentProcess.ReadyEvaluationVariable = base.ReadyEvaluationVariable;
            instrumentProcess.TriggerMessage = TriggerMessage;
            instrumentProcess.StaticallyScheduled = StaticallyScheduled;
            instrumentProcess.ExecutionTimeSeconds = base.ExecutionTimeSeconds;
            instrumentProcess.RobotGetTimeInSeconds = base.RobotGetTimeInSeconds;
            instrumentProcess.RobotPutTimeInSeconds = base.RobotPutTimeInSeconds;
            instrumentProcess.AgeBy = base.AgeBy;
            instrumentProcess.AgePriority = base.AgePriority;
            instrumentProcess.Priority = base.Priority;
            instrumentProcess.WaitToTakePlateUntilNextProcessIsReadyForPlate = WaitToTakePlateUntilNextProcessIsReadyForPlate;
            instrumentProcess.WaitToGiveUntilEstimatedTimeHasExpired = WaitToGiveUntilEstimatedTimeHasExpired;
            return instrumentProcess;
        }

        public override void OnBeginProgramUpdate(Program program)
        {
        }

        public override void OnEndProgramUpdate(Program program)
        {
            UpdateBadgeInfo();
        }

        public override void OnLoaded()
        {
            base.OnLoaded();
            if (Strategies == null)
            {
                return;
            }

            foreach (ProcessExecutionStrategy strategy in Strategies)
            {
                strategy.Parameters.Variables.ForEach(delegate (VariableBase v)
                {
                    v.Context = VariableContext.StrategeyParameter;
                });
            }
        }

        protected virtual void UpdateBadgeInfo()
        {
            SetInstrumentProcessProcedures();
            base.ProcessProcedureTextTooltip = "Procedure doesn't exist in the program. Typically this is automatically resolved if program is run or compile button is pressed.";
        }

        public InstrumentCommand CreateCommand(string commandName)
        {
            return CreateCommand(commandName, new Dictionary<string, string>(), new Dictionary<string, string>());
        }

        public InstrumentCommand CreateCommand(string commandName, Dictionary<string, string> commandInputParameters)
        {
            return CreateCommand(commandName, commandInputParameters, new Dictionary<string, string>());
        }

        public InstrumentCommand CreateCommand(string commandName, Dictionary<string, string> commandInputParameters, Dictionary<string, string> commandOutputParameters)
        {
            InstrumentCommand instrumentCommand = Instrument.Commands.FirstOrDefault((InstrumentCommand c) => c.Name == commandName);
            if (instrumentCommand == null)
            {
                instrumentCommand = Instrument.Commands.FirstOrDefault((InstrumentCommand c) => c.Name.Contains(commandName));
            }

            if (instrumentCommand == null)
            {
                throw new InvalidOperationException(base.Name + " could not find command " + commandName + " to create workflow.");
            }

            InstrumentCommand instrumentCommand2 = instrumentCommand.CreateNewInstance() as InstrumentCommand;
            if (instrumentCommand2 == null)
            {
                throw new InvalidOperationException(base.Name + " could not find command " + commandName + " to create workflow.");
            }

            foreach (string key2 in commandInputParameters.Keys)
            {
                if (!instrumentCommand2.InputParameters.Variables.Any((VariableBase v) => v.Name == key2))
                {
                    throw new InvalidOperationException(base.Name + " could not set property '" + key2 + "' on command " + instrumentCommand2.Name);
                }

                instrumentCommand2.InputParameters.Variables.Where((VariableBase v) => v.Name == key2).FirstOrDefault().BaseValue = commandInputParameters[key2];
            }

            foreach (string key in commandOutputParameters.Keys)
            {
                if (!instrumentCommand2.OutputParameters.Variables.Any((VariableBase v) => v.Name == key))
                {
                    throw new InvalidOperationException(base.Name + " could not set property '" + key + "' on command " + instrumentCommand2.Name);
                }

                instrumentCommand2.OutputParameters.Variables.Where((VariableBase v) => v.Name == key).FirstOrDefault().OutputMappedToGlobalVariable = commandOutputParameters[key];
            }

            return instrumentCommand2;
        }

        public override bool IsLockedByAnyAvailabilityManager()
        {
            if (InstrumentAvailabilityManagers == null)
            {
                InstrumentAvailabilityManagers = BootStrapper.GetInstances<IInstrumentAvailabilityManager>().ToArray();
            }

            return InstrumentAvailabilityManagers.Any((IInstrumentAvailabilityManager i) => i.IsLocked(Instrument));
        }

        public override ProcessStatus? InitialStatusCheck(string barcodeBeingEvaluatedForTransitionToThisProcess)
        {
            if (WaitToTakePlateUntilNextProcessIsReadyForPlate)
            {
                Process process = this;
                if (process.Parent is PoolProcess || process.Parent is StoragePoolProcess)
                {
                    process = process.Parent;
                }

                for (int i = process.Parent.SubProcesses.IndexOf(process) + 1; process.Parent.SubProcesses.Count > i; i++)
                {
                    Process process2 = process.Parent.SubProcesses[i];
                    if (!(process2 is WorkflowProcess))
                    {
                        ProcessStatus status = process2.GetStatus();
                        if (status == ProcessStatus.ReadyToTakePlate || status == ProcessStatus.ReadyToTakeOrGivePlate)
                        {
                            break;
                        }

                        base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Next process is not ready for plate, and 'Wait Until Next Process Ready' is true.");
                        return ProcessStatus.Busy;
                    }
                }
            }

            if (WaitToGiveUntilEstimatedTimeHasExpired)
            {
                DateTime now = DateTime.Now;
                if (Clock.Now < now + TimeSpan.FromSeconds(base.ExecutionTimeSeconds))
                {
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "'Enforce Estimated Time' is checked and execution time has not exceeded estimated time yet.");
                    return ProcessStatus.Busy;
                }
            }

            if (base.ProgramManager.Engine.AsyncCommandsWaitingToRunOnInstrument(Instrument))
            {
                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Async commands are waiting to run on this instrument, so another action cannot be enqueued.");
                return ProcessStatus.Busy;
            }

            ProcessStatus? result = base.InitialStatusCheck(barcodeBeingEvaluatedForTransitionToThisProcess);
            if (result.HasValue)
            {
                return result;
            }

            if (BlockingDeadlockResolution != null)
            {
                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Blocked by deadlock resolution '" + BlockingDeadlockResolution.Name + "'");
                return ProcessStatus.Busy;
            }

            if (StaticallyScheduled)
            {
                Clock.AdvanceSimulationTime();
                string name = ((base.Parent is PoolProcess) ? (base.Parent.Parent.Parent.Name + " " + base.Parent.Parent.Name + " " + InstrumentInstanceName + " " + base.Name + " Static Schedule") : (base.Parent.Parent.Name + " " + base.Parent.Name + " " + InstrumentInstanceName + " " + base.Name + " Static Schedule"));
                name = RuntimeDataManager.CleanName(name);
                IEnumerable<string[]> allRows = RuntimeDataManager.GetAllRows(name, new string[2] { "Plate", "Time" });
                foreach (string[] item in allRows)
                {
                    if (DateTime.TryParse(item[1], out var result2) && result2 < Clock.Now)
                    {
                        return null;
                    }
                }

                if (allRows.Count() == 0)
                {
                    base.StatusReason = "No times set in static schedule data table.";
                }
                else
                {
                    base.StatusReason = "Static Schedule data table time has not yet elapsed.";
                }

                return ProcessStatus.Busy;
            }

            return null;
        }

        public override void Initialize(RunType runType)
        {
            base.Initialize(runType);
            ProcessStartTime = DateTime.MinValue;
            if (Instrument != null && Instrument.ContentManager != null && Instrument.ContentManager.SelectedConfiguration != null)
            {
                Instrument.ContentManager.BuildDataTables();
                Instrument.ContentManager.LoadContent(forceLoad: true);
            }

            if (Instrument != null)
            {
                Instrument.PlatesOnNestMayHaveChanged -= Instrument_PlatesOnNestMayHaveChanged;
                Instrument.PlatesOnNestMayHaveChanged += Instrument_PlatesOnNestMayHaveChanged;
            }
        }

        private void Instrument_PlatesOnNestMayHaveChanged(object sender, EventArgs e)
        {
            RefreshRuntime();
        }

        public virtual void OnRun()
        {
            if (!StaticallyScheduled)
            {
                return;
            }

            string name = ((base.Parent is PoolProcess) ? (base.Parent.Parent.Parent.Name + " " + base.Parent.Parent.Name + " " + InstrumentInstanceName + " " + base.Name + " Static Schedule") : (base.Parent.Parent.Name + " " + base.Parent.Name + " " + InstrumentInstanceName + " " + base.Name + " Static Schedule"));
            name = RuntimeDataManager.CleanName(name);
            List<string[]> list = RuntimeDataManager.GetAllRows(name, new string[2] { "Plate", "Time" }).ToList();
            if (list.Count > 0)
            {
                list.RemoveAt(0);
            }

            RuntimeDataManager.ClearTable(name);
            foreach (string[] item in list)
            {
                RuntimeDataManager.Insert(name, new string[2] { "Plate", "Time" }, item);
            }
        }

        public override bool PlateBelongsToDifferentInstanceOfProcess()
        {
            if (Category == ProcessCategory.Standard || Category == ProcessCategory.MultiPlate)
            {
                string nestName = GetNestVariableName();
                VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == nestName).FirstOrDefault();
                if (variableBase == null)
                {
                    throw new InvalidOperationException("'" + base.Name + "' could not find its corresponding nest variable '" + nestName + "' to determine if the plate belonged to this instance of the process");
                }

                if (string.IsNullOrEmpty(variableBase.BaseValue))
                {
                    return false;
                }

                if (IsInProcess(variableBase.BaseValue))
                {
                    if (CurrentInstrumentProcessIsNotComplete(variableBase.BaseValue))
                    {
                        return false;
                    }

                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Process evaluated that plate does not belong to this instance but is part of this plate process");
                    return true;
                }

                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Process evaluated that plate does not belong to this instance nor is part of this plate process");
                return true;
            }

            return false;
        }

        protected override ProcessStatus GetStatusInternal()
        {
            if (Instrument.IsDisabled)
            {
                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Disabled, "Instrument is disabled");
                return ProcessStatus.Disabled;
            }

            switch (Instrument.Status)
            {
                case InstrumentStatus.Error:
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Error, "Instrument in error");
                    return ProcessStatus.Error;
                case InstrumentStatus.Busy:
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Instrument reports busy");
                    return ProcessStatus.Busy;
                case InstrumentStatus.Ready:
                    {
                        string nestName = GetNestVariableName();
                        VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == nestName).FirstOrDefault();
                        if (variableBase == null)
                        {
                            throw new InvalidOperationException(base.Name + " could not find its corresponding nest variable");
                        }

                        if (string.IsNullOrEmpty(variableBase.BaseValue))
                        {
                            base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Instrument reports ready, nest variable empty");
                            return ProcessStatus.ReadyToTakePlate;
                        }

                        if (IsInProcess(variableBase.BaseValue))
                        {
                            if (CurrentInstrumentProcessIsNotComplete(variableBase.BaseValue))
                            {
                                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Instrument reports ready, nest variable occupied by '" + variableBase.BaseValue + "'");
                                return ProcessStatus.ReadyToGivePlate;
                            }

                            base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Instrument occupied but plate does not belong to this process. Barcode: '" + variableBase.BaseValue + "'");
                            return ProcessStatus.Busy;
                        }

                        base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Instrument occupied but plate does not belong to this process. Barcode: '" + variableBase.BaseValue + "'");
                        return ProcessStatus.Busy;
                    }
                case InstrumentStatus.Locked:
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Locked, "Instrument is locked");
                    return ProcessStatus.Locked;
                default:
                    throw new InvalidOperationException(base.Name + " could not determine instrument status");
            }
        }

        public virtual bool CurrentInstrumentProcessIsNotComplete(string barcode)
        {
            string tableName = RuntimeDataManager.CleanName(AssayName + " " + PlateProcessName + " Runtime");
            string startColumn = RuntimeDataManager.CleanName(InstrumentInstanceName + " " + base.Name + " Start");
            string endColumn = RuntimeDataManager.CleanName(InstrumentInstanceName + " " + base.Name + " End");
            string text = RuntimeDataManager.GetValue2(tableName, "Barcode", barcode, startColumn);
            string text2 = RuntimeDataManager.GetValue2(tableName, "Barcode", barcode, endColumn);
            if (text.ToLower() == "null")
            {
                text = string.Empty;
            }

            if (text2.ToLower() == "null")
            {
                text2 = string.Empty;
            }

            if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
            {
                return true;
            }

            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            int num = 2;
            while (true)
            {
                startColumn = RuntimeDataManager.CleanName(InstrumentInstanceName + " " + base.Name + "_Pass_" + num + " Start");
                endColumn = RuntimeDataManager.CleanName(InstrumentInstanceName + " " + base.Name + "_Pass_" + num + " End");
                if (!RuntimeDataManager.GetColumnInfo(tableName).Any((ColumnInfo h) => h.Name == startColumn))
                {
                    break;
                }

                text = RuntimeDataManager.GetValue2(tableName, "Barcode", barcode, startColumn);
                if (!RuntimeDataManager.GetColumnInfo(tableName).Any((ColumnInfo h) => h.Name == endColumn))
                {
                    return true;
                }

                text2 = RuntimeDataManager.GetValue2(tableName, "Barcode", barcode, endColumn);
                if (text.ToLower() == "null")
                {
                    text = string.Empty;
                }

                if (text2.ToLower() == "null")
                {
                    text2 = string.Empty;
                }

                if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
                {
                    return true;
                }

                num++;
            }

            return false;
        }

        public bool IsInProcess()
        {
            string nestName = GetNestVariableName();
            VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == nestName).FirstOrDefault();
            if (variableBase == null)
            {
                throw new InvalidOperationException(base.Name + " could not find its corresponding nest variable");
            }

            return IsInProcess(variableBase.BaseValue);
        }

        public bool IsInProcess(string barcode)
        {
            if (base.ProgramManager.CurrentProgram.Assays.Count == 1 && base.ProgramManager.CurrentProgram.Assays.First().SubProcesses.Count() == 1)
            {
                return true;
            }

            string tableName = RuntimeDataManager.CleanName(AssayName + " " + PlateProcessName + " Runtime");
            List<string[]> list = RuntimeDataManager.GetAllRows(tableName, new string[1] { "Barcode" }).ToList();
            bool result = false;
            foreach (string[] item in list)
            {
                if (item.Length == 1 && item[0] == barcode)
                {
                    result = true;
                }
            }

            return result;
        }

        public virtual string GetMoveFromName()
        {
            return Instrument.InstanceName;
        }

        public virtual string GetMoveFromName(string barcode)
        {
            return GetMoveFromName();
        }

        public virtual string GetMoveToName()
        {
            return Instrument.InstanceName;
        }

        public virtual string GetMoveToName(string barcode)
        {
            return GetMoveToName();
        }

        public virtual bool CanReleasePlate()
        {
            if (Category == ProcessCategory.GetPlate)
            {
                return false;
            }

            _ = Category;
            _ = 3;
            if (Instrument.Status != 0)
            {
                return false;
            }

            string text = Instrument.Nests.First();
            string text2 = Instrument.InstanceName + ((text == "Default") ? "" : (" " + text));
            string plateVariableName = "Plate On " + text2;
            if (string.IsNullOrEmpty(base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == plateVariableName).BaseValue))
            {
                return false;
            }

            return true;
        }

        public override string GetNestVariableName()
        {
            return "Plate On " + InstrumentInstanceName;
        }

        public virtual string GetNestVariableName(NestVariableNameRequestContex context)
        {
            return GetNestVariableName();
        }

        public override string GetGrabPlateProcedureName()
        {
            return "Get Plate From " + InstrumentInstanceName;
        }

        public override string GetPutPlateProcedureName()
        {
            return "Put Plate On " + InstrumentInstanceName;
        }

        public override List<string> GetRunProcedureNames()
        {
            return new List<string> { GetRunProcedureName() };
        }

        public override string GetRunProcedureName()
        {
            return InstrumentInstanceName + "." + base.Name + ".Start";
        }

        public override string GetEndProcedureName()
        {
            return InstrumentInstanceName + "." + base.Name + ".End";
        }

        public override bool Finished()
        {
            bool flag = true;
            if (Category == ProcessCategory.NonPlateProcess)
            {
                IsFinished=true;
                return true;
            }

            foreach (string nest in Instrument.Nests)
            {
                string nestName = ((nest == "Default") ? Instrument.InstanceName : (Instrument.InstanceName + " " + nest));
                if (!string.IsNullOrWhiteSpace((base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == "Plate On " + nestName).FirstOrDefault() ?? throw new InvalidOperationException("Instrument process could not find a nest variable named: Plate On " + nestName)).BaseValue))
                {
                    flag = false;
                }
                
            }

            if (flag)
            {
                LogSchedulerTrace("Instrument Process reports finished");
            }

            return flag;
        }

        public virtual ObservableCollection<VariableBase> GetVariablesToSet()
        {
            return SelectedStrategy.Parameters.Variables;
        }

        private bool PlateHasRunThroughThisProcessBefore(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return false;
            }

            Process parent = base.Parent;
            if (base.Parent is PoolProcess)
            {
                parent = base.Parent.Parent;
            }

            string text = RuntimeDataManager.CleanName(parent.Parent.Name + " " + parent.Name + "_Runtime");
            string getColumnName = InstrumentInstanceName + "_" + base.Name + "_Start";
            try
            {
                string value = RuntimeDataManager.GetValue(text, "Barcode", barcode, getColumnName);
                if (string.IsNullOrEmpty(value) || value.ToLower().Trim() == "null")
                {
                    return false;
                }

                return true;
            }
            catch (Exception exception)
            {
                Log.LogException(exception, "Attempting to determine if Plate " + barcode + " has been run through this process before. TableName = " + text);
            }

            return false;
        }

        public override bool ShouldBeSkipped(string barcodeOfPlateOnPreviousProcess)
        {
            if (GetStatus() == ProcessStatus.ReadyToGivePlate)
            {
                return false;
            }

            if (base.OnlyRunOnce && PlateHasRunThroughThisProcessBefore(barcodeOfPlateOnPreviousProcess))
            {
                return true;
            }

            return base.ShouldBeSkipped(barcodeOfPlateOnPreviousProcess);
        }

        protected override void UpdateExecutionTime(double timeInSeconds)
        {
            if (base.ProgramManager == null || base.ProgramManager.CurrentProgram == null)
            {
                return;
            }

            base.UpdateExecutionTime(timeInSeconds);
            string runProcedureName = GetRunProcedureName();
            Procedure procedure = base.ProgramManager.CurrentProgram.Procedures.FirstOrDefault((Procedure p) => p.Title == runProcedureName);
            if (procedure == null)
            {
                return;
            }

            IEnumerable<WorkFlow> childrenRecursive = (procedure.WorkFlow as SequentialWorkflow).GetChildrenRecursive();
            IEnumerable<InstrumentCommand> enumerable = (from WorkflowCommandHandler w in childrenRecursive.Where((WorkFlow w) => w is WorkflowCommandHandler)
                                                         select w.Command into c
                                                         where c is InstrumentCommand
                                                         select c).Cast<InstrumentCommand>();
            foreach (InstrumentCommand item in enumerable)
            {
                item.EstimatedCommandDuration = TimeSpan.Zero;
            }

            enumerable.Where((InstrumentCommand c) => c.Instrument == Instrument);
            IEnumerable<InstrumentCommand> enumerable2 = enumerable.Where((InstrumentCommand c) => c.IsAsyncronous);
            List<WorkFlow> list = new List<WorkFlow>();
            foreach (InstrumentCommand asyncCommand in enumerable2)
            {
                WorkFlow workFlow = childrenRecursive.Where((WorkFlow c) => c is WorkflowCommandHandler && (c as WorkflowCommandHandler).Command == asyncCommand).FirstOrDefault();
                if (workFlow != null)
                {
                    WorkFlow parent = workFlow.Parent;
                    if (parent != null)
                    {
                        if (list.Contains(parent))
                        {
                            continue;
                        }

                        list.Add(parent);
                    }
                }

                asyncCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(timeInSeconds);
            }
        }

        public override void SyncEstimatedTimeWithIntrumentCommands()
        {
            try
            {
                UpdateRobotGetTime(base.RobotGetTimeInSeconds);
                UpdateRobotPutTime(base.RobotPutTimeInSeconds);
                UpdateExecutionTime(base.ExecutionTimeSeconds);
            }
            catch (Exception ex)
            {
                Log.LogException(ex, "Process SyncEstimatedTimeWithIntrumentCommands");
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not sync estimated times with instrument commands:") + ex.Message);
            }
        }

        public void OnImportsSatisfied()
        {
            MessagingService.Subscribe(delegate (ProgramPauseMessage m)
            {
                PauseTimeUTC = m.PauseTime;
                hasBeenPaused = true;
                RefreshRuntime();
            });
            MessagingService.Subscribe<ProgramStopMessage>(delegate
            {
                RefreshRuntime();
            });
            MessagingService.Subscribe(delegate (ProgramRunMessage m)
            {
                if (StaticallyScheduled && hasBeenPaused)
                {
                    string name = ((base.Parent is PoolProcess) ? (base.Parent.Parent.Parent.Name + " " + base.Parent.Parent.Name + " " + InstrumentInstanceName + " " + base.Name + " Static Schedule") : (base.Parent.Parent.Name + " " + base.Parent.Name + " " + InstrumentInstanceName + " " + base.Name + " Static Schedule"));
                    name = RuntimeDataManager.CleanName(name);
                    foreach (string[] allRow in RuntimeDataManager.GetAllRows(name, new string[2] { "Plate", "Time" }))
                    {
                        string s = allRow[1];
                        DateTime result = DateTime.MinValue;
                        DateTime.TryParse(s, out result);
                        if (result != DateTime.MinValue)
                        {
                            result += m.RunTime - PauseTimeUTC;
                        }

                        RuntimeDataManager.UpdateRow(name, "Plate", allRow[0], "Time", result.ToString());
                    }

                    hasBeenPaused = false;
                }

                RefreshRuntime();
            });
        }

        protected void SetInstrumentProcessProcedures()
        {
            base.ProcessProcedureEndText = null;
            base.ProcessProcedureEndTextEnabled = false;
            string endProcedure = GetEndProcedureName();
            if (!string.IsNullOrEmpty(endProcedure) && base.ProgramManager != null && base.ProgramManager.CurrentProgram != null && base.ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == endProcedure))
            {
                base.ProcessProcedureEndText = "End: " + endProcedure;
                base.ProcessProcedureEndTextEnabled = GetProcessProcedure(endProcedure) != null;
            }

            base.ProcessProcedureGetText = null;
            base.ProcessProcedureGetTextEnabled = false;
            string grabPlateProcedureName = GetGrabPlateProcedureName();
            if (!string.IsNullOrEmpty(grabPlateProcedureName) && Category != ProcessCategory.ReturnPlate && Category != ProcessCategory.NonPlateProcess)
            {
                base.ProcessProcedureGetText = "Get: " + grabPlateProcedureName;
                base.ProcessProcedureGetTextEnabled = GetProcessProcedure(grabPlateProcedureName) != null;
            }

            base.ProcessProcedurePresentText = null;
            base.ProcessProcedurePresentTextEnabled = false;
            string presentPlateProcedureName = GetPresentPlateProcedureName();
            if (!string.IsNullOrWhiteSpace(presentPlateProcedureName))
            {
                base.ProcessProcedurePresentText = "Present: " + presentPlateProcedureName;
                base.ProcessProcedurePresentTextEnabled = GetProcessProcedure(presentPlateProcedureName) != null;
            }

            base.ProcessProcedurePutText = null;
            base.ProcessProcedurePutTextEnabled = false;
            string putPlateProcedureName = GetPutPlateProcedureName();
            if (!string.IsNullOrEmpty(putPlateProcedureName) && Category != ProcessCategory.GetPlate && Category != ProcessCategory.NonPlateProcess)
            {
                base.ProcessProcedurePutText = "Put: " + putPlateProcedureName;
                base.ProcessProcedurePutTextEnabled = GetProcessProcedure(putPlateProcedureName) != null;
            }

            base.ProcessProcedureRunText = null;
            base.ProcessProcedureRunTextEnabled = false;
            string text = GetRunProcedureNames().FirstOrDefault();
            if (!string.IsNullOrEmpty(text) && Category != ProcessCategory.GetPlate)
            {
                base.ProcessProcedureRunText = "Start: " + text;
                base.ProcessProcedureRunTextEnabled = GetProcessProcedure(text) != null;
            }
        }

        public override void RefreshRuntime()
        {
            base.RefreshRuntime();
            RaisePropertyChanged("BarcodeOnNest");
        }

        private void AssignTags(string tags)
        {
            _tags.Clear();
            string[] array = tags.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < array.Length; i++)
            {
                string item = array[i].Replace(",", "").Trim();
                if (!_tags.Contains(item))
                {
                    _tags.Add(item);
                }
            }
        }

        public static bool HasTags(InstrumentProcess instrumentProcess)
        {
            return instrumentProcess.GetType().GetProperty("Tags") != null;
        }

        public static string[] GetTagsIfAny(InstrumentProcess instrumentProcess)
        {
            if (!HasTags(instrumentProcess))
            {
                return null;
            }

            return (string[])instrumentProcess.GetType().GetProperty("Tags").GetValue(instrumentProcess, null);
        }
    }
}
