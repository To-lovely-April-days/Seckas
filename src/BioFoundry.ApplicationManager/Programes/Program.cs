using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Drivers;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Scheduling;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.Security;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.Base.Common.Enums;
using BioFoundry.Base.Globals;
using BioFoundry.Controls.Languages;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Programes
{
    [Serializable]
    public class Program : BindableBase, IValidatable, IDisposable
    {
        private RuntimeDataManager RuntimeDataManagerPrivate;

        private bool LogSchedulerPrivate;
        private bool ShowMessageBeforeStopPrivate = true;
        private bool AutoSaveBeforeRunPrivate;
        private bool BreakPointsAreEnabledPrivate = true;
        private bool ValidateProgramBeforeRunPrivate = true;
        private bool IsInSimulationModePrivate;
        private bool AreInstrumentsLockedFromNewAdditionsPrivate;
        private bool SimulateRealTimePrivate = true;

        private User _CurrentUser;
        private ProgramManager ProgramManager;
        private DocumentManager DocumentManager; 
        private bool AutoAppend1ToFirstInstrumentPrivate;

        [XmlIgnore]
        private List<IDisposable> Subscriptions = new List<IDisposable>(); 
        private ConfigurationManager LocalConfigurationManagerPrivate;

        private string ScriptToRunOnProgramLoadPrivate; 
        private string RunOffTimerScriptPrivate;

        private bool RunScriptOffTimerPrivate; 
        private bool ShowCurrentlyExecutingCommandsPrivate;

        [XmlIgnore]
        public const string UserLogFileVariableName = "User's Log File";

        private RuntimeInfo RuntimeInfoPrivate; 
        private int NumberOfInstrumentLicenses; 
        private Command[] KnownCommands; 
        private WorkFlow[] KnownWorkflows; 
        private IKnownType[] OtherKnownTypes; 
        private Type[] KnownTypesPrivate;

        private Dictionary<string, Func<string>> ProgramEnvironmentVariablesPrivate;

        [XmlIgnore]
        private bool IsRunningPrivate; 
        private bool IsPausedPrivate; 
        private bool DisableAutoScrollPrivate; 
        private bool DeveloperModePrivate;

        private ObservableCollection<WorkcellProcess> AssaysPrivate;

        private string RootPathPrivate; 
        private string FileNamePrivate;

        private Parameters ParametersPrivate; 
        //private ObservableCollection<Screen> ScreensPrivate;

        private bool AutoGenerateTeachPointsPrivate = true; 
        private bool AutoGenerateSequencesPrivate = true; 
        private bool AutoGenerateProceduresPrivate = true; 
        private bool AutoGenerateVariablesPrivate = true; 
        private bool AutoGenerateProcessesPrivate = true; 
        private bool ShowSchedulerTracePrivate; 
        private bool _isEmpty; 
        private bool _useJobDataTable;

        protected ScheduleDataTableAccess _scheduleDataTableManager; 
        private JobDataTableManager _jobDataTableManager; 
        private AssayDataTableManager _assayDataTableManager; 
        private SortableObservableCollection<Procedure> ProceduresPrivate;

        public string AssayExtension = ".process";

        [XmlIgnore]
        public bool ProceduresLoaded; 
       private ObservableCollection<Script> ScriptsPrivate; 
        private bool PromptForSaveAfterRunPrivate; 
        private bool HasBeenModifiedPrivate; 
        private bool IsAValidatedProgramPrivate; 
        private object BuildLock = new object();

        private ObservableCollection<Instrument> InstrumentsPrivate; 
        private User CurrentUserPrivate; 
        private IMessagingService MessagingService; 
        public static bool InvalidateVariableChangeRequest; 
        private object InstrumentBuildLock = new object(); 
        private bool VariablesWereAlteredForSave;

        [XmlIgnore]
        public PlateTransition ActivePlateTransition { get; set; }

        [XmlIgnore]
        public bool IsLoaded { get; set; }

        [XmlIgnore]
        public bool ScheduledAssaysPrompted { get; set; }

        [XmlIgnore]
        public bool LayoutUpdated { get; set; }

        [XmlIgnore]
        public DynamicStringOptionsProvider DynamicStringOptionsProvider { get; set; } = new DynamicStringOptionsProvider();


        [XmlIgnore]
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

        public static string DefaultBioFoundryFolder => Path.Combine($"{GlobalValue.FileRootPath}\\BioFoundryPrograms");
        //public static string DefaultUserLogsFolder => Path.Combine(DefaultBioFoundryFolder, "Log Files\\");
        //public static string DefaultDiagnosticLogsFolder => Path.Combine(DefaultUserLogsFolder, "Diagnostics\\");

        public static string DefaultUserLogsFolder => Path.Combine(GlobalValue.FileRootPath, "Log Files\\");
        public static string DefaultDiagnosticLogsFolder => Path.Combine(DefaultUserLogsFolder, "Diagnostics\\");

        [XmlAttribute]
        public bool LogScheduler
        {
            get
            {
                return LogSchedulerPrivate;
            }
            set
            {
                if (LogSchedulerPrivate != value)
                {
                    LogSchedulerPrivate = value;
                    OnPropertyChanged("LogScheduler");
                }
            }
        }

        [XmlAttribute]
        public bool ShowMessageBeforeStop
        {
            get
            {
                return ShowMessageBeforeStopPrivate;
            }
            set
            {
                if (ShowMessageBeforeStopPrivate != value)
                {
                    ShowMessageBeforeStopPrivate = value;
                    OnPropertyChanged("ShowMessageBeforeStop");
                }
            }
        }

        [XmlAttribute]
        public bool AutoSaveBeforeRun
        {
            get
            {
                return AutoSaveBeforeRunPrivate;
            }
            set
            {
                if (AutoSaveBeforeRunPrivate != value)
                {
                    AutoSaveBeforeRunPrivate = value;
                    OnPropertyChanged("AutoSaveBeforeRun");
                }
            }
        }

        [XmlAttribute]
        public bool BreakPointsAreEnabled
        {
            get
            {
                return BreakPointsAreEnabledPrivate;
            }
            set
            {
                if (BreakPointsAreEnabledPrivate != value)
                {
                    BreakPointsAreEnabledPrivate = value;
                    OnPropertyChanged("BreakPointsAreEnabled");
                }
            }
        }

        [XmlAttribute]
        public bool ValidateProgramBeforeRun
        {
            get
            {
                return ValidateProgramBeforeRunPrivate;
            }
            set
            {
                if (ValidateProgramBeforeRunPrivate != value)
                {
                    ValidateProgramBeforeRunPrivate = value;
                    OnPropertyChanged("ValidateProgramBeforeRun");
                }
            }
        }

        [XmlAttribute]
        public bool IsInSimulationMode
        {
            get
            {
                return IsInSimulationModePrivate;
            }
            set
            {
                if (IsInSimulationModePrivate != value)
                {
                    IsInSimulationModePrivate = value;
                    OnPropertyChanged("IsInSimulationMode");
                }
                if (BootStrapper.HasBeenInitialized)
                {
                    if (MessagingService == null)
                    {
                        MessagingService = BootStrapper.GetInstance<IMessagingService>();
                    }
                    MessagingService.SafePublish(new SimulationModeChangedMessage(this));
                }
            }
        }

        public bool AreInstrumentsLockedFromNewAdditions
        {
            get
            {
                return AreInstrumentsLockedFromNewAdditionsPrivate;
            }
            set
            {
                if (AreInstrumentsLockedFromNewAdditionsPrivate != value)
                {
                    AreInstrumentsLockedFromNewAdditionsPrivate = value;
                    OnPropertyChanged("AreInstrumentsLockedFromNewAdditions");
                }
            }
        }

        [XmlAttribute]
        public bool SimulateRealTime
        {
            get
            {
                return SimulateRealTimePrivate;
            }
            set
            {
                if (SimulateRealTimePrivate != value)
                {
                    SimulateRealTimePrivate = value;
                    OnPropertyChanged("SimulateRealTime");
                }
            }
        }

        public bool AutoAppend1ToFirstInstrument
        {
            get
            {
                return AutoAppend1ToFirstInstrumentPrivate;
            }
            set
            {
                if (AutoAppend1ToFirstInstrumentPrivate != value)
                {
                    AutoAppend1ToFirstInstrumentPrivate = value;
                    OnPropertyChanged("AutoAppend1ToFirstInstrument");
                }
            }
        }

        [XmlIgnore]
        public ConfigurationManager LocalConfigurationManager
        {
            get
            {
                if (LocalConfigurationManagerPrivate == null)
                {
                    LocalConfigurationManagerPrivate = new ConfigurationManager();
                }
                return LocalConfigurationManagerPrivate;
            }
            set
            {
                if (LocalConfigurationManagerPrivate != value)
                {
                    LocalConfigurationManagerPrivate = value;
                }
            }
        }

        public string ScriptToRunOnProgramLoad
        {
            get
            {
                return ScriptToRunOnProgramLoadPrivate;
            }
            set
            {
                if (ScriptToRunOnProgramLoadPrivate != value)
                {
                    ScriptToRunOnProgramLoadPrivate = value;
                    OnPropertyChanged("ScriptToRunOnProgramLoad");
                }
            }
        }

        [XmlAttribute]
        public string RunOffTimerScript
        {
            get
            {
                return RunOffTimerScriptPrivate;
            }
            set
            {
                if (RunOffTimerScriptPrivate != value)
                {
                    RunOffTimerScriptPrivate = value;
                    OnPropertyChanged("RunOffTimerScript");
                }
            }
        }

        [XmlAttribute]
        public bool RunScriptOffTimer
        {
            get
            {
                return RunScriptOffTimerPrivate;
            }
            set
            {
                if (RunScriptOffTimerPrivate != value)
                {
                    RunScriptOffTimerPrivate = value;
                    OnPropertyChanged("RunScriptOffTimer");
                }
            }
        }

        [XmlIgnore]
        public bool ShowCurrentlyExecutingCommands
        {
            get
            {
                return ShowCurrentlyExecutingCommandsPrivate;
            }
            set
            {
                if (ShowCurrentlyExecutingCommandsPrivate != value)
                {
                    ShowCurrentlyExecutingCommandsPrivate = value;
                    OnPropertyChanged("ShowCurrentlyExecutingCommands");
                }
            }
        }

        [XmlIgnore]
        public RuntimeInfo RuntimeInfo
        {
            get
            {
                return RuntimeInfoPrivate;
            }
            set
            {
                if (RuntimeInfoPrivate != value)
                {
                    RuntimeInfoPrivate = value;
                    OnPropertyChanged("RuntimeInfo");
                }
            }
        }

        [XmlIgnore]
        public Type[] KnownTypes
        {
            get
            {
                if (KnownTypesPrivate == null)
                {
                    if (KnownCommands == null && BootStrapper.HasBeenInitialized)
                    {
                        KnownCommands = BootStrapper.GetInstances<Command>().ToArray();
                    }
                    if (KnownWorkflows == null && BootStrapper.HasBeenInitialized)
                    {
                        KnownWorkflows = BootStrapper.GetInstances<WorkFlow>().ToArray();
                    }
                    if (OtherKnownTypes == null && BootStrapper.HasBeenInitialized)
                    {
                        OtherKnownTypes = BootStrapper.GetInstances<IKnownType>().ToArray();
                    }
                    if (BootStrapper.HasBeenInitialized)
                    {
                        KnownTypesPrivate = KnownCommands.Select((Command c) => c.GetType()).Concat(KnownWorkflows.Select((WorkFlow w) => w.GetType())).Concat(OtherKnownTypes.Select((IKnownType t) => t.GetKnownType()))
                            .ToArray();
                    }
                    else
                    {
                        KnownTypesPrivate = new Type[0];
                    }
                }
                return KnownTypesPrivate;
            }
        }

        [XmlIgnore]
        public Dictionary<string, Func<string>> ProgramEnvironmentVariables
        {
            get
            {
                return ProgramEnvironmentVariablesPrivate;
            }
            set
            {
                if (ProgramEnvironmentVariablesPrivate != value)
                {
                    ProgramEnvironmentVariablesPrivate = value;
                    OnPropertyChanged("ProgramEnvironmentVariables");
                }
            }
        }

        [XmlIgnore]
        public bool IsRunning
        {
            get
            {
                return IsRunningPrivate;
            }
            set
            {
                if (IsRunningPrivate != value)
                {
                    IsRunningPrivate = value;
                    OnPropertyChanged("IsRunning");
                    OnPropertyChanged("UIEnabled");
                }
            }
        }

        [XmlIgnore]
        public bool UIEnabled
        {
            get
            {
                if (!IsRunning || (DeveloperMode && IsRunning && IsPaused))
                {
                    return true;
                }
                return !IsRunning;
            }
        }

        [XmlIgnore]
        public bool IsPaused
        {
            get
            {
                return IsPausedPrivate;
            }
            set
            {
                if (IsPausedPrivate != value && ProgramManager.Engine.IsPaused == value)
                {
                    IsPausedPrivate = value;
                    OnPropertyChanged("IsPaused");
                    OnPropertyChanged("UIEnabled");
                }
            }
        }

        [XmlIgnore]
        public bool IsShuttingDown { get; internal set; }

        [XmlAttribute]
        public bool DisableAutoScroll
        {
            get
            {
                return DisableAutoScrollPrivate;
            }
            set
            {
                if (DisableAutoScrollPrivate != value)
                {
                    DisableAutoScrollPrivate = value;
                    OnPropertyChanged("DisableAutoScroll");
                    LocalConfigurationManager.Set("DisableAutoScroll", value);
                    OnDisableAutoScroll();
                }
            }
        }

        [XmlIgnore]
        public bool FastSimulate { get; set; }

        [XmlAttribute]
        public bool DeveloperMode
        {
            get
            {
                return DeveloperModePrivate;
            }
            set
            {
                if (DeveloperModePrivate != value)
                {
                    DeveloperModePrivate = value;
                    OnPropertyChanged("DeveloperMode");
                    OnPropertyChanged("UIEnabled");
                }
            }
        }

        [XmlAttribute]
        public string AssaysFolder { get; set; }

        [XmlAttribute]
        public string ProceduresFolder { get; set; }

        [XmlAttribute]
        public string ScreensFolder { get; set; }

        [XmlAttribute]
        public string ScriptsFolder { get; set; }

        [XmlAttribute]
        public string SettingsFolder { get; set; }

        [XmlAttribute]
        public string DataFolder { get; set; }

        [XmlIgnore]
        public ObservableCollection<WorkcellProcess> Assays
        {
            get
            {
                if (AssaysPrivate == null)
                {
                    LoadAssaysFromFiles();
                }
                return AssaysPrivate;
            }
            set
            {
                if (AssaysPrivate != value)
                {
                    AssaysPrivate = value;
                    OnPropertyChanged("Assays");
                }
            }
        }

        [XmlIgnore]
        public string RootFilePath
        {
            get
            {
                return RootPathPrivate;
            }
            set
            {
                if (RootPathPrivate != value)
                {
                    RootPathPrivate = value;
                    OnPropertyChanged("RootPath");
                }
            }
        }

        public string FileName
        {
            get
            {
                return FileNamePrivate;
            }
            set
            {
                if (FileNamePrivate != value)
                {
                    FileNamePrivate = value;
                    UpdateFileName();
                }
            }
        }

        [XmlIgnore]
        public string DisplayName
        {
            get
            {
                if (File.Exists(FileName))
                {
                    return Path.GetFileNameWithoutExtension(FileName);
                }
                return "Untitled";
            }
        }

        [XmlIgnore]
        public Procedure StartupProcedure => Procedures.FirstOrDefault((Procedure p) => p.IsStartupProcedure);

        [XmlArray]
        public ObservableCollection<string> ScreenFiles { get; set; }

        [XmlArray]
        public ObservableCollection<string> ProcedureFiles { get; set; }

        [XmlArray]
        public ThreadSafeObservableCollection<DataTableDescription> DataTables { get; set; }

        [XmlArray]
        public ObservableCollection<DataTableDescription> ArchiveTables { get; set; }

        [XmlElement]
        public Parameters Parameters
        {
            get
            {
                return ParametersPrivate;
            }
            set
            {
                if (ParametersPrivate != value)
                {
                    if (ParametersPrivate != null)
                    {
                        ParametersPrivate.Variables.CollectionChanged -= Variables_CollectionChanged;
                    }
                    ParametersPrivate = value;
                    if (value != null)
                    {
                        value.Variables.CollectionChanged += Variables_CollectionChanged;
                        SyncVariables(value.Variables);
                    }
                }
            }
        }

        [XmlArray]
        public ObservableCollection<string> ScriptFiles { get; set; }

        [XmlIgnore]
        public ObservableCollection<VariableBase> Variables => Parameters.Variables;

        [XmlIgnore]
        public ObservableCollection<VariableBase> StringVariables { get; set; }

        [XmlIgnore]
        public ObservableCollection<VariableBase> BooleanVariables { get; set; }

        [XmlIgnore]
        public ObservableCollection<VariableBase> NumberVariables { get; set; }

        [XmlIgnore]
        public ObservableCollection<string> VariableNames { get; set; }

        [XmlIgnore]
        public SortableObservableCollection<string> VariableInsertionNames { get; set; }

        [XmlIgnore]
        public ObservableCollection<string> StringVariableNames { get; set; }

        [XmlIgnore]
        public ObservableCollection<string> StringVariableInsertionNames { get; set; }

        [XmlIgnore]
        public ObservableCollection<string> BooleanVariableNames { get; set; }

        [XmlIgnore]
        public ObservableCollection<string> BooleanVariableInsertionNames { get; set; }

        [XmlIgnore]
        public ObservableCollection<string> NumberVariableNames { get; set; }

        [XmlIgnore]
        public ObservableCollection<string> NumberVariableInsertionNames { get; set; }

        //[XmlIgnore]
        //public ObservableCollection<Screen> Screens
        //{
        //    get
        //    {
        //        if (ScreensPrivate == null)
        //        {
        //            LoadScreensFromFile();
        //        }
        //        return ScreensPrivate;
        //    }
        //}

        public bool AutoGenerateTeachPoints
        {
            get
            {
                return AutoGenerateTeachPointsPrivate;
            }
            set
            {
                if (AutoGenerateTeachPointsPrivate != value)
                {
                    AutoGenerateTeachPointsPrivate = value;
                    OnPropertyChanged("AutoGenerateTeachPoints");
                }
            }
        }

        public bool AutoGenerateSequences
        {
            get
            {
                return AutoGenerateSequencesPrivate;
            }
            set
            {
                if (AutoGenerateSequencesPrivate != value)
                {
                    AutoGenerateSequencesPrivate = value;
                    OnPropertyChanged("AutoGenerateSequences");
                }
            }
        }

        public bool AutoGenerateProcedures
        {
            get
            {
                return AutoGenerateProceduresPrivate;
            }
            set
            {
                if (AutoGenerateProceduresPrivate != value)
                {
                    AutoGenerateProceduresPrivate = value;
                    OnPropertyChanged("AutoGenerateProcedures");
                }
            }
        }

        public bool AutoGenerateVariables
        {
            get
            {
                return AutoGenerateVariablesPrivate;
            }
            set
            {
                if (AutoGenerateVariablesPrivate != value)
                {
                    AutoGenerateVariablesPrivate = value;
                    OnPropertyChanged("AutoGenerateVariables");
                }
            }
        }

        public bool AutoGenerateProcesses
        {
            get
            {
                return AutoGenerateProcessesPrivate;
            }
            set
            {
                if (AutoGenerateProcessesPrivate != value)
                {
                    AutoGenerateProcessesPrivate = value;
                    OnPropertyChanged("AutoGenerateProcesses");
                }
            }
        }

        public bool ShowSchedulerTrace
        {
            get
            {
                return ShowSchedulerTracePrivate;
            }
            set
            {
                if (ShowSchedulerTracePrivate != value)
                {
                    ShowSchedulerTracePrivate = value;
                    OnPropertyChanged("ShowSchedulerTrace");
                }
            }
        }

        public bool IsEmpty
        {
            get
            {
                foreach (WorkcellProcess assay in Assays)
                {
                    foreach (Process subProcess in assay.SubProcesses)
                    {
                        if (!PlateProcessProperties.IsEmptyPlateProcess(subProcess as PlateProcess))
                        {
                            return false;
                        }
                    }
                }
                return true;
            }
        }

        public bool UseJobDataTable
        {
            get
            {
                return _useJobDataTable;
            }
            set
            {
                if (_useJobDataTable != value)
                {
                    _useJobDataTable = value;
                    OnPropertyChanged("UseJobDataTable");
                    _scheduleDataTableManager = null;
                    if (MessagingService != null)
                    {
                        MessagingService.SafePublish(new ScheduleTableNameChangedMessage(this));
                    }
                }
            }
        }

        [XmlIgnore]
        public ScheduleDataTableAccess ScheduleDataTableManager
        {
            get
            {
                if (_jobDataTableManager == null)
                {
                    _jobDataTableManager = new JobDataTableManager();
                }
                if (_assayDataTableManager == null)
                {
                    _assayDataTableManager = new AssayDataTableManager();
                }
                if (_scheduleDataTableManager == null)
                {
                    _scheduleDataTableManager = (UseJobDataTable ? ((ScheduleDataTableAccess)_jobDataTableManager) : ((ScheduleDataTableAccess)_assayDataTableManager));
                }
                return _scheduleDataTableManager;
            }
        }

        [XmlIgnore]
        public XRelayCommand RebuildAllInstrumentArtifacts { get; set; }

        [XmlIgnore]
        public SortableObservableCollection<Procedure> Procedures
        {
            get
            {
                if (ProceduresPrivate == null)
                {
                    LoadProceduresFromFiles();
                }
                return ProceduresPrivate;
            }
        }

        [XmlIgnore]
        public ObservableCollection<Script> Scripts
        {
            get
            {
                if (ScriptsPrivate == null)
                {
                    LoadScriptsFromFiles();
                }
                return ScriptsPrivate;
            }
        }

        [XmlIgnore]
        public bool PromptForSaveAfterRun
        {
            get
            {
                return PromptForSaveAfterRunPrivate;
            }
            set
            {
                if (PromptForSaveAfterRunPrivate != value)
                {
                    PromptForSaveAfterRunPrivate = value;
                    OnPropertyChanged("PromptForSaveAfterRun");
                }
            }
        }

        [XmlIgnore]
        public bool HasBeenModified
        {
            get
            {
                if (!HasBeenModifiedPrivate)
                {
                    return AnyFilesHaveBeenChanged();
                }
                return true;
            }
            set
            {
                if (HasBeenModifiedPrivate == value)
                {
                    return;
                }
                HasBeenModifiedPrivate = value;
                OnPropertyChanged("HasBeenModified");
                Application.Current?.Dispatcher.BeginInvoke((Action)delegate
                {
                    if (Application.Current != null && Application.Current.MainWindow != null)
                    {
                        Application.Current.MainWindow.Focus();
                        CommandManager.InvalidateRequerySuggested();
                    }
                });
            }
        }

        public bool IsAValidatedProgram
        {
            get
            {
                return IsAValidatedProgramPrivate;
            }
            set
            {
                if (IsAValidatedProgramPrivate != value)
                {
                    IsAValidatedProgramPrivate = value;
                    OnPropertyChanged("IsAValidatedProgram");
                }
            }
        }

        [XmlArray]
        public List<InstrumentInstance> InstrumentInstances { get; set; }

        public bool InstrumentsBuilt { get; set; }

        [XmlIgnore]
        public ObservableCollection<Instrument> Instruments
        {
            get
            {
                lock (BuildLock)
                {
                    if (InstrumentsPrivate == null)
                    {
                        BuildInstruments();
                    }
                    return InstrumentsPrivate;
                }
            }
            set
            {
                if (InstrumentsPrivate != value)
                {
                    if (InstrumentsPrivate != null)
                    {
                        InstrumentsPrivate.CollectionChanged -= InstrumentsPrivate_CollectionChanged;
                    }
                    InstrumentsPrivate = value;
                    if (InstrumentsPrivate != null)
                    {
                        InstrumentsPrivate.CollectionChanged += InstrumentsPrivate_CollectionChanged;
                    }
                    OnPropertyChanged("Instruments");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<Instrument> AllAvailableInstruments { get; set; }

        [XmlIgnore]
        public User CurrentUser
        {
            get
            {
                return _CurrentUser;
            }
            set
            {
                if (_CurrentUser != value)
                {
                    _CurrentUser = value;
                    OnPropertyChanged("CurrentUser");
                }
            }
        }

        [XmlIgnore]
        public bool CurrentUserHasEditOrGreaterAccessLevel
        {
            get
            {

                return true;
                if (CurrentUser != null)
                {
                    if (CurrentUser.Role != UserRoles.Technician)
                    {
                        return CurrentUser.Role == UserRoles.Administrator;
                    }
                    return true;
                }
                return false;
            }
        }

        [XmlIgnore]
        public ObservableCollection<ValidationError> ValidationErrors { get; private set; }

        [XmlIgnore]
        protected List<string> ChangesToIgnore { get; set; }

        private void LoadScreensFromFile()
        {
            //IEnumerable<string> enumerable = ScreenFiles.Select((string s) => RootFilePath + ScreensFolder + Path.GetFileName(s));
            //ObservableCollection<Screen> observableCollection = new ObservableCollection<Screen>();
            //List<string> list = new List<string>();
            //foreach (string item in enumerable)
            //{
            //    try
            //    {
            //        Screen screen = Screen.Load(item, this);
            //        observableCollection.Add(screen);
            //        screen.OnLoaded();
            //    }
            //    catch (Exception ex)
            //    {
            //        list.Add("Could not load screen " + item + ": Error = " + ex.Message);
            //    }
            //}
            //ScreensPrivate = observableCollection;
            //if (list.Any())
            //{
            //    System.Windows.MessageBox.Show("The following errors where encountered while loading screens: " + Environment.NewLine + "\t" + string.Join(Environment.NewLine + "\t", list));
            //}
        }

        public void CreateAssayFolder()
        {
            try
            {
                Directory.CreateDirectory(RootFilePath + AssaysFolder);
            }
            catch (Exception ex)
            {
                UserInteraction.ShowMessageBox(LanguageManager.Instance.GetLangValue("Could not create Process folder:") + RootFilePath + AssaysFolder + " - " + ex.Message);
            }
        }

        public void ResetAssayFolderIfProcessFolderDoesNotExist()
        {
            if (AssaysFolder == "\\Processes\\" && !Directory.Exists(RootFilePath + AssaysFolder) && Directory.Exists(RootFilePath + "\\Assays\\"))
            {
                AssaysFolder = "\\Assays\\";
                AssayExtension = ".assay";
            }
        }

        private void LoadAssaysFromFiles()
        {
            AssaysPrivate = new SortableObservableCollection<WorkcellProcess>();
            ResetAssayFolderIfProcessFolderDoesNotExist();
            if (!Directory.Exists(RootFilePath + AssaysFolder))
            {
                CreateAssayFolder();
            }
            string[] files = Directory.GetFiles(RootFilePath + AssaysFolder, "*" + AssayExtension);
            bool flag = false;
            string text = string.Empty;
            string[] array = files;
            WorkcellProcess assay;
            foreach (string text2 in array)
            {
                try
                {
                    assay = WorkcellProcess.Load(text2, this);
                    Application.Current.Dispatcher.Invoke(delegate
                    {
                        Assays.Add(assay);
                    });
                    assay.OnLoaded();
                }
                catch (Exception ex)
                {
                    flag = true;
                    text = text + Environment.NewLine + Environment.NewLine + text2 + ": " + ex.Message;
                }
            }
            if (flag)
            {
                text = "Error loading workcell process" + text;
                System.Windows.MessageBox.Show(text, "Error Loading Program");
            }
            Assays.Sort((WorkcellProcess a) => a.Index);
            if (!Assays.Any())
            {
                WorkcellProcess.Create("Workcell Process 1", this);
                HasBeenModified = true;
            }
        }

        private void LoadProceduresFromFiles()
        {
            IEnumerable<string> fileNames = ProcedureFiles.Select((string p) => RootFilePath + ProceduresFolder + Path.GetFileName(p));
            List<string> Errors = new List<string>();
            SortableObservableCollection<Procedure> procedures = new SortableObservableCollection<Procedure>();
            Procedure procedure = default(Procedure);
            Task.Factory.StartNew(delegate
            {
                ProgramManager programManager = ((ProgramManager != null) ? ProgramManager : BootStrapper.GetInstance<ProgramManager>());
                foreach (string item in fileNames)
                {
                    try
                    {
                        if (programManager.CurrentProgram == this)
                        {
                            procedure = Procedure.Load(item);
                            //BeginInvoke
                            Application.Current.Dispatcher.Invoke((Action)delegate
                            {
                                procedure.HasBeenModified = false;
                                procedures.Add(procedure);
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        Errors.Add(LanguageManager.Instance.GetLangValue("Could not load procedure") + item + ": Error = " + ex.Message);
                    }
                }
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    Procedure procedure2 = procedures.FirstOrDefault((Procedure p) => p.IsStartupProcedure);
                    if (procedure2 != null)
                    {
                        DocumentManager documentManager = DocumentManager ?? BootStrapper.GetInstance<DocumentManager>();
                        if (programManager.CurrentProgram == this)
                        {
                            documentManager.OpenDocument(procedure2);
                        }
                    }
                    Procedures.Sort((Procedure p) => p.Title);
                    Task.Factory.StartNew(() => ProgramManager.ProgramLoaded = true);
                   
                });
            });
            ProceduresPrivate = procedures;
            if (Errors.Any())
            {
                System.Windows.MessageBox.Show("The following errors where encountered while loading procedures: " + Environment.NewLine + "\t" + string.Join(Environment.NewLine + "\t", Errors));
            }
        }

        private void LoadScriptsFromFiles()
        {
            IEnumerable<string> enumerable = ScriptFiles.Select((string s) => RootFilePath + ScriptsFolder + Path.GetFileName(s));
            List<string> list = new List<string>();
            ObservableCollection<Script> observableCollection = new ObservableCollection<Script>();
            foreach (string item2 in enumerable)
            {
                try
                {
                    Script item = Script.Load(item2);
                    observableCollection.Add(item);
                }
                catch (Exception ex)
                {
                    list.Add(LanguageManager.Instance.GetLangValue("Could not load script") + item2 + ": Error = " + ex.Message);
                }
            }
            ScriptsPrivate = observableCollection;
            if (list.Any())
            {
                System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("The following errors where encountered while loading scripts:") + Environment.NewLine + "\t" + string.Join(Environment.NewLine + "\t", list));
            }
        }

        public Program()
        {
            EnvironmnetVariablesManager.BuildDefaultEnvironmentVariables(this);
            ChangesToIgnore = new List<string> { "AccessLevel", "IsPaused", "UIEnabled", "IsRunning", "CurrentUser" };
            StringVariables = new ObservableCollection<VariableBase>();
            BooleanVariables = new ObservableCollection<VariableBase>();
            NumberVariables = new ObservableCollection<VariableBase>();
            VariableNames = new ObservableCollection<string>();
            VariableInsertionNames = new SortableObservableCollection<string>();
            StringVariableNames = new ObservableCollection<string>();
            BooleanVariableNames = new ObservableCollection<string>();
            NumberVariableNames = new ObservableCollection<string>();
            StringVariableInsertionNames = new ObservableCollection<string>();
            BooleanVariableInsertionNames = new ObservableCollection<string>();
            NumberVariableInsertionNames = new ObservableCollection<string>();
            ValidationErrors = new ObservableCollection<ValidationError>();
            Parameters = new Parameters();
            ScreenFiles = new ObservableCollection<string>();
            ProcedureFiles = new ObservableCollection<string>();
            ScriptFiles = new ObservableCollection<string>();
            InstrumentInstances = new List<InstrumentInstance>();
            AllAvailableInstruments = new ObservableCollection<Instrument>();
            if (BootStrapper.HasBeenInitialized)
            {
                IEnumerable<Lazy<Instrument>> lazyInstances = BootStrapper.GetLazyInstances<Instrument>();
                if (lazyInstances?.ToArray() != null)
                {
                    foreach (Lazy<Instrument> item in lazyInstances)
                    {
                        try
                        {
                            Instrument value = item.Value;
                            AllAvailableInstruments.Add(value);
                        }
                        catch (Exception ex)
                        {
                            System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("Unable to create instrument")+" - " + item.GetType()?.ToString() + " - " + ex.Message);
                        }
                    }
                }
            }
            Variables.Add(new StringVariable("User's Log File"));
            Variables.CollectionChanged += Variables_CollectionChanged;
            if (BootStrapper.HasBeenInitialized)
            {
                ShowSchedulerTrace = BootStrapCache.ProgramManager.GlobalConfigurationManager.GetOrDefault("Show Scheduler Trace", defaultValue: false);
            }
            RebuildAllInstrumentArtifacts = new XRelayCommand(delegate
            {
                BootStrapper.GetInstance<CompositionManager>().OnAddOrRemoveInstrument();
            });
            BootStrapper.GetInstance<SelectionManager>().ClearSelectionOnDocumentOpened = () => (!IsRunning || IsPaused) ? true : false;
        }

        public void OnLoaded(ProgramManager programManager, IMessagingService messagingService, DocumentManager documentManager)
        {
            DocumentManager = documentManager;
            RuntimeInfo = new RuntimeInfo
            {
                LogAction = delegate (string t)
                {
                    Log.Trace(t);
                },
                ProgramManager = programManager,
                Program = this,
                Database = BootStrapCache.RuntimeDataManager
            };
            ProgramManager = programManager;
            MessagingService = messagingService;
            IDisposable item = MessagingService.Subscribe<ProgramRunMessage>(delegate
            {
                IsRunning = true;
                IsPaused = false;
            });
            Subscriptions.Add(item);
            IDisposable item2 = MessagingService.Subscribe<ProgramStopMessage>(delegate
            {
                IsRunning = false;
                IsPaused = false;
                ResetHasBeenModifiedAtEndOfRun();
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    Application.Current.MainWindow.Focus();
                    CommandManager.InvalidateRequerySuggested();
                });
                foreach (Instrument instrument in Instruments)
                {
                    lock (instrument.AsyncCommandListLock)
                    {
                        instrument.AsyncCommandsInOrder.Clear();
                    }
                }
                VariableBase.ApplyCreatedByReflectionBestGuess = true;
            });
            Subscriptions.Add(item2);
            IDisposable item3 = MessagingService.Subscribe(delegate (EmergencyStopMessage m)
            {
                if (m.EstopLevel == EstopLevel.Platform)
                {
                    foreach (Instrument instrument2 in Instruments)
                    {
                        instrument2.PlatformEmergencyStop();
                    }
                }
            });
            Subscriptions.Add(item3);
            IDisposable item4 = MessagingService.Subscribe<InsturmentAddOrRemoveMessage>(delegate
            {
                foreach (Procedure procedure in Procedures)
                {
                    procedure.WorkFlow.CheckViability();
                }
            });
            Subscriptions.Add(item4);
            SyncVariables(Variables);
            IDisposable item5 = MessagingService.Subscribe<ProgramPauseMessage>(delegate
            {
                IsPaused = true;
            });
            Subscriptions.Add(item5);
            IDisposable item6 = MessagingService.Subscribe(delegate (ProgramDateTimeFormatSettingChangedMessage m)
            {
                ScheduleDataTableManager.UpdateAnyDateTimeRowCellsToNewDateTimeFormat(m.CurrentDateTimeFormat, m.NewDateTimeFormat);
            });
            Subscriptions.Add(item6);
            UIHelper.RemoveWait();
            RuntimeDataManager.OnProgramLoaded(this);
            CreateDefaultDataTables();
            RecomposeIfFirstTimeLoaded();
            ProgramManager.SetupUserLog(null);
            ProgramManager.SetupDiagnosticLog();
            UpdateVariableContexts();
            ProgramManager.AssayProgressLog.Initialize(ProgramManager.CurrentProgram.ScheduleDataTableManager);
            IsLoaded = true;
        }

        public void ResetHasBeenModifiedAtEndOfRun()
        {
            HasBeenModified = PromptForSaveAfterRun;
            foreach (Procedure procedure in Procedures)
            {
                procedure.HasBeenModified = procedure.PromptForSaveAfterRun;
            }
            //foreach (Script script in Scripts)
            //{
            //    script.HasBeenModified = script.PromptForSaveAfterRun;
            //}
            //foreach (Screen screen in Screens)
            //{
            //    screen.HasBeenModified = screen.PromptForSaveAfterRun;
            //}
        }

        private void UpdateVariableContexts()
        {
            foreach (VariableBase variable in Variables)
            {
                variable.Context = VariableContext.ProgramVariable;
            }
        }

        private void RecomposeIfFirstTimeLoaded()
        {
            try
            {
                if (!ProgramManager.GlobalConfigurationManager.ContainsKey("Loaded " + DisplayName))
                {
                    BootStrapper.GetInstance<CompositionManager>().OnAddOrRemoveInstrument();
                    ProgramManager.GlobalConfigurationManager.Create("Loaded " + DisplayName, value: true);
                }
            }
            catch (Exception exception)
            {
                Log.LogException(exception, "RecomposeIfFirstTimeLoaded");
            }
        }

        public void SyncVariables(IEnumerable<VariableBase> variables)
        {
            foreach (VariableBase variable in variables)
            {
                if (!VariableNames.Contains(variable.Name))
                {
                    VariableNames.Add(variable.Name);
                }
                if (!VariableInsertionNames.Contains(variable.InsertionName))
                {
                    VariableInsertionNames.Add(variable.InsertionName);
                }
                if (variable is StringVariable)
                {
                    if (!StringVariables.Contains(variable))
                    {
                        StringVariables.Add(variable);
                    }
                    if (!StringVariableNames.Contains(variable.Name))
                    {
                        StringVariableNames.Add(variable.Name);
                    }
                    if (!StringVariableInsertionNames.Contains(variable.InsertionName))
                    {
                        StringVariableInsertionNames.Add(variable.InsertionName);
                    }
                }
                if (variable is NumberVariable)
                {
                    if (!NumberVariables.Contains(variable))
                    {
                        NumberVariables.Add(variable);
                    }
                    if (!NumberVariableNames.Contains(variable.Name))
                    {
                        NumberVariableNames.Add(variable.Name);
                    }
                    if (!NumberVariableInsertionNames.Contains(variable.InsertionName))
                    {
                        NumberVariableInsertionNames.Add(variable.InsertionName);
                    }
                }
                if (variable is BooleanVariable)
                {
                    if (!BooleanVariables.Contains(variable))
                    {
                        BooleanVariables.Add(variable);
                    }
                    if (!BooleanVariableNames.Contains(variable.Name))
                    {
                        BooleanVariableNames.Add(variable.Name);
                    }
                    if (!BooleanVariableInsertionNames.Contains(variable.InsertionName))
                    {
                        BooleanVariableInsertionNames.Add(variable.InsertionName);
                    }
                }
            }
            VariableBase[] array = StringVariables.Where((VariableBase v) => !variables.Contains(v)).ToArray();
            foreach (VariableBase item in array)
            {
                StringVariables.Remove(item);
            }
            array = NumberVariables.Where((VariableBase v) => !variables.Contains(v)).ToArray();
            foreach (VariableBase item2 in array)
            {
                NumberVariables.Remove(item2);
            }
            array = BooleanVariables.Where((VariableBase v) => !variables.Contains(v)).ToArray();
            foreach (VariableBase item3 in array)
            {
                BooleanVariables.Remove(item3);
            }
            string[] array2 = VariableNames.Where((string vn) => !variables.Any((VariableBase v) => v.Name == vn)).ToArray();
            foreach (string item4 in array2)
            {
                VariableNames.Remove(item4);
            }
            array2 = StringVariableNames.Where((string vn) => !variables.Any((VariableBase v) => v.Name == vn && v is StringVariable)).ToArray();
            foreach (string item5 in array2)
            {
                StringVariableNames.Remove(item5);
            }
            array2 = NumberVariableNames.Where((string vn) => !variables.Any((VariableBase v) => v.Name == vn && v is NumberVariable)).ToArray();
            foreach (string item6 in array2)
            {
                NumberVariableNames.Remove(item6);
            }
            array2 = BooleanVariableNames.Where((string vn) => !variables.Any((VariableBase v) => v.Name == vn && v is BooleanVariable)).ToArray();
            foreach (string item7 in array2)
            {
                BooleanVariableNames.Remove(item7);
            }
            array2 = VariableInsertionNames.Where((string vn) => !variables.Any((VariableBase v) => v.InsertionName == vn)).ToArray();
            foreach (string item8 in array2)
            {
                VariableInsertionNames.Remove(item8);
            }
            array2 = StringVariableInsertionNames.Where((string vn) => !variables.Any((VariableBase v) => v.InsertionName == vn && v is StringVariable)).ToArray();
            foreach (string item9 in array2)
            {
                StringVariableInsertionNames.Remove(item9);
            }
            array2 = NumberVariableInsertionNames.Where((string vn) => !variables.Any((VariableBase v) => v.InsertionName == vn && v is NumberVariable)).ToArray();
            foreach (string item10 in array2)
            {
                NumberVariableInsertionNames.Remove(item10);
            }
            array2 = BooleanVariableInsertionNames.Where((string vn) => !variables.Any((VariableBase v) => v.InsertionName == vn && v is BooleanVariable)).ToArray();
            foreach (string item11 in array2)
            {
                BooleanVariableInsertionNames.Remove(item11);
            }
            StringVariableNames.Sort((string s) => s);
            StringVariableInsertionNames.Sort((string s) => s);
            StringVariables.Sort((VariableBase s) => s.Name);
            NumberVariableNames.Sort();
            NumberVariableInsertionNames.Sort();
            NumberVariables.Sort((VariableBase n) => n.Name);
            BooleanVariableNames.Sort();
            BooleanVariableInsertionNames.Sort();
            BooleanVariables.Sort((VariableBase v) => v.Name);
            VariableNames.Sort((string n) => GenerateSortKeyFromVariable(Variables.First((VariableBase v) => v.Name == n)));
            VariableInsertionNames.Sort((string n) => GenerateSortKeyFromVariable(Variables.First((VariableBase v) => v.InsertionName == n)));
        }

        private string GenerateSortKeyFromVariable(VariableBase variable)
        {
            string text = "A";
            if (variable is NumberVariable)
            {
                text = "B";
            }
            else if (variable is BooleanVariable)
            {
                text = "C";
            }
            return text + variable.Name;
        }

        private void Variables_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            InvalidateVariableChangeRequest = true;
            try
            {
                SyncVariables(Variables);
            }
            finally
            {
                UIHelper.ForceUIToUpdate();
                InvalidateVariableChangeRequest = false;
            }
        }

        private void InstrumentsPrivate_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (ProgramManager.User.HasPermission("DragDown"))
            {
                MessagingService.SafePublish(new InsturmentAddOrRemoveMessage(this));
                IList newItems = e.NewItems;
                if (newItems != null && newItems.Count > 0)
                {
                    Log.LogProgramChange("Added Instrument: " + (e.NewItems[0] as Instrument).InstanceName);
                }
                IList oldItems = e.OldItems;
                if (oldItems != null && oldItems.Count > 0)
                {
                    Log.LogProgramChange("Removed Instrument: " + (e.OldItems[0] as Instrument).InstanceName);
                }
            }
        }

        private void BuildInstruments()
        {
            lock (InstrumentBuildLock)
            {
                InstrumentsBuilt = false;
                ObservableCollection<Instrument> observableCollection = new ObservableCollection<Instrument>();
                bool hasBeenModified = HasBeenModified;
                bool flag = false;
                string text = "Driver warnings:";
                List<Instrument> list = new List<Instrument>();
                if (InstrumentsPrivate != null)
                {
                    InstrumentsPrivate.CollectionChanged -= InstrumentsPrivate_CollectionChanged;
                }
                foreach (InstrumentInstance instance in InstrumentInstances)
                {
                    Instrument instrument = AllAvailableInstruments.Where((Instrument i) => i.Name == instance.InstrumentName && MajorAndMinorVersionsMatch(i, instance) && i.Manufacturer == instance.Manufacturer).FirstOrDefault();
                    if (instrument != null)
                    {
                        Instrument instrument2 = instrument.CreateNewInstance(instance, loadDefaultValues: false);
                        foreach (VariableBase variable in instance.Parameters.Variables)
                        {
                            VariableBase variableBase = instrument2.Parameters.Variables.Where((VariableBase v) => v.Name == variable.Name).FirstOrDefault();
                            if (variableBase != null)
                            {
                                variableBase.BaseValue = variable.BaseValue;
                            }
                        }
                        observableCollection.Add(instrument2);
                        continue;
                    }
                    IEnumerable<Instrument> enumerable = AllAvailableInstruments.Where((Instrument i) => i.Name == instance.InstrumentName);
                    if (!enumerable.Any())
                    {
                        flag = true;
                        text = text + Environment.NewLine + "No driver with the specified name (" + instance.InstrumentName + ") was found.";
                    }
                    else
                    {
                        Instrument instrument3 = enumerable.FirstOrDefault();
                        foreach (Instrument item in enumerable)
                        {
                            if (AssemblyVersionIsMoreCurrent(instrument3.GetAssemblyVersion(), item.GetAssemblyVersion()))
                            {
                                instrument3 = item;
                            }
                        }
                        observableCollection.Add(instrument3.CreateNewInstance(instance, loadDefaultValues: false));
                        hasBeenModified = true;
                        if (!list.Contains(instrument3))
                        {
                            flag = true;
                            list.Add(instrument3);
                            text = text + Environment.NewLine + "The driver " + instance.InstrumentName + " version " + instance.AssemblyVersion + " has been changed. Using new driver version " + instrument3.GetAssemblyVersion() + ". Once the program is saved, this message will no long appear.";
                        }
                        instance.AssemblyVersion = instrument3.GetAssemblyVersion();
                    }
                    hasBeenModified = true;
                }
                if (flag)
                {
                    System.Windows.MessageBox.Show(text, "Driver Warnings", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
                InstrumentsPrivate = observableCollection;
                InstrumentsBuilt = true;
                foreach (Instrument item2 in InstrumentsPrivate)
                {
                    item2.OnLoaded();
                }
                InstrumentsPrivate.CollectionChanged += InstrumentsPrivate_CollectionChanged;
                HasBeenModified = hasBeenModified;
            }
        }

        private bool MajorAndMinorVersionsMatch(Instrument a, InstrumentInstance b)
        {
            InstalledDriver installedDriver = (from i in BootStrapper.GetInstances<Instrument>()
                                               select new InstalledDriver(i)).ToArray().FirstOrDefault((InstalledDriver i) => i.Name == a.Name);
            if (b.AssemblyVersion == null)
            {
                string text = (b.AssemblyVersion = installedDriver.Version);
            }
            if (GetMajor(a.GetAssemblyVersion()) == GetMajor(b.AssemblyVersion))
            {
                return GetMinor(a.GetAssemblyVersion()) == GetMinor(b.AssemblyVersion);
            }
            return false;
            static int GetMajor(string s)
            {
                return int.Parse(s.Split('.')[0]);
            }
            static int GetMinor(string s)
            {
                return int.Parse(s.Split('.')[1]);
            }
        }

        private bool AssemblyVersionIsMoreCurrent(string versionInUse, string versionInQuestion)
        {
            try
            {
                string[] array = versionInUse.Split('.');
                string[] array2 = versionInQuestion.Split('.');
                for (int i = 0; i < 4; i++)
                {
                    if (array.Length >= i + 1 && array2.Length >= i + 1 && int.Parse(array2[i]) > int.Parse(array[i]))
                    {
                        return true;
                    }
                }
            }
            catch (Exception exception)
            {
                Log.LogException(exception, "Parsing driver version");
                Log.WriteLine(EventType.Operation, "Unexpected version number while trying to parse and find most updated driver.");
            }
            return false;
        }

        private bool AnyFilesHaveBeenChanged()
        {
            //bool num = Scripts.Any((Script s) => s.HasBeenModified);
            //bool flag2 = Screens.Any((Screen s) => s.HasBeenModified);
            bool flag = Procedures.Any((Procedure p) => p.HasBeenModified);
           // return num || flag || flag2;
           return flag; 
        }

        private void UpdateFileName()
        {
            OnPropertyChanged("FileName");
            OnPropertyChanged("DisplayName");
        }

        public void Save(bool saveAll = true)
        {
            VariablesWereAlteredForSave = false;
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            try
            {
                if (!ProgramManager.ProgramLoaded)
                {
                    System.Windows.MessageBox.Show("Please wait for program to completely load before saving.");
                    return;
                }
                if (IsRunning || IsPaused || ProgramManager.Engine.IsOperating || ProgramManager.Engine.IsPaused)
                {
                    System.Windows.MessageBox.Show("Please stop the currently running program before saving.");
                    return;
                }
                UIHelper.SetWait();
                Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
                try
                {
                    dictionary2 = ProgramManager.GetGlobalVariablePersistTableName();
                }
                catch
                {
                }
                VariablesWereAlteredForSave = true;
                foreach (VariableBase variable in Variables)
                {
                    if (!dictionary.ContainsKey(variable.Name))
                    {
                        string value = ((variable.SyncWithDataTable && !dictionary2.ContainsKey(variable.Name)) ? variable.InitialValue : variable.BaseValue);
                        dictionary.Add(variable.Name, value);
                        variable.BaseValue = variable.InitialValue;
                    }
                }
                //foreach (Script script in Scripts)
                //{
                //    script.Save(this);
                //}
                 
                ProcedureFiles.Clear();
                foreach (Procedure procedure in Procedures)
                {
                    ProcedureFiles.Add(procedure.FileName);
                }
                //ScreenFiles.Clear();
                //foreach (Screen screen in Screens)
                //{
                //    ScreenFiles.Add(screen.FileName);
                //}
                //ScriptFiles.Clear();
                //foreach (Script script2 in Scripts)
                //{
                //    ScriptFiles.Add(script2.FileName);
                //}
                InstrumentInstances.Clear();
                foreach (Instrument instrument in Instruments)
                {
                    InstrumentInstances.Add(new InstrumentInstance(instrument));
                }
                ResetAssayFolderIfProcessFolderDoesNotExist();
                foreach (WorkcellProcess assay in Assays)
                {
                    assay.Save(RootFilePath + AssaysFolder, this);
                }
                Serializer.SerializeToXmlFile(FileName, this);
                //foreach (Script script3 in Scripts)
                //{
                //    script3.Save(this);
                //}
                if (saveAll)
                {
                    //foreach (Screen screen2 in Screens)
                    //{
                    //    screen2.Save(this);
                    //}
                    foreach (Procedure procedure2 in Procedures)
                    {
                        procedure2.Save(this);
                    }
                }
                else
                {
                    //foreach (Screen item in Screens.Where((Screen s) => s.HasBeenModified))
                    //{
                    //    item.Save(this);
                    //}
                    foreach (Procedure item2 in Procedures.Where((Procedure p) => p.HasBeenModified))
                    {
                        item2.Save(this);
                    }
                }
                HasBeenModified = false;
                MessagingService.SafePublish(new ProgramSavedMessage(this, this));
            }
            finally
            {
                if (VariablesWereAlteredForSave)
                {
                    bool hasBeenModified = HasBeenModified;
                    foreach (VariableBase variable2 in Variables)
                    {
                        variable2.BaseValue = dictionary[variable2.Name];
                    }
                    HasBeenModified = hasBeenModified;
                    VariablesWereAlteredForSave = false;
                }
                UIHelper.RemoveWait();
            }
        }

        public static Program Load(string fileName, ProgramManager programManager, IMessagingService messagingService, DocumentManager documentManager)
        {
            UIHelper.SetWait();
            UIHelper.ForceUIToUpdate();
            VariableBase._deserializationInProgress = true;
            try
            {
                Program program = Serializer.DeserializeFromXmlFile<Program>(fileName);
                program.FileName = fileName;
                program.RootFilePath = new FileInfo(fileName).DirectoryName;
                program.NameFolders();
                program._scheduleDataTableManager = null;
                program.CreateLocalSettingsFile();
                program.HasBeenModified = false;
                return program;
            }
            finally
            {
                UIHelper.RemoveWait();
                VariableBase._deserializationInProgress = false;
            }
        }

        public void CreateLocalSettingsFile()
        {
            string fromFile = Path.Combine(ConfigurationManager.AppDataFolder, "Settings.xml");
            CreateLocalSettingsFile(fromFile);
        }

        public void CreateLocalSettingsFile(string fromFile)
        {
            try
            {
                string text = RootFilePath + SettingsFolder + "Settings.xml";
                if (!File.Exists(text))
                {
                    if (!Directory.Exists(RootFilePath + SettingsFolder))
                    {
                        Directory.CreateDirectory(RootFilePath + SettingsFolder);
                    }
                    File.Copy(fromFile, text);
                }
                LocalConfigurationManager.LoadFromFile(text, continueToSyncChangesWithFile: true);
            }
            catch
            {
                Log.WriteLine(EventType.Error, "Failed to create settings file. Please check that the path specified in the Settings menu, Folders tab is correct.");
                LocalConfigurationManager.LoadFromFile(fromFile, continueToSyncChangesWithFile: true);
            }
        }

        public void OverwriteDefaultSettingsFile()
        {
            string destFileName = Path.Combine(ConfigurationManager.AppDataFolder, "Settings.xml");
            try
            {
                string text = RootFilePath + SettingsFolder + "Settings.xml";
                if (File.Exists(text))
                {
                    File.Copy(text, destFileName, overwrite: true);
                }
            }
            catch
            {
                Log.WriteLine(EventType.Error, "Failed to copy settings file to default.");
            }
        }

        public void SetPropertiesFromDefaultConfiguration()
        {
            BreakPointsAreEnabled = LocalConfigurationManager.GetOrDefault("BreakPointsAreEnabled", defaultValue: true);
            IsInSimulationMode = LocalConfigurationManager.GetOrDefault("IsInSimulationMode", defaultValue: true);
            DeveloperMode = true;
            ValidateProgramBeforeRun = LocalConfigurationManager.GetOrDefault("ValidateProgramBeforeRun", defaultValue: true);
            AutoSaveBeforeRun = LocalConfigurationManager.GetOrDefault("AutoSaveBeforeRun", defaultValue: true);
            ShowMessageBeforeStop = LocalConfigurationManager.GetOrDefault("ShowMessageBeforeStop", defaultValue: true);
            DisableAutoScroll = false;
        }

        public void NameFolders()
        {
            AssaysFolder = "\\Processes\\";
            ProceduresFolder = "\\Procedures\\";
            ScreensFolder = "\\Screens\\";
            ScriptsFolder = "\\Scripts\\";
            SettingsFolder = "\\Settings\\";
            DataFolder = "\\Data\\";
        }

        public  void OnPropertyChanged(string propertyName)
        {
            RaisePropertyChanged(propertyName);
            if (propertyName != "HasBeenModified" && (ChangesToIgnore == null || !ChangesToIgnore.Contains(propertyName)))
            {
                HasBeenModified = true;
            }
        }

        public bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            bool result = true;
            foreach (Procedure procedure in Procedures)
            {
                if (procedure.IsValid(program, errors))
                {
                    continue;
                }
                result = false;
                foreach (object item in errors.Select((ValidationError e) => e.Source))
                {
                    if (item is WorkFlow)
                    {
                        (item as WorkFlow).IsInError = true;
                    }
                }
            }
            //foreach (Screen screen in Screens)
            //{
            //    if (!screen.IsValid(program, errors))
            //    {
            //        result = false;
            //    }
            //}
            //foreach (Script script in Scripts)
            //{
            //    if (!script.IsValid(program, errors))
            //    {
            //        result = false;
            //    }
            //}
            foreach (Instrument instrument in Instruments)
            {
                if (!instrument.IsValid(program, errors))
                {
                    result = false;
                }
            }
            return result;
        }

        public void SaveVariableStateOnError()
        {
            lock (new object())
            {
                SaveVariableState();
                WriteVariableValuesToLogFile();
                if (BootStrapCache.ProgramManager.GlobalConfigurationManager.GetOrDefault("Save variable states to file on error", defaultValue: false))
                {
                    string text = ConfigurationManager.AppDataFolder + "\\Variable States\\";
                    if (!Directory.Exists(text))
                    {
                        Directory.CreateDirectory(text);
                    }
                    SaveVariableState(text + "VariableStates " + DateTime.Now.ToString("yyyy_MM_dd HH_mm_ss") + ".variables");
                }
            }
        }

        private void WriteVariableValuesToLogFile()
        {
            string text = string.Join(Environment.NewLine, from v in Parameters.Variables
                                                           orderby v.Name
                                                           select v.Name + " = " + v.BaseValue);
            Log.Trace("Variables: " + Environment.NewLine + text);
        }

        public void SaveVariableState(string fileName)
        {
            try
            {
                if (LocalConfigurationManager != null)
                {
                    LocalConfigurationManager.Set("LastSavedVariableState", fileName);
                }
                string contents = string.Join(Environment.NewLine, from v in Parameters.Variables
                                                                   orderby v.Name
                                                                   select v.Name + "<comma>" + v.BaseValue);
                File.WriteAllText(fileName, contents);
                if (!RuntimeDataManager.GetTableNames().Any((string t) => t == "Variables"))
                {
                    return;
                }
                foreach (VariableBase variable in Parameters.Variables)
                {
                    RuntimeDataManager.InsertOrUpdate("Variables", "Name", RuntimeDataManager.CleanTextForContents(variable.Name), new string[1] { "Value" }, new string[1] { variable.BaseValue });
                }
            }
            catch (Exception ex)
            {
                Log.WriteLine(EventType.Error, LanguageManager.Instance.GetLangValue("Error saving variable values:") + ex.Message);
            }
        }

        public void SaveVariableState()
        {
            try
            {
                VariableBase variableBase = Parameters.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName).FirstOrDefault();
                if (variableBase == null || string.IsNullOrWhiteSpace(variableBase.BaseValue))
                {
                    return;
                }
                string tableName = RuntimeDataManager.CleanName(variableBase.BaseValue + "_Variables");
                if (!RuntimeDataManager.GetTableNames().Any((string t) => t == tableName))
                {
                    return;
                }
                foreach (VariableBase variable in Parameters.Variables)
                {
                    RuntimeDataManager.InsertOrUpdate(tableName, "Name", RuntimeDataManager.CleanTextForContents(variable.Name), new string[1] { "Value" }, new string[1] { variable.BaseValue });
                }
            }
            catch (Exception ex)
            {
                Log.WriteLine(EventType.Error, LanguageManager.Instance.GetLangValue("Error saving variable values:") + ex.Message);
            }
        }

        public void RestoreVariableState(WorkcellProcess assay)
        {
            Application.Current.Dispatcher.Invoke(delegate
            {
                try
                {
                    string tableName = RuntimeDataManager.CleanName(assay.Name + "_Variables");
                    foreach (string[] row in RuntimeDataManager.GetAllRows(tableName, new string[2] { "Name", "Value" }).ToList())
                    {
                        if (row.Length == 2)
                        {
                            VariableBase variableBase = Parameters.Variables.Where((VariableBase v) => v.Name == row[0]).FirstOrDefault();
                            if (variableBase != null)
                            {
                                variableBase.BaseValue = row[1];
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.WriteLine(EventType.Error, LanguageManager.Instance.GetLangValue("Error saving variable values:") + ex.Message);
                }
            });
        }

        public void RestoreVariableState(string fileName)
        {
            Application.Current.Dispatcher.Invoke(delegate
            {
                try
                {
                    string[] array = File.ReadAllLines(fileName);
                    Log.Trace("Restoring Variables" + Environment.NewLine + string.Join(Environment.NewLine, array).Replace("<comma>", " = "));
                    string[] array2 = array;
                    string[] split = default(string[]);
                    foreach (string text in array2)
                    {
                        if (text.Trim().Length >= 1)
                        {
                            split = text.Split(new string[1] { "<comma>" }, StringSplitOptions.None);
                            VariableBase variableBase = Parameters.Variables.FirstOrDefault((VariableBase v) => v.Name == split[0].Trim());
                            if (variableBase != null)
                            {
                                string text2 = ((split.Length > 1) ? split[1] : string.Empty);
                                if (variableBase is StringVariable)
                                {
                                    (variableBase as StringVariable).Value = text2;
                                }
                                if (variableBase is NumberVariable)
                                {
                                    (variableBase as NumberVariable).Value = double.Parse(text2);
                                }
                                if (variableBase is BooleanVariable)
                                {
                                    (variableBase as BooleanVariable).Value = bool.Parse(text2);
                                }
                            }
                        }
                    }
                    foreach (string[] row in RuntimeDataManager.GetAllRows("Variables", new string[2] { "Name", "Value" }).ToList())
                    {
                        if (row.Length == 2)
                        {
                            VariableBase variableBase2 = Parameters.Variables.Where((VariableBase v) => v.Name == row[0]).FirstOrDefault();
                            if (variableBase2 != null)
                            {
                                variableBase2.BaseValue = row[1];
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.WriteLine(EventType.Error, LanguageManager.Instance.GetLangValue("Error saving variable values:") + ex.Message);
                }
            });
        }

        public void RefreshScriptVariables(Dictionary<string, object> scriptVariables)
        {
            string[] array = scriptVariables.Keys.ToArray();
            foreach (string key in array)
            {
                VariableBase variableBase = Parameters.Variables.FirstOrDefault((VariableBase v) => v.Name == key);
                if (variableBase != null)
                {
                    string baseValue = variableBase.BaseValue;
                    if (variableBase is StringVariable)
                    {
                        scriptVariables[key] = baseValue;
                    }
                    if (variableBase is NumberVariable)
                    {
                        scriptVariables[key] = double.Parse(baseValue);
                    }
                    if (variableBase is BooleanVariable)
                    {
                        scriptVariables[key] = bool.Parse(baseValue);
                    }
                }
            }
        }

        public void RestoreLastSavedVariableState()
        {
            if (LocalConfigurationManager != null)
            {
                RestoreVariableState(LocalConfigurationManager.GetOrDefault("LastSavedVariableState", string.Empty));
            }
        }

        public void Dispose()
        {
            Variables.CollectionChanged -= Variables_CollectionChanged;
            foreach (IDisposable subscription in Subscriptions)
            {
                subscription.Dispose();
            }
            foreach (Procedure procedure in Procedures)
            {
                procedure.Dispose();
            }
            foreach (VariableBase variable in Variables)
            {
                variable.Dispose();
            }
            //foreach (Screen screen in Screens)
            //{
            //    screen.Dispose();
            //}
            //foreach (Script script in Scripts)
            //{
            //    script.Dispose();
            //}
            Parameters.Variables.CollectionChanged -= Variables_CollectionChanged;
        }
        
        public void Compile(WorkcellProcess selectedWorkcellProcess, out string error)
        {
            error = "";
            bool flag = false;
            foreach (WorkcellProcess assay in Assays)
            {
                if (assay.GetAllSubProcesses().Any())
                {
                    flag = true;
                    break;
                }
            }
            if (!flag)
            {
                return;
            }
            if (AutoGenerateProcesses)
            {
                ProcessDataHelper.UpdateAllAssayTables();
            }
            foreach (WorkcellProcess assay2 in Assays)
            {
                try
                {
                    assay2.UpdateProgram(this);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("Error while compiling process:") + assay2.Name + " - " + ex.Message);
                }
            }
            CreateDefaultDataTables();
            CreateDefaultVariables();
            CreateSchedulerWorkflow(out error);
            try
            {
                BootStrapper.GetInstance<ProcessValidationManager>().ValidateRecursive(selectedWorkcellProcess);
            }
            catch (Exception ex2)
            {
                string text = "NULL";
                if (selectedWorkcellProcess != null)
                {
                    text = selectedWorkcellProcess.Name;
                }
                Log.LogException(ex2, "Process Validator - ValidateRecursive (Program.Compile())");
                error = "Error while validating process: " + text + " - " + ex2.Message;
            }
        }

        public void AbbreviatedCompileForSchedulePlugins(WorkcellProcess selectedWorkcellProcess, out string error)
        {
            error = "";
            bool flag = false;
            foreach (WorkcellProcess assay in Assays)
            {
                if (assay.GetAllSubProcesses().Any())
                {
                    flag = true;
                    break;
                }
            }
        }

        public void Compile(WorkcellProcess selectedWorkcellProcess)
        {
            Compile(selectedWorkcellProcess, out var error);
            if (!string.IsNullOrEmpty(error))
            {
                System.Windows.MessageBox.Show(error, "Compile Workcell Process");
            }
        }

        public void CreateDefaultDataTables()
        {
            if (DataTables != null && !DataTables.Any((DataTableDescription dt) => dt.Name == "Instrument_Utilization"))
            {
                List<string> source = new List<string> { "Instrument", "Start", "End" };
                DataTables.Add(new DataTableDescription
                {
                    Name = "Instrument_Utilization",
                    ClearAtBeginningOfRun = true,
                    ColumnInfos = new List<ColumnInfo>(source.Select((string h) => new ColumnInfo
                    {
                        Name = h,
                        Type = "TEXT"
                    }))
                });
                BootStrapper.GetInstance<RuntimeDataManager>().RefreshAndSyncProgramTableInfo();
            }
        }

        private void CreateDefaultVariables()
        {
            VariableNameHelper.Reset();
            if (!Variables.Any((VariableBase v) => v.Name == "Result"))
            {
                Variables.Add(new BooleanVariable("Result"));
            }
            if (!Variables.Any((VariableBase v) => v.Name == "Current Labware"))
            {
                Variables.Add(new StringVariable("Current Labware"));
            }
            if (!Variables.Any((VariableBase v) => v.Name == VariableNameHelper.BarcodeOfPlateInProcess))
            {
                Variables.Add(new StringVariable(VariableNameHelper.BarcodeOfPlateInProcess));
            }
            if (!Variables.Any((VariableBase v) => v.Name == "Strategy"))
            {
                Variables.Add(new StringVariable("Strategy"));
            }
            if (!Variables.Any((VariableBase v) => v.Name == "All Workcell Processes Complete"))
            {
                Variables.Add(new BooleanVariable("All Workcell Processes Complete", initialValue: false));
            }
            if (!Variables.Any((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName))
            {
                Variables.Add(new StringVariable(VariableNameHelper.CurrentWorkcellProcessVariableName));
            }
            if (!Variables.Any((VariableBase v) => v.Name == VariableNameHelper.CurrentPlateProcessVariableName))
            {
                Variables.Add(new StringVariable(VariableNameHelper.CurrentPlateProcessVariableName));
            }
            if (!Variables.Any((VariableBase v) => v.Name == VariableNameHelper.CurrentInstrumentProcessVariableName))
            {
                Variables.Add(new StringVariable(VariableNameHelper.CurrentInstrumentProcessVariableName));
            }
            if (!Variables.Any((VariableBase v) => v.Name == "Estimated Process Duration (sec)"))
            {
                Variables.Add(new NumberVariable("Estimated Process Duration (sec)"));
            }
            foreach (WorkcellProcess assay in Assays)
            {
                foreach (Process subProcess in assay.SubProcesses)
                {
                    _ = subProcess;
                    if (!Variables.Any((VariableBase v) => v.Name == assay.Name + ".Complete"))
                    {
                        Variables.Add(new BooleanVariable(assay.Name + ".Complete", initialValue: false));
                    }
                }
            }
        }

        private void CreateSchedulerWorkflow(out string error)
        {
            error = "";
            var schedulerWF = Procedures.SelectMany((Procedure p) => p.WorkFlow.GetChildrenRecursive()).Where((WorkFlow wf) => !string.IsNullOrWhiteSpace(wf.Name) && wf.Name.Contains("Scheduler")).FirstOrDefault();
            if (schedulerWF == null)
            {
                WhileLoopWorkflow whileLoopWorkflow = new WhileLoopWorkflow();
                whileLoopWorkflow.SkipLogging = true;
                whileLoopWorkflow.LoopType = TypeOfLoop.While;
                string left = string.Empty;
                string right = string.Empty;
                if (Assays.Count > 0 && Assays[0].SubProcesses.Count > 0)
                {
                    left = "All Workcell Processes Complete";
                    right = "False";
                }
                whileLoopWorkflow.Evaluation = new VariableEvaluation
                {
                    LeftType = Identifier.Variable,
                    Left = left,
                    RightType = Identifier.Value,
                    Right = right,
                    Evaluator = Evaluator.Equal
                };
                whileLoopWorkflow.Sequence.Sequence.Add(new RoundRobbinScheduler
                {
                    SkipLogging = true
                });
                Procedure procedure = Procedures.Where((Procedure p) => p.Title == "Start").FirstOrDefault();
                if (procedure != null)
                {
                    procedure.AddWorkflow(whileLoopWorkflow);
                }
                else
                {
                    error = "Could not add Scheduler to Start Procedure. Please ensure Start Procedure exists";
                }
            }
            else
            {
                var runSchedulerWF = schedulerWF as RoundRobbinScheduler;
                if(runSchedulerWF != null)
                {
                    runSchedulerWF.SkipLogging = true;

                    if(runSchedulerWF.Parent !=null && runSchedulerWF.Parent.Parent !=null)
                    {
                        runSchedulerWF.Parent.Parent.SkipLogging = true;
                    } 
                }

            }
        }

        public void CreateSchedulerWorkflow()
        {
            CreateSchedulerWorkflow(out var error);
            if (!string.IsNullOrEmpty(error))
            {
                System.Windows.MessageBox.Show("Could not add Scheduler to Start Procedure. Please ensure Start Procedure exists");
            }
        }

        public void ResetRecovery()
        {
            foreach (Instrument instrument in Instruments)
            {
                instrument.RecoveryVisible = false;
            }
        }

        public void ShowRecovery()
        {
            foreach (Instrument instrument in Instruments)
            {
                instrument.RecoveryVisible = true;
            }
        }

        public void OnDisableAutoScroll()
        {
        }

        #region Liscenses
        //public bool CheckInstrumentLicenses()
        //{
        //    int num = Instruments.Where((Instrument i) => !InstrumentIsSigned(i)).Count();
        //    if (num > GetNumberOfInstrumentLicenses() && !IsInSimulationMode)
        //    {
        //        System.Windows.MessageBox.Show($"The number of Instruments added to this program ({num}) exceeds the number of licensed Instruments ({NumberOfInstrumentLicenses}). The program can only be run in Simulation Mode.", "Warning! - Instrument Licenses Exceeded.");
        //        IsInSimulationMode = true;
        //        return false;
        //    }
        //    return true;
        //}

        //private bool InstrumentIsSigned(Instrument instrument)
        //{
        //    //string text = "BioFoundry_Driver_" + instrument.Manufacturer + "_" + instrument.Name;
        //    //string text2 = instrument.Signature;
        //    //if (string.IsNullOrEmpty(text2))
        //    //{
        //    //    text2 = "";
        //    //}
        //    //return SignatureValidateHelper.VerifySignature(BioHanlder.BioFoundry.Properties.Resources.driverSignatureKey, text2, text);
        //    return true;
        //}

        //private int UpdateNumberOfInstrumentLicenses()
        //{
        //    IEnumerable<string> enumerable = BootStrapper.GetInstance<LicensingManager>().LicensedComponentNames.Where((string c) => c.ToLower().Contains("instruments"));
        //    int num = 0;
        //    foreach (string item in enumerable)
        //    {
        //        int result = 0;
        //        if (int.TryParse(item.ToLower().Replace("instruments", string.Empty), out result) && result > num)
        //        {
        //            num = result;
        //        }
        //    }
        //    return num;
        //}

        //public int GetNumberOfInstrumentLicenses()
        //{
        //    if (NumberOfInstrumentLicenses <= 0)
        //    {
        //        NumberOfInstrumentLicenses = UpdateNumberOfInstrumentLicenses();
        //    }
        //    return NumberOfInstrumentLicenses;
        //} 
        #endregion
    }
}
