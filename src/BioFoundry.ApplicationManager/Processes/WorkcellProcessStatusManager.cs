using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Processes
{
    [Export]
    public class WorkcellProcessStatusManager
    {
        private RuntimeDataManager RuntimeDataManagerPrivate;

        private ArchiveDataManager ArchiveDataManagerPrivate;

        private static ProgramManager ProgramManagerPrivate;

        private static RuntimeDataManager RuntimeDataManagerStaticPrivate;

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

        protected ProgramManager ProgramManager => GetProgramManager();

        public RecoveryHelper RecoveryHelper { get; set; }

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

        protected static ProgramManager GetProgramManager()
        {
            if (ProgramManagerPrivate == null)
            {
                ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
            }
            return ProgramManagerPrivate;
        }

        public WorkcellProcessStatusManager()
        {
            RecoveryHelper = new RecoveryHelper(this);
        }

        public void CancelLastRecord(WorkcellProcess processToCancel)
        {
            RecoveryHelper.CancelLastRecord(processToCancel);
        }

        public static AssayStatus GetWorkcellProcessStatus(WorkcellProcess assay)
        {
            ProgramManager programManager = GetProgramManager();
            string text = LanguageManager.Instance.GetLangValue("Status for workcell process") + assay.Name + LanguageManager.Instance.GetLangValue("could not be determined. Reason:");
            if (programManager != null && programManager.CurrentProgram != null)
            {
                try
                {
                    return programManager.CurrentProgram.ScheduleDataTableManager.GetStatus(assay);
                }
                catch (Exception ex)
                {
                    text += ex.Message;
                }
            }
            Log.Trace(text);
            throw new InvalidOperationException(text);
        }

        public static DateTime? GetWorkcellProcessStartTime(WorkcellProcess assay)
        {
            ProgramManager programManager = GetProgramManager();
            string text = "StartTime for workcell process '" + assay.Name + "' could not be determined. Reason: ";
            if (programManager != null && programManager.CurrentProgram != null)
            {
                try
                {
                    return programManager.CurrentProgram.ScheduleDataTableManager.GetStartTime(assay);
                }
                catch (Exception ex)
                {
                    text += ex.Message;
                }
            }
            Log.Trace(text);
            throw new InvalidOperationException(text);
        }

        [Obsolete]
        public static void SetStatus(WorkcellProcess assay, AssayStatus status)
        {
            AssayStatus workcellProcessStatus = GetWorkcellProcessStatus(assay);
            string id = "-1";
            if (!GetRowID(assay, out id))
            {
                throw new InvalidOperationException("Status Manager could not find workcell process " + assay.Name + " row ID in the AssaySchedule data table.");
            }
            RuntimeDataManagerStatic.UpdateRowByID("Schedule", id, "Status", status.ToString());
            PublishStatusChangeMessage(assay, workcellProcessStatus, status);
            if (status == AssayStatus.Complete)
            {
                RuntimeDataManagerStatic.UpdateRowByID("Schedule", id, "EndTime", Clock.Get().NowString);
                Log.Trace(assay.Name + " - " + assay.Name + " - Workcell status set to 'Complete'");
                ((BootStrapper.GetInstance<ProgramManager>().CurrentProgram.Variables.Where((VariableBase v) => v.Name == assay.Name + ".Complete").FirstOrDefault() as BooleanVariable) ?? throw new InvalidOperationException("Scheduler could not find a variable named " + assay.Name + ".Complete")).BaseValue = "True";
            }
            if (status == AssayStatus.Canceled)
            {
                RuntimeDataManagerStatic.UpdateRowByID("Schedule", id, "EndTime", Clock.Get().NowString);
            }
        }

        public void SetStatusByRunID(string runID, AssayStatus status)
        {
            ProgramManager programManager = GetProgramManager();
            string text = "Status for workcell process with RunId '" + runID + "' could not be set. Reason: ";
            if (programManager != null && programManager.CurrentProgram != null)
            {
                try
                {
                    programManager.CurrentProgram.ScheduleDataTableManager.SetStatus(runID, status);
                }
                catch (Exception ex)
                {
                    text += ex.Message;
                }
            }
            Log.Trace(text);
            throw new InvalidOperationException(text);
        }

        public static void PublishStatusChangeMessage(WorkcellProcess assay, AssayStatus oldStatus, AssayStatus newStatus)
        {
            if (oldStatus != newStatus)
            {
                BootStrapCache.MessagingService.Publish(new WorkcellProcessStatusChangedMessage(assay, assay.Name, assay.CurrentRunID, oldStatus, newStatus));
                if (newStatus == AssayStatus.Running && oldStatus != AssayStatus.Postponed && oldStatus != AssayStatus.Suspended)
                {
                    BootStrapCache.MessagingService.Publish(new WorkcellProcessStartMessage(assay, assay.Name, assay.CurrentRunID, Clock.Get().Now));
                }
                else if (newStatus == AssayStatus.Complete)
                {
                    BootStrapCache.MessagingService.Publish(new WorkcellProcessCompleteMessage(assay, assay.Name, assay.CurrentRunID, Clock.Get().Now));
                }
                else if (oldStatus == AssayStatus.Running && newStatus == AssayStatus.Canceled)
                {
                    BootStrapCache.MessagingService.Publish(new WorkcellProcessCanceledMessage(assay, assay.Name, assay.CurrentRunID, Clock.Get().Now));
                }
            }
        }

        public string GetParameterByRunId(string runId, string parameter)
        {
            ProgramManager programManager = GetProgramManager();
            string text = "Parameter '" + parameter + "' for workcell process with RunId '" + runId + "' could not be determined. Reason: ";
            if (programManager != null && programManager.CurrentProgram != null)
            {
                try
                {
                    return programManager.CurrentProgram.ScheduleDataTableManager.GetValue(runId, parameter);
                }
                catch (Exception ex)
                {
                    text += ex.Message;
                }
            }
            Log.Trace(text);
            throw new InvalidOperationException(text);
        }

        public void SetParametersByRunID(string runId, string parameters)
        {
            ProgramManager programManager = GetProgramManager();
            string text = "Parameter 'RunParameters' for workcell process with RunId '" + runId + "' could not be set. Reason: ";
            if (programManager != null && programManager.CurrentProgram != null)
            {
                try
                {
                    programManager.CurrentProgram.ScheduleDataTableManager.UpdateRow(runId, "RunParameters", parameters);
                }
                catch (Exception ex)
                {
                    text += ex.Message;
                }
            }
            Log.Trace(text);
            throw new InvalidOperationException(text);
        }

        public static bool GetRowID(WorkcellProcess assay, out string id)
        {
            id = "-1";
            foreach (string[] allRow in RuntimeDataManagerStatic.GetAllRows("Schedule", new string[2] { "rowid", "RunId" }))
            {
                if (allRow[1] == assay.CurrentRunID)
                {
                    id = allRow[0];
                    return true;
                }
            }
            return false;
        }

        public void SetStateInDataTable(WorkcellProcess assay, WorkcellProcessRunState state)
        {
            ProgramManager programManager = GetProgramManager();
            string text = "Parameter 'RunState' for workcell process '" + assay.Name + "' could not be set. Reason: ";
            if (programManager != null && programManager.CurrentProgram != null)
            {
                try
                {
                    programManager.CurrentProgram.ScheduleDataTableManager.SetRunState(assay, state);
                }
                catch (Exception ex)
                {
                    text += ex.Message;
                }
            }
            Log.Trace(text);
            throw new InvalidOperationException(text);
        }

        public void ShowRecoveryPrompt(WorkcellProcess processToRecover, List<PlateRecoveryItem> recoveryItems)
        {
            RecoveryHelper.ShowRecoveryPrompt(processToRecover, recoveryItems);
        }

        public List<WorkcellProcess> GetAllRunningAssays()
        {
            ProgramManager programManager = GetProgramManager();
            string text = "Unable to get all running assays. Reason: ";
            List<WorkcellProcess> list = new List<WorkcellProcess>();
            List<string[]> list2 = null;
            if (programManager != null && programManager.CurrentProgram != null)
            {
                try
                {
                    list2 = programManager.CurrentProgram.ScheduleDataTableManager.GetAllRows(new string[2] { "Name", "Status" }).ToList();
                }
                catch (Exception ex)
                {
                    text += ex.Message;
                }
            }
            if (list2 == null)
            {
                Log.Trace(text);
                throw new InvalidOperationException(text);
            }
            foreach (string[] row in list2)
            {
                if (row[1] == "Running")
                {
                    WorkcellProcess workcellProcess = ProgramManager.CurrentProgram.Assays.Where((WorkcellProcess p) => p.Name == row[0]).FirstOrDefault();
                    if (workcellProcess == null)
                    {
                        throw new InvalidOperationException("Workcell Process Status Manager could not find a workcell process named " + row[0]);
                    }
                    list.Add(workcellProcess);
                }
            }
            return list;
        }
    }
}
