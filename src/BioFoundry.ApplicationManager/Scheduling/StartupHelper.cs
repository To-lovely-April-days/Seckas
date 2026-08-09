using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class StartupHelper
    {
        private LookAheadManager LookAheadManagerPrivate; 
        private WorkcellProcessStatusManager WorkcellProcessStatusManagerPrivate; 
        private ArchiveDataManager ArchiveDataManagerPrivate; 
        private ProgramManager ProgramManagerPrivate; 
        private RuntimeDataManager RuntimeDataManagerPrivate;

        public Clock Clock => Clock.Get();

        public LookAheadManager LookAheadManager
        {
            get
            {
                if (LookAheadManagerPrivate == null)
                {
                    LookAheadManagerPrivate = BootStrapper.GetInstance<LookAheadManager>();
                }
                return LookAheadManagerPrivate;
            }
        }

        public WorkcellProcessStatusManager WorkcellProcessStatusManager
        {
            get
            {
                if (WorkcellProcessStatusManagerPrivate == null)
                {
                    WorkcellProcessStatusManagerPrivate = BootStrapper.GetInstance<WorkcellProcessStatusManager>();
                }
                return WorkcellProcessStatusManagerPrivate;
            }
        }

        public ArchiveDataManager ArchiveDataManager
        {
            get
            {
                if (ArchiveDataManagerPrivate == null)
                {
                    ArchiveDataManagerPrivate = BootStrapper.GetInstance<ArchiveDataManager>();
                }
                return ArchiveDataManagerPrivate;
            }
        }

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

        public void ClearTables(List<string> tablesNotToClear)
        {
            foreach (string tableName in ProgramManager.CurrentProgram.ScheduleDataTableManager.GetTableNames().ToList())
            {
                bool flag = tablesNotToClear.Any((string t) => tableName.StartsWith(RuntimeDataManager.CleanName(t)));
                if ((ProgramManager.CurrentProgram.DataTables.Where((DataTableDescription t) => t.Name == tableName).FirstOrDefault() ?? throw new InvalidOperationException("Run View Model could not clear table '" + tableName + "' because it was not found in the program")).ClearAtBeginningOfRun && !flag)
                {
                    RuntimeDataManager.ClearTable(tableName);
                }
            }
        }

        private IAssayData CreateAssayToAdd(WorkcellProcess SelectedWorkcellProcess)
        {
            IAssayData assayData = null;
            assayData = (IAssayData)((!ProgramManager.CurrentProgram.UseJobDataTable) ? ((object)AssayData.New(SelectedWorkcellProcess)) : ((object)JobData.New(SelectedWorkcellProcess, "RB")));
            assayData.Assay = SelectedWorkcellProcess;
            SelectedWorkcellProcess.CurrentRunID = assayData.RunId;
            assayData.Status = AssayStatus.Running;
            BootStrapCache.MessagingService.SafePublish(new WorkcellProcessStartMessage(assayData, SelectedWorkcellProcess.Name, SelectedWorkcellProcess.CurrentRunID, Clock.Get().Now));
            assayData.Assay.RunState = WorkcellProcessRunState.Startup;
            if (ProgramManager.CurrentProgram.IsInSimulationMode)
            {
                assayData.RunMode = WorkcellProcessRunMode.Simulated;
            }
            else if (ProgramManager.CurrentProgram.Instruments.Any((Instrument i) => i.IsSelectivelySimulated))
            {
                assayData.RunMode = WorkcellProcessRunMode.PartialSimulation;
            }
            else
            {
                assayData.RunMode = WorkcellProcessRunMode.Actual;
            }
            assayData.StartTime = Clock.Now;
            return assayData;
        }

        [Obsolete]
        public bool AddAssayToDataTable(IAssayData assayData, WorkcellProcess workcellProcess, bool callingAtRunTime)
        {
            if (assayData == null)
            {
                assayData = CreateAssayToAdd(workcellProcess);
            }
            if ((assayData.Assay.ShowStartupVariableWindow && callingAtRunTime) || (assayData.Assay.ShowStartupVariableWindowOnSchedule && !callingAtRunTime))
            {
                if (!BootStrapper.GetInstance<IStartupVariableManager>().EditStartupVariables(assayData.Assay.StartupVariableSettings))
                {
                    return false;
                }
                string scriptTitle = assayData.Assay.OnScheduledScript;
                //if (!string.IsNullOrEmpty(scriptTitle))
                //{
                //    Script script = ProgramManager.CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Title == scriptTitle);
                //    if (script == null && UserInteraction.RequestResponse("Continue Scheduling?", "Could not find Run On Scheduled script titled " + scriptTitle, MessageBoxButton.YesNo) == MessageBoxResult.No)
                //    {
                //        return false;
                //    }
                //    Parameters parameters = new Parameters();
                //    parameters.Variables = new ObservableCollection<VariableBase>();
                //    foreach (StartupVariableSetting startupVariableSetting2 in assayData.Assay.StartupVariableSettings)
                //    {
                //        parameters.Variables.Add(new StringVariable(startupVariableSetting2.VariableName)
                //        {
                //            BaseValue = startupVariableSetting2.Value
                //        });
                //    }
                //    parameters.Variables.Add(new StringVariable("Workcell Process Run ID")
                //    {
                //        BaseValue = assayData.RunId
                //    });
                //    if (BootStrapCache.ProgramManager.CurrentProgram.RuntimeInfo == null)
                //    {
                //        BootStrapCache.ProgramManager.CurrentProgram.RuntimeInfo = new RuntimeInfo();
                //    }
                //    RuntimeInfo runtimeInfo = BootStrapCache.ProgramManager.CurrentProgram.RuntimeInfo;
                //    script.Run(parameters, runtimeInfo);
                //    foreach (VariableBase variable in parameters.Variables)
                //    {
                //        StartupVariableSetting startupVariableSetting = assayData.Assay.StartupVariableSettings.FirstOrDefault((StartupVariableSetting v) => v.VariableName == variable.Name);
                //        if (startupVariableSetting != null)
                //        {
                //            startupVariableSetting.Value = variable.BaseValue;
                //        }
                //    }
                //}
            }
            if (ProgramManager.CurrentProgram.UseJobDataTable)
            {
                (ProgramManager.CurrentProgram.ScheduleDataTableManager as JobDataTableManager).AddToDataTable(assayData as JobData);
            }
            else
            {
                (ProgramManager.CurrentProgram.ScheduleDataTableManager as AssayDataTableManager).AddToDataTable(assayData as AssayData);
            }
            return true;
        }

        [Obsolete]
        public void RunOffTimer(IAssayData assayData)
        {
        }

        public void RecoverAllInclusive(IAssayData assayData)
        {
            List<PlateRecoveryItem> list = new List<PlateRecoveryItem>();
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
                            text = text + Environment.NewLine + "Attn: Multiplate Process";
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
            bool hasBeenModified = ProgramManager.CurrentProgram.HasBeenModified;
            ((ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == "All Workcell Processes Complete").FirstOrDefault() as BooleanVariable) ?? throw new InvalidOperationException("Run View Model could not find a variable named 'All Workcell Processes Complete'")).BaseValue = "False";
            ProgramManager.CurrentProgram.HasBeenModified = hasBeenModified;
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
            RecoveryPopupWindow recoveryPopupWindow = new RecoveryPopupWindow();
            recoveryPopupWindow.Owner = Application.Current.MainWindow;
            recoveryPopupWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            recoveryPopupWindow.Show();
        }

        [Obsolete]
        public List<WorkcellProcess> Run(WorkcellProcess selectedWorkcellProcess, out bool runStartedSucessfully)
        {
            List<WorkcellProcess> result = new List<WorkcellProcess>();
            runStartedSucessfully = Run(selectedWorkcellProcess.Name, "UK", null, out var _, new List<string>());
            return result;
        }

        public bool Run(string workcellProcessName, out string runID, List<string> errors)
        {
            return Run(workcellProcessName, "UK", null, out runID, errors);
        }

        public bool Run(string workcellProcessName, string categoryCode, Dictionary<string, string> parameters, out string runID, List<string> errors)
        {
            runID = "";
            WorkcellProcess workcellProcess = ProgramManager.CurrentProgram.Assays.FirstOrDefault((WorkcellProcess a) => a.Name == workcellProcessName);
            if (workcellProcess == null)
            {
                errors.Add("A Workcell Process named '" + workcellProcessName + "' does not exist.");
                return false;
            }
            IAssayData assayData = ProgramManager.TryToRunNow(workcellProcess, categoryCode, parameters, errors);
            if (assayData == null)
            {
                string info = string.Join(", ", errors.ToArray());
                ProgramManager.AssayProgressLog.LogFailedAssayRun(workcellProcess, "StartupHelper.Run", ProgramManager.CurrentProgram.CurrentUser.Name, info);
            }
            else
            {
                ProgramManager.AssayProgressLog.LogRun(assayData, "StartupHelper.Run");
                runID = assayData.RunId;
            }
            return assayData != null;
        }

        public bool Schedule(string workcellProcessName, DateTime time, string categoryCode, out string runID, List<string> errors)
        {
            return Schedule(workcellProcessName, time, categoryCode, out runID, errors);
        }

        public bool Schedule(string workcellProcessName, DateTime startTime, string categoryCode, Dictionary<string, string> parameters, out string runID, List<string> errors)
        {
            runID = "";
            WorkcellProcess workcellProcess = ProgramManager.CurrentProgram.Assays.FirstOrDefault((WorkcellProcess a) => a.Name == workcellProcessName);
            if (workcellProcess == null)
            {
                errors.Add("A Workcell Process named '" + workcellProcessName + "' does not exist.");
                return false;
            }
            TimeSpan needToAdvanceStartTime;
            IAssayData assayData = ProgramManager.ScheduleAtThisTime(workcellProcess, startTime, categoryCode, parameters, out needToAdvanceStartTime, errors);
            if (assayData == null)
            {
                string info = string.Join(", ", errors.ToArray());
                ProgramManager.AssayProgressLog.LogFailedAssayRun(workcellProcess, "StartupHelper.Schedule could not fit this into the schedule at " + startTime.ToString(), ProgramManager.CurrentProgram.CurrentUser.Name, info);
            }
            else
            {
                ProgramManager.AssayProgressLog.LogScheduled(assayData, "StartupHelper.Schedule");
                runID = assayData.RunId;
            }
            return assayData != null;
        }

        public bool ScheduleForBestFit(string workcellProcessName, DateTime startTime, string categoryCode, Dictionary<string, string> parameters, string runAfter, out string runID, List<string> errors, out DateTime scheduledStartTime)
        {
            if (!string.IsNullOrEmpty(runAfter))
            {
                //SchedulePluginBaseVM.GetRunIdsValidForRunAfter(ProgramManager.CurrentProgram.ScheduleDataTableManager.GetFromTable(), runAfter, out var error);
                //if (!string.IsNullOrEmpty(error))
                //{
                //    throw new InvalidOperationException("The RunId assigned to the 'RunAfter' can not be used: " + error);
                //}
            }
            runID = "";
            scheduledStartTime = DateTime.MaxValue;
            WorkcellProcess workcellProcess = ProgramManager.CurrentProgram.Assays.FirstOrDefault((WorkcellProcess a) => a.Name == workcellProcessName);
            if (workcellProcess == null)
            {
                errors.Add("A Workcell Process named '" + workcellProcessName + "' does not exist.");
                return false;
            }
            IAssayData assayData = ProgramManager.ScheduleAtOrAfter(workcellProcess, startTime, runAfter, categoryCode, parameters, errors);
            if (assayData == null)
            {
                string info = string.Join(", ", errors.ToArray());
                ProgramManager.AssayProgressLog.LogFailedAssayRun(workcellProcess, "StartupHelper.Schedule could not fit this into the schedule at all", ProgramManager.CurrentProgram.CurrentUser.Name, info);
            }
            else
            {
                ProgramManager.AssayProgressLog.LogScheduled(assayData, "StartupHelper.Schedule");
                scheduledStartTime = assayData.StartTime.Value;
                runID = assayData.RunId;
            }
            return assayData != null;
        }
    }
}
