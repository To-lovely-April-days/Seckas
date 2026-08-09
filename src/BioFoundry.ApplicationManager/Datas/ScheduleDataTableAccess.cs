using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace BioFoundry.ApplicationManager.Datas
{
    public abstract class ScheduleDataTableAccess
    {
        public const string RunIdHeader = "RunId"; 
        private const string _parametersHeader = "RunParameters"; 
        private const string _startTimeHeader = "StartTime"; 
        private const string _runAfterHeader = "RunAfter"; 
        private readonly string _workcellProcessNameHeader;

        private IMessagingService _messagingService; 
        private RuntimeDataManager _runtimeDataManager; 
        private ProgramManager _programManager; 
        protected Dictionary<string, bool> EstimatedDurationConversion = new Dictionary<string, bool>(); 
        private RecoveryHelper _recoveryHelper; 

        private static RuntimeDataManager RuntimeDataManagerStaticPrivate;
        public static string[] SkipColors = new string[14]
        {
            "NavajoWhite", "Ivory", "White", "Black", "AntiqueWhite", "Transparent", "Wheat", "Linen", "OldLace", "WhiteSmoke",
            "Gray", "LightGray", "LightSlateGray", "SlateGray"
        };

        protected static string[] AutoColors = Colorz.ColorsTable.Keys.Where((string c) => !SkipColors.Contains(c)).ToArray();

        public string ScheduleTableName { get; private set; }

        public string[] TableHeaders { get; private set; }

        public bool IsConnected => RuntimeDataManager.IsConnected;

        public string DisallowedTableName { get; set; }

        protected IMessagingService MessagingService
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

        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (_runtimeDataManager == null)
                {
                    _runtimeDataManager = BootStrapper.GetInstances<RuntimeDataManager>().FirstOrDefault();
                }
                return _runtimeDataManager;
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

        protected Clock Clock => Clock.Get();

        protected Program Program => ProgramManager.CurrentProgram;

        public RecoveryHelper RecoveryHelper
        {
            get
            {
                if (_recoveryHelper == null)
                {
                    _recoveryHelper = new RecoveryHelper();
                }
                return _recoveryHelper;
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

        private void ExceptionOnDisallowedTableName(string tableName)
        {
            if (!string.IsNullOrEmpty(DisallowedTableName) && string.Compare(tableName, DisallowedTableName, ignoreCase: true) == 0)
            {
                throw new InvalidOperationException("You are not allowed to access a table named '" + tableName + "'!");
            }
        }

        protected ScheduleDataTableAccess(string tableName, string[] tableHeaders, string workcellProcessNameHeader)
        {
            ScheduleTableName = tableName;
            TableHeaders = tableHeaders;
            _workcellProcessNameHeader = workcellProcessNameHeader;
        }

        public abstract IEnumerable<IAssayData> GetFromTable();

        private bool CanScheduleAtThisTime(string assayName, string assayRunId, DateTime startTime, TimeSpan duration, bool allowSimultaneousExecution, List<string> errorMsgs, TimeSequence<TimeBlock> conflictingTimeSequence, bool testOnlyRunningAssays, out TimeSpan advanceRequiredToSchedule)
        {
            errorMsgs.Clear();
            bool flag = false;
            if (conflictingTimeSequence == null)
            {
                conflictingTimeSequence = new TimeSequence<TimeBlock>();
            }
            conflictingTimeSequence.Clear();
            TimeBlock timeBlock = new TimeBlock
            {
                Start = startTime,
                End = startTime + duration
            };
            new Dictionary<IAssayData, string>();
            IEnumerable<IAssayData> source = from a in GetFromTable()
                                             where a.RunId != assayRunId
                                             select a;
            source = source.Where((IAssayData a) => a.Assay != null);
            foreach (IAssayData item in testOnlyRunningAssays ? source.Where((IAssayData a) => a.Status == AssayStatus.Running) : source.Where((IAssayData a) => a.Status == AssayStatus.Running || a.Status == AssayStatus.Scheduled))
            {
                TimeBlock timeBlock2 = new TimeBlock
                {
                    Start = item.StartTime.Value,
                    End = item.EndTime.Value
                };
                string text = null;
                if (assayName == item.Assay.Name)
                {
                    text = "Cannot run the same Workcell Process in parallel" + ((item.Status == AssayStatus.Running) ? ", it is already running." : ".");
                }
                else if (allowSimultaneousExecution)
                {
                    if (!item.Assay.AllowSimultaneousExecution)
                    {
                        text = "This Workcell Process will conflict with '" + item.Assay.Name + "' which is not configured for simultaneous execution.";
                    }
                }
                else
                {
                    text = "This Workcell Process is not configured for simultaneous execution.";
                }
                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }
                conflictingTimeSequence.OR(timeBlock2);
                if (TimeBlock.IsOverlap(timeBlock, timeBlock2) || item.Status == AssayStatus.Running)
                {
                    flag = true;
                    if (!errorMsgs.Contains(text))
                    {
                        errorMsgs.Add(text);
                    }
                }
            }
            advanceRequiredToSchedule = conflictingTimeSequence.TestFit(timeBlock);
            if (!flag)
            {
                return advanceRequiredToSchedule == TimeSpan.Zero;
            }
            return false;
        }

        public bool CanScheduleAtThisTime(IAssayData newAssayData, List<string> errorMsgs, TimeSequence<TimeBlock> conflictingTimeSequence, out TimeSpan advanceRequiredToSchedule)
        {
            return CanScheduleAtThisTime(newAssayData.AssayName, newAssayData.RunId, newAssayData.StartTime.Value, newAssayData.Duration, newAssayData.Assay.AllowSimultaneousExecution, errorMsgs, conflictingTimeSequence, testOnlyRunningAssays: false, out advanceRequiredToSchedule);
        }

        public bool CanScheduleAtThisTime(IAssayData newAssayData, DateTime overrideStartTime, List<string> errorMsgs, TimeSequence<TimeBlock> conflictingTimeSequence, out TimeSpan advanceRequiredToSchedule)
        {
            return CanScheduleAtThisTime(newAssayData.AssayName, newAssayData.RunId, overrideStartTime, newAssayData.Duration, newAssayData.Assay.AllowSimultaneousExecution, errorMsgs, conflictingTimeSequence, testOnlyRunningAssays: false, out advanceRequiredToSchedule);
        }

        public bool CanScheduleAtThisTime(IAssayData newAssayData, List<string> errorMsgs, out TimeSpan advanceRequiredToSchedule)
        {
            return CanScheduleAtThisTime(newAssayData.AssayName, newAssayData.RunId, newAssayData.StartTime.Value, newAssayData.Duration, newAssayData.Assay.AllowSimultaneousExecution, errorMsgs, null, testOnlyRunningAssays: false, out advanceRequiredToSchedule);
        }

        public bool CanRunAtThisTime(IAssayData newAssayData, List<string> errorMsgs, out TimeSpan advanceRequiredToSchedule)
        {
            if (ProgramManager.CurrentProgram.IsShuttingDown)
            {
                errorMsgs.Add("Program is currently shutting down");
                advanceRequiredToSchedule = TimeSpan.FromSeconds(5.0);
                return false;
            }
            return CanScheduleAtThisTime(newAssayData.AssayName, newAssayData.RunId, newAssayData.StartTime.Value, newAssayData.Duration, newAssayData.Assay.AllowSimultaneousExecution, errorMsgs, null, testOnlyRunningAssays: true, out advanceRequiredToSchedule);
        }

        public void UpdateDataTable(IAssayData assayData)
        {
            RuntimeDataManager.UpdateRow(ScheduleTableName, "RunId", assayData.RunId, "StartTime", assayData.StartTime.Value.ToString(Clock.Get().DateTimeFormat));
            RuntimeDataManager.UpdateRow(ScheduleTableName, "RunId", assayData.RunId, "RunAfter", assayData.RunAfter.ToString());
        }

        protected void TestCategoryCode(string categoryCode)
        {
            if (string.IsNullOrEmpty(categoryCode) || categoryCode.Length != 2)
            {
                throw new InvalidOperationException("The Category code for table '" + ScheduleTableName + "' must be 2 characters in length");
            }
        }

        public void BeginFastSimMode()
        {
            RuntimeDataManager.BeginFastSimMode();
        }

        public void EndFastSimMode()
        {
            RuntimeDataManager.EndFastSimMode();
        }

        public IEnumerable<ColumnInfo> GetColumnInfo(string tableName)
        {
            ExceptionOnDisallowedTableName(tableName);
            return RuntimeDataManager.GetColumnInfo(tableName);
        }

        public IEnumerable<ColumnInfo> GetColumnInfo()
        {
            return GetColumnInfo(ScheduleTableName);
        }

        public void Delete(IAssayData assayData)
        {
            DeleteRow(assayData.RunId);
        }

        public void Delete(IEnumerable<IAssayData> assayData)
        {
            Delete(assayData.Select((IAssayData a) => a.RunId));
        }

        public void Delete(IEnumerable<string> ids)
        {
            if (!ContainsTable(ScheduleTableName))
            {
                CreateOrClearTable();
            }
            else
            {
                foreach (string id in ids)
                {
                    DeleteRow(id);
                }
            }
            PublishTableChangeMessage();
        }

        public void DeleteTable(string tableName)
        {
            ExceptionOnDisallowedTableName(tableName);
            RuntimeDataManager.DeleteTable(tableName);
        }

        public void DeleteTable()
        {
            DeleteTable(ScheduleTableName);
        }

        public void CreateOrClearTable(string tableName, IEnumerable<string> columns)
        {
            ExceptionOnDisallowedTableName(tableName);
            RuntimeDataManager.CreateOrClearTable(tableName, columns);
        }

        public void CreateOrClearTable<T>(string tableName) where T : IDataTableRow
        {
            ExceptionOnDisallowedTableName(tableName);
            RuntimeDataManager.CreateOrClearTable<T>(tableName);
        }

        public void CreateOrClearTable()
        {
            CreateOrClearTable(ScheduleTableName, TableHeaders);
        }

        protected void UpdateRow(string tableName, string whereColumnName, string whereColumnValue, string setColumnName, string setColumnValue)
        {
            ExceptionOnDisallowedTableName(tableName);
            RuntimeDataManager.UpdateRow(tableName, whereColumnName, whereColumnValue, setColumnName, setColumnValue);
        }

        public void UpdateRow(string runId, string setColumnName, string setColumnValue)
        {
            if (setColumnName == "RunId")
            {
                throw new InvalidOperationException("The RunId can never be changed.");
            }
            UpdateRow(ScheduleTableName, "RunId", runId, setColumnName, setColumnValue);
        }

        public void UpdateRow(string runId, string[] headers, string[] values)
        {
            if (headers.Contains("RunId"))
            {
                throw new InvalidOperationException("The RunId can never be changed.");
            }
            if (headers.Length != values.Length)
            {
                throw new InvalidOperationException("UpdateRow requires the same number of headers as values");
            }
            for (int i = 0; i < headers.Length; i++)
            {
                UpdateRow(runId, headers[i], values[i]);
            }
        }

        public void UpdateRow(string runId, Dictionary<string, string> columnNameAndValuePairs)
        {
            if (columnNameAndValuePairs.ContainsKey("RunId"))
            {
                throw new InvalidOperationException("The RunId can never be changed.");
            }
            UpdateRow(runId, columnNameAndValuePairs.Keys.ToArray(), columnNameAndValuePairs.Values.ToArray());
        }

        public ObservableDataTableCollection<T> LoadCollectionFromTable<T>(string tableName) where T : DataTableRowBase
        {
            ExceptionOnDisallowedTableName(tableName);
            return RuntimeDataManager.LoadCollectionFromTable<T>(tableName);
        }

        public void Insert(string tableName, string[] headers, string[] values)
        {
            ExceptionOnDisallowedTableName(tableName);
            RuntimeDataManager.Insert(tableName, headers, values);
            PublishTableChangeMessage();
        }

        public void InsertOrUpdate(string tableName, string whereColumnName, string whereColumnValue, string[] headers, string[] values)
        {
            ExceptionOnDisallowedTableName(tableName);
            RuntimeDataManager.InsertOrUpdate(tableName, whereColumnName, whereColumnValue, headers, values);
        }

        public string InsertOnly(string tableName, string[] headers, string[] values)
        {
            ExceptionOnDisallowedTableName(tableName);
            string result = RuntimeDataManager.InsertOnly(tableName, headers, values);
            PublishTableChangeMessage();
            return result;
        }

        public string InsertOnly(string[] headers, string[] values)
        {
            return InsertOnly(ScheduleTableName, headers, values);
        }

        public string GetValue(string runId, string getColumnName)
        {
            return GetValue2(ScheduleTableName, "RunId", runId, getColumnName);
        }

        public string GetValue2(string tableName, string whereColumnName, string whereColumnValue, string getColumnName)
        {
            ExceptionOnDisallowedTableName(tableName);
            return RuntimeDataManager.GetValue2(tableName, whereColumnName, whereColumnValue, getColumnName);
        }

        public static string GetCleanName(string name)
        {
            StringBuilder stringBuilder = new StringBuilder(name.Length + 1);
            for (int i = 0; i < name.Length; i++)
            {
                if (i == 0 && char.IsDigit(name[i]))
                {
                    stringBuilder.Append('_');
                }
                if (!char.IsLetterOrDigit(name[i]))
                {
                    stringBuilder.Append('_');
                }
                else
                {
                    stringBuilder.Append(name[i]);
                }
            }
            return stringBuilder.ToString();
        }

        public IEnumerable<string> GetTableNames()
        {
            return RuntimeDataManager.GetTableNames();
        }

        public IEnumerable<string[]> GetAllRows(string tableName, string[] headers)
        {
            ExceptionOnDisallowedTableName(tableName);
            return RuntimeDataManager.GetAllRows(tableName, headers);
        }

        public IEnumerable<string[]> GetAllRows(string[] headers)
        {
            return GetAllRows(ScheduleTableName, headers);
        }

        public IEnumerable<string[]> GetAllRows()
        {
            return GetAllRows(TableHeaders);
        }

        public DataTable GetTable(string tableName)
        {
            ExceptionOnDisallowedTableName(tableName);
            return RuntimeDataManager.GetTable(tableName);
        }

        public DataTable GetTable()
        {
            return GetTable(ScheduleTableName);
        }

        public void Save(DataTable table, string tableName)
        {
            ExceptionOnDisallowedTableName(tableName);
            string[] array = (from DataColumn x in table.Columns
                              select x.ColumnName).ToArray();
            CreateOrClearTable(tableName, array);
            foreach (DataRow row in table.Rows)
            {
                Insert(tableName, array, row.ItemArray.Select((object x) => x.ToString()).ToArray());
            }
            PublishTableChangeMessage();
        }

        public bool ContainsTable(string tableName)
        {
            return GetTableNames().Any((string t) => t == tableName);
        }

        public void PublishTableChangeMessage()
        {
            MessagingService.SafePublish(new DataTableModifiedMessage(this, ScheduleTableName));
        }

        public void DeleteRow(string tableName, string whereColumnName, string whereColumnValue)
        {
            ExceptionOnDisallowedTableName(tableName);
            RuntimeDataManager.DeleteRow(tableName, whereColumnName, whereColumnValue);
        }

        public void DeleteRow(string whereColumnName, string whereColumnValue)
        {
            DeleteRow(ScheduleTableName, whereColumnName, whereColumnValue);
        }

        public void DeleteRow(string runId)
        {
            DeleteRow("RunId", runId);
        }

        public void Resume()
        {
            RuntimeDataManager.Resume();
        }

        public void Suspend()
        {
            RuntimeDataManager.Suspend();
        }

        private void PublishStatusChangeMessage(WorkcellProcess wcp, AssayStatus oldStatus, AssayStatus newStatus)
        {
            if (oldStatus != newStatus)
            {
                MessagingService.Publish(new WorkcellProcessStatusChangedMessage(wcp, wcp.Name, wcp.CurrentRunID, oldStatus, newStatus));
                if (newStatus == AssayStatus.Running && oldStatus != AssayStatus.Postponed && oldStatus != AssayStatus.Suspended)
                {
                    MessagingService.Publish(new WorkcellProcessStartMessage(wcp, wcp.Name, wcp.CurrentRunID, Clock.Get().Now));
                }
                else if (newStatus == AssayStatus.Complete)
                {
                    MessagingService.Publish(new WorkcellProcessCompleteMessage(wcp, wcp.Name, wcp.CurrentRunID, Clock.Get().Now));
                }
                else if (oldStatus == AssayStatus.Running && newStatus == AssayStatus.Canceled)
                {
                    MessagingService.Publish(new WorkcellProcessCanceledMessage(wcp, wcp.Name, wcp.CurrentRunID, Clock.Get().Now));
                }
            }
        }

        public void Cancel(IAssayData assayData)
        {
            string runId = assayData.RunId;
            WorkcellProcess assay = assayData.Assay;
            string scriptTitle = assay.OnCanceledScript;
            if (string.IsNullOrEmpty(scriptTitle))
            {
                return;
            }
            Script script = Program.Scripts.FirstOrDefault((Script s) => s.Title == scriptTitle);
            if (script == null)
            {
                MessageBox.Show("Could not find script to run on canceled titled " + scriptTitle);
                return;
            }
            Parameters parameters = new Parameters();
            parameters.Variables = new ObservableCollection<VariableBase>();
            foreach (StartupVariableSetting startupVariableSetting2 in assay.StartupVariableSettings)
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
            if (Program.RuntimeInfo == null)
            {
                Program.RuntimeInfo = new RuntimeInfo();
            }
            RuntimeInfo runtimeInfo = Program.RuntimeInfo;
            script.Run(parameters, runtimeInfo);
            foreach (VariableBase variable in parameters.Variables)
            {
                StartupVariableSetting startupVariableSetting = assay.StartupVariableSettings.FirstOrDefault((StartupVariableSetting v) => v.VariableName == variable.Name);
                if (startupVariableSetting != null)
                {
                    startupVariableSetting.Value = variable.BaseValue;
                }
            }
        }

        protected abstract void RecordEndTimeOrDuration(string runId, DateTime endTime);

        public void SetStatus(string runID, AssayStatus status)
        {
            string text = "Status";
            string workcellProcessName = GetValue(runID, _workcellProcessNameHeader);
            AssayStatus assayStatus = (AssayStatus)Enum.Parse(typeof(AssayStatus), GetValue(runID, text));
            if (assayStatus == status)
            {
                return;
            }
            UpdateRow(runID, text, status.ToString());
            WorkcellProcess workcellProcess = Program.Assays.FirstOrDefault((WorkcellProcess a) => a.Name == workcellProcessName);
            PublishStatusChangeMessage(workcellProcess, assayStatus, status);
            if (status != AssayStatus.Complete && status != AssayStatus.Canceled)
            {
                return;
            }
            if (assayStatus == AssayStatus.Running)
            {
                RecordEndTimeOrDuration(runID, Clock.Get().Now);
            }
            if (status == AssayStatus.Complete)
            {
                Log.Trace("Assay '" + workcellProcess.Name + "' Workcell status set to 'Complete' in table '" + ScheduleTableName + "'");
                string varName = workcellProcess.Name + ".Complete";
                ((ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == varName).FirstOrDefault() as BooleanVariable) ?? throw new InvalidOperationException("Scheduler could not find variable '" + varName + "'")).BaseValue = "True";
            }
        }

        public void SetStatus(WorkcellProcess assay, AssayStatus status)
        {
            SetStatus(assay.CurrentRunID, status);
        }

        public AssayStatus GetStatus(string runId)
        {
            if (!Enum.TryParse<AssayStatus>(GetValue(runId, "Status"), out var result))
            {
                return AssayStatus.Canceled;
            }
            return result;
        }

        public AssayStatus GetStatus(WorkcellProcess assay)
        {
            return GetStatus(assay.CurrentRunID);
        }

        public void SetParameters(string runID, string parameters)
        {
            if (!string.IsNullOrEmpty("RunParameters"))
            {
                UpdateRow(runID, "RunParameters", parameters);
                PublishTableChangeMessage();
            }
        }

        public void SetStartTime(string runID, DateTime startTime)
        {
            if (!string.IsNullOrEmpty("StartTime"))
            {
                UpdateRow(runID, "StartTime", startTime.ToString(Clock.Get().DateTimeFormat));
                PublishTableChangeMessage();
            }
        }

        private DateTime? GetStartTime(string runId)
        {
            DateTime? result = null;
            string value = GetValue(runId, "StartTime");
            if (Clock.Get().TryParse(value, out var time))
            {
                result = time;
            }
            return result;
        }

        public DateTime? GetStartTime(WorkcellProcess assay)
        {
            return GetStartTime(assay.CurrentRunID);
        }

        public void SetRunAfter(string runID, string parameters)
        {
            if (!string.IsNullOrEmpty("RunAfter"))
            {
                UpdateRow(runID, "RunAfter", parameters);
                PublishTableChangeMessage();
            }
        }

        public void RecoverAllInclusive(IAssayData assayData)
        {
            List<PlateRecoveryItem> list = new List<PlateRecoveryItem>();
            RecoveryHelper.ShowRecoveryPrompt(assayData.Assay, list);
            foreach (Instrument instrument in ProgramManager.CurrentProgram.Instruments)
            {
                bool flag = false;
                string text = string.Empty;
                foreach (PlateRecoveryItem item2 in list)
                {
                    InstrumentProcess instrumentProcess = item2.ProcessesWithThisBarcode.FirstOrDefault();
                    if (instrumentProcess.Instrument == instrument)
                    {
                        text = ((instrumentProcess is MultiPlateInstrumentProcess) ? (text + instrumentProcess.Name + ": " + item2.Barcode) : (string.IsNullOrEmpty(text) ? (text + item2.Barcode.ToString()) : (text + Environment.NewLine + "Error - multiple barcodes: " + item2.Barcode)));
                        if (item2.ProcessesWithThisBarcode.Count > 1)
                        {
                            flag = true;
                            text = text + Environment.NewLine + "Attn: Barcode on 2+ processes";
                        }
                        if (item2.ReturnToStorage)
                        {
                            flag = true;
                            text = text + Environment.NewLine + "Attn: Return to storage";
                        }
                        if (item2.ProcessesWithThisBarcode.FirstOrDefault() is MultiPlateInstrumentProcess)
                        {
                            flag = true;
                            text = text + Environment.NewLine + "Attn: Multiplate Process" + Environment.NewLine;
                        }
                    }
                }
                text = (instrument.RecoveryBarcode = text.Trim());
                if (flag)
                {
                    instrument.RecoveryColor = "Red";
                }
                else
                {
                    instrument.RecoveryColor = "#FF9FD387";
                }
            }
            ProgramManager.CurrentProgram.ScheduleDataTableManager.SetStatus(assayData.Assay, AssayStatus.Running);
            ((ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == "All Workcell Processes Complete").FirstOrDefault() as BooleanVariable) ?? throw new InvalidOperationException("Run View Model could not find a variable named 'All Workcell Processes Complete'")).BaseValue = "False";
            if (!ProgramManager.Engine.IsOperating && !ProgramManager.RunOrContinueCurrentProgram(assayData.Assay))
            {
                ProgramManager.CancelExecutingWorkflowProcesses();
            }
            ProgramManager.CurrentProgram.RestoreVariableState(assayData.Assay);
            foreach (PlateRecoveryItem item3 in list)
            {
                InstrumentProcess instrumentProcess2 = item3.ProcessesWithThisBarcode.FirstOrDefault();
                _ = item3.ProcessesWithThisBarcode.Count;
                _ = 1;
                string variableName = instrumentProcess2.GetNestVariableName();
                VariableBase variableBase = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == variableName).FirstOrDefault();
                if (string.IsNullOrEmpty(variableBase.BaseValue))
                {
                    variableBase.BaseValue = item3.Barcode;
                }
            }
            Instrument robot = ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument).FirstOrDefault();
            if (robot != null)
            {
                VariableBase variableBase2 = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == "Plate On " + robot.InstanceName).FirstOrDefault();
                if (variableBase2 != null && !string.IsNullOrWhiteSpace(variableBase2.BaseValue))
                {
                    variableBase2.BaseValue = string.Empty;
                }
            }
            foreach (PlateRecoveryItem item in list)
            {
                if (item.ReturnToStorage)
                {
                    if (RuntimeDataManager.GetAllRows(item.TableName, new string[1] { "Barcode" }).Any((string[] r) => r[0] == item.Barcode))
                    {
                        RuntimeDataManager.DeleteRow(item.TableName, "Barcode", item.Barcode);
                    }
                    continue;
                }
                if (!string.IsNullOrWhiteSpace(item.NameOfStartColumnToLog))
                {
                    RuntimeDataManager.UpdateRow(item.TableName, "Barcode", item.Barcode, item.NameOfStartColumnToLog, DateTime.Now.ToString());
                }
                if (!string.IsNullOrWhiteSpace(item.NameOfEndColumnToClear))
                {
                    RuntimeDataManager.UpdateRow(item.TableName, "Barcode", item.Barcode, item.NameOfEndColumnToClear, string.Empty);
                }
            }
            assayData.Assay.Initialize(RunType.Recovery);
            ProgramManager.CurrentProgram.ShowRecovery();
            ProgramManager.Engine.Pause();
            SendUIToRunTab();
            RecoveryPopupWindow recoveryPopupWindow = new RecoveryPopupWindow();
            recoveryPopupWindow.Owner = Application.Current.MainWindow;
            recoveryPopupWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            recoveryPopupWindow.Show();
        }

        private void SendUIToRunTab()
        {
            string bioFoundryAssemblyName = "BioFoundry";
            Type type = AppDomain.CurrentDomain.GetAssemblies().SingleOrDefault((Assembly a) => a.GetName().Name == bioFoundryAssemblyName).GetType("BioFoundry.ProcessDesigner.MainWindowViewModel");
            dynamic val = typeof(BootStrapper).GetMethod("GetInstance").MakeGenericMethod(type).Invoke(null, null);
            val.IsRunTabSelected = true;
        }

        public void CancelLastRecord(WorkcellProcess processToCancel)
        {
            RecoveryHelper.CancelLastRecord(processToCancel);
        }

        public bool GetRowID(WorkcellProcess assay, out string id)
        {
            id = "-1";
            foreach (string[] item in GetAllRows(new string[2] { "rowid", "RunId" }).ToList())
            {
                if (item[1] == assay.CurrentRunID)
                {
                    id = item[0];
                    return true;
                }
            }
            return false;
        }

        public void SetRunState(string runId, WorkcellProcessRunState state)
        {
            string setColumnValue = string.Empty;
            switch (state)
            {
                case WorkcellProcessRunState.PlateProcesses:
                    setColumnValue = "PlateProcesses";
                    break;
                case WorkcellProcessRunState.Shutdown:
                    setColumnValue = "Shutdown";
                    break;
                case WorkcellProcessRunState.Startup:
                    setColumnValue = "Startup";
                    break;
            }
            GetCleanName(ScheduleTableName);
            UpdateRow(runId, "RunState", setColumnValue);
        }

        public void SetRunState(WorkcellProcess assay, WorkcellProcessRunState state)
        {
            SetRunState(assay.CurrentRunID, state);
        }

        public void ShowRecoveryPrompt(WorkcellProcess processToRecover, List<PlateRecoveryItem> recoveryItems)
        {
            RecoveryHelper.ShowRecoveryPrompt(processToRecover, recoveryItems);
        }

        public List<WorkcellProcess> GetAllRunningAssays()
        {
            return (from assay in GetFromTable().ToList()
                    where assay.Status == AssayStatus.Running
                    select assay into a
                    select a.Assay).ToList();
        }

        public void RefreshAndSyncProgramTableInfo()
        {
            RuntimeDataManager.RefreshAndSyncProgramTableInfo();
        }

        public void SetState(string runID, WorkcellProcessRunState state)
        {
            UpdateRow(runID, "RunState", state.ToString());
        }

        public void SetStateInDataTable(WorkcellProcess assay, WorkcellProcessRunState state)
        {
            SetState(assay.CurrentRunID, state);
        }

        public ObservableCollection<DataTableDescription> GetDataTableDescriptions()
        {
            return RuntimeDataManager.GetDataTableDescriptions();
        }

        public ObservableCollection<DataTableDescription> GetDataTableDescriptions(bool refresh)
        {
            return RuntimeDataManager.GetDataTableDescriptions(refresh);
        }

        public ObservableCollection<DataTableDescription> GetRuntimeDataTables(List<WorkcellProcess> processes)
        {
            return RuntimeDataManager.GetRuntimeDataTables(processes);
        }

        public ObservableCollection<DataTableDescription> GetRuntimeDataTables(WorkcellProcess process)
        {
            return RuntimeDataManager.GetRuntimeDataTables(process);
        }

        public bool ScheduleParametersPrompt(IAssayData assayData)
        {
            return true;
        }

        private static int GetRand(long num)
        {
            return (int)(DateTime.Now.Ticks % num);
        }

        protected static Color FromColorz(string colorName)
        {
            return Colorz.FromColorsTable(colorName);
        }

        protected static Color FromColorz(int colorIndex)
        {
            return Colorz.FromColorsTable(AutoColors[colorIndex]);
        }

        protected static Color GetRandomColor()
        {
            return FromColorz(AutoColors[GetRand(AutoColors.Length - 1)]);
        }

        public static string GetRandomColorCode()
        {
            return FromColorz(AutoColors[GetRand(AutoColors.Length - 1)]).ToHexString();
        }

        public abstract void UpdateAnyDateTimeRowCellsToNewDateTimeFormat(string currentDateTimeFormat, string newDateTimeFormat);

        public void UpdateDateTimeRowCellToNewDateTimeFormatIfDifferent(string runId, string header, string currentDateTime, string currentDateTimeFormat, string newDateTimeFormat)
        {
            string text = DateTimeHelper.ConvertDateTimeToNewFormatIfPossible(currentDateTime, currentDateTimeFormat, newDateTimeFormat);
            if (!string.IsNullOrEmpty(text) && text != currentDateTime)
            {
                RuntimeDataManager.UpdateRow(ScheduleTableName, "RunId", runId, header, text);
            }
        }
    }
}
