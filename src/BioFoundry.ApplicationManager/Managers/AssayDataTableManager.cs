using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.Utilities.AssayDataExtensions;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    public class AssayDataTableManager : ScheduleDataTableAccess
    {
        public const string RUN_ID = "RunId";

        public AssayDataTableManager()
            : base("Schedule", AssayData.Headers, "Name")
        {
        }

        protected override void RecordEndTimeOrDuration(string runId, DateTime endTime)
        {
            string setColumnValue = endTime.ToString(base.Clock.DateTimeFormat);
            UpdateRow(runId, "EndTime", setColumnValue);
        }

        public override IEnumerable<IAssayData> GetFromTable()
        {
            if (!ContainsTable(base.ScheduleTableName))
            {
                CreateOrClearTable();
            }
            else if (!GetColumnInfo("Schedule").Any((ColumnInfo c) => c.Name == "EndTime"))
            {
                DeleteTable();
                CreateOrClearTable();
            }
            else if (!GetColumnInfo("Schedule").Any((ColumnInfo c) => c.Name == "Output"))
            {
                DeleteTable();
                CreateOrClearTable();
            }
            List<AssayData> list = new List<AssayData>();
            foreach (string[] item in GetAllRows().ToList())
            {
                try
                {
                    list.Add(AssayData.Parse(item));
                }
                catch (Exception exception)
                {
                    DeleteRow(item[0]);
                    Log.LogException(exception, LanguageManager.Instance.GetLangValue("Parsing row in schedule table."));
                }
            }
            return ((IEnumerable<AssayData>)list).Select((Func<AssayData, IAssayData>)((AssayData a) => a));
        }

        private AssayData CreateAssayToAdd(WorkcellProcess wcp)
        {
            AssayData assayData = AssayData.New(wcp);
            assayData.Assay = wcp;
            wcp.CurrentRunID = assayData.RunId;
            assayData.Status = AssayStatus.Running;
            BootStrapCache.MessagingService.SafePublish(new WorkcellProcessStartMessage(assayData, wcp.Name, wcp.CurrentRunID, Clock.Get().Now));
            assayData.Assay.RunState = WorkcellProcessRunState.Startup;
            if (base.Program.IsInSimulationMode)
            {
                assayData.RunMode = WorkcellProcessRunMode.Simulated;
            }
            else if (base.Program.Instruments.Any((Instrument i) => i.IsSelectivelySimulated))
            {
                assayData.RunMode = WorkcellProcessRunMode.PartialSimulation;
            }
            else
            {
                assayData.RunMode = WorkcellProcessRunMode.Actual;
            }
            assayData.StartTime = base.Clock.Now;
            assayData.EndTime = assayData.StartTime + TimeSpan.FromMinutes(assayData.Assay.ExecutionTimeMinutes);
            return assayData;
        }

        public bool EditPrompt(AssayData assayData)
        {
            _ = base.ProgramManager.CurrentProgram.DataTables;
            bool? flag = true;
            if (flag.HasValue && flag.Value)
            {
                string scriptTitle = assayData.Assay.OnScheduledScript;
                if (!string.IsNullOrEmpty(scriptTitle))
                {
                    //Script script = base.Program.Scripts.FirstOrDefault((Script s) => s.Title == scriptTitle);
                    //if (script == null)
                    //{
                    //    MessageBox.Show("Could not find run on schedule script titled " + scriptTitle);
                    //}
                    //else
                    {
                        Parameters parameters = new Parameters();
                        parameters.Variables = new ObservableCollection<VariableBase>();
                        foreach (StartupVariableSetting startupVariableSetting2 in assayData.Assay.StartupVariableSettings)
                        {
                            parameters.Variables.Add(new StringVariable(startupVariableSetting2.VariableName)
                            {
                                BaseValue = startupVariableSetting2.Value
                            });
                        }
                        parameters.Variables.Add(new StringVariable("Workcell Process Run ID")
                        {
                            BaseValue = assayData.RunId
                        });
                        if (BootStrapCache.ProgramManager.CurrentProgram.RuntimeInfo == null)
                        {
                            BootStrapCache.ProgramManager.CurrentProgram.RuntimeInfo = new RuntimeInfo();
                        }
                        RuntimeInfo runtimeInfo = BootStrapCache.ProgramManager.CurrentProgram.RuntimeInfo;
                        //script.Run(parameters, runtimeInfo);
                        //foreach (VariableBase variable in parameters.Variables)
                        //{
                        //    StartupVariableSetting startupVariableSetting = assayData.Assay.StartupVariableSettings.FirstOrDefault((StartupVariableSetting v) => v.VariableName == variable.Name);
                        //    if (startupVariableSetting != null)
                        //    {
                        //        startupVariableSetting.Value = variable.BaseValue;
                        //    }
                        //}
                    }
                }
                return true;
            }
            return false;
        }

        public void AddToDataTable(AssayData assayData)
        {
            ThreadSafeObservableCollection<DataTableDescription> dataTables = base.ProgramManager.CurrentProgram.DataTables;
            if (!dataTables.Any((DataTableDescription t) => t.Name == "Schedule"))
            {
                CreateOrClearTable();
            }
            else if (!GetColumnInfo().Any((ColumnInfo c) => c.Name == "EndTime"))
            {
                DeleteTable();
                CreateOrClearTable();
            }
            else if (!GetColumnInfo().Any((ColumnInfo c) => c.Name == "Output"))
            {
                DeleteTable();
                CreateOrClearTable();
            }
            Dictionary<string, string> currentValues = assayData.GetCurrentValues();
            InsertOnly(base.ScheduleTableName, currentValues.Keys.ToArray(), currentValues.Values.ToArray());
            if (!dataTables.Any((DataTableDescription t) => t.Name == ScheduleDataTableAccess.GetCleanName(assayData.Assay.Name + "_Variables")))
            {
                CreateOrClearTable(ScheduleDataTableAccess.GetCleanName(assayData.Assay.Name + "_Variables"), AssayData.VariableTableHeaders);
            }
        }

        public override void UpdateAnyDateTimeRowCellsToNewDateTimeFormat(string currentDateTimeFormat, string newDateTimeFormat)
        {
            foreach (string[] allRow in GetAllRows())
            {
                string rowRunId = allRow.GetRowRunId();
                UpdateDateTimeRowCellToNewDateTimeFormatIfDifferent(rowRunId, "StartTime", allRow.GetRowStartTime(), currentDateTimeFormat, newDateTimeFormat);
                UpdateDateTimeRowCellToNewDateTimeFormatIfDifferent(rowRunId, "EndTime", allRow.GetRowEndTime(), currentDateTimeFormat, newDateTimeFormat);
            }
        }
    }
}
