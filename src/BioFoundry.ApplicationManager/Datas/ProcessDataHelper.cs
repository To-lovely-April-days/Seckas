using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public static class ProcessDataHelper
    {
        private static RuntimeDataManager DataTablePrivate;

        private static ProgramManager ProgramManagerPrivate;

        public static RuntimeDataManager DataTable
        {
            get
            {
                if (DataTablePrivate == null)
                {
                    DataTablePrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                }
                return DataTablePrivate;
            }
        }

        public static ProgramManager ProgramManager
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

        public static string GetPlateProcessRuntimeTableName(PlateProcess plateProcess)
        {
            return DataTable.CleanName(plateProcess.Parent.Name + "_" + plateProcess.Name + "_Runtime");
        }

        public static void UpdateAllAssayTables()
        {
            if (ProgramManager.CurrentProgram == null)
            {
                return;
            }
            Program currentProgram = ProgramManager.CurrentProgram;
            foreach (WorkcellProcess assay in currentProgram.Assays)
            {
                DataTableDescription[] array = currentProgram.DataTables.Where((DataTableDescription t) => t.Name.StartsWith(assay.Name)).ToArray();
                foreach (DataTableDescription dataTableDescription in array)
                {
                    DataTable.DeleteTable(dataTableDescription.Name);
                }
                foreach (PlateProcess item in assay.SubProcesses.Cast<PlateProcess>())
                {
                    OnPlateProcessAdded(item);
                }
                if (assay.StartupProcess.Parent == null)
                {
                    assay.StartupProcess.Parent = assay;
                }
                if (assay.ShutdownProcess.Parent == null)
                {
                    assay.ShutdownProcess.Parent = assay;
                }
            }
            DataTable.RefreshAndSyncProgramTableInfo();
        }

        public static void OnPlateProcessAdded(PlateProcess plateProcess)
        {
            if (!DataTable.IsConnected)
            {
                return;
            }
            string tableName = GetPlateProcessRuntimeTableName(plateProcess);
            List<string> headers = new List<string> { "Barcode", "Location", "Canceled", "Is Sealed", "Is Lidded", "Owns Lid", "Lid Location", "Labware Type", "Data", "Complete" };
            ValidationResult validationResult = new NoDuplicateProcessNamesRule().Validate(plateProcess);
            if (validationResult.Level == ValidationLevel.Error)
            {
                throw new InvalidOperationException(validationResult.Message);
            }
            foreach (Process item in plateProcess.SubProcesses.Where((Process p) => !(p is EmptyProcess)))
            {
                if (item is PoolProcess)
                {
                    foreach (Process subProcess in item.SubProcesses)
                    {
                        string name = ((subProcess is InstrumentProcess) ? ((subProcess as InstrumentProcess).InstrumentInstanceName + "_" + subProcess.Name) : subProcess.Name);
                        SetHeaders(ref headers, name, subProcess);
                    }
                }
                else
                {
                    string name2 = ((item is InstrumentProcess) ? ((item as InstrumentProcess).InstrumentInstanceName + "_" + item.Name) : item.Name);
                    if (!(item is WorkflowProcess))
                    {
                        SetHeaders(ref headers, name2, item);
                    }
                }
            }
            DataTableDescription dataTableDescription = ProgramManager.CurrentProgram.DataTables.Where((DataTableDescription t) => t.Name == tableName).FirstOrDefault();
            bool flag = false;
            if (dataTableDescription != null)
            {
                flag = ColumnInfosMatchHeaders(dataTableDescription, headers);
                if (!flag)
                {
                    ProgramManager.CurrentProgram.DataTables.Remove(dataTableDescription);
                    DataTable.CreateOrClearTable(dataTableDescription.Name, headers);
                }
            }
            if (!flag)
            {
                ProgramManager.CurrentProgram.DataTables.Add(new DataTableDescription
                {
                    Name = tableName,
                    ClearAtBeginningOfRun = true,
                    ColumnInfos = new List<ColumnInfo>(headers.Select((string h) => new ColumnInfo
                    {
                        Name = h,
                        Type = "TEXT"
                    }))
                });
            }
        }

        private static bool ColumnInfosMatchHeaders(DataTableDescription table, List<string> headers)
        {
            if (headers.Count != table.ColumnInfos.Count)
            {
                return false;
            }
            foreach (string header in headers)
            {
                if (!table.ColumnInfos.Any((ColumnInfo c) => c.Name == header))
                {
                    return false;
                }
            }
            return true;
        }

        public static List<string> GetSubProcessNames(PlateProcess plateProcess)
        {
            return (from p in GetSubProcesses(plateProcess)
                    select (!(p is InstrumentProcess)) ? p.Name : ((p as InstrumentProcess).InstrumentInstanceName + "_" + p.Name)).ToList();
        }

        public static List<Process> GetSubProcesses(PlateProcess plateProcess)
        {
            List<Process> list = new List<Process>();
            foreach (Process item in plateProcess.SubProcesses.Where((Process p) => !(p is EmptyProcess)))
            {
                if (item is PoolProcess)
                {
                    foreach (Process subProcess in item.SubProcesses)
                    {
                        list.Add(subProcess);
                    }
                }
                else
                {
                    list.Add(item);
                }
            }
            return list;
        }

        private static void SetHeaders(ref List<string> headers, string name, Process process)
        {
            headers.Add(DataTable.CleanName(name) + "_Start");
            headers.Add(DataTable.CleanName(name) + "_End");
            if (process is InstrumentProcess && (process as InstrumentProcess).Category == ProcessCategory.Incubate)
            {
                headers.Add(DataTable.CleanName((process as InstrumentProcess).InstrumentInstanceName + "_" + process.Name + "_Duration"));
            }
        }

        public static void OnPlateProcessRemoved(PlateProcess plateProcess)
        {
            if (DataTable.IsConnected)
            {
                string tableName = GetPlateProcessRuntimeTableName(plateProcess);
                DataTableDescription dataTableDescription = ProgramManager.CurrentProgram.DataTables.FirstOrDefault((DataTableDescription t) => t.Name == tableName);
                if (dataTableDescription != null)
                {
                    ProgramManager.CurrentProgram.DataTables.Remove(dataTableDescription);
                }
                DataTable.DeleteTable(tableName);
            }
        }
    }
}
