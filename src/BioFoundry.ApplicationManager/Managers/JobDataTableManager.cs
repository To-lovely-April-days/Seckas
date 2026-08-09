using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{

    public class JobDataTableManager : ScheduleDataTableAccess
    {
        public JobDataTableManager()
            : base("Job_Schedule", JobData.Headers, "WorkcellProcess")
        {
            base.DisallowedTableName = "Schedule";
        }

        protected override void RecordEndTimeOrDuration(string runId, DateTime endTime)
        {
            JobData fromTable = GetFromTable(runId);
            UpdateRow(runId, "Duration", (endTime - fromTable.StartTime.Value).ToString());
        }

        public void Cancel(JobData jobData)
        {
            string runId = jobData.RunId;
            WorkcellProcess assay = jobData.Assay;
            string scriptTitle = assay.OnCanceledScript;
            if (string.IsNullOrEmpty(scriptTitle))
            {
                return;
            }
            //Script script = base.Program.Scripts.FirstOrDefault((Script s) => s.Title == scriptTitle);
            //if (script == null)
            //{
            //    MessageBox.Show("Could not find script to run on canceled titled " + scriptTitle);
            //    return;
            //}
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
            if (base.Program.RuntimeInfo == null)
            {
                base.Program.RuntimeInfo = new RuntimeInfo();
            }
            RuntimeInfo runtimeInfo = base.Program.RuntimeInfo;
            //script.Run(parameters, runtimeInfo);
            //foreach (VariableBase variable in parameters.Variables)
            //{
            //    StartupVariableSetting startupVariableSetting = assay.StartupVariableSettings.FirstOrDefault((StartupVariableSetting v) => v.VariableName == variable.Name);
            //    if (startupVariableSetting != null)
            //    {
            //        startupVariableSetting.Value = variable.BaseValue;
            //    }
            //}
        }

        public void Delete(JobData jobData)
        {
            DeleteRow(jobData.RunId);
        }

        private void Update(JobData jobData, Dictionary<string, string> changed)
        {
            if (jobData.IsChanged)
            {
                if (changed.ContainsKey("RunId"))
                {
                    changed.Remove("RunId");
                }
                UpdateRow(jobData.RunId, changed.Keys.ToArray(), changed.Values.ToArray());
            }
        }

        public void Update(JobData jobData)
        {
            Update(jobData, jobData.Changed);
        }

        public void UpdateAll(JobData jobData)
        {
            Update(jobData, jobData.GetCurrentValues());
        }

        public JobData GetFromTable(string runId)
        {
            bool flag = false;
            if (!ContainsTable(base.ScheduleTableName))
            {
                flag = true;
                CreateOrClearTable();
            }
            JobData result = null;
            string[] array = GetAllRows().ToList().FirstOrDefault((string[] r) => r[0] == runId);
            if (array != null)
            {
                try
                {
                    result = JobData.Parse(array);
                }
                catch (Exception exception)
                {
                    DeleteRow(array[0]);
                    Log.LogException(exception, LanguageManager.Instance.GetLangValue("Parsing row in schedule table."));
                    flag = true;
                }
            }
            if (flag)
            {
                PublishTableChangeMessage();
            }
            return result;
        }

        public override IEnumerable<IAssayData> GetFromTable()
        {
            bool flag = false;
            if (!ContainsTable(base.ScheduleTableName))
            {
                flag = true;
                CreateOrClearTable();
            }
            List<JobData> list = new List<JobData>();
            foreach (string[] item in GetAllRows().ToList())
            {
                try
                {
                    list.Add(JobData.Parse(item));
                }
                catch (Exception exception)
                {
                    DeleteRow(item[0]);
                    Log.LogException(exception, LanguageManager.Instance.GetLangValue("Parsing row in schedule table."));
                    flag = true;
                }
            }
            if (flag)
            {
                PublishTableChangeMessage();
            }
            return ((IEnumerable<JobData>)list).Select((Func<JobData, IAssayData>)((JobData j) => j));
        }

        public bool EditPrompt(JobData jobData)
        {
            bool? flag = true;
            if (flag.HasValue && flag.Value)
            {
                string scriptTitle = jobData.Assay.OnScheduledScript;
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
                        foreach (StartupVariableSetting startupVariableSetting2 in jobData.Assay.StartupVariableSettings)
                        {
                            parameters.Variables.Add(new StringVariable(startupVariableSetting2.VariableName)
                            {
                                BaseValue = startupVariableSetting2.Value
                            });
                        }
                        parameters.Variables.Add(new StringVariable("Workcell Process Run ID")
                        {
                            BaseValue = jobData.RunId
                        });
                        if (BootStrapCache.ProgramManager.CurrentProgram.RuntimeInfo == null)
                        {
                            BootStrapCache.ProgramManager.CurrentProgram.RuntimeInfo = new RuntimeInfo();
                        }
                        RuntimeInfo runtimeInfo = BootStrapCache.ProgramManager.CurrentProgram.RuntimeInfo;
                        //script.Run(parameters, runtimeInfo);
                        //foreach (VariableBase variable in parameters.Variables)
                        //{
                        //    StartupVariableSetting startupVariableSetting = jobData.Assay.StartupVariableSettings.FirstOrDefault((StartupVariableSetting v) => v.VariableName == variable.Name);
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

        public void AddToDataTable(JobData jobData)
        {
            if (!ContainsTable(base.ScheduleTableName))
            {
                CreateOrClearTable();
            }
            Dictionary<string, string> currentValues = jobData.GetCurrentValues();
            InsertOnly(base.ScheduleTableName, currentValues.Keys.ToArray(), currentValues.Values.ToArray());
            string cleanName = ScheduleDataTableAccess.GetCleanName(jobData.Assay.Name + "_Variables");
            if (!GetTableNames().Any((string t) => t == cleanName))
            {
                CreateOrClearTable(cleanName, JobData.VariableTableHeaders);
            }
        }

        public override void UpdateAnyDateTimeRowCellsToNewDateTimeFormat(string currentDateTimeFormat, string newDateTimeFormat)
        {
            foreach (string[] allRow in GetAllRows())
            {
                string rowRunId = allRow.GetRowRunId();
                UpdateDateTimeRowCellToNewDateTimeFormatIfDifferent(rowRunId, "StartTime", allRow.GetRowStartTime(), currentDateTimeFormat, newDateTimeFormat);
                UpdateDateTimeRowCellToNewDateTimeFormatIfDifferent(rowRunId, "CreationDate", allRow.GetRowCreationDate(), currentDateTimeFormat, newDateTimeFormat);
            }
        }
    }
}
