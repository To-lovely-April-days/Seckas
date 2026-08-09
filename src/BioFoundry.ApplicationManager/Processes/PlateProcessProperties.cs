using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Scheduling;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Processes
{
    public class PlateProcessProperties
    {
        private const bool TRACE = true;

        public const string NO_VALID_PROCESSES_ERR = "The Assay Planner tool requires at least one valid Plate Process. The process must contain a storage instrument with a strategy that can be set to 'From Worklist'.";
        public const string WRONG_STRATEGY_LONG_MSG = "This Plate Process can be used but the GetPlate strategy will have to be set to either 'From Worklist' or 'From Queue', and the parameter 'End If Empty' set to false.";
        public const string NO_SUITABLE_STRATEGY_ERROR = "The Assay Planner tool requires at least one Plate Process where the storage has a strategy set to either 'From Worklist' or 'From Queue', and the parameter 'End If Empty' set to false.";
        public const string NO_GET_PLATE_MSG = "A batch can not be created using this Plate Process as it does not start with a valid storage access process.";
        public const string WRONG_STRATEGY_SHORT_MSG = "A batch can be created but the Plate Process Strategy must be changed.";

        private const string FROM_WORKLIST = "From Worklist";

        public string WorkcellProcessName { get; protected set; }

        public string PlateProcessName { get; protected set; }

        public bool WorkcellProcessCompiles => string.IsNullOrEmpty(WorkcellProcessCompileError);

        public string WorkcellProcessCompileError { get; protected set; }

        public bool WorkcellProcessHasValidStartupProcess { get; set; }

        public bool WorkcellProcessHasValidShutdownProcess { get; set; }

        public bool WorkcellProcessHasAnyNonEmptyPlateProcesses { get; set; }

        public bool IsTableNameDuplicated { get; set; }

        public bool IsMultipleGetsWithDifferentTables { get; set; }

        public Dictionary<InstrumentProcess, string> GetFromStorage_InstrumentProcesses { get; protected set; }

        public bool IsValidStrategySelected
        {
            get
            {
                if (GetFromStorage_InstrumentProcesses != null && GetFromStorage_InstrumentProcesses.Any())
                {
                    return !GetFromStorage_InstrumentProcesses.Values.Where((string w) => string.IsNullOrEmpty(w)).Any();
                }
                return false;
            }
        }

        public bool IsWorkcellDeadlockDetectionEnabled { get; protected set; }

        public bool IsEmptyProcess { get; protected set; }

        public bool IsReadyToSchedule
        {
            get
            {
                if (!IsTableNameDuplicated && !IsMultipleGetsWithDifferentTables && IsValidStrategySelected && !IsWorkcellDeadlockDetectionEnabled)
                {
                    return !IsEmptyProcess;
                }
                return false;
            }
        }

        public static string EmptyProcessName { get; private set; } = new EmptyProcess().Name;


        public override string ToString()
        {
            return "Plate process '" + PlateProcessName + "' in WorkcellProcess '" + WorkcellProcessName + "'";
        }

        public static bool IsEmptyPlateProcess(PlateProcess plateProcess)
        {
            if ((plateProcess == null || plateProcess.SubProcesses.Count != 0) && !string.IsNullOrEmpty(plateProcess.SubProcesses[0].Name))
            {
                return plateProcess.SubProcesses[0].Name == EmptyProcessName;
            }
            return true;
        }

        public static List<PlateProcessProperties> AssemblePlateProcessProperties(Program program, List<PlateProcessProperties> differentTableNames, Dictionary<string, List<PlateProcessProperties>> duplicateTableNameOwners)
        {
            List<PlateProcessProperties> list = new List<PlateProcessProperties>();
            differentTableNames.Clear();
            duplicateTableNameOwners.Clear();
            List<WorkcellProcess> list2 = new List<WorkcellProcess>(program.Assays);
            if (program.AutoGenerateProcesses)
            {
                ProcessDataHelper.UpdateAllAssayTables();
            }
            foreach (WorkcellProcess item in list2)
            {
                bool workcellProcessHasAnyNonEmptyPlateProcesses = item.SubProcesses.Where((Process p) => !IsEmptyPlateProcess(p as PlateProcess)).Any();
                foreach (Process subProcess in item.SubProcesses)
                {
                    try
                    {
                        PlateProcess plateProcess = subProcess as PlateProcess;
                        PlateProcessProperties plateProcessProperties = new PlateProcessProperties();
                        plateProcessProperties.WorkcellProcessName = item.Name;
                        plateProcessProperties.WorkcellProcessHasValidStartupProcess = !IsEmptyPlateProcess(item.StartupProcess);
                        plateProcessProperties.WorkcellProcessHasValidShutdownProcess = !IsEmptyPlateProcess(item.ShutdownProcess);
                        plateProcessProperties.PlateProcessName = plateProcess.Name;
                        plateProcessProperties.IsWorkcellDeadlockDetectionEnabled = item.EnableDeadlockDetection;
                        plateProcessProperties.GetFromStorage_InstrumentProcesses = new Dictionary<InstrumentProcess, string>();
                        Process process = plateProcess.SubProcesses.FirstOrDefault();
                        StoragePoolProcess storagePoolProcess = process as StoragePoolProcess;
                        InstrumentProcess instrumentProcess = process as InstrumentProcess;
                        if (instrumentProcess != null || storagePoolProcess != null)
                        {
                            try
                            {
                                if (storagePoolProcess != null)
                                {
                                    plateProcessProperties.GetFromStorage_InstrumentProcesses = storagePoolProcess.SubProcesses.Select((Process s) => s as InstrumentProcess).ToList().ToDictionary((InstrumentProcess k) => k, (InstrumentProcess k) => "");
                                }
                                else
                                {
                                    plateProcessProperties.GetFromStorage_InstrumentProcesses.Add(instrumentProcess, "");
                                }
                                _ = plateProcessProperties.GetFromStorage_InstrumentProcesses.Count;
                            }
                            catch (Exception ex)
                            {
                                Trace.Write(ex.Message ?? "");
                            }
                        }
                        plateProcessProperties.IsTableNameDuplicated = false;
                        plateProcessProperties.IsMultipleGetsWithDifferentTables = false;
                        plateProcessProperties.IsEmptyProcess = IsEmptyPlateProcess(plateProcess);
                        plateProcessProperties.WorkcellProcessHasAnyNonEmptyPlateProcesses = workcellProcessHasAnyNonEmptyPlateProcesses;
                        list.Add(plateProcessProperties);
                    }
                    catch (Exception ex2)
                    {
                        Trace.Write(ex2.Message ?? "");
                    }
                }
            }
            foreach (PlateProcessProperties item2 in list)
            {
                item2.GenerateAllStorageTableNames();
                if (item2.GetFromStorage_InstrumentProcesses != null && item2.GetFromStorage_InstrumentProcesses.Values.Distinct().Count() != 1)
                {
                    differentTableNames.Add(item2);
                    item2.IsMultipleGetsWithDifferentTables = true;
                }
                if (item2.IsEmptyProcess || item2.GetFromStorage_InstrumentProcesses == null)
                {
                    continue;
                }
                foreach (KeyValuePair<InstrumentProcess, string> getFromStorage_InstrumentProcess in item2.GetFromStorage_InstrumentProcesses)
                {
                    if (getFromStorage_InstrumentProcess.Value != null)
                    {
                        if (duplicateTableNameOwners.Keys.Contains(getFromStorage_InstrumentProcess.Value))
                        {
                            duplicateTableNameOwners[getFromStorage_InstrumentProcess.Value].Add(item2);
                            continue;
                        }
                        duplicateTableNameOwners.Add(getFromStorage_InstrumentProcess.Value, new List<PlateProcessProperties> { item2 });
                    }
                }
            }
            foreach (string item3 in duplicateTableNameOwners.Keys.ToList())
            {
                duplicateTableNameOwners[item3] = duplicateTableNameOwners[item3].Distinct().ToList();
                if (duplicateTableNameOwners[item3].Count == 1)
                {
                    duplicateTableNameOwners.Remove(item3);
                }
            }
            foreach (KeyValuePair<string, List<PlateProcessProperties>> duplicateTableNameOwner in duplicateTableNameOwners)
            {
                duplicateTableNameOwner.Value.ForEach(delegate (PlateProcessProperties p)
                {
                    p.IsTableNameDuplicated = true;
                });
            }
            return list;
        }

        public static bool DoesWorkcellProcessHaveAnyValidProcesses(List<PlateProcessProperties> allPlateProcessProperties, string workcellProcessName)
        {
            List<PlateProcessProperties> list = allPlateProcessProperties.Where((PlateProcessProperties p) => p.WorkcellProcessName == workcellProcessName).ToList();
            if (!list.Any())
            {
                throw new InvalidOperationException("The Workcell Process '" + workcellProcessName + "' is not part of this collection");
            }
            if (!list[0].WorkcellProcessHasValidStartupProcess && !list[0].WorkcellProcessHasValidShutdownProcess)
            {
                return list.Where((PlateProcessProperties p) => !p.IsEmptyProcess).Any();
            }
            return true;
        }

        private void GenerateAllStorageTableNames()
        {
            if (GetFromStorage_InstrumentProcesses == null)
            {
                return;
            }
            foreach (InstrumentProcess item in GetFromStorage_InstrumentProcesses.Keys.ToList())
            {
                _ = item.SelectedStrategy;
                if (item.SelectedStrategy != null && item.SelectedStrategy.Name == "From Worklist")
                {
                    GetFromStorage_InstrumentProcesses[item] = ScheduleDataTableAccess.GetCleanName(item.SelectedStrategy.Parameters.GetValue<string>("Table Name"));
                }
                else
                {
                    GetFromStorage_InstrumentProcesses[item] = null;
                }
            }
        }

        public void SetValidStrategyAndTable(JobDataTableManager jobDataTableManager, WorkcellProcess workcellProcess)
        {
            foreach (InstrumentProcess ip in GetFromStorage_InstrumentProcesses.Keys.ToList())
            {
                ip.SelectedStrategy = ip.Strategies.First((ProcessExecutionStrategy s) => s.Name == "From Worklist");
                GetFromStorage_InstrumentProcesses[ip] = ScheduleDataTableAccess.GetCleanName(ip.SelectedStrategy.Parameters.GetValue<string>("Table Name"));
                ip.SelectedStrategy.Parameters.SetValue("End If Empty", value: true);
                if (!jobDataTableManager.ContainsTable(GetFromStorage_InstrumentProcesses[ip]))
                {
                    jobDataTableManager.CreateOrClearTable<TimePointWorklistItem>(GetFromStorage_InstrumentProcesses[ip]);
                    jobDataTableManager.RefreshAndSyncProgramTableInfo();
                    foreach (DataTableDescription item in from t in jobDataTableManager.GetDataTableDescriptions()
                                                          where t.Name == GetFromStorage_InstrumentProcesses[ip]
                                                          select t)
                    {
                        item.ClearAtBeginningOfRun = false;
                    }
                }
                jobDataTableManager.LoadCollectionFromTable<TimePointWorklistItem>(GetFromStorage_InstrumentProcesses[ip]);
                ip.SelectedStrategy.Parameters.SetValue("End If Empty", value: false);
                jobDataTableManager.LoadCollectionFromTable<TimePointWorklistItem>(GetFromStorage_InstrumentProcesses[ip]);
                ip.SelectedStrategy.Parameters.SetValue("End If Empty", value: true);
                ip.Finished();
                ip.SelectedStrategy.Parameters.SetValue("End If Empty", value: false);
            }
            workcellProcess.EnableDeadlockDetection = false;
        }
    }
}
