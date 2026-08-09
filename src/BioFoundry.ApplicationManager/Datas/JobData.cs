using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.Base.Common;
using Newtonsoft.Json;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO.Compression;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Mvvm;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Utilities;

namespace BioFoundry.ApplicationManager.Datas
{
    public class JobData : BindableBase, IAssayData
    {
        internal class BlobClass<T> where T : ScheduledEventsInfo
        {
            public List<T> List { get; set; } = new List<T>();


            public int CycleNumber { get; set; }
        }

        public const string ScheduledFromRunButton = "RB";

        public const string ScheduledFromScript = "SS";

        public const string ScheduledFromUnknown = "UK";

        public const string TableName = "Job_Schedule";

        public const string VariableTableNameEnd = "_Variables";

        public const string WorkcellProcessNameHeader = "WorkcellProcess";

        public const string MetadataHeader = "Metadata";

        public const string ParametersHeader = "RunParameters";

        public const string DurationHeader = "Duration";

        public const string NotesHeader = "Notes";

        public const string CreationDateHeader = "CreationDate";

        public const string StartTimeHeader = "StartTime";

        private ProgramManager _programManager;

        private WorkcellProcess _assay;

        private MetadataJson _metadataJson;

        private bool _isChanged;

        public IList<string> _changed = new List<string>();

        public static string[] Headers = new string[20]
        {
            "RunId", "ParentId", "WorkcellProcess", "ScheduledBy", "StartTime", "Duration", "Status", "Priority", "Notes", "RunParameters",
            "Output", "Metadata", "Category", "JobPhase", "RunMode", "CreationDate", "Validation", "Version", "RunAfter", "RunState"
        };

        public static string[] VariableTableHeaders = new string[2] { "Name", "Value" };

        private string _runId;

        private string _workcellProcess;

        private string _scheduledBy;

        private bool InStartTime;

        private DateTime? _startTime;

        private TimeSpan _duration;

        private AssayStatus _status;

        private double _priority = 5.0;

        private string _notes;

        private string _runAfter;

        public const string ApostropheSubst = "AP_OST_ROPHE";

        private string _parameters;

        private string _output;

        private string _version;

        private string _metadata;

        private string _parentId;

        private string _category;

        private string _jobPhase;

        private string _validation;

        private WorkcellProcessRunMode _runMode;

        private DateTime? _creationDate;

        private DateTime _startTimeDay;

        private TimeSpan _startTimeOfDay;

        private static ObservableCollection<AssayStatus> _assayStatuses = new ObservableCollection<AssayStatus>
        {
            AssayStatus.Canceled,
            AssayStatus.Complete,
            AssayStatus.Postponed,
            AssayStatus.Running,
            AssayStatus.Scheduled,
            AssayStatus.Suspended
        };

        private ProgramManager ProgramManager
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

        public WorkcellProcess Assay
        {
            get
            {
                if (_assay == null && !string.IsNullOrEmpty(WorkcellProcess))
                {
                    _assay = ProgramManager.CurrentProgram.Assays.FirstOrDefault((WorkcellProcess a) => WorkcellProcess == a.Name);
                }
                return _assay;
            }
            set
            {
                _assay = value;
                WorkcellProcess = _assay.Name;
            }
        }

        public WorkcellProcessRunState RunState => Assay.RunState;

        private MetadataJson MetadataJson
        {
            get
            {
                if (_metadataJson == null)
                {
                    try
                    {
                        _metadataJson = (string.IsNullOrEmpty(Metadata) ? null : JsonConvert.DeserializeObject<MetadataJson>(Metadata.Replace("AP_OST_ROPHE", "'")));
                    }
                    catch (Exception)
                    {
                        _metadataJson = null;
                    }
                    if (_metadataJson == null)
                    {
                        _metadataJson = new MetadataJson();
                    }
                }
                return _metadataJson;
            }
        }

        public string ColorCode
        {
            get
            {
                return MetadataJson.ColorCode;
            }
            set
            {
                MetadataJson.ColorCode = value;
                UpdateMetadataJson();
            }
        }

        public string UserLabel
        {
            get
            {
                return MetadataJson.UserLabel;
            }
            set
            {
                MetadataJson.UserLabel = value;
                UpdateMetadataJson();
            }
        }

        public string ValidationHash
        {
            get
            {
                return MetadataJson.ValidationHash;
            }
            set
            {
                MetadataJson.ValidationHash = value;
                UpdateMetadataJson();
            }
        }

        public string JsonBlob
        {
            get
            {
                return MetadataJson.JsonBlob;
            }
            set
            {
                MetadataJson.JsonBlob = value;
                UpdateMetadataJson();
            }
        }

        public bool IsJsonBlobCompressed
        {
            get
            {
                return MetadataJson.IsJsonBlobCompressed;
            }
            set
            {
                MetadataJson.IsJsonBlobCompressed = value;
                UpdateMetadataJson();
            }
        }

        public string PrimaryPlateProcessName
        {
            get
            {
                return MetadataJson.PrimaryPlateProcessName;
            }
            set
            {
                MetadataJson.PrimaryPlateProcessName = value;
                UpdateMetadataJson();
            }
        }

        public string AssayName => WorkcellProcess;

        public string StatusString => Status.ToString();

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

        public string RunId
        {
            get
            {
                return _runId;
            }
            set
            {
                if (_runId != value)
                {
                    _runId = value;
                }
            }
        }

        public string WorkcellProcess
        {
            get
            {
                return _workcellProcess;
            }
            set
            {
                if (_workcellProcess != value)
                {
                    _workcellProcess = value;
                    OnPropertyChanged("WorkcellProcess");
                }
            }
        }

        public string ScheduledBy
        {
            get
            {
                return _scheduledBy;
            }
            set
            {
                if (_scheduledBy != value)
                {
                    _scheduledBy = value;
                    OnPropertyChanged("ScheduledBy");
                }
            }
        }

        public DateTime? StartTime
        {
            get
            {
                return _startTime = _startTimeDay + _startTimeOfDay;
            }
            set
            {
                if (_startTime != value)
                {
                    InStartTime = true;
                    StartTimeDay = value.Value.Date;
                    StartTimeOfDay = value.Value - StartTimeDay;
                    _startTime = _startTimeDay + _startTimeOfDay;
                    OnPropertyChanged("StartTime");
                    InStartTime = false;
                    EndTime = StartTime.Value + Duration;
                }
            }
        }

        public DateTime? EndTime
        {
            get
            {
                return StartTime + Duration;
            }
            set
            {
                Duration = value.Value - StartTime.Value;
            }
        }

        public TimeSpan Duration
        {
            get
            {
                return _duration;
            }
            set
            {
                if (_duration != value)
                {
                    _duration = value;
                    OnPropertyChanged("Duration");
                }
            }
        }

        public AssayStatus Status
        {
            get
            {
                return _status;
            }
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged("Status");
                }
            }
        }

        public double Priority
        {
            get
            {
                return _priority;
            }
            set
            {
            }
        }

        public string Notes
        {
            get
            {
                return _notes;
            }
            set
            {
                if (_notes != value)
                {
                    _notes = value;
                    OnPropertyChanged("Notes");
                }
            }
        }

        public string RunAfter
        {
            get
            {
                return _runAfter;
            }
            set
            {
                if (_runAfter != value)
                {
                    _runAfter = value;
                    OnPropertyChanged("RunAfter");
                }
            }
        }

        public IEnumerable<StartupVariableSetting> Parameters
        {
            get
            {
                IEnumerable<StartupVariableSetting> enumerable = JsonConvert.DeserializeObject<IEnumerable<StartupVariableSetting>>(_parameters);
                foreach (StartupVariableSetting item in enumerable)
                {
                    item.VariableName = item.VariableName.Replace("AP_OST_ROPHE", "'");
                    item.Value = item.Value.Replace("AP_OST_ROPHE", "'");
                }
                return enumerable;
            }
            set
            {
                foreach (StartupVariableSetting item in value)
                {
                    item.VariableName = item.VariableName.Replace("'", "AP_OST_ROPHE");
                    item.Value = item.Value.Replace("'", "AP_OST_ROPHE");
                }
                _parameters = JsonConvert.SerializeObject(value);
                OnPropertyChanged("RunParameters");
                OnPropertyChanged("Parameters");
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

        public string Version
        {
            get
            {
                return _version;
            }
            set
            {
                if (_version != value)
                {
                    _version = value;
                    OnPropertyChanged("Version");
                }
            }
        }

        public string Metadata
        {
            get
            {
                return _metadata;
            }
            set
            {
                if (_metadata != value)
                {
                    _metadata = value;
                    OnPropertyChanged("Metadata");
                    _metadataJson = null;
                }
            }
        }

        public string ParentId
        {
            get
            {
                return _parentId;
            }
            set
            {
                if (_parentId != value)
                {
                    _parentId = value;
                    OnPropertyChanged("ParentId");
                }
            }
        }

        public string Category
        {
            get
            {
                return _category;
            }
            set
            {
                if (_category != value)
                {
                    _category = value;
                    OnPropertyChanged("Category");
                }
            }
        }

        public string JobPhase
        {
            get
            {
                return _jobPhase;
            }
            set
            {
                if (_jobPhase != value)
                {
                    _jobPhase = value;
                    OnPropertyChanged("JobPhase");
                }
            }
        }

        public string Validation
        {
            get
            {
                return _validation;
            }
            set
            {
                if (_validation != value)
                {
                    _validation = value;
                    OnPropertyChanged("Validation");
                }
            }
        }

        public WorkcellProcessRunMode RunMode
        {
            get
            {
                return _runMode;
            }
            set
            {
                if (_runMode != value)
                {
                    _runMode = value;
                    OnPropertyChanged("RunMode");
                }
            }
        }

        public DateTime? CreationDate
        {
            get
            {
                return _creationDate;
            }
            set
            {
                if (_creationDate != value)
                {
                    _creationDate = value;
                    OnPropertyChanged("CreationDate");
                }
            }
        }

        public XRelayCommand ShowRunDurationCalculator { get; set; }

        public static Func<IAssayData, double> EstimedRunDurationInMinutesProvider { get; set; }

        public DateTime StartTimeDay
        {
            get
            {
                return _startTimeDay;
            }
            set
            {
                if (_startTimeDay != value)
                {
                    _startTimeDay = value;
                    OnPropertyChanged("StartTimeDay");
                    if (!InStartTime)
                    {
                        _startTime = StartTimeDay + StartTimeOfDay;
                        OnPropertyChanged("StartTime");
                    }
                }
            }
        }

        public TimeSpan StartTimeOfDay
        {
            get
            {
                return _startTimeOfDay;
            }
            set
            {
                if (_startTimeOfDay != value)
                {
                    _startTimeOfDay = value;
                    OnPropertyChanged("StartTimeOfDay");
                    if (!InStartTime)
                    {
                        _startTime = StartTimeDay + StartTimeOfDay;
                        OnPropertyChanged("StartTime");
                    }
                }
            }
        }

        public ObservableCollection<AssayStatus> AssayStatuses => _assayStatuses;

        public ObservableCollection<string> AssayIDsForRunAfterPrompt { get; set; }

        public string RelatedEventsInfo { get; set; }

        private void UpdateMetadataJson()
        {
            Metadata = JsonConvert.SerializeObject(MetadataJson).Replace("'", "AP_OST_ROPHE");
        }

        private void SetJsonBlob(string jsonBlob, bool compress)
        {
            string text = (string.IsNullOrEmpty(jsonBlob) ? " empty" : $" {jsonBlob.Length} bytes");
            if (!string.IsNullOrEmpty(jsonBlob))
            {
                if (compress)
                {
                    jsonBlob = Compress(jsonBlob);
                    text = $"JsonBlob compressed to {jsonBlob.Length} bytes from" + text;
                }
                else
                {
                    text = "JsonBlob" + text;
                }
            }
            else
            {
                compress = false;
                JsonBlob = "";
            }
            JsonBlob = jsonBlob;
            IsJsonBlobCompressed = compress;
        }

        private string GetJsonBlob()
        {
            string text = null;
            string jsonBlob = JsonBlob;
            if (string.IsNullOrEmpty(jsonBlob))
            {
                string text2 = "JsonBlob 0 bytes (empty)";
            }
            else
            {
                string text2 = $"JsonBlob {jsonBlob.Length} bytes";
                if (IsJsonBlobCompressed)
                {
                    text = Decompress(jsonBlob);
                    text2 += $" decompressed to {text.Length} bytes.";
                }
                else
                {
                    text = jsonBlob;
                }
            }
            return text;
        }

        public void SetJsonBlob<T>(IEnumerable<T> list, int cycleNumber, bool compress) where T : ScheduledEventsInfo
        {
            BlobClass<T> blobClass = new BlobClass<T>
            {
                CycleNumber = cycleNumber
            };
            foreach (T item in list)
            {
                blobClass.List.Add(item);
            }
            string jsonBlob = null;
            try
            {
                jsonBlob = JsonConvert.SerializeObject(blobClass);
            }
            catch
            {
            }
            SetJsonBlob(jsonBlob, compress);
        }

        public void SetJsonBlob<T>(IEnumerable<T> list, bool compress) where T : ScheduledEventsInfo
        {
            SetJsonBlob(list, 0, compress);
        }

        public void GetJsonBlob<T>(List<T> list, out int cycleNumber) where T : ScheduledEventsInfo
        {
            cycleNumber = 0;
            list.Clear();
            string jsonBlob = GetJsonBlob();
            if (string.IsNullOrEmpty(jsonBlob))
            {
                return;
            }
            BlobClass<T> blobClass = new BlobClass<T>();
            try
            {
                blobClass = JsonConvert.DeserializeObject<BlobClass<T>>(jsonBlob);
            }
            catch
            {
            }
            foreach (T item in blobClass.List)
            {
                list.Add(item);
            }
            cycleNumber = blobClass.CycleNumber;
        }

        public Dictionary<string, string> GetCurrentValues()
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            IList<string> list = new List<string>
            {
                RunId,
                ParentId,
                WorkcellProcess,
                ScheduledBy,
                StartTime.Value.ToString(Clock.Get().DateTimeFormat),
                Duration.ToString(),
                Status.ToString(),
                Priority.ToString(),
                Notes,
                _parameters,
                Output,
                Metadata,
                Category,
                JobPhase,
                RunMode.ToString(),
                CreationDate.Value.ToString(Clock.Get().DateTimeFormat),
                Validation,
                Version,
                RunAfter,
                RunState.ToString()
            };
            if (list.Count != Headers.Length)
            {
                throw new InvalidOperationException("JobData headers and values must be the same length.");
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

        public string GetParametersAsString()
        {
            return _parameters;
        }

        private static string GetData(string name, string[] headers, string[] data)
        {
            int num = headers.IndexOf(name);
            if (num == -1)
            {
                throw new InvalidOperationException("'" + name + "' is not in table header.");
            }
            return data[num];
        }

        public static JobData Parse(string[] data)
        {
            JobData jobData = new JobData();
            if (data.Length != Headers.Length)
            {
                throw new InvalidOperationException("Job data length is invalid.");
            }
            jobData.RunId = data.GetRowRunId();
            jobData.ParentId = GetData("ParentId", Headers, data);
            jobData.WorkcellProcess = GetData("WorkcellProcess", Headers, data);
            if (jobData.Assay == null)
            {
                throw new InvalidOperationException("Could not find assay '" + jobData.WorkcellProcess + "'");
            }
            jobData.ScheduledBy = GetData("ScheduledBy", Headers, data);
            jobData.StartTime = (DateTime.TryParseExact(data.GetRowStartTime(), Clock.Get().DateTimeFormat, null, DateTimeStyles.None, out var result) ? result : Clock.Get().Now);
            jobData.Duration = (TimeSpan.TryParse(GetData("Duration", Headers, data), out var result2) ? result2 : TimeSpan.FromMinutes(5.0));
            if (jobData.Duration <= TimeSpan.Zero)
            {
                jobData.Duration = TimeSpan.FromMinutes(5.0);
            }
            jobData.Status = (Enum.TryParse<AssayStatus>(GetData("Status", Headers, data), out var result3) ? result3 : AssayStatus.Canceled);
            jobData.Priority = (int.TryParse(GetData("Priority", Headers, data), out var result4) ? result4 : 0);
            jobData.Notes = GetData("Notes", Headers, data);
            jobData._parameters = GetData("RunParameters", Headers, data);
            jobData.Output = GetData("Output", Headers, data);
            jobData.Metadata = GetData("Metadata", Headers, data);
            jobData.Category = GetData("Category", Headers, data);
            jobData.JobPhase = GetData("JobPhase", Headers, data);
            jobData.Validation = GetData("Validation", Headers, data);
            jobData.RunMode = (WorkcellProcessRunMode)Enum.Parse(typeof(WorkcellProcessRunMode), GetData("RunMode", Headers, data));
            jobData.CreationDate = (DateTime.TryParseExact(data.GetRowCreationDate(), Clock.Get().DateTimeFormat, null, DateTimeStyles.None, out result) ? result : Clock.Get().Now);
            jobData.Version = GetData("Version", Headers, data);
            jobData.RunAfter = GetData("RunAfter", Headers, data);
            return jobData;
        }

        protected JobData()
        {
            ShowRunDurationCalculator = new XRelayCommand(delegate
            {
                Assay.ExecutionTimeMinutes = ((EstimedRunDurationInMinutesProvider == null) ? 60.0 : EstimedRunDurationInMinutesProvider(this));
            });
        }

        public static JobData[] New(WorkcellProcess wcp, string schedulerIdCode, int numToCreate, string colorCode = null)
        {
            if (string.IsNullOrEmpty(colorCode))
            {
                colorCode = ScheduleDataTableAccess.GetRandomColorCode();
            }
            List<JobData> list = new List<JobData>();
            DateTime now = DateTime.Now;
            string text = schedulerIdCode + now.ToString("yyMMddHHmmss.");
            ScheduleDataTableAccess scheduleDataTableManager = wcp.ProgramManager.CurrentProgram.ScheduleDataTableManager;
            IList<string> list2 = (from r in scheduleDataTableManager.GetAllRows(new string[1] { "RunId" }).ToList()
                                   select r[0]).ToList();
            int num = 0;
            string text2 = null;
            for (int i = 0; i < numToCreate; i++)
            {
                text2 = null;
                while (true)
                {
                    text2 = text + num.ToString("D3");
                    if (!list2.Contains(text2))
                    {
                        break;
                    }
                    num++;
                }
                list2.Add(text2);
                JobData jobData = new JobData();
                jobData.CreationDate = now;
                jobData.RunId = text2;
                jobData.ParentId = "";
                jobData.WorkcellProcess = wcp.Name;
                jobData.ScheduledBy = "";
                    //todo scheduleDataTableManager.ProgramManager.User.Name;
                jobData.StartTime = now;
                jobData.Duration = TimeSpan.FromMinutes(Math.Max(jobData.Assay.ExecutionTimeMinutes, 10.0));
                jobData.Priority = 5.0;
                jobData.Notes = "";
                jobData.Parameters = wcp.StartupVariableSettings;
                jobData.Output = "";
                jobData.Category = schedulerIdCode;
                jobData.JobPhase = "";
                jobData.Version = "";
                jobData.ColorCode = colorCode;
                jobData.Status = AssayStatus.Scheduled;
                jobData.RunAfter = string.Empty;
                list.Add(jobData);
            }
            if (list.Count > 1)
            {
                string runId = list[0].RunId;
                foreach (JobData item in list)
                {
                    item.ParentId = runId;
                }
            }
            return list.ToArray();
        }

        public static JobData New(WorkcellProcess wcp, string schedulerIdCode, string colorCode = null)
        {
            if (string.IsNullOrEmpty(colorCode))
            {
                colorCode = ScheduleDataTableAccess.GetRandomColorCode();
            }
            return New(wcp, schedulerIdCode, 1, colorCode)[0];
        }

        public void InitForEditPrompt(IEnumerable<JobData> allJobData)
        {
            new ObservableCollection<string>();
            IEnumerable<JobData> source = allJobData.Where((JobData a) => a.Status == AssayStatus.Postponed || a.Status == AssayStatus.Running || a.Status == AssayStatus.Scheduled || a.Status == AssayStatus.Suspended).ToList();
            AssayIDsForRunAfterPrompt = new ObservableCollection<string>(source.Select((JobData d) => d.RunId));
            string parentId = ParentId;
            if (!string.IsNullOrEmpty(parentId))
            {
                parentId = RunId;
            }
            IEnumerable<JobData> source2 = allJobData.Where((JobData j) => j.ParentId == parentId);
            RelatedEventsInfo = source2.Count().ToString();
            IsChanged = false;
        }

        public static string Compress(string inputStr)
        {
            byte[] inArray;
            using (MemoryStream memoryStream2 = new MemoryStream(Encoding.UTF8.GetBytes(inputStr)))
            {
                using MemoryStream memoryStream = new MemoryStream();
                using (DeflateStream destination = new DeflateStream(memoryStream, CompressionLevel.Fastest, leaveOpen: true))
                {
                    memoryStream2.CopyTo(destination);
                }
                inArray = memoryStream.ToArray();
            }
            return Convert.ToBase64String(inArray);
        }

        public static string Decompress(string compressedString)
        {
            byte[] bytes;
            using (DeflateStream deflateStream = new DeflateStream(new MemoryStream(Convert.FromBase64String(compressedString)), CompressionMode.Decompress))
            {
                using MemoryStream memoryStream = new MemoryStream();
                deflateStream.CopyTo(memoryStream);
                bytes = memoryStream.ToArray();
            }
            return Encoding.UTF8.GetString(bytes);
        }

        public static List<T> GetJobDataBlobInfo<T>(JobData jobData, out int cycleIndex, out string error) where T : ScheduledEventsInfo
        {
            cycleIndex = 0;
            error = "";
            List<T> list = new List<T>();
            try
            {
                WorkcellProcess assay = jobData.Assay;
                List<T> list2 = new List<T>();
                jobData.GetJsonBlob(list2, out cycleIndex);
                if (list2.Any())
                {
                    _ = TimeSpan.Zero;
                    foreach (T info in list2)
                    {
                        PlateProcess plateProcess = assay.SubProcesses.FirstOrDefault((Process n) => n.Name == info.PrimaryPlateProcessName) as PlateProcess;
                        if (plateProcess == null)
                        {
                            error = "Unable to resolve Plate Process '" + info.PrimaryPlateProcessName + "' in Workcell Process '" + assay.Name + "'.";
                            return null;
                        }
                        if (info.Events != null && info.Events.Any())
                        {
                            foreach (InstrumentOccupationEvent ioe in info.Events)
                            {
                                if (ioe.InstrumentProcessObj != null)
                                {
                                    continue;
                                }
                                List<InstrumentProcess> allInstrumentProcesses = plateProcess.GetAllInstrumentProcesses();
                                if (!ioe.IsPool)
                                {
                                    ioe.InstrumentProcessObj = allInstrumentProcesses.FirstOrDefault((InstrumentProcess n) => n.Name == ioe.InstrumentProcess);
                                    if (ioe.InstrumentProcessObj == null)
                                    {
                                        error = "Unable to resolve Instrument Process '" + ioe.InstrumentProcess + "' from Plate Process '" + info.PrimaryPlateProcessName + "' in Workcell Process '" + assay.Name + "'.";
                                        return null;
                                    }
                                    continue;
                                }
                                foreach (InstrumentOccupationEvent pioe in ioe.PooledInstrumentEvents)
                                {
                                    pioe.InstrumentProcessObj = allInstrumentProcesses.FirstOrDefault((InstrumentProcess n) => n.Name == pioe.InstrumentProcess);
                                    if (pioe.InstrumentProcessObj == null)
                                    {
                                        error = "Unable to resolve Pooled Instrument Process '" + pioe.InstrumentProcess + "' from Plate Process '" + info.PrimaryPlateProcessName + "' in Workcell Process '" + assay.Name + "'.";
                                        return null;
                                    }
                                }
                            }
                        }
                        list.Add(info);
                    }
                }
                return list;
            }
            catch
            {
            }
            return null;
        }

        public static List<ScheduledEventsInfo> GetScheduledEventsInfo(JobData jobData, out int cycleIndex, out string error)
        {
            return GetJobDataBlobInfo<ScheduledEventsInfo>(jobData, out cycleIndex, out error);
        }

        public static List<ScheduledEventsAndWorklistInfo> GetScheduledEventsAndWorklistInfo(JobData jobData, out int cycleIndex, out string error)
        {
            return GetJobDataBlobInfo<ScheduledEventsAndWorklistInfo>(jobData, out cycleIndex, out error);
        }

        public static void AdjustEventStartTimesToJobStartTime<T>(DateTime newStartTime, List<T> eventsAndWorklist) where T : ScheduledEventsInfo
        {
            try
            {
                foreach (T item in eventsAndWorklist)
                {
                    if (item.Events == null || !item.Events.Any())
                    {
                        continue;
                    }
                    DateTime dateTime = item.Events.Min((InstrumentOccupationEvent e) => e.StartTime);
                    TimeSpan timeSpan = newStartTime - dateTime;
                    foreach (InstrumentOccupationEvent @event in item.Events)
                    {
                        @event.StartTime += timeSpan;
                    }
                }
            }
            catch
            {
            }
        }
    }
}
