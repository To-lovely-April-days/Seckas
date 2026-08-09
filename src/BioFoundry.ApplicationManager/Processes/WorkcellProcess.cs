using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Scheduling;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using Microsoft.Win32;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Processes
{
    public class WorkcellProcess : Process
    {
        #region 属性字段
        private bool _AllowSimultaneousExecution;
        public bool AllowSimultaneousExecution
        {
            get
            {
                return _AllowSimultaneousExecution;
            }
            set
            {
                if (_AllowSimultaneousExecution != value)
                {
                    _AllowSimultaneousExecution = value;
                    OnPropertyChanged(unsave: true);
                }
            }
        }

        private string _SkipInitializationOfTheseInstruments = string.Empty;
        public string SkipInitializationOfTheseInstruments
        {
            get
            {
                return _SkipInitializationOfTheseInstruments;
            }
            set
            {
                if (_SkipInitializationOfTheseInstruments != value)
                {
                    _SkipInitializationOfTheseInstruments = value;
                    OnPropertyChanged(unsave: true);
                }
            }
        }

        private bool _ShouldSyncEstimatedTimeWithInstrument;
        public bool ShouldSyncEstimatedTimeWithInstrument
        {
            get
            {
                return _ShouldSyncEstimatedTimeWithInstrument;
            }
            set
            {
                if (_ShouldSyncEstimatedTimeWithInstrument != value)
                {
                    _ShouldSyncEstimatedTimeWithInstrument = value;
                    SyncEstimatedTimeWithIntrumentCommands();
                    OnPropertyChanged(unsave: true);
                }
            }
        }

        private string _GoldStandardRunDataExportFileName;
        public string GoldStandardRunDataExportFileName
        {
            get
            {
                return _GoldStandardRunDataExportFileName;
            }
            set
            {
                SetProperty(ref _GoldStandardRunDataExportFileName, value);
            }
        }

        [XmlIgnore]
        public XRelayCommand BrowseForRunDataFile { get; set; }

        public IEnumerable<string> ScriptsComboSelection
        {
            get
            {
                if (base.ProgramManager.CurrentProgram == null || base.ProgramManager.CurrentProgram.Scripts == null)
                {
                    return null;
                }

                List<string> list = new List<string>();
                list.Add("");
                list.AddRange(base.ProgramManager.CurrentProgram.Scripts.Select((Script s) => s.Title));
                return list;
            }
        }

        public int Index { get; set; }

        private bool _EnableDeadlockDetection = true;
        public bool EnableDeadlockDetection
        {
            get
            {
                return _EnableDeadlockDetection;
            }
            set
            {
                if (_EnableDeadlockDetection != value)
                {
                    _EnableDeadlockDetection = value;
                    OnPropertyChanged(unsave: true);
                }
            }
        }

        private bool _EnableDeadlockPrevention = true;
        public bool EnableDeadlockPrevention
        {
            get
            {
                return _EnableDeadlockPrevention;
            }
            set
            {
                if (_EnableDeadlockPrevention != value)
                {
                    _EnableDeadlockPrevention = value;
                    OnPropertyChanged(unsave: true);
                }
            }
        }

        private string _runScriptOnInactivity;
        public string RunScriptOnInactivityTimeout
        {
            get
            {
                return _runScriptOnInactivity;
            }
            set
            {
                SetProperty(ref _runScriptOnInactivity, value);
            }
        }

        [XmlAttribute]
        public string DeadlockTypesSerialString
        {
            get
            {
                if (DeadlockTypes == null || DeadlockTypes.Count == 0)
                {
                    return string.Empty;
                }

                string text = string.Empty;
                foreach (DeadlockBase deadlockType in DeadlockTypes)
                {
                    text = text + deadlockType.Name + ":" + deadlockType.PreventThisDeadlock + ",";
                }

                text.Trim().TrimEnd(",".ToCharArray());
                return text;
            }
            set
            {
                DeadlockTypes = new List<DeadlockBase>();
                foreach (string item in value.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).ToList())
                {
                    List<string> deadlockAndBool = item.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).ToList();
                    if (deadlockAndBool.Count != 2)
                    {
                        continue;
                    }

                    DeadlockBase deadlockBase = DeadlockTypes.Where((DeadlockBase d) => d.Name.ToLower().Trim() == deadlockAndBool[0].ToLower().Trim() || (!string.IsNullOrWhiteSpace(d.PreviousName) && d.PreviousName.ToLower().Trim() == deadlockAndBool[0].ToLower().Trim())).FirstOrDefault();
                    if (deadlockBase != null)
                    {
                        bool result = false;
                        if (bool.TryParse(deadlockAndBool[1], out result))
                        {
                            deadlockBase.PreventThisDeadlock = result;
                            deadlockBase.PropertyChanged += DeadlockType_PropertyChanged;
                        }
                    }
                }
            }
        }

        private List<DeadlockBase> _DeadlockTypes;
        [XmlIgnore]
        public List<DeadlockBase> DeadlockTypes
        {
            get
            {
                if (_DeadlockTypes == null || _DeadlockTypes.Count == 0)
                {
                    IEnumerable<DeadlockBase> instances = BootStrapper.GetInstances<DeadlockBase>();
                    _DeadlockTypes = new List<DeadlockBase>(instances);
                }

                return _DeadlockTypes;
            }
            set
            {
                SetProperty(ref _DeadlockTypes, value);
            }
        }

        private bool _EnableDeadlockResolution = true;
        public bool EnableDeadlockResolution
        {
            get
            {
                return _EnableDeadlockResolution;
            }
            set
            {
                if (_EnableDeadlockResolution != value)
                {
                    _EnableDeadlockResolution = value;
                    OnPropertyChanged(unsave: true);
                }
            }
        }

        [XmlIgnore]
        public XRelayCommand SetDurations { get; private set; }

        [XmlIgnore]
        public XRelayCommand MoveUp { get; private set; }

        [XmlIgnore]
        public XRelayCommand MoveDown { get; private set; }

        [XmlIgnore]
        public int SchedulerChecks { get; set; }

        private ArchiveDataManager _ArchiveDataManager;
        [XmlIgnore]
        public ArchiveDataManager ArchiveDataManager
        {
            get
            {
                if (_ArchiveDataManager == null)
                {
                    _ArchiveDataManager = BootStrapper.GetInstance<ArchiveDataManager>();
                }

                return _ArchiveDataManager;
            }
        }

        private double _DeadlockInactivityTimeoutInSeconds = 60.0;
        public double DeadlockInactivityTimeoutInSeconds
        {
            get
            {
                return _DeadlockInactivityTimeoutInSeconds;
            }
            set
            {
                SetProperty(ref _DeadlockInactivityTimeoutInSeconds, value);
            }
        }

        private ObservableCollection<StartupVariableSetting> _StartupVariableSettings = new ObservableCollection<StartupVariableSetting>();
        public ObservableCollection<StartupVariableSetting> StartupVariableSettings
        {
            get
            {
                return _StartupVariableSettings;
            }
            set
            {
                SetProperty(ref _StartupVariableSettings, value);
            }
        }

        private string _CurrentRunID;
        [XmlIgnore]
        public string CurrentRunID
        {
            get
            {
                return _CurrentRunID;
            }
            set
            {
                SetProperty(ref _CurrentRunID, value);
            }
        }

        private PlateProcess _StartupProcess = PlateProcess.New("Startup");
        public PlateProcess StartupProcess
        {
            get
            {
                return _StartupProcess;
            }
            set
            {
                SetProperty(ref _StartupProcess, value);
            }
        }

        private PlateProcess _ShutdownProcess = PlateProcess.New("Shutdown");
        public PlateProcess ShutdownProcess
        {
            get
            {
                return _ShutdownProcess;
            }
            set
            {
                SetProperty(ref _ShutdownProcess, value);
            }
        }

        private bool _ShowStartupVariableWindow;
        public bool ShowStartupVariableWindow
        {
            get
            {
                return _ShowStartupVariableWindow;
            }
            set
            {
                SetProperty(ref _ShowStartupVariableWindow, value);
            }
        }

        private bool _ShowStartupVariableWindowOnSchedule;
        public bool ShowStartupVariableWindowOnSchedule
        {
            get
            {
                return _ShowStartupVariableWindowOnSchedule;
            }
            set
            {
                SetProperty(ref _ShowStartupVariableWindowOnSchedule, value);
            }
        }

        [XmlIgnore]
        public DateTime StartTime { get; set; }

        private WorkcellProcessRunState _RunState;
        [XmlIgnore]
        public WorkcellProcessRunState RunState
        {
            get
            {
                return _RunState;
            }
            set
            {
                if (_RunState != value)
                {
                    _RunState = value;
                    Log.Trace(base.Name + " Runstate set to " + value);
                }
            }
        }

        private string _OnScheduledScript;
        public string OnScheduledScript
        {
            get
            {
                return _OnScheduledScript;
            }
            set
            {
                SetProperty(ref _OnScheduledScript, value);
            }
        }

        private string _OnCanceledScript;
        public string OnCanceledScript
        {
            get
            {
                return _OnCanceledScript;
            }
            set
            {
                SetProperty(ref _OnCanceledScript, value);
            }
        }

        private ObservableCollection<string> _onScheduledScriptsAndScreens = new ObservableCollection<string>();
        public ObservableCollection<string> OnScheduledScriptsAndScreens
        {
            get
            {
                return _onScheduledScriptsAndScreens;
            }
            set
            {
                SetProperty(ref _onScheduledScriptsAndScreens, value);
            }
        }

        public override object PropertiesView
        {
            get
            {
                return new WorkcellProcessPropertiesView
                {
                    DataContext = this
                };
            }
        } 
        #endregion
         
        public WorkcellProcess()
        {
            base.ExecutionTimeHours = 6.0;
            SchedulerChecks = 0;
            SetDurations = new XRelayCommand(delegate
            {
                ObservableCollection<string> tableNames = ArchiveDataManager.TableNames;
                foreach (WorkcellProcess assay in base.ProgramManager.CurrentProgram.Assays.OrderByDescending((WorkcellProcess a) => a.Name))
                {
                    List<string> list = tableNames.Where((string n) => n.StartsWith(ArchiveDataManager.CleanName(assay.Name))).ToList();
                    foreach (string item in list)
                    {
                        tableNames.Remove(item);
                    }

                    if (assay == this)
                    {
                        List<string> list2 = list.Where((string t) => t.StartsWith(ArchiveDataManager.CleanName(base.Name + " " + StartupProcess.Name))).ToList();
                        if (list2.Any())
                        {
                            SetProcessEstimatedTimes(StartupProcess, list2);
                        }

                        foreach (PlateProcess subProcess in SubProcesses)
                        {
                            list2 = list.Where((string t) => t.StartsWith(ArchiveDataManager.CleanName(base.Name + " " + subProcess.Name))).ToList();
                            if (list2.Any())
                            {
                                SetProcessEstimatedTimes(subProcess, list2);
                            }
                        }

                        list2 = list.Where((string t) => t.StartsWith(ArchiveDataManager.CleanName(base.Name + " " + ShutdownProcess.Name))).ToList();
                        if (list2.Any())
                        {
                            SetProcessEstimatedTimes(ShutdownProcess, list2);
                        }
                    }
                }
            });
            MoveUp = new XRelayCommand(delegate
            {
                if (base.ProgramManager.CurrentProgram.Assays.Contains(this))
                {
                    int num3 = base.ProgramManager.CurrentProgram.Assays.IndexOf(this);
                    if (num3 >= 1)
                    {
                        int num4 = num3 - 1;
                        if (num4 < 0)
                        {
                            num4 = 0;
                        }

                        base.ProgramManager.CurrentProgram.Assays.Move(num3, num4);
                        foreach (WorkcellProcess assay2 in base.ProgramManager.CurrentProgram.Assays)
                        {
                            assay2.Index = base.ProgramManager.CurrentProgram.Assays.IndexOf(assay2);
                        }

                        base.ProgramManager.CurrentProgram.HasBeenModified = true;
                    }
                }
            });
            MoveDown = new XRelayCommand(delegate
            {
                if (base.ProgramManager.CurrentProgram.Assays.Contains(this))
                {
                    int num = base.ProgramManager.CurrentProgram.Assays.IndexOf(this);
                    if (num < base.ProgramManager.CurrentProgram.Assays.Count)
                    {
                        int num2 = num + 1;
                        if (num2 >= base.ProgramManager.CurrentProgram.Assays.Count)
                        {
                            num2 = base.ProgramManager.CurrentProgram.Assays.Count - 1;
                        }

                        base.ProgramManager.CurrentProgram.Assays.Move(num, num2);
                        foreach (WorkcellProcess assay3 in base.ProgramManager.CurrentProgram.Assays)
                        {
                            assay3.Index = base.ProgramManager.CurrentProgram.Assays.IndexOf(assay3);
                        }
                    }
                }
            });
            BrowseForRunDataFile = new XRelayCommand(delegate
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Excel File (*.xlsx)|*.xlsx|All Files (*.*)|*.*"
                };
                ProgramManager instance = BootStrapper.GetInstance<ProgramManager>();
                openFileDialog.InitialDirectory = instance.GlobalConfigurationManager.GetOrDefault("LogFilePath", Program.DefaultUserLogsFolder) + "Run Data\\" + CoerceValidFileName.MakeValid(instance.CurrentProgram.DisplayName);
                bool? flag = openFileDialog.ShowDialog();
                if (flag.HasValue && flag.Value)
                {
                    GoldStandardRunDataExportFileName = openFileDialog.FileName;
                }
            });
            base.ProgramManager.CurrentProgram.Scripts.CollectionChanged += delegate
            {
                OnPropertyChanged("ScriptsComboSelection");
            };
            OnPropertyChanged("ScriptsComboSelection");
        }

        internal override void RenameProcedures(string oldProcessName, string newProcessName)
        {
            base.RenameProcedures(oldProcessName, newProcessName);
        }

        private void SetProcessEstimatedTimes(PlateProcess plateProcess, List<string> tableNames)
        {
            Dictionary<InstrumentProcess, List<TimeSpan>> dictionary = new Dictionary<InstrumentProcess, List<TimeSpan>>();
            foreach (string tableName in tableNames)
            {
                string[] array = (from c in ArchiveDataManager.GetColumnInfo(tableName).ToList()
                                  select ArchiveDataManager.CleanName(c.Name)).ToArray();
                List<string[]> list = ArchiveDataManager.GetAllRows(tableName, array).ToList();
                List<InstrumentProcess> allInstrumentProcesses = plateProcess.GetAllInstrumentProcesses();
                foreach (string[] item2 in list)
                {
                    Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
                    int num = 0;
                    string[] array2 = array;
                    foreach (string key in array2)
                    {
                        dictionary2.Add(key, item2[num]);
                        num++;
                    }

                    foreach (string key2 in dictionary2.Keys)
                    {
                        if (!key2.Trim().EndsWith("Start"))
                        {
                            continue;
                        }

                        InstrumentProcess instrumentProcess = RecoveryHelper.FindProcessFromColumn(key2, allInstrumentProcesses);
                        if (instrumentProcess == null)
                        {
                            continue;
                        }

                        DateTime result = default(DateTime);
                        string text = dictionary2[key2];
                        if (string.IsNullOrWhiteSpace(text) || !DateTime.TryParse(text, out result))
                        {
                            continue;
                        }

                        DateTime result2 = default(DateTime);
                        string text2 = key2.Trim().Substring(0, key2.Length - 5);
                        text2 += "End";
                        string text3 = dictionary2[text2];
                        if (!string.IsNullOrWhiteSpace(text3) && DateTime.TryParse(text3, out result2))
                        {
                            TimeSpan item = result2 - result;
                            if (dictionary.Keys.Contains(instrumentProcess))
                            {
                                dictionary[instrumentProcess].Add(item);
                                continue;
                            }

                            dictionary.Add(instrumentProcess, new List<TimeSpan> { item });
                        }
                    }
                }
            }

            foreach (InstrumentProcess key3 in dictionary.Keys)
            {
                List<TimeSpan> list2 = dictionary[key3];
                if (!list2.Any())
                {
                    continue;
                }

                TimeSpan timeSpan = default(TimeSpan);
                foreach (TimeSpan item3 in list2)
                {
                    timeSpan += item3;
                }

                double num2 = timeSpan.TotalSeconds / (double)list2.Count;
                key3.ExecutionTimeSeconds = num2 - (key3.RobotPutTimeInSeconds + key3.RobotGetTimeInSeconds);
            }
        }

        private void DeadlockType_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "PreventThisDeadlock")
            {
                Unsave();
            }
        }

        public override void Delete(bool confirm)
        {
            if (MessageBox.Show("Are you sure you want to delete '" + base.Name + "'?", "Delete Workcell?", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                base.Delete(confirm);
                DeletionHelper.DeleteWorkcellProcessTables(this);
                base.ProgramManager.CurrentProgram.Assays.Remove(this);
                DeletionHelper.DeleteWorkcellProcessFile(this);
                base.ProgramManager.CurrentProgram.HasBeenModified = true;
            }
        }

        public override Process Clone(bool isMove)
        {
            WorkcellProcess workcellProcess = new WorkcellProcess
            {
                Name = base.Name,
                ImageSource = base.ImageSource
            };
            foreach (Process subProcess in SubProcesses)
            {
                workcellProcess.SubProcesses.Add(subProcess.Clone(isMove));
            }

            workcellProcess.StartupProcess = StartupProcess.Clone(isMove) as PlateProcess;
            workcellProcess.ShutdownProcess = ShutdownProcess.Clone(isMove) as PlateProcess;
            workcellProcess.StartupVariableSettings = new ObservableCollection<StartupVariableSetting>(StartupVariableSettings.Select((StartupVariableSetting s) => s.Clone()));
            workcellProcess.ShowStartupVariableWindow = ShowStartupVariableWindow;
            workcellProcess.ShowStartupVariableWindowOnSchedule = ShowStartupVariableWindowOnSchedule;
            workcellProcess.OnScheduledScript = OnScheduledScript;
            workcellProcess.OnCanceledScript = OnCanceledScript;
            workcellProcess.StartupProcess.Parent = workcellProcess;
            workcellProcess.ShutdownProcess.Parent = workcellProcess;
            workcellProcess.AgeBy = base.AgeBy;
            workcellProcess.AgePriority = base.AgePriority;
            workcellProcess.Priority = base.Priority;
            return workcellProcess;
        }

        public void NewPlateProcess()
        {
            PlateProcess plateProcess = PlateProcess.New("Plate");
            if (SubProcesses.Count == 1 && SubProcesses[0].Name == "Source")
            {
                plateProcess.Name = "Destination";
            }

            if (SubProcesses.Count == 1 && SubProcesses[0].Name == "Source Plate")
            {
                plateProcess.Name = "Destination Plate";
            }

            if (SubProcesses.Count == 1 && SubProcesses[0].Name == "source")
            {
                plateProcess.Name = "destination";
            }

            if (SubProcesses.Count == 1 && SubProcesses[0].Name == "source plate")
            {
                plateProcess.Name = "destination Plate";
            }

            int num = 2;
            while (SubProcesses.Any((Process p) => p.Name == plateProcess.Name))
            {
                plateProcess.Name = "Plate " + num;
                num++;
            }

            plateProcess.SubProcesses.Add(new EmptyProcess());
            SubProcesses.Add(plateProcess);
        }

        public static WorkcellProcess Create(string name, Program program)
        {
            WorkcellProcess workcellProcess = new WorkcellProcess();
            workcellProcess.Name = name;
            workcellProcess.Index = ((program.Assays.Count <= 0) ? 1 : (program.Assays.Max((WorkcellProcess p) => p.Index) + 1));
            program.Assays.Add(workcellProcess);
            workcellProcess.NewPlateProcess();
            workcellProcess.StartupProcess.Parent = workcellProcess;
            workcellProcess.ShutdownProcess.Parent = workcellProcess;
            return workcellProcess;
        }

        public static WorkcellProcess Load(string name, Program program)
        {
            foreach (Instrument instrument in program.Instruments)
            {
                Log.Trace("loading " + instrument.InstanceName);
            }

            IEnumerable<Type> knownTypes = from p in program.Instruments.Where((Instrument i) => i.Processes != null).SelectMany((Instrument i) => i.Processes)
                                           select p.GetType();
            WorkcellProcess workcellProcess = Serializer.ExplicitlyDeserializeFromXmlFileCacheByTypes<WorkcellProcess>(name, knownTypes);
            foreach (Process subProcess in workcellProcess.SubProcesses)
            {
                subProcess.Parent = workcellProcess;
            }

            workcellProcess.StartupProcess.Parent = workcellProcess;
            workcellProcess.ShutdownProcess.Parent = workcellProcess;
            return workcellProcess;
        }

        public void Save(string folder, Program program)
        {
            string text = folder + base.Name + program.AssayExtension;
            try
            {
                List<Type> list = (from p in program.Instruments.Where((Instrument i) => i.Processes != null).SelectMany((Instrument i) => i.Processes)
                                   select p.GetType()).ToList();
                list.Concat(new Type[6]
                {
                    typeof(ConfigureContentsProcess),
                    typeof(GetFromHotelProcess),
                    typeof(GetFromStackProcess),
                    typeof(PutInHotelProcess),
                    typeof(PutInStackProcess),
                    typeof(IncubateProcess)
                });
                Serializer.ExplicitlySerializeToXmlFileCacheByTypes(text, this, list);
            }
            catch (Exception ex)
            {
                UserInteraction.ShowMessageBox(LanguageManager.Instance.GetLangValue("Could not save workcell process:") + text + " - " + ex.Message + ((ex.InnerException != null) ? (" - " + ex.InnerException.Message) : ""));
            }
        }

        public List<InstrumentProcess> GetAllInstrumentSubProcesses()
        {
            List<InstrumentProcess> list = new List<InstrumentProcess>();
            foreach (Process subProcess in SubProcesses)
            {
                foreach (Process subProcess2 in subProcess.SubProcesses)
                {
                    if (subProcess2 is PoolProcess)
                    {
                        foreach (Process subProcess3 in subProcess2.SubProcesses)
                        {
                            if (subProcess3 is InstrumentProcess)
                            {
                                list.Add(subProcess3 as InstrumentProcess);
                            }
                        }
                    }
                    else if (subProcess2 is InstrumentProcess)
                    {
                        list.Add(subProcess2 as InstrumentProcess);
                    }
                }
            }

            return list;
        }

        public List<Process> GetAllSubProcesses()
        {
            List<Process> list = new List<Process>();
            GetSubProcessesOfPlateProcess(StartupProcess, list);
            foreach (PlateProcess subProcess in SubProcesses)
            {
                GetSubProcessesOfPlateProcess(subProcess, list);
            }

            GetSubProcessesOfPlateProcess(ShutdownProcess, list);
            return list;
        }

        private void GetSubProcessesOfPlateProcess(PlateProcess plateProcess, List<Process> processes)
        {
            foreach (Process subProcess in plateProcess.SubProcesses)
            {
                if (subProcess is PoolProcess)
                {
                    foreach (Process subProcess2 in subProcess.SubProcesses)
                    {
                        if (!(subProcess2 is EmptyProcess))
                        {
                            processes.Add(subProcess2);
                        }
                    }
                }
                else if (!(subProcess is EmptyProcess))
                {
                    processes.Add(subProcess);
                }
            }
        }

        public void IncrementState()
        {
            Log.Trace("Incrementing state on " + base.Name);
            if (RunState == WorkcellProcessRunState.Startup)
            {
                RunState = WorkcellProcessRunState.PlateProcesses;
            }
            else if (RunState == WorkcellProcessRunState.PlateProcesses)
            {
                RunState = WorkcellProcessRunState.Shutdown;
            }
            else if (RunState == WorkcellProcessRunState.Shutdown)
            {
                base.ProgramManager.CurrentProgram.ScheduleDataTableManager.SetStatus(this, AssayStatus.Complete);
            }

            base.ProgramManager.CurrentProgram.ScheduleDataTableManager.SetStateInDataTable(this, RunState);
        }

        public override void UpdateProgram(Program program)
        {
            if (!program.AutoGenerateProcesses)
            {
                return;
            }

            OnBeginProgramUpdate(program);
            try
            {
                StartupProcess.UpdateProgram(program);
            }
            catch (Exception ex)
            {
                throw new Exception(LanguageManager.Instance.GetLangValue("Error compiling startup process:") + ex.Message, ex);
            }

            foreach (Process subProcess in SubProcesses)
            {
                try
                {
                    subProcess.UpdateProgram(program);
                }
                catch (Exception ex2)
                {
                    throw new Exception(LanguageManager.Instance.GetLangValue("Error compiling sub process:") + subProcess.Name + " - " + ex2.Message, ex2);
                }
            }

            try
            {
                ShutdownProcess.UpdateProgram(program);
            }
            catch (Exception ex3)
            {
                throw new Exception(LanguageManager.Instance.GetLangValue("Error compiling shutdown process:") + ex3.Message, ex3);
            }

            OnEndProgramUpdate(program);
        }

        public override void OnBeginProgramUpdate(Program program)
        {
        }

        public override void Initialize(RunType runType)
        {
            base.Initialize(runType);
            if (runType == RunType.NewStart)
            {
                StartTime = DateTime.Now;
            }
            else if (StartTime == default(DateTime))
            {
                StartTime = Clock.Get().Now;
            }

            StartupProcess.Initialize(runType);
            ShutdownProcess.Initialize(runType);
        }

        public override bool Finished()
        {
            bool result = true;
            if (!StartupProcess.Finished())
            {
                result = false;
            }

            if (!ShutdownProcess.Finished())
            {
                result = false;
            }

            foreach (Process subProcess in SubProcesses)
            {
                if (!subProcess.Finished())
                {
                    result = false;
                }
            }

            return result;
        }

        public static string EncodeKeyValuePairs(Dictionary<string, string> keyValues)
        {
            return string.Join("|", keyValues.Select((KeyValuePair<string, string> s) => s.Key + "=" + s.Value)).Replace(",", "<comma>").Replace("'", "<ap>");
        }

        public static Dictionary<string, string> DecodeKeyValues(string text)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(text))
            {
                foreach (string[] item in from p in text.Split('|')
                                          select p.Split('='))
                {
                    string key = item[0].Replace("<comma>", ",").Replace("<ap>", "'");
                    string value = item[1].Replace("<comma>", ",").Replace("<ap>", "'");
                    dictionary.Add(key, value);
                }

                return dictionary;
            }

            return dictionary;
        }

        public void Cancel(string runId)
        {
            OnCanceled(runId);
        }

        protected virtual void OnCanceled(string runId)
        {
            string scriptTitle = OnCanceledScript;
            if (string.IsNullOrEmpty(scriptTitle))
            {
                return;
            }
            
            Script script = base.ProgramManager.CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Title == scriptTitle);
            if (script == null)
            {
                MessageBox.Show("Could not find script to run on canceled titled " + scriptTitle);
                return;
            }

            Parameters parameters = new Parameters();
            parameters.Variables = new ObservableCollection<VariableBase>();
            foreach (StartupVariableSetting startupVariableSetting2 in StartupVariableSettings)
            {
                parameters.Variables.Add(new StringVariable(startupVariableSetting2.VariableName)
                {
                    BaseValue = startupVariableSetting2.Value
                });
            }

            parameters.Variables.Add(new StringVariable("Workcell Process Run ID")
            {
                BaseValue = runId
            });
            if (BootStrapCache.ProgramManager.CurrentProgram.RuntimeInfo == null)
            {
                BootStrapCache.ProgramManager.CurrentProgram.RuntimeInfo = new RuntimeInfo();
            }

            RuntimeInfo runtimeInfo = BootStrapCache.ProgramManager.CurrentProgram.RuntimeInfo;
            script.Run(parameters, runtimeInfo);
            foreach (VariableBase variable in parameters.Variables)
            {
                StartupVariableSetting startupVariableSetting = StartupVariableSettings.FirstOrDefault((StartupVariableSetting v) => v.VariableName == variable.Name);
                if (startupVariableSetting != null)
                {
                    startupVariableSetting.Value = variable.BaseValue;
                }
            }
        }

        public override void SyncEstimatedTimeWithIntrumentCommands()
        {
            if (!ShouldSyncEstimatedTimeWithInstrument)
            {
                return;
            }

            foreach (PlateProcess subProcess in SubProcesses)
            {
                subProcess.SyncEstimatedTimeWithIntrumentCommands();
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName="", bool unsave=false)
        {
            if (unsave)
            {
                Unsave();
            }

            RaisePropertyChanged(propertyName);
        }

        public override void OnLoaded()
        {
            base.OnLoaded();
            StartupProcess.OnLoaded();
            ShutdownProcess.OnLoaded();
        }
    }
}
