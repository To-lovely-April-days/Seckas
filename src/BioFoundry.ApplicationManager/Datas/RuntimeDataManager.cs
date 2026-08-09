using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    [Export]
    [Export(typeof(IService))]
    public class RuntimeDataManager : DatabaseManager, IPartImportsSatisfiedNotification, IService, IDisposable
    {
        [Import]
        private ProgramManager ProgramManager;

        protected override void DebugLog(string text)
        {
        }

        public void OnImportsSatisfied()
        {
            base.MessagingService.Subscribe<ProgramLoadedMessage>(delegate
            {
                EstimatedDurationConversion.Clear();
            });
            base.MessagingService.Subscribe<ApplicationClosingMessage>(delegate
            {
                try
                {
                    Shutdown();
                }
                catch (Exception)
                {
                }
            });
            base.MessagingService.Subscribe<ProgramClosedMessage>(delegate
            {
                try
                {
                    Shutdown();
                }
                catch (Exception ex)
                {
                    _ = ex.Message;
                }
            });
        }

        public void OnProgramLoaded(Program program, bool inMemoryDb = false)
        {
            string text = (inMemoryDb ? ":memory:" : Path.Combine(program.RootFilePath + program.DataFolder ,"RuntimeDatabase.db"));
            if (base.FileName != text)
            {
                Shutdown();
            }
            LoadTables(text, program);
            base.FileName = text;
            base.CacheData = program.LocalConfigurationManager.GetOrDefault("Cache Runtime Data", defaultValue: false);
        }

        public void LoadTables(string fileName, Program program)
        {
            try
            {
                if (program.DataTables == null)
                {
                    ProgramManager.CurrentProgram.DataTables = new ThreadSafeObservableCollection<DataTableDescription>();
                }
                Shutdown();
                Connect(fileName);
                RefreshAndSyncProgramTableInfo();
            }
            catch (Exception ex)
            {
                UserInteraction.ShowMessageBox(LanguageManager.Instance.GetLangValue("Error loading data table") + base.FileName + ": " + ex.Message);
            }
        }

        public void RefreshAndSyncProgramTableInfo()
        {
            if (ProgramManager.CurrentProgram == null || ProgramManager.CurrentProgram.DataTables == null)
            {
                return;
            }
            List<string> list = new List<string>();
            foreach (string name in GetTableNames())
            {
                list.Add(name);
                if (!ProgramManager.CurrentProgram.DataTables.Any((DataTableDescription t) => t.Name == name))
                {
                    ProgramManager.CurrentProgram.DataTables.Add(new DataTableDescription
                    {
                        Name = name,
                        ClearAtBeginningOfRun = false,
                        ColumnInfos = new List<ColumnInfo>(GetColumnInfo(name))
                    });
                }
            }
            foreach (DataTableDescription table in ProgramManager.CurrentProgram.DataTables)
            {
                if (table.Name == "Schedule" && !table.ColumnInfos.Any((ColumnInfo ci) => ci.Name == "RunAfter"))
                {
                    table.ColumnInfos.Add(new ColumnInfo
                    {
                        Name = "RunAfter",
                        Type = "TEXT"
                    });
                    DeleteTable(table.Name);
                }
                if (table.Name == "Schedule" && !table.ColumnInfos.Any((ColumnInfo ci) => ci.Name == "Output"))
                {
                    table.ColumnInfos.Add(new ColumnInfo
                    {
                        Name = "Output",
                        Type = "TEXT"
                    });
                    DeleteTable(table.Name);
                }
                if (!list.Any((string n) => n == table.Name))
                {
                    CreateOrClearTable(table.Name, table.ColumnInfos.Select((ColumnInfo c) => c.Name));
                }
            }
            IGrouping<string, DataTableDescription>[] array = (from t in ProgramManager.CurrentProgram.DataTables
                                                               group t by t.Name).ToArray();
            foreach (IGrouping<string, DataTableDescription> source in array)
            {
                if (source.Count() <= 1)
                {
                    continue;
                }
                foreach (DataTableDescription item in source.Skip(1))
                {
                    ProgramManager.CurrentProgram.DataTables.Remove(item);
                }
            }
        }

        public ObservableCollection<DataTableDescription> GetDataTableDescriptions()
        {
            return GetDataTableDescriptions(refresh: true);
        }

        public ObservableCollection<DataTableDescription> GetDataTableDescriptions(bool refresh)
        {
            if (refresh)
            {
                RefreshAndSyncProgramTableInfo();
            }
            return ProgramManager.CurrentProgram.DataTables;
        }

        public ObservableCollection<DataTableDescription> GetRuntimeDataTables(List<WorkcellProcess> processes)
        {
            ObservableCollection<DataTableDescription> observableCollection = new ObservableCollection<DataTableDescription>();
            foreach (WorkcellProcess process in processes)
            {
                foreach (DataTableDescription runtimeDataTable in GetRuntimeDataTables(process))
                {
                    observableCollection.Add(runtimeDataTable);
                }
            }
            return observableCollection;
        }

        public ObservableCollection<DataTableDescription> GetRuntimeDataTables(WorkcellProcess process)
        {
            ObservableCollection<DataTableDescription> observableCollection = new ObservableCollection<DataTableDescription>();
            List<string> list = new List<string>
            {
                process.StartupProcess.Name,
                process.ShutdownProcess.Name
            };
            foreach (PlateProcess subProcess in process.SubProcesses)
            {
                list.Add(subProcess.Name);
            }
            foreach (DataTableDescription table in GetDataTableDescriptions(refresh: false))
            {
                if (list.Any((string n) => table.Name.StartsWith(CleanName(process.Name + " " + n)) && table.Name.Contains("Runtime")))
                {
                    observableCollection.Add(table);
                }
            }
            return observableCollection;
        }

        public List<DataTable> GetRuntimeData()
        {
            List<DataTable> list = new List<DataTable>();
            foreach (string item in GetTableNames().ToList())
            {
                List<ColumnInfo> list2 = GetColumnInfo(item).ToList();
                List<string[]> list3 = GetAllRows(item, list2.Select((ColumnInfo h) => h.Name).ToArray()).ToList();
                DataTable dataTable = new DataTable();
                foreach (ColumnInfo item2 in list2)
                {
                    dataTable.Columns.Add(item2.Name);
                }
                foreach (string[] item3 in list3)
                {
                    DataRowCollection rows = dataTable.Rows;
                    object[] values = item3;
                    rows.Add(values);
                }
                list.Add(dataTable);
                dataTable.TableName = item;
            }
            return list;
        }

        public void Intitialize()
        {
        }

        public void Dispose()
        {
        }
    }
}
