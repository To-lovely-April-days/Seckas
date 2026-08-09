using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Security;
using BioFoundry.ApplicationManager.Utilities.AssayDataExtensions;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public class AssayData : BindableBase, IAssayData
    {
        public const string AssayTableName = "Schedule";

        public const string VariableTableNameEnd = "_Variables";

        public const string WorkcellProcessNameHeader = "Name";

        public const string StartTimeHeader = "StartTime";

        public const string EndTimeHeader = "EndTime";

        private WorkcellProcess AssayPrivate;

        private string NotesPrivate;

        private string RunIdPrivate;

        private string RunAfterPrivate;

        private string ScheduledByPrivate;

        private string _parameters;

        private DateTime? EndTimePrivate;

        private DateTime? StartTimePrivate;

        private double PriorityPrivate = 5.0;

        private string _output;

        private AssayStatus StatusPrivate;

        private WorkcellProcessRunMode RunModePrivate;

        private RuntimeDataManager RuntimeDataManagerPrivate;

        private static RuntimeDataManager RuntimeDataManagerStaticPrivate;

        public static string[] Headers = new string[13]
        {
            "Name", "Status", "RunState", "RunId", "ScheduledBy", "StartTime", "Priority", "Notes", "RunMode", "RunAfter",
            "RunParameters", "Output", "EndTime"
        };

        public static string[] VariableTableHeaders = new string[2] { "Name", "Value" };

        private bool _isChanged;

        public IList<string> _changed = new List<string>();

        public WorkcellProcess Assay
        {
            get
            {
                return AssayPrivate;
            }
            set
            {
                if (AssayPrivate != value)
                {
                    AssayPrivate = value;
                    OnPropertyChanged("Assay");
                    StartTime = Clock.Get().Now;
                    EndTime = StartTime.Value + TimeSpan.FromSeconds(AssayPrivate.ExecutionTimeSeconds);
                }
            }
        }

        public string Notes
        {
            get
            {
                return NotesPrivate;
            }
            set
            {
                if (NotesPrivate != value)
                {
                    NotesPrivate = value;
                    OnPropertyChanged("Notes");
                }
            }
        }

        public string RunId
        {
            get
            {
                return RunIdPrivate;
            }
            set
            {
                if (RunIdPrivate != value)
                {
                    RunIdPrivate = value;
                    OnPropertyChanged("RunId");
                }
            }
        }

        public string RunAfter
        {
            get
            {
                return RunAfterPrivate;
            }
            set
            {
                if (RunAfterPrivate != value)
                {
                    RunAfterPrivate = value;
                    OnPropertyChanged("RunAfter");
                }
            }
        }

        public string ScheduledBy
        {
            get
            {
                return ScheduledByPrivate;
            }
            set
            {
                if (ScheduledByPrivate != value)
                {
                    ScheduledByPrivate = value;
                    OnPropertyChanged("ScheduledBy");
                }
            }
        }

        public IEnumerable<StartupVariableSetting> Parameters
        {
            get
            {
                List<StartupVariableSetting> list = new List<StartupVariableSetting>();
                if (!string.IsNullOrWhiteSpace(_parameters))
                {
                    foreach (string[] item2 in from p in _parameters.Split('|')
                                               select p.Split('='))
                    {
                        StartupVariableSetting item = new StartupVariableSetting
                        {
                            VariableName = item2[0].Replace("<comma>", ",").Replace("<ap>", "'"),
                            Value = item2[1].Replace("<comma>", ",").Replace("<ap>", "'")
                        };
                        list.Add(item);
                    }
                    return list;
                }
                return list;
            }
            set
            {
                string text = string.Join("|", value.Select((StartupVariableSetting s) => s.VariableName + "=" + s.Value));
                _parameters = text.Replace(",", "<comma>").Replace("'", "<ap>");
                OnPropertyChanged("RunParameters");
                OnPropertyChanged("Parameters");
            }
        }

        public DateTime? EndTime
        {
            get
            {
                return EndTimePrivate;
            }
            set
            {
                if (EndTimePrivate != value)
                {
                    EndTimePrivate = value;
                    OnPropertyChanged("EndTime");
                }
            }
        }

        public WorkcellProcessRunState RunState => Assay.RunState;

        public DateTime? StartTime
        {
            get
            {
                return StartTimePrivate;
            }
            set
            {
                if (StartTimePrivate != value)
                {
                    StartTimePrivate = value;
                    OnPropertyChanged("StartTime");
                }
            }
        }

        public double Priority
        {
            get
            {
                return PriorityPrivate;
            }
            set
            {
            }
        }

        public string Output
        {
            get
            {
                return _output;
            }
            set
            {
                if (_output != value)
                {
                    _output = value;
                    OnPropertyChanged("Output");
                }
            }
        }

        public AssayStatus Status
        {
            get
            {
                return StatusPrivate;
            }
            set
            {
                if (StatusPrivate != value)
                {
                    StatusPrivate = value;
                    OnPropertyChanged("Status");
                }
            }
        }

        public WorkcellProcessRunMode RunMode
        {
            get
            {
                return RunModePrivate;
            }
            set
            {
                if (RunModePrivate != value)
                {
                    RunModePrivate = value;
                    OnPropertyChanged("RunMode");
                }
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

        private static RuntimeDataManager RuntimeDataManagerStatic
        {
            get
            {
                if (RuntimeDataManagerStaticPrivate == null)
                {
                    RuntimeDataManagerStaticPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                }
                return RuntimeDataManagerStaticPrivate;
            }
        }

        public XRelayCommand ShowRunDurationCalculator { get; set; }

        public static Func<IAssayData, double> EstimedRunDurationInMinutesProvider { get; set; }

        public string AssayName => Assay.Name;

        public string StatusString => Status.ToString();

        public TimeSpan Duration
        {
            get
            {
                if (!EndTime.HasValue || !StartTime.HasValue)
                {
                    return TimeSpan.Zero;
                }
                return EndTime.Value - StartTime.Value;
            }
            set
            {
                EndTime = StartTime.Value + value;
            }
        }

        public bool IsChanged
        {
            get
            {
                return _isChanged;
            }
            set
            {
                _isChanged = value;
                if (!_isChanged)
                {
                    _changed.Clear();
                }
            }
        }

        public Dictionary<string, string> Changed => (from v in GetCurrentValues()
                                                      where _changed.Contains(v.Key)
                                                      select v).ToDictionary((KeyValuePair<string, string> i) => i.Key, (KeyValuePair<string, string> i) => i.Value);

        public string GetParametersAsString()
        {
            return _parameters;
        }

        public static AssayData Parse(string[] data)
        {
            if (data.Length != Headers.Length)
            {
                throw new InvalidOperationException("Assay data length is invalid.");
            }
            WorkcellProcess workcellProcess = BootStrapper.GetInstance<ProgramManager>().CurrentProgram.Assays.FirstOrDefault((WorkcellProcess a) => a.Name == data[0]);
            if (workcellProcess == null)
            {
                throw new InvalidOperationException("Could not find assay named: " + data[0]);
            }
            AssayData assayData = new AssayData();
            assayData.Assay = workcellProcess;
            assayData.Status = (AssayStatus)Enum.Parse(typeof(AssayStatus), data[1]);
            assayData.RunId = data.GetRowRunId();
            assayData.ScheduledBy = data[4];
            string rowStartTime = data.GetRowStartTime();
            assayData.StartTime = (string.IsNullOrWhiteSpace(rowStartTime) ? Clock.Get().Now : DateTime.ParseExact(rowStartTime, Clock.Get().DateTimeFormat, null));
            assayData.Priority = (string.IsNullOrEmpty(data[6]) ? 0.0 : double.Parse(data[6]));
            assayData.Notes = data[7];
            assayData.RunMode = (WorkcellProcessRunMode)Enum.Parse(typeof(WorkcellProcessRunMode), data[8]);
            assayData.RunAfter = data[9];
            assayData._parameters = data[10];
            assayData.Output = data[11];
            string rowEndTime = data.GetRowEndTime();
            assayData.EndTime = (string.IsNullOrWhiteSpace(rowEndTime) ? (assayData.StartTime.Value + TimeSpan.FromSeconds(assayData.Assay.ExecutionTimeSeconds)) : DateTime.ParseExact(rowEndTime, Clock.Get().DateTimeFormat, null));
            if (assayData.EndTime <= assayData.StartTime)
            {
                assayData.EndTime = assayData.StartTime + TimeSpan.FromHours(1.0);
            }
            return assayData;
        }

        protected AssayData()
        {
            ShowRunDurationCalculator = new XRelayCommand(delegate
            {
                Assay.ExecutionTimeMinutes = ((EstimedRunDurationInMinutesProvider == null) ? 60.0 : EstimedRunDurationInMinutesProvider(this));
            });
        }

        public static AssayData New(WorkcellProcess assay)
        {
            AssayData obj = new AssayData
            {
                Assay = assay,
                Priority = 5.0
            };
            obj.RunId = GenerateRunId(obj.Assay.Name);
            obj.ScheduledBy = BootStrapper.GetInstance<ISecurityManager>().CurrentUser.Name;
            obj.StartTime = Clock.Get().Now;
            obj.EndTime = obj.StartTime + TimeSpan.FromMinutes(Math.Max(assay.ExecutionTimeMinutes, 10.0));
            obj.RunAfter = string.Empty;
            obj.Parameters = assay.StartupVariableSettings;
            obj.Status = AssayStatus.Scheduled;
            return obj;
        }

        public static string GenerateRunId(string assayName)
        {
            ProgramManager instance = BootStrapper.GetInstance<ProgramManager>();
            if (instance.RunIdProvider != null)
            {
                string id = instance.RunIdProvider();
                if (!(from r in RuntimeDataManagerStatic.GetAllRows("Schedule", new string[1] { "RunId" })
                      select r[0]).Any((string r) => r == id))
                {
                    return id;
                }
            }
            int maxRunIdIndexFromScheduleTable = GetMaxRunIdIndexFromScheduleTable(assayName);
            int num = instance.CurrentProgram.LocalConfigurationManager.GetOrDefault("RunIdIndex", 1);
            if (!instance.CurrentProgram.LocalConfigurationManager.ContainsKey("RunIdIndex"))
            {
                instance.CurrentProgram.LocalConfigurationManager.Create("RunIdIndex", num);
            }
            instance.CurrentProgram.LocalConfigurationManager.Set("RunIdIndex", num + 1);
            if (num < maxRunIdIndexFromScheduleTable)
            {
                num = maxRunIdIndexFromScheduleTable;
            }
            return assayName + " " + num;
        }

        private string GenerateUniqueRunId()
        {
            return Clock.Get().Now.ToString("YYMMDDHHmmss");
        }

        public override string ToString()
        {
            return Assay.Name + " (" + RunId + ")";
        }

        private static int GetMaxRunIdIndexFromScheduleTable(string assayName)
        {
            try
            {
                List<string> list = (from x in RuntimeDataManagerStatic.GetAllRows("Schedule", new string[1] { "RunId" })
                                     where x[0].StartsWith(assayName + " ")
                                     select x[0]).Distinct().ToList();
                if (list != null && list.Any())
                {
                    List<int> indexes = new List<int>();
                    list.ForEach(delegate (string x)
                    {
                        int item = int.Parse(x.Split(" ".ToCharArray()).Last());
                        if (!indexes.Contains(item))
                        {
                            indexes.Add(item);
                        }
                    });
                    return indexes.Max() + 1;
                }
            }
            catch (Exception exception)
            {
                Log.LogException(exception, LanguageManager.Instance.GetLangValue("Getting max RunId from Schedule table."));
            }
            return 1;
        }

        public Dictionary<string, string> GetCurrentValues()
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            IList<string> list = new List<string>
            {
                Assay.Name,
                Status.ToString(),
                RunState.ToString(),
                RunId.ToString(),
                ScheduledBy,
                StartTime.Value.ToString(Clock.Get().DateTimeFormat),
                Priority.ToString(),
                Notes,
                RunMode.ToString(),
                RunAfter,
                _parameters,
                "",
                EndTime.Value.ToString(Clock.Get().DateTimeFormat)
            };
            if (list.Count != Headers.Length)
            {
                throw new InvalidOperationException("AssayData headers and values must be the same length.");
            }
            for (int i = 0; i < Headers.Length; i++)
            {
                dictionary.Add(Headers[i], list[i]);
            }
            return dictionary;
        }

        protected  void OnPropertyChanged(string propertyName)
        {
            if (Headers.Contains(propertyName) && propertyName != "RunId")
            {
                IsChanged = true;
                _changed.Add(propertyName);
            }
            base.RaisePropertyChanged(propertyName);
        }
    }
}
