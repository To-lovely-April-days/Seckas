using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Documents;
using BioFoundry.ApplicationManager.Drivers;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.RemoteExecution;
using BioFoundry.ApplicationManager.Scheduling;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.Security;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using BioFoundry.Base.Common.Enums;
using BioFoundry.Controls.Languages;
//using HandyControl.Tools.Extension;
using Microsoft.Win32;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using Application = System.Windows.Application;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export]
    public class ProgramManager : BindableBase, IPartImportsSatisfiedNotification
    {
        public enum RuntimeExceptionResponse
        {
            Ignore,
            Retry,
            Continue,
            Abort,
            Modify
        }

        private bool IsInDebugModePrivate;

        [Import]
        private DocumentManager DocumentManager;

        [Import]
        private IMessagingService MessagingService;

        [Import]
        private ViewProvider ViewProvider;

        [Import]
        private FileLogger FileLogger;

        [Import]
        private UndoRedoService UndoRedoService;

        [ImportMany(typeof(IService))]
        private IEnumerable<IService> Services;

        [ImportMany(typeof(IBioFoundryService))]
        private IEnumerable<IBioFoundryService> BioFoundryServices;

        private System.Timers.Timer Timer = new System.Timers.Timer();
        private const string RecentProgramsKey = "Recent Programs";
        private object _selectedAssayLog;
        private Program CurrentProgramPrivate;
        private bool SoundIsPlayingPrivate;
        private StartupHelper StartupHelper;
        private LookAheadManager _lookAheadManager;
        private RuntimeDataManager RuntimeDataManagerPrivate;

        public const bool IS_SCRIPT = false;
        public const bool IS_SCREEN = true;
        private object _lockScheduleTableAccess = new object();
        private const bool TTRACE = false;
        private volatile bool _inTimerTick;
        private volatile bool _shortTimerIntervalNeeded;
        private volatile bool _inTryOpenProgram;

        private List<IDocument> OpenDocumentsAtStartOfProgram = new List<IDocument>();
        private IDocument FocusedDocumentAtStartOfProgram;
        private Dictionary<string, DateTime?> _tryToRunNowConfirmation = new Dictionary<string, DateTime?>();

        public Func<string> RunIdProvider { get; set; }

        public bool IsInDebugMode
        {
            get
            {
                return IsInDebugModePrivate;
            }
            set
            {
                if (IsInDebugModePrivate != value)
                {
                    IsInDebugModePrivate = value;
                    Log.LogGuids = value;
                }
            }
        }

        [Import]
        public Clock Clock { get; private set; } 
        public User User { get; set; } // private set; 
        public List<string> CommandLineArguments { get; set; } 
        public ConfigurationManager GlobalConfigurationManager { get; private set; } 
        public XRelayCommand NewScriptCommand { get; set; } 
        public XRelayCommand NewVariableCommand { get; set; } 
        public XRelayCommand NewProcedureCommand { get; set; } 
        public XRelayCommand NewScreenCommand { get; set; } 
        public XRelayCommand NewInstrumentCommand { get; set; } 
        public XRelayCommand OpenRecent { get; set; } 
        public Stack<Procedure> ProcedureStack { get; private set; } 
        public AssayDataProgressLog AssayProgressLog { get; set; } = new AssayDataProgressLog();


        public object SelectedAssayLog
        {
            get
            {
                return _selectedAssayLog;
            }
            set
            {
               SetProperty(ref _selectedAssayLog, value);
            }
        }

        public XRelayCommand DblClickOnAssayLog { get; private set; }

        public XRelayCommand ClearAssayLog { get; private set; }

        public bool LoadedProgramIsValidated
        {
            get
            {
                if (CurrentProgram != null && CurrentProgram.IsAValidatedProgram)
                {
                    return true;
                }
                return false;
            }
        }

        public Program CurrentProgram
        {
            get
            {
                return CurrentProgramPrivate;
            }
            set
            {
                if (CurrentProgramPrivate != value)
                {
                    if (CurrentProgram != null)
                    {
                        CurrentProgram.Dispose();
                        CurrentProgramPrivate = null;
                    } 
                     SetProperty(ref CurrentProgramPrivate, value);
                    if (MessagingService != null)
                    {
                        MessagingService.SafePublish(new SimulationModeChangedMessage(this));
                    }
                   
                    value?.Instruments.ForEach(delegate (Instrument i)
                    {
                        i.OnLoaded();
                    });
                }
            }
        }

        public bool SoundIsPlaying
        {
            get
            {
                return SoundIsPlayingPrivate;
            }
            set
            {
                SetProperty(ref SoundIsPlayingPrivate, value);
            }
        }

        public string CurrentErrorText { get; set; }

        public static bool ProgramLoaded { get; set; }

        public WorkFlowEngine Engine { get; set; }

        public LookAheadManager LookAheadManager
        {
            get
            {
                if (_lookAheadManager == null)
                {
                    _lookAheadManager = BootStrapper.GetInstance<LookAheadManager>();
                }
                return _lookAheadManager;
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

        public List<string> AssayDataRunIdsFromRunButton { get; set; } = new List<string>();


        public List<string> AssayToRunImmediately { get; private set; } = new List<string>();


        public Func<int> GetCurrentTab { get; set; }

        public Action<int> SetCurrentTab { get; set; }

        public string DiagnosticsLogFile { get; private set; }

        public static bool Hidden { get; set; }

        public bool IsProgramRunning
        {
            get
            {
                if (CurrentProgram != null)
                {
                    if (!CurrentProgram.IsRunning && !CurrentProgram.IsPaused && !Engine.IsOperating)
                    {
                        return Engine.IsPaused;
                    }
                    return true;
                }
                return false;
            }
        }

        public bool IsSaveAllowed
        {
            get
            {
                //todo:权限管控
                return true;
                if (CurrentProgram != null && !IsProgramRunning && User != null)
                {
                    return User.Role != UserRoles.CommonUser;
                }
                return false;

            }
        }

        public ProgramManager(DocumentManager documentManager, IMessagingService messagingService, UndoRedoService undoRedoService)
        {
            DocumentManager = documentManager;
            MessagingService = messagingService;
            UndoRedoService = undoRedoService;
        }

        public ProgramManager()
        {
            CommandLineArguments = new List<string>();
            CurrentErrorText = string.Empty;
            ProcedureStack = new Stack<Procedure>();
            Engine = new WorkFlowEngine(this);
            OpenRecent = new XRelayCommand(delegate
            {
            });
            DblClickOnAssayLog = new XRelayCommand(delegate
            {
                if (SelectedAssayLog != null && ProgramLoaded && AssayProgressLog.Entries.Count > 0)
                {
                    AssayDataProgressLog.AssayDataProgressLogEntry assayDataProgressLogEntry = SelectedAssayLog as AssayDataProgressLog.AssayDataProgressLogEntry;
                    if (assayDataProgressLogEntry != null)
                    {
                        Clipboard.SetText(assayDataProgressLogEntry.ToClipboardText());
                    }
                }
            }, () => ProgramLoaded && AssayProgressLog.Entries.Count > 0);
            ClearAssayLog = new XRelayCommand(delegate
            {
                if (ProgramLoaded && AssayProgressLog.Entries.Count > 0)
                {
                    AssayProgressLog.Entries.Clear();
                    SelectedAssayLog = null;
                }
            }, ( ) => ProgramLoaded && AssayProgressLog.Entries.Count > 0);
            BindCommands();
            StartupHelper = new StartupHelper();
        }

        private void WarnOfScheduledAssays()
        {
            if (CurrentProgram == null || CurrentProgram.ScheduledAssaysPrompted)
            {
                return;
            }
            CurrentProgram.ScheduledAssaysPrompted = true;
            List<IAssayData> source = CurrentProgram.ScheduleDataTableManager.GetFromTable().ToList();
            List<IAssayData> list = source.Where((assay) => assay.Status == AssayStatus.Running).ToList();
            if (list.Any())
            {
                string text = "The following assay(s) have a running status. This facilitates a recovery in case of a crash. Keep this status?" + Environment.NewLine;
                foreach (IAssayData item in list)
                {
                    text = text + Environment.NewLine + item.Assay.Name;
                }
                if (7 == 7)
                {
                    BootStrapper.GetInstance<RuntimeDataManager>();
                    foreach (IAssayData item2 in list)
                    {
                        CurrentProgram.ScheduleDataTableManager.SetStatus(item2.RunId, AssayStatus.Canceled);
                    }
                }
            }
            DateTime now = DateTime.Now;
            int minutesLookAhead = 15;
            List<IAssayData> list2 = (from assay in source
                                      where assay.Status == AssayStatus.Scheduled
                                      select assay into a
                                      where a.StartTime < now + TimeSpan.FromMinutes(minutesLookAhead)
                                      select a).ToList();
            if (!list2.Any())
            {
                return;
            }
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            foreach (IAssayData item3 in list2)
            {
                JobData jobData = item3 as JobData;
                string text2 = jobData != null ? ", with user label '" + jobData.UserLabel + "'," : "";
                string text3 = "Assay '" + item3.Assay.Name + "'" + text2 + " (RunId '" + item3.RunId + "') will start ";
                dictionary.Add(item3.RunId, text3 + (item3.StartTime.Value < now ? "immediately." : "in " + (int)(item3.StartTime.Value - now).TotalMinutes + " minutes."));
            }
            CancelBeforeStartVM cancelBeforeStartVM = new CancelBeforeStartVM($"The following assay(s) are scheduled to start within the next {minutesLookAhead} minutes.", dictionary);
            bool? flag = new CheckboxListPrompt
            {
                DataContext = cancelBeforeStartVM,
                Owner = Application.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            }.ShowDialog();
            if (!flag.HasValue || !flag.Value)
            {
                return;
            }
            foreach (string cancelRunId in cancelBeforeStartVM.CancelRunIds)
            {
                CurrentProgram.ScheduleDataTableManager.SetStatus(cancelRunId, AssayStatus.Canceled);
            }
        }

        public void ClearTables(List<string> tablesNotToClear)
        {
            foreach (string tableName in CurrentProgram.ScheduleDataTableManager.GetTableNames().ToList())
            {
                bool flag = tablesNotToClear.Any((t) => tableName.StartsWith(ScheduleDataTableAccess.GetCleanName(t)));
                if ((CurrentProgram.DataTables.Where((t) => t.Name == tableName).FirstOrDefault() ?? throw new InvalidOperationException("Run View Model could not clear table '" + tableName + "' because it was not found in the program")).ClearAtBeginningOfRun && !flag)
                {
                    RuntimeDataManager.ClearTable(tableName);
                }
            }
        }

        public void StartAssay(IAssayData assayData)
        {
            bool isOperating = Engine.IsOperating;
            assayData.Assay.CurrentRunID = assayData.RunId;
            assayData.Assay.RunState = WorkcellProcessRunState.Startup;
            CurrentProgram.ScheduleDataTableManager.SetRunState(assayData.Assay, WorkcellProcessRunState.Startup);
            assayData.Status = AssayStatus.Running;
            CurrentProgram.ScheduleDataTableManager.SetStatus(assayData.RunId, assayData.Status);
            DateTime now = DateTime.Now;
            DateTime now2 = Clock.Now;
            DateTime startTime = CurrentProgram.IsInSimulationMode ? now2 : now;
            CurrentProgram.ScheduleDataTableManager.SetStartTime(assayData.RunId, startTime);
            if (!isOperating)
            {
                BootStrapper.GetInstance<ProcessStatusRecordManager>();
                LookAheadManager.SetContextsToNull();
                VariableBase.ApplyCreatedByReflectionBestGuess = true;
                CurrentProgram.Compile(assayData.Assay);
                VariableBase.ApplyCreatedByReflectionBestGuess = false;
                assayData.Assay.Initialize(RunType.NewStart);
                ClearTables(new List<string>());
                bool hasBeenModified = CurrentProgram.HasBeenModified;
                BooleanVariable booleanVariable = CurrentProgram.Variables.Where((v) => v.Name == "All Workcell Processes Complete").FirstOrDefault() as BooleanVariable;
                if (booleanVariable != null)
                {
                    booleanVariable.BaseValue = "False";
                }
                CurrentProgram.HasBeenModified = hasBeenModified;
                if (!RunOrContinueCurrentProgram(assayData.Assay))
                {
                    CancelExecutingWorkflowProcesses();
                }
            }
            else
            {
                VariableBase.ApplyCreatedByReflectionBestGuess = false;
                assayData.Assay.Initialize(RunType.NewStart);
                SetupUserLog(assayData.Assay);
            }
            foreach (StartupVariableSetting setting in assayData.Parameters)
            {
                VariableBase variableBase = CurrentProgram.Variables.FirstOrDefault((v) => v.Name == setting.VariableName);
                if (variableBase == null)
                {
                    throw new InvalidOperationException("Startup variable setting could not be processed - variable " + setting.VariableName + " could not be found.");
                }
                variableBase.BaseValue = setting.Value;
            }
        }

        public void InitParametersAndProcessAllOnScheduleScreensAndScripts(IAssayData assayData, Dictionary<string, bool> scriptsAndScreens, List<string> failures)
        {
            failures.Clear();
            List<string> usedVariables = new List<string>();
            ObservableCollection<VariableBase> workingVarValues = new ObservableCollection<VariableBase>();
            foreach (VariableBase variable in CurrentProgram.Variables)
            {
                workingVarValues.Add(variable.Clone());
            }
            if (assayData != null)
            {
                workingVarValues.Add(new StringVariable("Workcell Process Run ID", assayData.RunId));
                VariableBase variableBase = null;
                foreach (StartupVariableSetting setting in assayData.Assay.StartupVariableSettings)
                {
                    if ((variableBase = workingVarValues.FirstOrDefault((VariableBase v) => v.Name == setting.VariableName)) != null)
                    {
                        variableBase.BaseValue = setting.Value;
                    }
                    usedVariables.Add(setting.VariableName);
                }
                if (assayData.Assay.ShowStartupVariableWindowOnSchedule)
                {
                    BootStrapper.GetInstance<IStartupVariableManager>().EditStartupVariables(assayData.Assay.StartupVariableSettings.Select((v) => v.Clone()), delegate (StartupVariableSetting changedStartupVar)
                    {
                        VariableBase variableBase2 = workingVarValues.FirstOrDefault((VariableBase v) => v.Name == changedStartupVar.VariableName);
                        if (variableBase2 != null)
                        {
                            variableBase2.BaseValue = changedStartupVar.Value;
                        }
                    });
                }
            }
            Dictionary<string, string> before;
            foreach (KeyValuePair<string, bool> kvp in scriptsAndScreens)
            {
                //if (kvp.Value)
                //{
                //    Screen screen = CurrentProgram.Screens.FirstOrDefault((Screen s) => s.DisplayName == kvp.Key.Trim());
                //    if (screen != null)
                //    {
                //        try
                //        {
                //            screen.Initialize(workingVarValues);
                //            BootStrapper.GetInstance<ScreenDisplayService>().DisplayScreen(screen, showDialog: true);
                //            foreach (BioHanlder.BioFoundry.Screens.Control item in screen.Controls.Where((BioHanlder.BioFoundry.Screens.Control b) => b.BindingVariableName != null))
                //            {
                //                usedVariables.Add(item.BindingVariableName);
                //            }
                //        }
                //        catch (Exception ex)
                //        {
                //            failures.Add("Screen '" + kvp.Key + "' threw exception: " + ex.Message);
                //        }
                //        finally
                //        {
                //            screen.Initialize(null);
                //        }
                //    }
                //    else
                //    {
                //        failures.Add("Screen '" + kvp.Key + "' does not exist.");
                //    }
                //    continue;
                //}
                //Script script = CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Title == kvp.Key);
                //if (script == null)
                //{
                //    continue;
                //}
                //try
                //{
                //    Parameters parameters = new Parameters();
                //    parameters.Variables = workingVarValues;
                //    if (CurrentProgram.RuntimeInfo == null)
                //    {
                //        CurrentProgram.RuntimeInfo = new RuntimeInfo();
                //    }
                //    if (CurrentProgram.RuntimeInfo == null || CurrentProgram.RuntimeInfo.ObjectBag == null)
                //    {
                //        failures.Add("Script '" + kvp.Key + "' cannot run because the program's runtime info or object bag is null.");
                //        continue;
                //    }
                //    before = new Dictionary<string, string>();
                //    foreach (VariableBase variable2 in parameters.Variables)
                //    {
                //        before.Add(variable2.Name, variable2.BaseValue);
                //    }
                //    if (assayData != null)
                //    {
                //        CurrentProgram.RuntimeInfo.ObjectBag.Add("New Job", assayData);
                //    }
                //    script.Run(parameters, CurrentProgram.RuntimeInfo);
                //    usedVariables.AddRange(from v in parameters.Variables
                //                           select v.Name into c
                //                           where !before.ContainsKey(c)
                //                           select c);
                //    foreach (VariableBase variable3 in parameters.Variables)
                //    {
                //        if (variable3.BaseValue != before[variable3.Name])
                //        {
                //            usedVariables.Add(variable3.Name);
                //        }
                //    }
                //}
                //catch (Exception ex2)
                //{
                //    failures.Add("Script '" + kvp.Key + "' threw exception: " + ex2.Message);
                //}
                //finally
                //{
                //    if (assayData != null)
                //    {
                //        CurrentProgram.RuntimeInfo.ObjectBag.Remove("New Job");
                //    }
                //}
            }
            if (assayData == null)
            {
                return;
            }
            usedVariables = usedVariables.Distinct().ToList();
            List<StartupVariableSetting> list = new List<StartupVariableSetting>();
            foreach (VariableBase item2 in workingVarValues.Where((VariableBase v) => usedVariables.Contains(v.Name)))
            {
                list.Add(new StartupVariableSetting
                {
                    VariableName = item2.Name,
                    Value = item2.BaseValue
                });
            }
            assayData.Parameters = list;
        }

        public Dictionary<string, bool> MarshalScriptsAndScreens(IAssayData assayData)
        {
            Dictionary<string, bool> dictionary = MarshalScriptsAndScreens(assayData.Assay.OnScheduledScriptsAndScreens.Where((s) => !string.IsNullOrEmpty(s)).Distinct());
            //if (!string.IsNullOrEmpty(assayData.Assay.OnScheduledScript))
            //{
            //    string scriptTitle = assayData.Assay.OnScheduledScript.Trim();
            //    if (CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Title == scriptTitle) != null)
            //    {
            //        dictionary.Add(scriptTitle, value: false);
            //    }
            //}
            return dictionary;
        }

        public Dictionary<string, bool> MarshalScriptsAndScreens(IEnumerable<string> names)
        {
            Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
            //foreach (string name in names)
            //{
            //    string entry = name.Trim();
            //    if (!string.IsNullOrEmpty(entry))
            //    {
            //        if (CurrentProgram.Screens.FirstOrDefault((Screen s) => s.DisplayName == entry) != null)
            //        {
            //            dictionary.Add(entry, value: true);
            //        }
            //        if (CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Title == entry) != null)
            //        {
            //            dictionary.Add(entry, value: false);
            //        }
            //    }
            //}
            return dictionary;
        }

        public Dictionary<string, bool> GetLegacyOnScheduleScript(IAssayData assayData)
        {
            Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
            //string scriptTitle = assayData.Assay.OnScheduledScript?.Trim();
            //if (!string.IsNullOrEmpty(scriptTitle) && CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Title == scriptTitle) != null)
            //{
            //    dictionary.Add(scriptTitle, value: false);
            //}
            return dictionary;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_inTimerTick || _inTryOpenProgram || CurrentProgram == null || !CurrentProgram.ScheduleDataTableManager.IsConnected || !CurrentProgram.IsLoaded)
            {
                return;
            }
            _inTimerTick = true;
            Timer.Stop();
            Timer.Interval = 10000.0;
            int num = 30;
            try
            {
                Trace.WriteLineIf(condition: false, "PM Timer tick");
                List<string> list = new List<string>();
                new List<int>();
                if (CurrentProgram != null && Engine != null && !Engine.IsWaitingForAsyncCommandsToShutDown)
                {
                    //if (CurrentProgram.RunScriptOffTimer && !string.IsNullOrEmpty(CurrentProgram.RunOffTimerScript))
                    //{
                    //    Script script = CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Title == CurrentProgram.RunOffTimerScript);
                    //    if (script == null)
                    //    {
                    //        Log.Trace("Run Off Timer Script titled " + CurrentProgram.RunOffTimerScript + " not found.");
                    //    }
                    //    else
                    //    {
                    //        script.Run(CurrentProgram.Parameters, CurrentProgram.RuntimeInfo);
                    //    }
                    //}
                    BootStrapper.GetInstance<DelayedShutdownManager>().Operate();
                    num = StartScheduledAssays();
                    Dictionary<string, DateTime?> tryToRunNowConfirmation = _tryToRunNowConfirmation.Where((v) => v.Value.HasValue).ToDictionary((k) => k.Key, (k) => k.Value);
                    if (tryToRunNowConfirmation.Any())
                    {
                        Trace.WriteLineIf(condition: false, "tryToRunNowConfirmation before: " + string.Join(", ", tryToRunNowConfirmation.Select((s) => s.Key).ToArray()));
                        string[] source = (from t in tryToRunNowConfirmation
                                           where t.Value.Value < DateTime.Now
                                           select t into s
                                           select s.Key).ToArray();
                        foreach (IAssayData item in from a in CurrentProgram.ScheduleDataTableManager.GetFromTable()
                                                    where tryToRunNowConfirmation.Keys.Contains(a.RunId)
                                                    select a)
                        {
                            if (item.Status != 0)
                            {
                                if (tryToRunNowConfirmation.ContainsKey(item.RunId))
                                {
                                    _tryToRunNowConfirmation[item.RunId] = null;
                                }
                            }
                            else if (source.Contains(item.RunId))
                            {
                                AssayProgressLog.LogFailedConfirmAssayStarted(item, "Did not start in required time");
                                list.Add("RunId '" + item.RunId + "' Did not start in required time.");
                                _tryToRunNowConfirmation[item.RunId] = null;
                            }
                        }
                        tryToRunNowConfirmation = _tryToRunNowConfirmation.Where((v) => v.Value.HasValue).ToDictionary((k) => k.Key, (k) => k.Value);
                        Trace.WriteLineIf(condition: false, "tryToRunNowConfirmation after: " + string.Join(", ", tryToRunNowConfirmation.Select((s) => s.Key).ToArray()));
                    }
                    if (_shortTimerIntervalNeeded)
                    {
                        num = 1;
                    }
                    else if (num >= 5)
                    {
                        if (tryToRunNowConfirmation.Any())
                        {
                            num = 5;
                        }
                        else if (num > 30)
                        {
                            num = 30;
                        }
                    }
                    _shortTimerIntervalNeeded = false;
                    Timer.Interval = num * 1000;
                    if (list.Any())
                    {
                        string msg = string.Join(Environment.NewLine, list.ToArray());
                        Application.Current.Dispatcher.Invoke(delegate
                        {
                            MessageBoxEx.Show(LanguageManager.Instance.GetLangValue("Some scheduled assays failed to start:") + Environment.NewLine + msg, LanguageManager.Instance.GetLangValue("Program Manager Timer"));
                        });
                    }
                }
            }
            catch (Exception ex2)
            {
                Exception ex = ex2;
                Trace.WriteLineIf(condition: false, "   >>" + ex.Message);
                Log.Trace("Exception in timer tick: " + ex.Message);
                Application.Current.Dispatcher.Invoke(delegate
                {
                    MessageBoxEx.Show(LanguageManager.Instance.GetLangValue("There was an exception in the Program Manager timer operation."), LanguageManager.Instance.GetLangValue("Program Manager Timer"), ex.InnerException != null ? ex.InnerException : ex);
                });
            }
            finally
            {
                Timer.Start();
                _inTimerTick = false;
            }
            Trace.WriteLineIf(condition: false, $"PM Timer next tick in {Timer.Interval} ms");
        }

        public void PauseCheckAssayStatusesForTimeToRunTimer()
        {
            while (_inTimerTick)
            {
                Thread.Sleep(50);
            }
            Timer.Stop();
            Trace.WriteLineIf(condition: false, "PM Timer paused");
        }

        public void RestartCheckAssayStatusesForTimeToRunTimer()
        {
            Timer.Interval = 200.0;
            Timer.Start();
            Trace.WriteLineIf(condition: false, "PM Timer started");
        }

        public void SetShortRestartIntervalForRunTimer()
        {
            _shortTimerIntervalNeeded = true;
        }

        private int StartScheduledAssays()
        {
            if (CurrentProgram.IsShuttingDown)
            {
                return 5;
            }
            int num = 30;
            lock (_lockScheduleTableAccess)
            {
                if (CurrentProgram == null)
                {
                    return num;
                }
                if (CurrentProgram.ScheduleDataTableManager == null || !CurrentProgram.ScheduleDataTableManager.IsConnected)
                {
                    return num;
                }
                bool isRunning = CurrentProgram.IsRunning;
                bool anyStarted = false;
                DateTime realNow = DateTime.Now;
                DateTime now = Clock.Now;
                IEnumerable<IAssayData> fromTable = CurrentProgram.ScheduleDataTableManager.GetFromTable();
                List<IAssayData> list = (from assay in fromTable
                                         where assay.Status == AssayStatus.Scheduled
                                         select assay into a
                                         orderby a.StartTime
                                         select a).ToList();
                List<IAssayData> runsThatShouldStartNow = GetRunsThatShouldStartNow(list, realNow, now);
                List<IAssayData> list2 = new List<IAssayData>();
                List<string> list3 = new List<string>();
                foreach (string assayToRunImmediately in AssayToRunImmediately)
                {
                    IAssayData assayData = list.FirstOrDefault((e) => e.RunId == assayToRunImmediately);
                    if (assayData != null)
                    {
                        assayData.StartTime = DateTime.Now;
                        list2.Add(assayData);
                        if (runsThatShouldStartNow.Contains(assayData))
                        {
                            runsThatShouldStartNow.Remove(assayData);
                        }
                    }
                    else
                    {
                        list3.Add(assayToRunImmediately);
                    }
                }
                for (int i = 0; i < list2.Count; i++)
                {
                    IAssayData assayData2 = list2[i];
                    runsThatShouldStartNow.Insert(i, assayData2 as JobData);
                }
                foreach (string item in list3)
                {
                    if (AssayToRunImmediately.Contains(item))
                    {
                        AssayToRunImmediately.Remove(item);
                    }
                }
                IEnumerable<IAssayData> source = fromTable.Where((assay) => assay.Status == AssayStatus.Scheduled && assay.StartTime > realNow);
                num = source.Any() ? Math.Min(30, source.Select((s) => (int)(s.StartTime.Value - realNow).TotalSeconds).Min()) : 30;
                while (runsThatShouldStartNow.Any())
                {
                    IAssayData assayToRun = null;
                    if (CurrentProgram.UseJobDataTable)
                    {
                        List<JobData> source2 = runsThatShouldStartNow.Select((a) => a as JobData).ToList();
                        assayToRun = source2.FirstOrDefault((a) => a.Category == "RB");
                    }
                    else
                    {
                        assayToRun = runsThatShouldStartNow.FirstOrDefault((a) => AssayDataRunIdsFromRunButton.Contains(a.RunId));
                    }
                    if (assayToRun == null)
                    {
                        assayToRun = runsThatShouldStartNow[0];
                    }
                    Trace.WriteLine("                      assayToRun=" + assayToRun.AssayName + ", " + assayToRun.RunId);
                    List<string> list4 = new List<string>();
                    string text = null;
                    if (!CurrentProgram.ScheduleDataTableManager.CanRunAtThisTime(assayToRun, list4, out var _))
                    {
                        text = string.Join(", ", list4.ToArray());
                        AssayProgressLog.LogCanNotStartAssay(assayToRun, "Can not start at this time: " + text, ignoreIfAlreadyPosted: true);
                    }
                    if (text == null)
                    {
                        list4.Clear();
                        string basedOn = "scheduled time.";
                        if (CurrentProgram.UseJobDataTable)
                        {
                            JobData jobData = assayToRun as JobData;
                            if (SchedulePluginBaseVM.WorkcellProcessScheduleActions.ContainsKey(jobData.Category) && 
                                SchedulePluginBaseVM.WorkcellProcessScheduleActions[jobData.Category].OnStartWorkcellProcess != null)
                            {
                                try
                                {
                                    SchedulePluginBaseVM.WorkcellProcessScheduleActions[jobData.Category].OnStartWorkcellProcess(jobData, list4);
                                }
                                catch (Exception ex)
                                {
                                    string text2 = "Exception in [" + jobData.Category + "].OnStartWorkcellProcess";
                                    AssayProgressLog.LogFailedAssayInitialize(jobData, text2, ex);
                                    jobData.Status = AssayStatus.Canceled;
                                    CurrentProgram.ScheduleDataTableManager.SetStatus(jobData.RunId, AssayStatus.Canceled);
                                    throw new InvalidOperationException(text2, ex);
                                }
                                if (list4.Any())
                                {
                                    string text3 = "Failed [" + jobData.Category + "].OnStartWorkcellProcess: " + string.Join(", ", list4.ToArray());
                                    AssayProgressLog.LogFailedAssayInitialize(jobData, text3);
                                    throw new InvalidOperationException(text3);
                                }
                            }
                            if (jobData.Category == "SS")
                            {
                                basedOn = "script schedule command.";
                            }
                            else if (jobData.Category == "RB")
                            {
                                basedOn = "Run button.";
                            }
                            else if (AssayToRunImmediately.Contains(jobData.RunId))
                            {
                                basedOn = "run after '" + jobData.RunAfter + "'.";
                            }
                        }
                        else if (AssayDataRunIdsFromRunButton.Contains(assayToRun.RunId))
                        {
                            basedOn = "Run button.";
                        }
                        else if (AssayToRunImmediately.Contains(assayToRun.RunId))
                        {
                            basedOn = "run after '" + assayToRun.RunAfter + "'.";
                        }
                        try
                        {
                            Trace.WriteLine("                      basedOn=" + basedOn);
                            Application.Current.Dispatcher.Invoke(delegate
                            {
                                StartAssay(assayToRun);
                                if (!CurrentProgram.Variables.Any((v) => v.Name == "Scheduled"))
                                {
                                    CurrentProgram.Variables.Add(new BooleanVariable("Scheduled", initialValue: false));
                                }
                                CurrentProgram.Variables.Where((v) => v.Name == "Scheduled").FirstOrDefault().BaseValue = (!_tryToRunNowConfirmation.ContainsKey(assayToRun.RunId)).ToString();
                                anyStarted = true;
                                AssayProgressLog.LogAssayStarted(assayToRun, "Starting based on " + basedOn);
                                if (AssayDataRunIdsFromRunButton.Contains(assayToRun.RunId))
                                {
                                    AssayDataRunIdsFromRunButton.Remove(assayToRun.RunId);
                                }
                                if (AssayToRunImmediately.Contains(assayToRun.RunId))
                                {
                                    AssayToRunImmediately.Remove(assayToRun.RunId);
                                }
                                Trace.WriteLine("             started " + assayToRun.RunId);
                            });
                        }
                        catch (Exception ex2)
                        {
                            AssayProgressLog.LogFailedAssayStart(assayToRun, "", ex2);
                            throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Failed to start assay") + assayToRun.AssayName + "' with RunId '" + assayToRun.RunId + "'", ex2);
                        }
                    }
                    runsThatShouldStartNow.Remove(assayToRun);
                    Trace.WriteLine($"             end loop allScheduledAssaysThatNeedToStart={runsThatShouldStartNow.Count}");
                    Trace.WriteLine($"             end loop AssayToRunImmediately={AssayToRunImmediately.Count}");
                }
                if (anyStarted && isRunning)
                {
                    MessagingService.SafePublish(new ProgramRunMessage(this));
                }
            }
            if (num <= 0)
            {
                num = 1000;
            }
            return num;
        }

        private List<IAssayData> GetRunsThatShouldStartNow(List<IAssayData> allScheduledAssays, DateTime realNow, DateTime clockNow)
        {
            List<IAssayData> list = (from assay in allScheduledAssays
                                     where assay.StartTime <= realNow
                                     select assay into a
                                     orderby a.StartTime
                                     select a).ToList();
            foreach (IAssayData allScheduledAssay in allScheduledAssays)
            {
                if (!list.Contains(allScheduledAssay) && allScheduledAssay.StartTime <= clockNow
                     && CurrentProgram.IsInSimulationMode && allScheduledAssay.RunMode == WorkcellProcessRunMode.Simulated)
                {
                    list.Add(allScheduledAssay);
                }
            }
            return list.OrderBy((a) => a.StartTime).ToList();
        }

        private void SetScheduledVariableToTrue()
        {
            if (!CurrentProgram.Variables.Any((v) => v.Name == "Scheduled"))
            {
                CurrentProgram.Variables.Add(new BooleanVariable("Scheduled", initialValue: false));
            }
            CurrentProgram.Variables.Where((v) => v.Name == "Scheduled").FirstOrDefault().BaseValue = "True";
        }

        public void OnAssayComplete(string justCompletedRunId)
        {
            try
            {
                PauseCheckAssayStatusesForTimeToRunTimer();
                List<IAssayData> source = CurrentProgram.ScheduleDataTableManager.GetFromTable().ToList();
                IAssayData assayData = source.FirstOrDefault((a) => a.RunId == justCompletedRunId);
                if (assayData != null)
                {
                    AssayProgressLog.LogAssayCompleted(assayData, "");
                    IAssayData assayData2 = source.FirstOrDefault((a) => a.Status == AssayStatus.Scheduled && !string.IsNullOrWhiteSpace(a.RunAfter) && a.RunAfter == justCompletedRunId);
                    if (assayData2 != null)
                    {
                        AssayToRunImmediately.Add(assayData2.RunId);
                    }
                }
                else
                {
                    AssayProgressLog.LogGeneral(justCompletedRunId, "An assay with RunId '" + justCompletedRunId + "' was completed but could not be found in the schedule table '" + CurrentProgram.ScheduleDataTableManager.ScheduleTableName + "'.");
                }
            }
            catch
            {
            }
            finally
            {
                RestartCheckAssayStatusesForTimeToRunTimer();
            }
        }

        [Obsolete]
        public void CheckAssayStatusesForRunAfter(string runAfterId)
        {
            List<IAssayData> list = CurrentProgram.ScheduleDataTableManager.GetFromTable().ToList();
            List<IAssayData> source = list.Where((assay) => assay.Status == AssayStatus.Running).ToList();
            foreach (IAssayData data in list)
            {
                if (data.Status != 0 || string.IsNullOrWhiteSpace(data.RunAfter) || !(data.RunAfter == runAfterId))
                {
                    continue;
                }
                IAssayData assayData = source.Where((runningAssay) => runningAssay.Assay.Name == data.Assay.Name).FirstOrDefault();
                if (assayData != null)
                {
                    Log.Trace(data.Assay.Name + " with run id " + data.RunId + " was instructed to start after run id " + runAfterId + " but this workcell process was already running under the id " + assayData.RunId);
                }
                else
                {
                    Application.Current.Dispatcher.Invoke(delegate
                    {
                        StartAssay(data);
                        Log.Trace(data.Assay.Name + " starting based on 'Run After' label. Following workcell process ID '" + runAfterId + "'");
                        MessagingService.SafePublish(new ProgramRunMessage(this));
                    });
                }
            }
        }

        public void UpdateScheduleTableWithOutputVariables(string currentRunID)
        {
            Dictionary<string, string> keyValues = new Dictionary<string, string>();
            CurrentProgram.Variables.Where((v) => v.Name.StartsWith("Output.")).ForEach(delegate (VariableBase v)
            {
                keyValues.Add(v.Name.Replace("Output.", string.Empty), v.BaseValue);
            });
            string setColumnValue = WorkcellProcess.EncodeKeyValuePairs(keyValues);
            if (BootStrapCache.RuntimeDataManager.GetColumnInfo("Scheduler").Any((c) => c.Name.ToUpper() == "OUTPUT"))
            {
                CurrentProgram.ScheduleDataTableManager.UpdateRow(currentRunID, "Output", setColumnValue);
            }
        }

        private void BeforeClose(BeforeApplicationCloseMessage message)
        {
            if (CurrentProgram != null)
            {
                if (Engine.IsOperating)
                {
                    MessageBoxEx.Show("Please stop program before closing BioFoundry.", "Stop Program", MessageBoxButton.OK);
                    message.Canceled = true;
                }
                else if (!CloseProgram())
                {
                    message.Canceled = true;
                }
            }
        }

        public Program NewProgram(IDialogService dialogService = null)
        {
            if (CurrentProgram != null && CurrentProgram.HasBeenModified)
            {
                switch (MessageBoxEx.Show("Current program has not been saved.  Save current program?", "Save Current Program?", MessageBoxButton.YesNoCancel, MessageBoxImage.Exclamation))
                {
                    case MessageBoxResult.Yes:
                        if (SaveProgram())
                        {
                            CreateNewProgram(promptForSave: true, dialogService);
                            return CurrentProgram;
                        }
                        return CurrentProgram;
                    case MessageBoxResult.No:
                        CreateNewProgram(promptForSave: false, dialogService);
                        return CurrentProgram;
                    case MessageBoxResult.Cancel:
                        return CurrentProgram;
                    default:
                        throw new ArgumentOutOfRangeException("result");
                }
            }
            CreateNewProgram(promptForSave: true, dialogService);
            return CurrentProgram;
        }

        private bool CreateNewProgram(bool promptForSave = true, IDialogService dialogService = null)
        {
            VariableNameHelper.Reset();
            if (UndoRedoService == null)
            {
                UndoRedoService = BootStrapper.GetInstance<UndoRedoService>();
            }
            UndoRedoService.Clear();
            if (dialogService == null)
            {
                // dialogService = BootStrapper.GetInstance<IDialogService>();
                return false ;
            }
            dialogService.ShowDialog("FileNewDialog", null, arg =>
            {
                if (arg.Result == ButtonResult.OK)
                {
                    //返回结果
                    var location = arg.Parameters.GetValue<string>("location");
                    var programname = arg.Parameters.GetValue<string>("programname");
                    var programFileInfo = arg.Parameters.GetValue<FileInfo>("ProgramFileInfo");
                  
                    try
                    {
                        ProgramLoaded = false;
                        if (!CloseAllWindows(promptForSave))
                        {
                            return ;
                        } 
                        if (!Directory.Exists(programFileInfo.DirectoryName))  
                        {
                            Directory.CreateDirectory(programFileInfo.DirectoryName);
                        }
                        programFileInfo.Name.Replace(programFileInfo.Extension, string.Empty);
                        Program program = new Program();
                        program.FileName = programFileInfo.FullName;
                        program.RootFilePath = programFileInfo.DirectoryName;
                        program.UseJobDataTable = true;
                        if (!Directory.Exists(program.RootFilePath))
                        {
                            Directory.CreateDirectory(program.RootFilePath);
                        }
                        program.NameFolders();
                        Directory.CreateDirectory(program.RootFilePath + program.ProceduresFolder);
                        Directory.CreateDirectory(program.RootFilePath + program.ScreensFolder);
                        Directory.CreateDirectory(program.RootFilePath + program.ScriptsFolder);
                        Directory.CreateDirectory(program.RootFilePath + program.SettingsFolder);
                        Directory.CreateDirectory(program.RootFilePath + program.DataFolder);
                        program.CreateLocalSettingsFile();
                        program.SetPropertiesFromDefaultConfiguration();
                        ProgramLoaded = true;
                        CreateStartProcedure(program);
                        CurrentProgram = program;
                        program.OnLoaded(this, MessagingService, DocumentManager);
                        program.Save();
                        program.CurrentUser = User;
                        DocumentManager.OpenDocument(program.StartupProcedure);
                        AddToRecentsList();
                        MessagingService.SafePublish(new ProgramLoadedMessage(this, program)); 
                    }
                    catch (Exception ex)
                    {
                        MessageBoxEx.Show(LanguageManager.Instance.GetLangValue("An error occurred while creating a new program.  Please check to make sure the specified name and location are valid. Error:") + ex.Message, "Error creating program!", MessageBoxButton.OK);
                    }
 
                }
            }, "DialogWindowBase");//父级别的窗口
             
            return true;
        }

        public static void CreateStartProcedure(Program program)
        {
            Procedure procedure = new Procedure();
            procedure.FileName = "Start.procedure";
            procedure.IsStartupProcedure = true;
            procedure.Save(program);
            program.Procedures.Insert(0, procedure);
        }

        public Program OpenProgram()
        {
            return OpenProgram(string.Empty);
        }

        public Program OpenProgram(string fileName)
        {
            if (CurrentProgram != null && CurrentProgram.HasBeenModified && CurrentProgram.CurrentUserHasEditOrGreaterAccessLevel)
            {
                VariableNameHelper.Reset();
                switch (MessageBoxEx.Show("Current program has not been saved.  Save current program?", "Save Current Program?", MessageBoxButton.YesNoCancel, MessageBoxImage.Exclamation))
                {
                    case MessageBoxResult.Yes:
                        if (SaveProgram())
                        {
                            DisconnectProgram(CurrentProgram);
                            TryOpenProgram(fileName);
                        }
                        break;
                    case MessageBoxResult.No:
                        DisconnectProgram(CurrentProgram);
                        TryOpenProgram(fileName);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("result");
                    case MessageBoxResult.Cancel:
                        break;
                }
            }
            else
            {
                DisconnectProgram(CurrentProgram);
                TryOpenProgram(fileName);
            }
            return CurrentProgram;
        }

        private void DisconnectProgram(Program program)
        {
            if (program == null)
            {
                return;
            }
            foreach (Instrument instrument in program.Instruments)
            {
                if (instrument.HasBeenInitialized)
                {
                    instrument.ProtectedShutdown();
                }
            }
        }

        private List<DirectoryInfo> GetAllChildDirectories(DirectoryInfo directory)
        {
            List<DirectoryInfo> list = new List<DirectoryInfo>();
            DirectoryInfo[] directories = directory.GetDirectories();
            foreach (DirectoryInfo item in directories)
            {
                list.Add(item);
            }
            foreach (DirectoryInfo item2 in new List<DirectoryInfo>(list))
            {
                foreach (DirectoryInfo allChildDirectory in GetAllChildDirectories(item2))
                {
                    list.Add(allChildDirectory);
                }
            }
            return list;
        }

        public bool TryOpenProgram(string fileName)
        {
            try
            {
                _inTryOpenProgram = true;
                if (UndoRedoService == null)
                {
                    UndoRedoService = BootStrapper.GetInstance<UndoRedoService>();
                }
                UndoRedoService.Clear();
                if (string.IsNullOrEmpty(fileName))
                {
                    OpenFileDialog openFileDialog = new OpenFileDialog();
                    string text = GetRecentPrograms().FirstOrDefault();
                    if (!string.IsNullOrEmpty(text))
                    {
                        DirectoryInfo directoryInfo = new DirectoryInfo(text).Parent;
                        if (string.IsNullOrEmpty(directoryInfo.FullName))
                        {
                            directoryInfo = new DirectoryInfo(GlobalConfigurationManager.GetOrDefault("BioFoundryProgramsFolder", Program.DefaultBioFoundryFolder));
                        }
                        string fullName = directoryInfo.FullName;
                        if (Directory.Exists(fullName))
                        {
                            try
                            {
                                fullName = Path.GetFullPath(fullName);
                            }
                            catch
                            {
                                fullName = string.Empty;
                            }
                        }
                        else
                        {
                            fullName = string.Empty;
                        }
                        openFileDialog.InitialDirectory = fullName;
                    }
                    openFileDialog.Filter = "BioFoundry files (*.pro)|*.pro|All files (*.*)|*.*";
                    bool? flag = null;
                    try
                    {
                        flag = openFileDialog.ShowDialog();
                    }
                    catch (Exception)
                    {
                        openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
                        flag = openFileDialog.ShowDialog();
                    }
                    if (!flag.HasValue || !flag.Value)
                    {
                        return false;
                    }
                    fileName = openFileDialog.FileName;
                }
                ProgramLoadingMessage programLoadingMessage = new ProgramLoadingMessage(this, fileName);
                MessagingService.SafePublish(programLoadingMessage);
                if (programLoadingMessage.Cancel)
                {
                   MessageBox.Show(programLoadingMessage.CancelReason);
                    return false;
                }
                DriverManager driverManager = new DriverManager();
                List<InstalledDriver> list = new List<InstalledDriver>();
                List<InstalledDriver> list2 = new List<InstalledDriver>();
                if (!driverManager.AllNecessaryDriversAreLoaded(fileName, list, list2))
                {
                    UpdaterLauncher updaterLauncher = new UpdaterLauncher();
                    bool num = updaterLauncher.UpdateHashKeysForFeedService();
                    string text2 = "";
                    if (list.Count != 0)
                    {
                        text2 = "The program can not be loaded because the following instrument drivers are missing: " + string.Join(", ", list.Select((d) => d.Name).ToArray());
                    }
                    if (list2 != null && list2.Count != 0)
                    {
                        if (text2.Length != 0)
                        {
                            text2 += Environment.NewLine;
                        }
                        text2 = text2 + "The following instrument drivers are older versions: " + string.Join(", ", list2.Select((d) => d.Name).ToArray());
                    }
                    if (num)
                    {
                        text2 += Environment.NewLine;
                        text2 += "Select [Yes] to attempt to resolve these issues automatically or [No] to try to run with the existing set of installed drivers.";
                        switch (MessageBoxEx.Show(text2, "Missing Instrument Drivers", MessageBoxButton.YesNoCancel))
                        {
                            case MessageBoxResult.Cancel:
                                return false;
                            case MessageBoxResult.Yes:
                                updaterLauncher.LaunchUpdater();
                                break;
                        }
                    }
                    else
                    {
                        text2 += Environment.NewLine;
                        text2 += "Select [Ok] to try to run with the existing set of installed drivers or [Cancel] to cancel program load";
                        if (MessageBoxEx.Show(text2, "Missing/Old Instrument Drivers", MessageBoxButton.OKCancel) == MessageBoxResult.Cancel)
                        {
                            return false;
                        }
                    }
                }
                ProgramLoaded = false;
                Program program = Program.Load(fileName, this, MessagingService, DocumentManager);
                UIHelper.SetWait();
                UIHelper.ForceUIToUpdate();
                CloseAllWindows(promptForSave: false);
                UIHelper.ForceUIToUpdate();
             
                CurrentProgram = program;
                CurrentProgram.CurrentUser = User;
                foreach (Procedure procedure in CurrentProgram.Procedures)
                {
                    procedure.HasBeenModified = false;
                }
                program.OnLoaded(this, MessagingService, DocumentManager);
                if (program.StartupProcedure != null)
                {
                    DocumentManager.OpenDocument(program.StartupProcedure);
                }
                AddToRecentsList();
                foreach (Instrument instrument in program.Instruments)
                {
                    Log.Trace(instrument.InstanceName);
                }
                MessagingService.SafePublish(new ProgramLoadedMessage(this, program));
                CurrentProgram.HasBeenModified = false;
                CurrentProgram.Procedures.ForEach(delegate (Procedure p)
                {
                    p.HasBeenModified = false;
                });
                CurrentProgram.LayoutUpdated = false;
                ValidateProgramVariables();
                RaisePropertyChanged("LoadedProgramIsValidated");
                UIHelper.RemoveWait();
                return true;
            }
            catch (Exception ex2)
            {
                UIHelper.RemoveWait();
                MessageBoxEx.Show("Could not open file " + fileName + ", error: " + ex2.Message, "Could not open file!", MessageBoxButton.OK, MessageBoxImage.Hand);
                return false;
            }
            finally
            {
                _inTryOpenProgram = false;
            }
        }

        public bool CloseProgram()
        {
            if (UndoRedoService == null)
            {
                UndoRedoService = BootStrapper.GetInstance<UndoRedoService>();
            }
            UndoRedoService.Clear();
            BootStrapper.GetInstance<DelayedShutdownManager>().ShutdownAll();
            if (CurrentProgram != null && CurrentProgram.HasBeenModified && CurrentProgram.CurrentUserHasEditOrGreaterAccessLevel)
            {
                switch (MessageBoxEx.Show("Current program has not been saved.  Save current program?", "Save Current Program?", MessageBoxButton.YesNoCancel, MessageBoxImage.Exclamation))
                {
                    case MessageBoxResult.Yes:
                        if (!SaveProgram())
                        {
                            return false;
                        }
                        break;
                    case MessageBoxResult.Cancel:
                        return false;
                }
            }
            CloseAllWindows(promptForSave: false);
            Program currentProgram = CurrentProgram;
            CurrentProgram = null;
            MessagingService.SafePublish(new ProgramClosedMessage(this, currentProgram));
            return true;
        }

        public void PromptForSave()
        {
            if (MessageBoxEx.Show("Current program has been modified.  Save current program?", "Save Current Program?", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
            {
                SaveProgram();
            }
        }

        public bool SaveProgram()
        {
            if (LoadedProgramIsValidated)
            {
                System.Windows.MessageBox.Show("This program has been validated by a security plugin. To save this validated version, use the tool provided by that plugin (tools menu, elevated BioFoundry permissions typically required). To save an unvalidated copy, use Save As from the Start Tab.", "Use Different Save Mechanism");
                return false;
            }
            int obj = 0;
            if (GetCurrentTab != null)
            {
                obj = GetCurrentTab();
            }
            if (string.IsNullOrEmpty(CurrentProgram.FileName))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.FileName = CurrentProgram.FileName;
                saveFileDialog.Filter = "BioFoundry files (*.pro)|*.pro|All files (*.*)|*.*";
                bool? flag = saveFileDialog.ShowDialog();
                if (!flag.HasValue || !flag.Value)
                {
                    return false;
                }
                CurrentProgram.FileName = saveFileDialog.FileName;
            }
            try
            {
                CurrentProgram.Save();
                AddToRecentsList();
                if (CurrentProgram.LayoutUpdated)
                {
                    string fileName = CurrentProgram.RootFilePath + CurrentProgram.DataFolder + "LayoutImage.png";
                    (from e in BootStrapper.GetInstances<IExportService>()
                     where e.Name == "Image (.png)"
                     select e).FirstOrDefault().Export(fileName);
                    if (SetCurrentTab != null)
                    {
                        SetCurrentTab(obj);
                    }
                }
                CurrentProgram.LayoutUpdated = false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBoxEx.Show(LanguageManager.Instance.GetLangValue("Could not save file") + CurrentProgram.FileName + ", error: " + ex.Message, LanguageManager.Instance.GetLangValue("Could not save file") + "!", MessageBoxButton.OK, MessageBoxImage.Hand);
                return false;
            }
        }

        public bool SaveProgramAs(IProgramWindow window = null)
        {
            if (window == null)
            {
                window = new NewProgramWindow("Save As", "Save Program As...");
            }
            window.Owner = Application.Current.MainWindow;
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            bool? flag = window.ShowDialog();
            if (flag.HasValue && flag.Value)
            {
                try
                {
                    string fromFile = CurrentProgram.RootFilePath + CurrentProgram.SettingsFolder + "Settings.xml";
                    FileInfo programFileInfo = window.ProgramFileInfo;
                    if (!Directory.Exists(programFileInfo.DirectoryName))
                    {
                        Directory.CreateDirectory(programFileInfo.DirectoryName);
                    }
                    string path = CurrentProgram.RootFilePath + CurrentProgram.DataFolder;
                    programFileInfo.Name.Replace(programFileInfo.Extension, string.Empty);
                    CurrentProgram.FileName = programFileInfo.FullName;
                    CurrentProgram.RootFilePath = programFileInfo.DirectoryName;
                    if (!Directory.Exists(CurrentProgram.RootFilePath))
                    {
                        Directory.CreateDirectory(CurrentProgram.RootFilePath);
                    }
                    CurrentProgram.NameFolders();
                    Directory.CreateDirectory(CurrentProgram.RootFilePath + CurrentProgram.ProceduresFolder);
                    Directory.CreateDirectory(CurrentProgram.RootFilePath + CurrentProgram.ScreensFolder);
                    Directory.CreateDirectory(CurrentProgram.RootFilePath + CurrentProgram.ScriptsFolder);
                    Directory.CreateDirectory(CurrentProgram.RootFilePath + CurrentProgram.SettingsFolder);
                    Directory.CreateDirectory(CurrentProgram.RootFilePath + CurrentProgram.DataFolder);
                    Directory.CreateDirectory(CurrentProgram.RootFilePath + CurrentProgram.AssaysFolder);
                    CurrentProgram.CreateLocalSettingsFile(fromFile);
                    if (Directory.Exists(path))
                    {
                        foreach (FileInfo item in new DirectoryInfo(path).EnumerateFiles())
                        {
                            string destFileName = Path.Combine(CurrentProgram.RootFilePath + CurrentProgram.DataFolder, item.Name);
                            File.Copy(item.FullName, destFileName, overwrite: true);
                        }
                    }
                    CurrentProgram.OnLoaded(this, MessagingService, DocumentManager);
                    CurrentProgram.IsAValidatedProgram = false;
                    CurrentProgram.Save();
                    RaisePropertyChanged("CurrentProgram");
                    AddToRecentsList();
                    MessagingService.SafePublish(new ProgramLoadedMessage(this, CurrentProgram));
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBoxEx.Show(LanguageManager.Instance.GetLangValue("Could not save file") + CurrentProgram.FileName + ", error: " + ex.Message, LanguageManager.Instance.GetLangValue("Could not save file")+"!", MessageBoxButton.OK, MessageBoxImage.Hand);
                    return false;
                }
            }
            return false;
        }

        public bool CloseAllWindows(bool promptForSave)
        {
            return DocumentManager.CloseAllDocuments(promptForSave);
        }

        private void BindCommands()
        {
            if (Application.Current == null || Application.Current.MainWindow == null)
            {
                return;
            }
            CommandBinding commandBinding = new CommandBinding(ApplicationCommands.New);
            commandBinding.Executed += delegate
            {
                NewProgram();
            };
            commandBinding.CanExecute += delegate (object s, CanExecuteRoutedEventArgs e)
            {
                if (CurrentProgram != null && CurrentProgram.IsRunning)
                {
                    e.CanExecute = false;
                }
                else
                {
                    e.CanExecute = true;
                }
            };
            Application.Current.MainWindow.CommandBindings.Add(commandBinding);
            commandBinding = new CommandBinding(ApplicationCommands.Open);
            commandBinding.Executed += delegate
            {
                OpenProgram();
            };
            commandBinding.CanExecute += delegate (object s, CanExecuteRoutedEventArgs e)
            {
                if (CurrentProgram != null && CurrentProgram.IsRunning)
                {
                    e.CanExecute = false;
                }
                else
                {
                    e.CanExecute = true;
                }
            };
            Application.Current.MainWindow.CommandBindings.Add(commandBinding);
            commandBinding = new CommandBinding(ApplicationCommands.Save);
            commandBinding.Executed += delegate
            {
                SaveProgram();
            };
            commandBinding.CanExecute += delegate (object s, CanExecuteRoutedEventArgs e)
            {
                e.CanExecute = CurrentProgram != null && CurrentProgram.HasBeenModified && !CurrentProgram.IsRunning && CurrentProgram.CurrentUserHasEditOrGreaterAccessLevel;
            };
            Application.Current.MainWindow.CommandBindings.Add(commandBinding);
            commandBinding = new CommandBinding(ApplicationCommands.SaveAs);
            commandBinding.Executed += delegate
            {
                SaveProgramAs();
            };
            commandBinding.CanExecute += delegate (object s, CanExecuteRoutedEventArgs e)
            {
                e.CanExecute = CurrentProgram != null && !CurrentProgram.IsRunning && CurrentProgram.CurrentUserHasEditOrGreaterAccessLevel;
            };
            Application.Current.MainWindow.CommandBindings.Add(commandBinding);
            commandBinding = new CommandBinding(ApplicationCommands.Close);
            commandBinding.Executed += delegate
            {
                CloseProgram();
            };
            commandBinding.CanExecute += delegate (object s, CanExecuteRoutedEventArgs e)
            {
                if (CurrentProgram == null || CurrentProgram != null && CurrentProgram.IsRunning)
                {
                    e.CanExecute = false;
                }
                else
                {
                    e.CanExecute = true;
                }
            };
            Application.Current.MainWindow.CommandBindings.Add(commandBinding);
            commandBinding = new CommandBinding(ProgramCommands.Run);
            commandBinding.Executed += delegate
            {
                RunOrContinueCurrentProgram(null);
            };
            commandBinding.CanExecute += delegate (object s, CanExecuteRoutedEventArgs e)
            {
                bool flag2 = e.CanExecute = !Engine.IsOperating && CurrentProgram != null && CurrentProgram.StartupProcedure != null && CurrentProgram.Procedures.Count == CurrentProgram.ProcedureFiles.Count || Engine.IsOperating && Engine.IsPaused;
            };
            Application.Current.MainWindow.CommandBindings.Add(commandBinding);
            commandBinding = new CommandBinding(ProgramCommands.Pause);
            commandBinding.Executed += delegate
            {
                Pause();
            };
            commandBinding.CanExecute += delegate (object s, CanExecuteRoutedEventArgs e)
            {
                e.CanExecute = Engine.IsOperating && CurrentProgram != null && CurrentProgram.StartupProcedure != null && !Engine.IsPaused;
            };
            Application.Current.MainWindow.CommandBindings.Add(commandBinding);
            commandBinding = new CommandBinding(ProgramCommands.Step);
            commandBinding.Executed += delegate
            {
                StepForward();
            };
            commandBinding.CanExecute += delegate (object s, CanExecuteRoutedEventArgs e)
            {
                e.CanExecute = Engine.IsOperating && Engine.IsPaused;
            };
            Application.Current.MainWindow.CommandBindings.Add(commandBinding);
            commandBinding = new CommandBinding(ProgramCommands.StepBack);
            commandBinding.Executed += delegate
            {
                StepBack();
            };
            commandBinding.CanExecute += delegate (object s, CanExecuteRoutedEventArgs e)
            {
                e.CanExecute = Engine.IsOperating && Engine.IsPaused && CurrentProgram != null;
            };
            Application.Current.MainWindow.CommandBindings.Add(commandBinding);
            commandBinding = new CommandBinding(ApplicationCommands.Stop);
            commandBinding.Executed += delegate
            {
                StopProgram();
            };
            commandBinding.CanExecute += delegate (object s, CanExecuteRoutedEventArgs e)
            {
                e.CanExecute = Engine.IsOperating;
            };
            Application.Current.MainWindow.CommandBindings.Add(commandBinding);
        }

        public bool RunOrContinueCurrentProgram(WorkcellProcess workcellProcess)
        {
            bool flag = false;
            //todo:暂时不校验Lisenses
            //if (!CurrentProgram.CheckInstrumentLicenses())
            //{
            //    return false;
            //}
            SetWorkflowErrorPropertiesToFalse();
            flag = Engine.IsOperating || RunProgram(workcellProcess);
            if (Engine.IsPaused)
            {
                Engine.UnPause();
            }
            CommandManager.InvalidateRequerySuggested();
            CurrentProgram.ResetRecovery();
            return flag;
        }

        public void ContinueIfRecovery()
        {
            CommandManager.InvalidateRequerySuggested();
            CurrentProgram.ResetRecovery();
        }

        public void Pause()
        {
            if (Engine.IsOperating)
            {
                Engine.IsPaused = true;
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    Application.Current.MainWindow.Focus();
                    CommandManager.InvalidateRequerySuggested();
                });
            }
        }

        public void StepForward()
        {
            if (Engine.IsOperating)
            {
                Engine.PerformNextStep = true;
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    Application.Current.MainWindow.Focus();
                    CommandManager.InvalidateRequerySuggested();
                });
            }
            SetWorkflowErrorPropertiesToFalse();
        }

        public void StepBack()
        {
            if (Engine.IsOperating)
            {
                Engine.StepBack = true;
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    Application.Current.MainWindow.Focus();
                    CommandManager.InvalidateRequerySuggested();
                });
            }
        }

        public void StopProgram()
        {
            StopProgram(fireSilently: false);
        }

        public void StopProgram(bool fireSilently)
        {
            if (Engine.IsOperating)
            {
                MessageBoxResult messageBoxResult = MessageBoxResult.OK;
                if (CurrentProgram.ShowMessageBeforeStop && !fireSilently)
                {
                    messageBoxResult = System.Windows.MessageBox.Show("Are you sure you want to stop?", "Stop?", MessageBoxButton.OKCancel, MessageBoxImage.Question);
                }
                if (messageBoxResult != MessageBoxResult.OK)
                {
                    return;
                }
                SetWorkflowErrorPropertiesToFalse();
                CurrentProgram.SaveVariableState();
                Engine.StopCurrentlyExecutingCommands();
                CancelExecutingWorkflowProcesses();
                Engine.Stop();
                Engine.PublishStopNotification();
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    Application.Current.MainWindow.Focus();
                    CommandManager.InvalidateRequerySuggested();
                    CloseAllWindowsThatWhereNotOpenBeforeRun();
                });
            }
            if (CurrentProgram.IsRunning)
            {
                CurrentProgram.IsRunning = false;
            }
            if (Engine.IsPaused)
            {
                Engine.IsPaused = false;
            }
            if (CurrentProgram.IsPaused)
            {
                CurrentProgram.IsPaused = false;
            }
            UIHelper.RunOnGuiThread(delegate
            {
                UIHelper.RemoveWait();
            });
            CurrentProgram.ResetRecovery();
        }
        
        public void CancelExecutingWorkflowProcesses()
        {
            try
            {
                IEnumerable<IAssayData> source = from a in CurrentProgram.ScheduleDataTableManager.GetFromTable()
                                                 where a.Status == AssayStatus.Running || a.Status == AssayStatus.Suspended
                                                 select a;
                foreach (WorkcellProcess assay in CurrentProgram.Assays)
                {
                    IAssayData assayData = source.FirstOrDefault((a) => a.AssayName == assay.Name);
                    if (assayData != null)
                    {
                        assayData.Status = AssayStatus.Canceled;
                        AssayProgressLog.LogAssayCompleted(assayData, "Canceled");
                        CurrentProgram.ScheduleDataTableManager.SetStatus(assayData.RunId, AssayStatus.Canceled);
                    }
                }
                SetShortRestartIntervalForRunTimer();
            }
            catch (Exception ex)
            {
                Log.Trace("On stop, could not set workcell processes to Canceled. Error: " + ex.Message);
            }
        }

        public void SetupUserLog(WorkcellProcess workcellProcess)
        {
            string text = GlobalConfigurationManager.GetOrDefault("LogFileExtension", ".csv");
            if (!text.StartsWith("."))
            {
                text = "." + text;
            }
            if (workcellProcess != null)
            {
                text = "." + workcellProcess.Name + text;
            }
            string orDefault = GlobalConfigurationManager.GetOrDefault("LogFilePath", Program.DefaultUserLogsFolder);
            DateTime dateTime = DateTime.Now;
            if (workcellProcess != null && workcellProcess.StartTime != default)
            {
                dateTime = workcellProcess.StartTime;
            }
            string text2 = $"User_Log_{dateTime:yyyy-MM-dd_HH-mm-ss}{text}";
            string text3 = Path.Combine(orDefault, text2);
            VariableBase variableBase = CurrentProgram.Variables.FirstOrDefault((v) => v.Name == "User's Log File");
            if (variableBase == null || !(variableBase is StringVariable))
            {
                return;
            }
            variableBase.Context = VariableContext.Unknown;
            if (variableBase.InitialValue != text3)
            {
                variableBase.InitialValue = text3;
                variableBase.BaseValue = text3;
                try
                {
                    if (!File.Exists(text3))
                    {
                        File.WriteAllText(text3, string.Empty);
                    }
                }
                catch (Exception exception)
                {
                    MessageBoxEx.Show("Could not create user log file '" + text2 + "'." + Environment.NewLine + "The specified user log file folder may not exist. Please go to Settings/Folders and make sure it is set to a valid folder location.", "User Log Error", exception);
                }
            }
            variableBase.Context = VariableContext.ProgramVariable;
        }

        public void SetupDiagnosticLog()
        {
            string text = Path.Combine(GlobalConfigurationManager.GetOrDefault("DiagnosticsLogFilePath", Program.DefaultDiagnosticLogsFolder), $"Diagnostics_Log_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt");
            try
            {
                File.WriteAllText(text, string.Empty);
            }
            catch (Exception exception)
            {
                MessageBoxEx.Show("Could not create diagnostics log file '" + text + "'." + Environment.NewLine + "The specified diagnostics log file folder may not exist. Please go to Settings/Folders and make sure it is set to a valid folder location.", "User Log Error", exception);
                text = null;
            }
            Log.LogTraceEvents = GlobalConfigurationManager.GetOrDefault("LogTraceEvents", defaultValue: true);
            DiagnosticsLogFile = text;
            FileLogger.FileName = text;
        }

        private void SetupLogFiles(WorkcellProcess workcellProcess)
        {
            if (!CurrentProgram.IsInSimulationMode)
            {
                Log.SkipLogging = false;
            }
            if (workcellProcess != null)
            {
                SetupUserLog(workcellProcess);
            }
            SetupDiagnosticLog();
        }

        public void ValidateProgram()
        {
            if (CurrentProgram != null)
            {
                CurrentProgram.ValidationErrors.Clear();
                CurrentProgram.IsValid(CurrentProgram, CurrentProgram.ValidationErrors);
                ValidateProgramVariables();
            }
        }

        public Dictionary<string, string> GetGlobalVariablePersistTableName()
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            RuntimeDataManager instance = BootStrapper.GetInstance<RuntimeDataManager>();
            if (instance != null)
            {
                string tableName = instance.CleanName("Sync_Variables");
                if (!instance.ContainsTable(tableName))
                {
                    instance.CreateOrClearTable(tableName, new string[2] { "Name", "Value" });
                }
                else
                {
                    DataTable table = instance.GetTable(tableName);
                    if (table != null && table.Columns.Contains("Name") && table.Columns.Contains("Value"))
                    {
                        foreach (DataRow row in table.Rows)
                        {
                            dictionary.Add(row["Name"].ToString(), row["Value"].ToString());
                        }
                        return dictionary;
                    }
                }
            }
            return dictionary;
        }

        private void ValidateProgramVariables()
        {
            IEnumerable<string> source = from v in CurrentProgram.Variables
                                         where v.SyncWithDataTable
                                         select v.Name;
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            if (source.Any())
            {
                try
                {
                    dictionary = GetGlobalVariablePersistTableName();
                }
                catch
                {
                }
            }
            bool hasBeenModified = CurrentProgram.HasBeenModified;
            foreach (VariableBase variable in CurrentProgram.Variables)
            {
                if (variable.SyncWithDataTable && dictionary.ContainsKey(variable.Name))
                {
                    variable.BaseValue = dictionary[variable.Name];
                }
                else if (variable.InitialValue != null && variable.IsValid(CurrentProgram, CurrentProgram.ValidationErrors, null))
                {
                    variable.BaseValue = Variable.ReplaceVariablesInText(variable.InitialValue.ToString(), CurrentProgram.Variables);
                }
            }
            CurrentProgram.HasBeenModified = hasBeenModified;
        }

        public bool RunProgram(WorkcellProcess workcellProcess)
        {
            List<string> skipInitializationOfTheseInstruments = new List<string>();
            if (workcellProcess != null)
            {
                skipInitializationOfTheseInstruments = (from s in workcellProcess.SkipInitializationOfTheseInstruments.Split(',')
                                                        select s.Trim()).ToList();
            }
            if (CurrentProgram.AutoSaveBeforeRun && CurrentProgram.CurrentUserHasEditOrGreaterAccessLevel)
            {
                SaveProgram(); 
            }
            CurrentProgram.PromptForSaveAfterRun = CurrentProgram.HasBeenModified;
            foreach (Procedure procedure in CurrentProgram.Procedures)
            {
                procedure.SetPromptForSaveAfteRunToHasBeenModifiedPrivate();
            }
            //foreach (Script script in CurrentProgram.Scripts)
            //{
            //    script.SetPromptForSaveAfteRunToHasBeenModifiedPrivate();
            //}
            //foreach (Screen screen in CurrentProgram.Screens)
            //{
            //    screen.SetPromptForSaveAfteRunToHasBeenModifiedPrivate();
            //}
            SetupLogFiles(workcellProcess);
            Log.LogProgram("=====================================");
            Log.LogProgram("Start of Program: " + CurrentProgram.DisplayName);
            Log.LogProgram("Workcell Name: " + CurrentProgram.LocalConfigurationManager.GetOrDefault("WorkcellName", ""));
            Log.LogProgram("Workcell Identifier: " + CurrentProgram.LocalConfigurationManager.GetOrDefault("WorkcellIdentifier", ""));
            Log.LogProgram("BioFoundy " + Assembly.GetEntryAssembly().GetName().Version.ToString());
            if (CurrentProgram.IsInSimulationMode)
            {
                Clock.Reset(CurrentProgram.SimulateRealTime);
                Log.LogProgram("Mode: Simulation, Real Time = " + CurrentProgram.SimulateRealTime);
            }
            else
            {
                Clock.Reset(isRealTime: true);
                Log.LogProgram("Mode: Execute");
            }
            if (CurrentProgram.CurrentUser != null)
            {
                Log.LogProgram("User = " + CurrentProgram.CurrentUser.Name);
            }
            else
            {
                Log.LogProgram("No user logged in.");
            }

            foreach (var plateProcess in workcellProcess.SubProcesses)
            {
                foreach (var item in plateProcess.SubProcesses)
                {
                    if (item is InstrumentProcess)
                    {
                        var p = item as InstrumentProcess;
                        p.IsFinished = false;
                        p.IsRunning = false;
                    }
                }
            }

            bool num = RunProcedure(CurrentProgram.StartupProcedure, skipInitializationOfTheseInstruments);
            if (!num)
            {
                CurrentProgram.ResetHasBeenModifiedAtEndOfRun();
            }
            return num;
        }

        public bool RunProcedure(Procedure procedure)
        {
            return RunProcedure(procedure, new List<string>());
        }

        public bool RunProcedure(Procedure procedure, List<string> skipInitializationOfTheseInstruments)
        {
            if (!CurrentProgram.IsInSimulationMode)
            {
                Clock.SetIsRealTime(value: true);
            }
            CurrentProgram.CreateDefaultDataTables();
            FocusedDocumentAtStartOfProgram = DocumentManager.CurrentDocument;
            OpenDocumentsAtStartOfProgram.Clear();
            OpenDocumentsAtStartOfProgram.AddRange(DocumentManager.AllOpenDocuments);
            CurrentProgram.RuntimeInfo.ObjectBag.Clear();
            CurrentProgram.RuntimeInfo.CurrentUser = User != null ? User.Name : null;
            CurrentProgram.RuntimeInfo.Role = User != null ? User.Role.ToString() : null;
            CurrentProgram.RuntimeInfo.LogAction = delegate (string t)
            {
                Log.Trace(t);
            };
            try
            {
                bool validateProgramBeforeRun = CurrentProgram.ValidateProgramBeforeRun;
                CurrentProgram.ValidationErrors.Clear();
                ValidateProgramVariables();
                if (validateProgramBeforeRun)
                {
                    CurrentProgram.IsValid(CurrentProgram, CurrentProgram.ValidationErrors);
                    if (CurrentProgram.ValidationErrors.Any())
                    {
                        Engine.PublishStopNotification();
                        MessagingService.SafePublish(new ValidationMessage(CurrentProgram.ValidationErrors, this));
                        MessageBoxEx.Show("The program has errors and can not run. Please fix all errors listed in the Program Errors window before running the program.\nErrors:\n   " + string.Join("\n   ", CurrentProgram.ValidationErrors.Select((v) => v.Message).ToArray()), "Program Validation Errors", showClipboard: true);
                        return false;
                    }
                }
                ProcedureStack.Clear();
                ProcedureStack.Push(procedure);
                MessagingService.SafePublish(new ProcedureStartMessage(this, procedure.FileName, Clock.Get().Now));
                foreach (Procedure procedure2 in CurrentProgram.Procedures)
                {
                    procedure2.IsActive = false;
                }
                procedure.IsActive = true;
                if (!CurrentProgram.DisableAutoScroll)
                {
                    DocumentManager.OpenDocument(procedure);
                }
                Engine.IsOperating = true;
                CommandManager.InvalidateRequerySuggested();
                UIHelper.SetWait();
                try
                {
                    InitializeProgram(skipInitializationOfTheseInstruments);
                }
                catch
                {
                    Engine.IsOperating = false;
                    throw;
                }
                finally
                {
                    UIHelper.RemoveWait();
                }
                Engine.Run(procedure.WorkFlow, CurrentProgram.Parameters, CurrentProgram.RuntimeInfo).ContinueWith(delegate (Task t)
                {
                    if (t.IsFaulted)
                    {
                        Log.Trace("Shutdown task...");
                    }
                    ShutdownProgram();
                    Application.Current.Dispatcher.BeginInvoke((Action)delegate
                    {
                        CloseAllWindowsThatWhereNotOpenBeforeRun();
                    });
                });
                return true;
            }
            catch (Exception exception)
            {
                MessageBoxEx.Show("Error executing program.", "Program Error", exception);
                return false;
            }
        }

        public void RunProcedureRightClick(Procedure procedure)
        {
            bool alreadyRunning = CurrentProgram.IsPaused;
            if (alreadyRunning)
            {
                MessageBoxEx.Show("Can not execute procedure while program is already running.", "Run Procedure");
                return;
            }
            if (!alreadyRunning)
            {
                FocusedDocumentAtStartOfProgram = DocumentManager.CurrentDocument;
                OpenDocumentsAtStartOfProgram.Clear();
                OpenDocumentsAtStartOfProgram.AddRange(DocumentManager.AllOpenDocuments);
                CurrentProgram.RuntimeInfo.CurrentUser = CurrentProgram.CurrentUser != null ? CurrentProgram.CurrentUser.Name : null;
                CurrentProgram.RuntimeInfo.Role = CurrentProgram.CurrentUser != null ? CurrentProgram.CurrentUser.Role.ToString() : null;
                CurrentProgram.RuntimeInfo.LogAction = delegate (string t)
                {
                    Log.Trace(t);
                };
            }
            try
            {
                if (alreadyRunning)
                {
                    goto IL_01af;
                }
                bool validateProgramBeforeRun = CurrentProgram.ValidateProgramBeforeRun;
                CurrentProgram.ValidationErrors.Clear();
                if (!validateProgramBeforeRun)
                {
                    goto IL_01af;
                }
                CurrentProgram.IsValid(CurrentProgram, CurrentProgram.ValidationErrors);
                if (!CurrentProgram.ValidationErrors.Any())
                {
                    goto IL_01af;
                }
                Engine.PublishStopNotification();
                MessagingService.SafePublish(new ValidationMessage(CurrentProgram.ValidationErrors, this));
                MessageBoxEx.Show("The program has errors and can not run. Please fix all errors listed in the Program Errors window before running the program.", "Program Errors", MessageBoxButton.OK, MessageBoxImage.Hand);
                goto end_IL_0113;
            IL_01af:
                ProcedureStack.Push(procedure);
                MessagingService.SafePublish(new ProcedureStartMessage(this, procedure.FileName, Clock.Get().Now));
                foreach (Procedure procedure2 in CurrentProgram.Procedures)
                {
                    procedure2.IsActive = false;
                }
                procedure.IsActive = true;
                DocumentManager.OpenDocument(procedure);
                Engine.IsOperating = true;
                CommandManager.InvalidateRequerySuggested();
                if (!alreadyRunning)
                {
                    UIHelper.SetWait();
                    try
                    {
                        InitializeProgram();
                    }
                    catch
                    {
                        Engine.IsOperating = false;
                        throw;
                    }
                    finally
                    {
                        UIHelper.RemoveWait();
                    }
                }
                Engine.Run(procedure.WorkFlow, CurrentProgram.Parameters, CurrentProgram.RuntimeInfo).ContinueWith(delegate (Task t)
                {
                    _ = t.IsFaulted;
                    if (!alreadyRunning)
                    {
                        ShutdownProgram();
                    }
                    Application.Current.Dispatcher.BeginInvoke((Action)delegate
                    {
                        CloseAllWindowsThatWhereNotOpenBeforeRun();
                    });
                });
            end_IL_0113:;
            }
            catch (Exception exception)
            {
                MessageBoxEx.Show("Error executing program.", "Program Error", exception);
            }
        }

        private void CloseAllWindowsThatWhereNotOpenBeforeRun()
        {
            IDocument[] array = DocumentManager.AllOpenDocuments.ToArray();
            foreach (IDocument document in array)
            {
                if (!OpenDocumentsAtStartOfProgram.Contains(document))
                {
                    DocumentManager.CloseDocument(document);
                }
            }
            if (FocusedDocumentAtStartOfProgram != null)
            {
                DocumentManager.OpenDocument(FocusedDocumentAtStartOfProgram);
            }
        }

        public RuntimeExceptionResponse GetResponseToException(Exception exception, WorkFlow workflow, string userNotes = null, bool isFailedAutoRetry = false)
        {
            RuntimeExceptionResponse response = RuntimeExceptionResponse.Ignore;
            bool open = true;
            ErrorPopupWindowViewModel errorPopupWindowViewModel = null;
            Application.Current.Dispatcher.Invoke(delegate
            {
                Window window = new ErrorPopupWindowView();
                string text = GlobalConfigurationManager.GetOrDefault("IgnoreMessage", "Ignore");
                string orDefault = GlobalConfigurationManager.GetOrDefault("RetryMessage", "Retry");
                string orDefault2 = GlobalConfigurationManager.GetOrDefault("StopMessage", "Stop");
                string orDefault3 = GlobalConfigurationManager.GetOrDefault("ModifyMessage", "Modify");
                Instrument instrument = null;
                InstrumentCommand instrumentCommand = null;
                bool flag = true;
                if (workflow is WorkflowCommandHandler && (workflow as WorkflowCommandHandler).Command is RaiseErrorCommand)
                {
                    text = "Continue";
                    flag = false;
                }
                bool showContinue = false;
                if (workflow is WorkflowCommandHandler && (workflow as WorkflowCommandHandler).Command is InstrumentCommand)
                {
                    instrumentCommand = (workflow as WorkflowCommandHandler).Command as InstrumentCommand;
                    instrument = instrumentCommand.Instrument;
                    if (instrumentCommand.ContinueAction != null)
                    {
                        showContinue = true;
                    }
                }
                bool flag2 = true;
                if (workflow is WorkflowCommandHandler && (workflow as WorkflowCommandHandler).Command is InstrumentCommand)
                {
                    instrumentCommand = (workflow as WorkflowCommandHandler).Command as InstrumentCommand;
                    if (instrumentCommand.Name == "Run Sequence Activities")
                    {
                        flag2 = false;
                    }
                }
                if (CurrentProgram != null)
                {
                    errorPopupWindowViewModel = new ErrorPopupWindowViewModel(showModifyButton: true, text, orDefault, orDefault2, orDefault3, showContinue, "Continue", flag2);
                }
                else
                {
                    errorPopupWindowViewModel = new ErrorPopupWindowViewModel(showModifyButton: false, text, orDefault, orDefault2, orDefault3, showContinue, "Continue", flag2);
                }
                if (!flag)
                {
                    errorPopupWindowViewModel.RetryButtonVisibility = Visibility.Collapsed;
                    errorPopupWindowViewModel.ErrorPopupMessage = "Error while executing program.  Press '" + text + "' to continue, or '" + orDefault2 + "' to end the run.";
                }
                if (!flag2)
                {
                    errorPopupWindowViewModel.RetryButtonVisibility = Visibility.Collapsed;
                    errorPopupWindowViewModel.ErrorPopupMessage = "Error while executing sequence.  Press 'Continue' to proceed to the sequence error recovery window '" + orDefault2 + "' to end the run, or 'Modify' to change the program.";
                }
                if (workflow is WorkflowCommandHandler && (workflow as WorkflowCommandHandler).Command is RaiseErrorCommand)
                {
                    errorPopupWindowViewModel.IgnoreMessage = "Continue";
                    errorPopupWindowViewModel.RetryButtonVisibility = Visibility.Collapsed;
                }
                string text2 = workflow != null ? workflow.Name + Environment.NewLine : string.Empty;
                if (workflow is WorkflowCommandHandler && (workflow as WorkflowCommandHandler).Command is InstrumentCommand)
                {
                    instrumentCommand = (workflow as WorkflowCommandHandler).Command as InstrumentCommand;
                    text2 = (instrumentCommand.Instrument != null ? instrumentCommand.Instrument.InstanceName : string.Empty) + " - " + instrumentCommand.Name + Environment.NewLine;
                }
                if (isFailedAutoRetry)
                {
                    text2 = "Auto retry has failed." + Environment.NewLine + text2;
                }
                errorPopupWindowViewModel.ErrorText = Clock.NowString + Environment.NewLine + text2 + exception.Message;
                errorPopupWindowViewModel.Exception = exception;
                if (exception.InnerException != null)
                {
                    ErrorPopupWindowViewModel errorPopupWindowViewModel2 = errorPopupWindowViewModel;
                    errorPopupWindowViewModel2.ErrorText = errorPopupWindowViewModel2.ErrorText + Environment.NewLine + exception.InnerException.Message;
                }
                if (!string.IsNullOrEmpty(userNotes))
                {
                    ErrorPopupWindowViewModel errorPopupWindowViewModel3 = errorPopupWindowViewModel;
                    errorPopupWindowViewModel3.ErrorText = errorPopupWindowViewModel3.ErrorText + Environment.NewLine + userNotes;
                }
                window.DataContext = errorPopupWindowViewModel;
                window.Owner = Application.Current.MainWindow;
                window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                UIHelper.ForceUIToUpdate();
                CurrentErrorText = errorPopupWindowViewModel.ErrorText;
                if (instrument != null)
                {
                    window = instrument.BeforeErrorPopup(window as ErrorPopupWindowView, errorPopupWindowViewModel, instrumentCommand);
                }
                try
                {
                    window.Closed += delegate
                    {
                        open = false;
                        CurrentErrorText = string.Empty;
                    };
                    window.Show();
                    window.BringIntoView();
                }
                catch (Exception exception2)
                {
                    Log.WriteLine(EventType.Error, LanguageManager.Instance.GetLangValue("An error occurred while trying to show the error dialog window:") + exception2.FormatException());
                    window.ShowDialog();
                    CurrentErrorText = string.Empty;
                }
            });
            while (open)
            {
                Thread.Sleep(1000);
            }
            Application.Current.Dispatcher.Invoke(delegate
            {
                if (errorPopupWindowViewModel.ErrorPopupResult == Result.Ignore)
                {
                    response = RuntimeExceptionResponse.Ignore;
                }
                else if (errorPopupWindowViewModel.ErrorPopupResult == Result.Retry)
                {
                    response = RuntimeExceptionResponse.Retry;
                }
                else if (errorPopupWindowViewModel.ErrorPopupResult == Result.Modify)
                {
                    response = RuntimeExceptionResponse.Modify;
                }
                else if (errorPopupWindowViewModel.ErrorPopupResult == Result.Continue)
                {
                    response = RuntimeExceptionResponse.Continue;
                }
                else
                {
                    response = RuntimeExceptionResponse.Abort;
                }
            });
            return response;
        }

        private void InitializeProgram(List<string> skipInitializationOnTheseInstruments = null)
        {
            UIHelper.ForceUIToUpdate();
            if (skipInitializationOnTheseInstruments == null)
            {
                skipInitializationOnTheseInstruments = new List<string>();
            }
            if (CurrentProgram == null)
            {
                return;
            }
            foreach (Instrument instrument in CurrentProgram.Instruments)
            {
                if (instrument.Status == InstrumentStatus.Error)
                {
                    instrument.Status = InstrumentStatus.Ready;
                }
                if (instrument.HasBeenInitialized)
                {
                    continue;
                }
                if (skipInitializationOnTheseInstruments.Contains(instrument.InstanceName))
                {
                    Log.LogProgram("Skipping initialization of " + instrument.InstanceName);
                    continue;
                }
                MessagingService.SafePublish(new NotificationMessage(this, "Initializing " + instrument.InstanceName));
                Log.LogProgram("Initializing " + instrument.InstanceName);
                instrument.RetryFlag = false;
                UIHelper.ForceUIToUpdate();
                 
                if ((CurrentProgram.IsInSimulationMode || instrument.IsDisabled || instrument.IsSelectivelySimulated) && !instrument.DoNotSimulate)
                {
                    try
                    {
                        instrument.SimulateInitialization();
                        instrument.HasBeenInitialized = true;
                    }
                    catch (Exception ex)
                    {
                        foreach (Instrument instrument2 in CurrentProgram.Instruments)
                        {
                            if (instrument2.HasBeenInitialized)
                            {
                                try
                                {
                                    instrument2.SimulateShutDown();
                                }
                                catch
                                {
                                }
                            }
                        }
                        throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Error while simulating initialization of instrument") + instrument.Name + ". Error = " + ex.Message, ex);
                    }
                    continue;
                }
                try
                {
                    if (instrument.IsRemote)
                    {
                        BootStrapper.GetInstance<RemoteExecutionManager>().Initialize(instrument);
                        instrument.LocalInitializeIfRunningRemote();
                    }
                    else
                    {
                        instrument.Initialize();
                    }
                    instrument.HasBeenInitialized = true;
                }
                catch (Exception ex2)
                {
                    Log.LogProgram("Failed During Initializing " + instrument.InstanceName + ": " + ex2.Message);
                    foreach (Instrument instrument3 in CurrentProgram.Instruments)
                    {
                        if (!instrument3.HasBeenInitialized)
                        {
                            continue;
                        }
                        try
                        {
                            if (instrument3.IsRemote)
                            {
                                BootStrapper.GetInstance<RemoteExecutionManager>().Shutdown(instrument3);
                                continue;
                            }
                            instrument3.HasBeenInitialized = false;
                            instrument3.ProtectedShutdown();
                        }
                        catch
                        {
                        }
                    }
                    MessagingService.SafePublish(new NotificationMessage(this, string.Empty));
                    throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Error while initializing instrument") + instrument.InstanceName + ". Error = " + ex2.Message, ex2);
                }
            }
            //foreach (Screen screen in CurrentProgram.Screens)
            //{
            //    screen.Initialize();
            //}
            MessagingService.SafePublish(new NotificationMessage(this, string.Empty));
        }

        private void ShutdownProgram()
        {
            if (CurrentProgram == null)
            {
                return;
            }
            try
            {
                foreach (Instrument instrument in CurrentProgram.Instruments)
                {
                    if ((CurrentProgram.IsInSimulationMode || instrument.IsSelectivelySimulated) && !instrument.DoNotSimulate)
                    {
                        try
                        {
                            Log.Trace("Simulating shutting down " + instrument.InstanceName);
                            instrument.HasBeenInitialized = false;
                            instrument.SimulateShutDown();
                        }
                        catch (Exception ex)
                        {
                            throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Error while simulating shut down of instrument") + instrument.Name + ". Error = " + ex.Message, ex);
                        }
                        continue;
                    }
                    try
                    {
                        Log.Trace("Shutting down " + instrument.InstanceName);
                        if (instrument.IsRemote)
                        {
                            instrument.HasBeenInitialized = false;
                            BootStrapper.GetInstance<RemoteExecutionManager>().Shutdown(instrument);
                        }
                        if (instrument.DelayShutdown)
                        {
                            if (CurrentProgram.IsRunning)
                            {
                                MessageBoxEx.Show(LanguageManager.Instance.GetLangValue("Current program is running."), LanguageManager.Instance.GetLangValue("Program Shutdown"));
                            }
                            BootStrapper.GetInstance<DelayedShutdownManager>().EnqueueInstrumentToShutdown(instrument);
                        }
                        else
                        {
                            instrument.HasBeenInitialized = false;
                            instrument.ProtectedShutdown();
                        }
                    }
                    catch (Exception ex2)
                    {
                        throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Error while shutting down instrument") + instrument.Name + ". Error = " + ex2.Message, ex2);
                    }
                }
                //foreach (Screen screen in CurrentProgram.Screens)
                //{
                //    screen.Shutdown();
                //}
            }
            finally
            {
                CurrentProgram.IsShuttingDown = false;
            }
            Log.Trace("Completed Shutdown");
        }

        public void CreateVariable(string name, UserVariableType type)
        {
            if (CurrentProgram.Variables.Any((v) => v.Name.ToLower() == name.ToLower()))
            {
                throw new InvalidOperationException("A variable with the specified name already exists.");
            }
            switch (type)
            {
                case UserVariableType.Text:
                    CurrentProgram.Parameters.Variables.Add(new StringVariable(name));
                    break;
                case UserVariableType.Number:
                    CurrentProgram.Parameters.Variables.Add(new NumberVariable(name));
                    break;
                case UserVariableType.TrueFalse:
                    CurrentProgram.Parameters.Variables.Add(new BooleanVariable(name));
                    break;
                default:
                    throw new ArgumentException("type");
            }
            CurrentProgram.HasBeenModified = true;
        }

        public void CreateAssay(string assayName)
        {
            if (CurrentProgram.Assays.Any((p) => p.Name.ToLower() == assayName.ToLower()))
            {
                throw new InvalidOperationException("An assay with the specified name already exists.");
            }
            CurrentProgram.ResetAssayFolderIfProcessFolderDoesNotExist();
            string text = CurrentProgram.RootFilePath + CurrentProgram.AssaysFolder + assayName + CurrentProgram.AssayExtension;
            if (File.Exists(text))
            {
                if (MessageBoxEx.Show("This assay already exists in the folder. Recover it?", "Recover Existing Assay?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        WorkcellProcess item = WorkcellProcess.Load(text, CurrentProgram);
                        CurrentProgram.Assays.Add(item);
                        CurrentProgram.HasBeenModified = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBoxEx.Show(LanguageManager.Instance.GetLangValue("Error loading workcell process") + assayName + " - " + ex.Message, "Error Loading");
                    }
                }
                else
                {
                    WorkcellProcess.Create(assayName, CurrentProgram);
                }
            }
            else
            {
                WorkcellProcess.Create(assayName, CurrentProgram);
            }
            CurrentProgram.HasBeenModified = true;
            CurrentProgram.Assays.Sort((p) => p.Index);
        }

        public void CreateProcedure(string procedureName)
        {
            if (CurrentProgram.Procedures.Any((p) => p.Title.ToLower() == procedureName.ToLower()))
            {
                throw new InvalidOperationException("A procedure with the specified name already exists.");
            }
            string text = CurrentProgram.RootFilePath + CurrentProgram.ProceduresFolder + procedureName + ".procedure";
            if (File.Exists(text))
            {
                if (MessageBoxEx.Show("This procedure already exists in the folder. Recover it?", "Recover Existing Procedure?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    Procedure item = Procedure.Load(text);
                    CurrentProgram.Procedures.Add(item);
                    CurrentProgram.HasBeenModified = true;
                }
                else
                {
                    Procedure.Create(procedureName, CurrentProgram);
                }
            }
            else
            {
                Procedure.Create(procedureName, CurrentProgram);
            }
            CurrentProgram.Procedures.Sort((p) => p.Title);
        }

        //public void CreateScript(string scriptName, ScriptLanguage language)
        //{
        //    if (CurrentProgram.Scripts.Any((Script s) => s.Title.Split('.')[0].ToLower() == scriptName.ToLower()))
        //    {
        //        throw new InvalidOperationException("A script with the specified name already exists.");
        //    }
        //    string extension = ScriptHelper.GetExtension(language);
        //    string text = CurrentProgram.RootFilePath + CurrentProgram.ScriptsFolder + scriptName + extension;
        //    if (File.Exists(text))
        //    {
        //        if (MessageBoxEx.Show("This script already exists in the folder. Recover it?", "Recover Existing Script?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
        //        {
        //            CurrentProgram.Scripts.Add(Script.Load(text));
        //        }
        //        else
        //        {
        //            Script.Create(scriptName, language, CurrentProgram);
        //        }
        //    }
        //    else
        //    {
        //        Script.Create(scriptName, language, CurrentProgram);
        //    }
        //}

        //public void CreateScreen(string screenName)
        //{
        //    if (CurrentProgram.Screens.Any((Screen s) => s.Title.ToLower() == screenName.ToLower()))
        //    {
        //        throw new InvalidOperationException("A screen with the specified name already exists.");
        //    }
        //    string text = CurrentProgram.RootFilePath + CurrentProgram.ScreensFolder + screenName + ".screen";
        //    if (File.Exists(text))
        //    {
        //        if (MessageBoxEx.Show("This screen already exists in the folder. Recover it?", "Recover Existing Screen?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
        //        {
        //            CurrentProgram.Screens.Add(Screen.Load(text, CurrentProgram));
        //        }
        //        else
        //        {
        //            Screen.Create(screenName, CurrentProgram);
        //        }
        //    }
        //    else
        //    {
        //        Screen.Create(screenName, CurrentProgram);
        //    }
        //}

        private void AddToRecentsList()
        {
            if (CurrentProgram != null)
            {
                AddToRecentsList(CurrentProgram);
            }
            else
            {
                MessageBoxEx.Show("Cannot add Current Program to list of recent programs as Current Program is null.", "Add To Recents List");
            }
        }

        private void AddToRecentsList(Program program)
        {
            try
            {
                ConfigurationManager globalConfigurationManager = GlobalConfigurationManager;
                if (!globalConfigurationManager.ContainsKey("Recent Programs"))
                {
                    globalConfigurationManager.Create("Recent Programs", string.Empty);
                }
                string orDefault = globalConfigurationManager.GetOrDefault("Recent Programs", string.Empty);
                orDefault = orDefault + "," + program.FileName;
                List<string> list = orDefault.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                list.Reverse();
                list = list.Distinct().ToList();
                list.Reverse();
                if (list.Count > 6)
                {
                    while (list.Count > 6)
                    {
                        list.RemoveAt(0);
                    }
                }
                orDefault = string.Empty;
                foreach (string item in list)
                {
                    orDefault = orDefault + item + ",";
                }
                orDefault.Trim(',');
                globalConfigurationManager.Set("Recent Programs", orDefault);
            }
            catch (Exception exception)
            {
                MessageBoxEx.Show(LanguageManager.Instance.GetLangValue("Error adding current program to list of recent programs."), LanguageManager.Instance.GetLangValue("Add To Recents List"), exception);
            }
        }

        public ObservableCollection<string> GetRecentPrograms()
        {
            try
            {
                ConfigurationManager globalConfigurationManager = GlobalConfigurationManager;
                if (!globalConfigurationManager.ContainsKey("Recent Programs"))
                {
                    globalConfigurationManager.Create("Recent Programs", string.Empty);
                }
                return new ObservableCollection<string>(globalConfigurationManager.GetOrDefault("Recent Programs", string.Empty).Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries).Reverse());
            }
            catch (Exception exception)
            {
                MessageBoxEx.Show(LanguageManager.Instance.GetLangValue("Error adding current program to list of recent programs."), LanguageManager.Instance.GetLangValue("Get Recent Programs"), exception);
                return null;
            }
        }

        public void OpenRecentProgram(string programFileName)
        {
            if (!string.IsNullOrEmpty(programFileName))
            {
                OpenProgram(programFileName);
                CurrentProgram.CurrentUser = User;
            }
        }

        public void OnImportsSatisfied()
        {
            GlobalConfigurationManager = BootStrapper.GetInstance<ConfigurationManager>();
            if (!GlobalConfigurationManager.ContainsKey("IgnoreMessage"))
            {
                GlobalConfigurationManager.Set("IgnoreMessage", "Ignore");
            }
            if (!GlobalConfigurationManager.ContainsKey("RetryMessage"))
            {
                GlobalConfigurationManager.Set("RetryMessage", "Retry");
            }
            if (!GlobalConfigurationManager.ContainsKey("StopMessage"))
            {
                GlobalConfigurationManager.Set("StopMessage", "Stop");
            }
            if (!GlobalConfigurationManager.ContainsKey("ModifyMessage"))
            {
                GlobalConfigurationManager.Set("ModifyMessage", "Modify");
            }
            if (!GlobalConfigurationManager.ContainsKey("DebugMode"))
            {
                GlobalConfigurationManager.Set("DebugMode", value: false);
            }
            IsInDebugMode = GlobalConfigurationManager.GetOrDefault("DebugMode", defaultValue: false);
            RegisterViews();
            MessagingService.ExceptionLoggerForSafePublish = delegate (Exception e)
            {
                Log.LogException(e, "MessagingService Publish");
            };
            MessagingService.Subscribe(delegate (BeforeApplicationCloseMessage m)
            {
                BeforeClose(m);
            });
            MessagingService.Subscribe<ApplicationClosingMessage>(delegate
            {
                ShutdownServices();
            });
            MessagingService.Subscribe<RequestProgramStopMessage>(delegate
            {
                StopProgram();
            });
            MessagingService.Subscribe(delegate (UserChangedMessage m)
            {
                if (m.NewUser != null)
                {
                    Log.WriteLine(EventType.Operation, "User changed: " + m.NewUser);
                }
                User = m.NewUser;
                if (CurrentProgram != null)
                {
                    CurrentProgram.CurrentUser = User;
                }
                if (CurrentProgram != null && !CurrentProgram.IsRunning && CurrentProgram.HasBeenModified && m.NewUser == null && (m.OldUser.Role == UserRoles.Administrator || m.OldUser.Role == UserRoles.Technician))
                {
                    PromptForSave();
                }
                if (CurrentProgram != null && !CurrentProgram.IsRunning && CurrentProgram.HasBeenModified && m.NewUser != null && m.NewUser.Role == UserRoles.CommonUser && m.OldUser != null && (m.OldUser.Role == UserRoles.Administrator || m.OldUser.Role == UserRoles.Technician))
                {
                    PromptForSave();
                }
            });
            MessagingService.Subscribe<ProgramLoadedMessage>(delegate
            {
                WarnOfScheduledAssays();
                Timer.Interval = 30000.0;
                Timer.Elapsed -= Timer_Tick;
                if (Timer.Enabled)
                {
                    Timer.Stop();
                }
                Timer.Elapsed += Timer_Tick;
                Timer.Start();
            });
            MessagingService.Subscribe<ProgramLoadedMessage>(delegate
            {
                Timer.Stop();
                Timer.Interval = 250.0;
                Timer.Start();
            });
            foreach (IService service in Services)
            {
                if (IsServiceEnabled(service))
                {
                    try
                    {
                        service.Intitialize();
                    }
                    catch (Exception exception)
                    {
                        Log.LogException(exception, LanguageManager.Instance.GetLangValue("Initializing Service:") + service.GetType().ToString());
                    }
                }
            }
            foreach (IBioFoundryService service in BioFoundryServices)
            {
                if (IsBioFoundryServiceEnabled(service))
                {
                    try
                    {
                        service.Initialize();
                    }
                    catch (Exception exception2)
                    {
                        Log.LogException(exception2, LanguageManager.Instance.GetLangValue("Initializing Service:") + service.GetType().ToString());
                    }
                }
            }
        }

        private bool IsServiceEnabled(IService service)
        {
            return GlobalConfigurationManager.GetOrDefault(service.GetType().ToString() + ".Enabled", defaultValue: true);
        }

        private bool IsBioFoundryServiceEnabled(IBioFoundryService service)
        {
            return GlobalConfigurationManager.GetOrDefault(service.Name + ".Enabled", defaultValue: true);
        }

        private void ShutdownServices()
        {
            foreach (IService service in Services)
            {
                try
                {
                    if (IsServiceEnabled(service))
                    {
                        service.Dispose();
                    }
                }
                catch (Exception exception)
                {
                    Log.LogException(exception, LanguageManager.Instance.GetLangValue("Shutting down service:") + service.GetType().ToString());
                }
            }
            foreach (IBioFoundryService service in BioFoundryServices)
            {
                try
                {
                    if (IsBioFoundryServiceEnabled(service))
                    {
                        service.Dispose();
                    }
                }
                catch (Exception exception2)
                {
                    Log.LogException(exception2, LanguageManager.Instance.GetLangValue("Shutting down service:") + service.Name);
                }
            }
        }

        private void RegisterViews()
        {
            ViewProvider.RegisterViewBuilder(typeof(Command), delegate (ViewContext context, object obj)
            {
                Command command = obj as Command;
                return context switch
                {
                    ViewContext.Control => command.Name,
                    ViewContext.TreeView => command.Name,
                    ViewContext.Icon => new Image
                    {
                        Width = 64.0,
                        Height = 64.0,
                        Source = new BitmapImage(new Uri(command.ImageLocation, UriKind.RelativeOrAbsolute))
                    },
                    ViewContext.Title => command.Name,
                    ViewContext.Properties => new CommandPropertiesTabControlView(new DefaultCommandPropertiesView(), command),
                    _ => null,
                };
            });
        }

        public static void BringBioFoundryToFront()
        {
            if (Application.Current == null)
            {
                return;
            }
            Application.Current.Dispatcher.Invoke(delegate
            {
                try
                {
                    if ((Application.Current == null || Application.Current.MainWindow == null || Application.Current.MainWindow.ShowInTaskbar) && Application.Current != null && Application.Current.MainWindow != null)
                    {
                        Window mainWindow = Application.Current.MainWindow;
                        if (!mainWindow.IsVisible)
                        {
                            mainWindow.Show();
                        }
                        if (mainWindow.WindowState == WindowState.Minimized)
                        {
                            mainWindow.WindowState = WindowState.Normal;
                        }
                        mainWindow.Activate();
                        mainWindow.Topmost = true;
                        mainWindow.Topmost = false;
                        mainWindow.Focus();
                    }
                }
                catch (Exception exception)
                {
                    Log.LogException(exception, LanguageManager.Instance.GetLangValue("Bring BioFoundry window to front"));
                }
            });
        }

        private void SetWorkflowErrorPropertiesToFalse()
        {
            Engine.CommandsInError.Clear();
            foreach (Procedure procedure in CurrentProgram.Procedures)
            {
                WorkFlow workFlow = procedure.WorkFlow;
                foreach (WorkFlow child in GetChildren(workFlow))
                {
                    child.IsInError = false;
                }
            }
        }

        private IEnumerable<WorkFlow> GetChildren(WorkFlow workFlow)
        {
            List<WorkFlow> list = new List<WorkFlow>();
            foreach (WorkFlow child in workFlow.GetChildren())
            {
                list.Add(child);
                list.AddRange(GetChildren(child));
            }
            return list;
        }

        public void UnsaveIfRunning()
        {
            if (CurrentProgram == null || !CurrentProgram.IsRunning)
            {
                return;
            }
            CurrentProgram.HasBeenModified = true;
            CurrentProgram.PromptForSaveAfterRun = true;
            foreach (Procedure procedure in CurrentProgram.Procedures)
            {
                procedure.HasBeenModified = true;
                procedure.PromptForSaveAfterRun = true;
            }
        }

        public void UpdateAssays()
        {
            RaisePropertyChanged("Assays");
        }

        private IAssayData TestOrSchedule(bool testRunOnly, bool addToScheduleIfItFits, WorkcellProcess selectedWorkcellProcess, DateTime startTime, string categoryCode, bool useBestScheduleFit, Dictionary<string, string> parameters, string runAfter, out TimeSpan needToAdvanceStartTime, List<string> errors)
        {
            needToAdvanceStartTime = TimeSpan.Zero;
            bool flag = false;
            IAssayData result = null;
            List<StartupVariableSetting> list = new List<StartupVariableSetting>();
            lock (_lockScheduleTableAccess)
            {
                try
                {
                    if (parameters != null)
                    {
                        foreach (KeyValuePair<string, string> parameter in parameters)
                        {
                            list.Add(new StartupVariableSetting
                            {
                                VariableName = parameter.Key,
                                Value = parameter.Value
                            });
                        }
                    }
                    PauseCheckAssayStatusesForTimeToRunTimer();
                    if (CurrentProgram.UseJobDataTable)
                    {
                        JobDataTableManager jobDataTableManager = CurrentProgram.ScheduleDataTableManager as JobDataTableManager;
                        JobData jobData = JobData.New(selectedWorkcellProcess, categoryCode);
                        jobData.StartTime = startTime;
                        if (!string.IsNullOrEmpty(runAfter))
                        {
                            jobData.RunAfter = runAfter;
                        }
                        flag = testRunOnly ? CurrentProgram.ScheduleDataTableManager.CanRunAtThisTime(jobData, errors, out needToAdvanceStartTime) : CurrentProgram.ScheduleDataTableManager.CanScheduleAtThisTime(jobData, errors, out needToAdvanceStartTime);
                        if (!testRunOnly && !flag && useBestScheduleFit)
                        {
                            jobData.StartTime = jobData.StartTime.Value + needToAdvanceStartTime;
                            flag = CurrentProgram.ScheduleDataTableManager.CanScheduleAtThisTime(jobData, errors, out needToAdvanceStartTime);
                        }
                        if (flag && addToScheduleIfItFits)
                        {
                            AssayDataRunIdsFromRunButton.Add(jobData.RunId);
                            jobData.Parameters = list;
                            jobDataTableManager.AddToDataTable(jobData);
                            result = jobData;
                            return result;
                        }
                        return result;
                    }
                    AssayDataTableManager assayDataTableManager = CurrentProgram.ScheduleDataTableManager as AssayDataTableManager;
                    AssayData assayData = AssayData.New(selectedWorkcellProcess);
                    assayData.StartTime = startTime;
                    if (!string.IsNullOrEmpty(runAfter))
                    {
                        assayData.RunAfter = runAfter;
                    }
                    assayData.EndTime = assayData.StartTime + TimeSpan.FromMinutes(assayData.Assay.ExecutionTimeMinutes);
                    flag = testRunOnly ? CurrentProgram.ScheduleDataTableManager.CanRunAtThisTime(assayData, errors, out needToAdvanceStartTime) : CurrentProgram.ScheduleDataTableManager.CanScheduleAtThisTime(assayData, errors, out needToAdvanceStartTime);
                    if (!testRunOnly && !flag && useBestScheduleFit)
                    {
                        TimeSpan timeSpan = assayData.EndTime.Value - assayData.StartTime.Value;
                        assayData.StartTime = assayData.StartTime.Value + needToAdvanceStartTime;
                        assayData.EndTime = assayData.StartTime.Value + timeSpan;
                        flag = CurrentProgram.ScheduleDataTableManager.CanScheduleAtThisTime(assayData, errors, out needToAdvanceStartTime);
                    }
                    if (flag && addToScheduleIfItFits)
                    {
                        AssayDataRunIdsFromRunButton.Add(assayData.RunId);
                        assayData.Parameters = list;
                        assayDataTableManager.AddToDataTable(assayData);
                        result = assayData;
                        return result;
                    }
                    return result;
                }
                catch (Exception ex)
                {
                    Trace.WriteLine(ex.Message);
                    return result;
                }
                finally
                {
                    RestartCheckAssayStatusesForTimeToRunTimer();
                }
            }
        }

        public bool TestToSchedule(WorkcellProcess selectedWorkcellProcess, DateTime startTime, string runAfter, out TimeSpan needToAdvanceStartTime, List<string> errors)
        {
            TestOrSchedule(testRunOnly: false, addToScheduleIfItFits: false, selectedWorkcellProcess, startTime, "na", useBestScheduleFit: false, null, runAfter, out needToAdvanceStartTime, errors);
            return needToAdvanceStartTime == TimeSpan.Zero;
        }

        public bool TestToRun(WorkcellProcess selectedWorkcellProcess, string categoryCode, out TimeSpan needToAdvanceStartTime, List<string> errors)
        {
            TestOrSchedule(testRunOnly: true, addToScheduleIfItFits: false, selectedWorkcellProcess, DateTime.Now, categoryCode, useBestScheduleFit: false, null, null, out needToAdvanceStartTime, errors);
            return needToAdvanceStartTime == TimeSpan.Zero;
        }

        public IAssayData ScheduleAtThisTime(WorkcellProcess selectedWorkcellProcess, DateTime startTime, string categoryCode, Dictionary<string, string> parameters, out TimeSpan needToAdvanceStartTime, List<string> errors)
        {
            return TestOrSchedule(testRunOnly: false, addToScheduleIfItFits: true, selectedWorkcellProcess, startTime, categoryCode, useBestScheduleFit: false, parameters, null, out needToAdvanceStartTime, errors);
        }

        public IAssayData ScheduleAtOrAfter(WorkcellProcess selectedWorkcellProcess, DateTime startTime, string runAfter, string categoryCode, Dictionary<string, string> parameters, List<string> errors)
        {
            TimeSpan needToAdvanceStartTime;
            return TestOrSchedule(testRunOnly: false, addToScheduleIfItFits: true, selectedWorkcellProcess, startTime, categoryCode, useBestScheduleFit: true, parameters, runAfter, out needToAdvanceStartTime, errors);
        }

        public IAssayData TryToRunNow(WorkcellProcess selectedWorkcellProcess, string categoryCode, Dictionary<string, string> parameters, List<string> errors)
        {
            TimeSpan needToAdvanceStartTime;
            IAssayData assayData = TestOrSchedule(testRunOnly: true, addToScheduleIfItFits: true, selectedWorkcellProcess, DateTime.Now, categoryCode, useBestScheduleFit: false, parameters, null, out needToAdvanceStartTime, errors);
            if (assayData != null)
            {
                _tryToRunNowConfirmation[assayData.RunId] = DateTime.Now + TimeSpan.FromSeconds(20.0);
            }
            return assayData;
        }
    }
}
