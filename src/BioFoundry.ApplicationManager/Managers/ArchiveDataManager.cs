using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export]
    [Export(typeof(IService))]
    public class ArchiveDataManager : DatabaseManager, IPartImportsSatisfiedNotification, IService, IDisposable
    {
        [Import]
        private ProgramManager ProgramManager;
        private ConfigurationManager ConfigurationManagerPrivate;
        private RuntimeDataManager RuntimeDataManagerPrivate;
        private DataTable DataTablePrivate;
        private string SelectedNamePrivate;
        private TimeSpan PixelLengthPrivate = TimeSpan.FromSeconds(1.0);

        public ConfigurationManager ConfigurationManager
        {
            get
            {
                if (ConfigurationManagerPrivate == null)
                {
                    ConfigurationManagerPrivate = BootStrapper.GetInstance<ConfigurationManager>();
                }
                return ConfigurationManagerPrivate;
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

        public DataTable DataTable
        {
            get
            {
                return DataTablePrivate;
            }
            set
            {
             SetProperty(ref DataTablePrivate, value);
            }
        }

        public ObservableCollection<string> TableNames => new ObservableCollection<string>(GetTableNames().ToList());

        public string SelectedName
        {
            get
            {
                return SelectedNamePrivate;
            }
            set
            {
                if (SelectedNamePrivate != value)
                {
                   SetProperty(ref SelectedNamePrivate, value);
                    UpdateGanttChart();
                    UpdateDataTable();
                }
            }
        }


        #region
        // todo: 排程甘特图暂时不做

        //private ObservableCollection<IGanttTask> AssaySchedulePrivate = new ObservableCollection<IGanttTask>();
        //private DateRange GanttVisibleRangePrivate = new DateRange(new DateTime(2012, 1, 1), new DateTime(2012, 5, 1));
        //public ObservableCollection<IGanttTask> AssaySchedule
        //{
        //    get
        //    {
        //        return AssaySchedulePrivate;
        //    }
        //    set
        //    {
        //        if (AssaySchedulePrivate != value)
        //        {
        //            AssaySchedulePrivate = value;
        //            OnPropertyChanged("AssaySchedule");
        //        }
        //    }
        //}

        //public DateRange GanttVisibleRange
        //{
        //    get
        //    {
        //        return GanttVisibleRangePrivate;
        //    }
        //    set
        //    {
        //        if (GanttVisibleRangePrivate != value)
        //        {
        //            GanttVisibleRangePrivate = value;
        //            OnPropertyChanged("GanttVisibleRange");
        //        }
        //    }
        //}

        //public TimeSpan PixelLength
        //{
        //    get
        //    {
        //        return PixelLengthPrivate;
        //    }
        //    set
        //    {
        //        if (PixelLengthPrivate != value)
        //        {
        //            PixelLengthPrivate = value;
        //            OnPropertyChanged("PixelLength");
        //        }
        //    }
        //} 
        #endregion

        public XRelayCommand SaveTable { get; set; }

        public XRelayCommand Refresh { get; set; }

        public ArchiveDataManager()
        {
            SaveTable = new XRelayCommand(delegate
            {
                if (DataTable != null)
                {
                    Save(SelectedName, DataTable);
                }
                UpdateGanttChart();
            });
            Refresh = new XRelayCommand(delegate
            {
                UpdateGanttChart();
                UpdateDataTable();
            });
        }

        public void OnImportsSatisfied()
        {
        }

        private void LoadTables(string fileName)
        {
            try
            {
                if (ProgramManager.CurrentProgram.ArchiveTables == null)
                {
                    ProgramManager.CurrentProgram.ArchiveTables = new ObservableCollection<DataTableDescription>();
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
        }

        public double GetAvgAssayTimeInMin(WorkcellProcess assay, out int numberOfPlates)
        {
            double num = -1.0;
            int num2 = 0;
            numberOfPlates = 0;
            string text = CleanName(assay.Name + " Summary");
            if (!GetTableNames().ToList().Contains(text))
            {
                return -1.0;
            }
            foreach (string[] item in GetAllRows(text, new string[4] { "Start_Time", "End_Time", "Completion_Status", "Total_Plates" }).ToList())
            {
                if (item[2] == "Completed")
                {
                    DateTime result = default(DateTime);
                    DateTime result2 = default(DateTime);
                    if (!DateTime.TryParse(item[0], out result))
                    {
                        throw new InvalidOperationException("Could not parse a start time from '" + item[0] + "'");
                    }
                    if (!DateTime.TryParse(item[1], out result2))
                    {
                        throw new InvalidOperationException("Could not parse an end time from '" + item[1] + "'");
                    }
                    num += (result2 - result).TotalMinutes;
                    num2++;
                    int result3 = 0;
                    if (!int.TryParse(item[3], out result3))
                    {
                        throw new InvalidOperationException("Could not parse a number of plates from '" + item[3] + "'");
                    }
                    numberOfPlates += result3;
                }
            }
            double result4 = -1.0;
            if (num2 > 0)
            {
                result4 = num / (double)num2;
                numberOfPlates /= num2;
            }
            return result4;
        }

        public void ArchiveCompletedRun(WorkcellProcess assay)
        {
            try
            {
                RecordSummary(assay, "Completed");
                ArchiveGanttTable(assay);
                CheckForTablesToDelete();
            }
            catch (Exception exception)
            {
                Log.LogException(exception, LanguageManager.Instance.GetLangValue("ArchiveCompletedRun in ArchiveDataManager"));
            }
        }

        public void ArchiveCanceledRun(WorkcellProcess assay)
        {
            try
            {
                RecordSummary(assay, "Canceled");
                ArchiveGanttTable(assay);
                CheckForTablesToDelete();
            }
            catch (Exception exception)
            {
                Log.LogException(exception, LanguageManager.Instance.GetLangValue("Logging canceled run in ArchiveDataManager."));
            }
        }

        private void RecordSummary(WorkcellProcess assay, string completionStatus)
        {
            try
            {
                string text = CleanName(assay.Name + " Summary");
                CreateSummaryTable(assay, text);
                string text2 = (from ad in ProgramManager.CurrentProgram.ScheduleDataTableManager.GetFromTable().ToList()
                                where ad.RunId == assay.CurrentRunID
                                select ad).FirstOrDefault().StartTime.ToString();
                string text3 = DateTime.Now.ToString();
                int totalPlates = GetTotalPlates(assay);
                string[] headers = new string[4]
                {
                    CleanName("Start Time"),
                    CleanName("End Time"),
                    CleanName("Completion Status"),
                    CleanName("Total Plates")
                };
                string[] values = new string[4]
                {
                    text2,
                    text3,
                    completionStatus,
                    totalPlates.ToString()
                };
                InsertOnly(text, headers, values);
            }
            catch (Exception exception)
            {
                Log.LogException(exception, LanguageManager.Instance.GetLangValue("Archive Manager Record Summary"));
            }
        }

        private int GetTotalPlates(WorkcellProcess assay)
        {
            int num = 0;
            foreach (string item in assay.SubProcesses.Select((Process p) => p.Name).ToList())
            {
                string tableName = RuntimeDataManager.CleanName(assay.Name + " " + item + " Runtime");
                List<string[]> list = RuntimeDataManager.GetAllRows(tableName, new string[1] { "Barcode" }).ToList();
                num += list.Count;
            }
            return num;
        }

        private void CreateSummaryTable(WorkcellProcess assay, string tableName)
        {
            if (!ContainsTable(CleanName(tableName)))
            {
                List<string> columns = new List<string> { "Start Time", "End Time", "Completion Status", "Total Plates" };
                CreateOrClearTable(CleanName(tableName), columns);
            }
        }

        private void CheckForTablesToDelete()
        {
            if (!ConfigurationManager.ContainsKey("DaysToKeepArchivedTables"))
            {
                ConfigurationManager.Create("DaysToKeepArchivedTables", 365);
            }
            int orDefault = ConfigurationManager.GetOrDefault("DaysToKeepArchivedTables", 365);
            foreach (string item in GetTableNames().ToList())
            {
                if (!item.EndsWith("Summary"))
                {
                    string s = item.Substring(item.Length - 19, 19);
                    DateTime result = default(DateTime);
                    if (!DateTime.TryParseExact(s, "yyyy_MM_dd_HH_mm_ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
                    {
                        Log.WriteLine("Archive Data Manager could not parse a date from the archived table name " + item);
                    }
                    if (result < DateTime.Now.Subtract(TimeSpan.FromDays(orDefault)))
                    {
                        DeleteTable(item);
                    }
                }
            }
        }

        private void ArchiveGanttTable(WorkcellProcess assay)
        {
            foreach (PlateProcess subProcess in assay.SubProcesses)
            {
                string tableName = CleanName(assay.Name + " " + subProcess.Name + " Runtime");
                List<ColumnInfo> source = RuntimeDataManager.GetColumnInfo(tableName).ToList();
                List<string[]> list = RuntimeDataManager.GetAllRows(tableName, source.Select((ColumnInfo c) => CleanName(c.Name)).ToArray()).ToList();
                string id = assay.CurrentRunID;
                IAssayData assayData = (from ad in ProgramManager.CurrentProgram.ScheduleDataTableManager.GetFromTable().ToList()
                                        where ad.RunId == id
                                        select ad).FirstOrDefault();
                DateTime dateTime = default(DateTime);
                if (assayData != null && assayData.StartTime.HasValue)
                {
                    dateTime = assayData.StartTime.Value;
                    string text = CleanName(assay.Name + " " + subProcess.Name + " " + dateTime.ToString("yyyy MM dd HH:mm:ss"));
                    CreateOrClearTable(text, source.Select((ColumnInfo c) => CleanName(c.Name)));
                    for (int i = 0; i < list.Count; i++)
                    {
                        InsertOnly(text, source.Select((ColumnInfo c) => CleanName(c.Name)).ToArray(), list[i]);
                    }
                    continue;
                }
                throw new InvalidOperationException("Archive Data Manager could not find the start time for workcell process with ID: '" + id + "'");
            }
            RefreshAndSyncProgramTableInfo();
        }

        private void CreateArchiveTable(WorkcellProcess assay)
        {
            foreach (PlateProcess subProcess in assay.SubProcesses)
            {
                List<string> subProcessNames = ProcessDataHelper.GetSubProcessNames(subProcess);
                List<string> list = new List<string>();
                foreach (string item2 in subProcessNames)
                {
                    list.Add(CleanName(item2 + " Start"));
                    list.Add(CleanName(item2 + " End"));
                }
                list.Insert(0, "Barcode");
                subProcessNames.Insert(0, "Barcode");
                string id = assay.CurrentRunID;
                IAssayData assayData = (from ad in ProgramManager.CurrentProgram.ScheduleDataTableManager.GetFromTable().ToList()
                                        where ad.RunId == id
                                        select ad).FirstOrDefault();
                DateTime dateTime = default(DateTime);
                if (assayData != null && assayData.StartTime.HasValue)
                {
                    dateTime = assayData.StartTime.Value;
                    string text = CleanName(assay.Name + " " + subProcess.Name + " " + dateTime.ToString());
                    if (!ContainsTable(text))
                    {
                        CreateOrClearTable(text, subProcessNames);
                    }
                    string tableName = CleanName(assay.Name + " " + subProcess.Name + " Runtime");
                    foreach (string[] item3 in RuntimeDataManager.GetAllRows(tableName, list.ToArray()).ToList())
                    {
                        List<string> list2 = new List<string>();
                        list2.Add(item3[0]);
                        int num = (item3.Length - 1) / 2;
                        for (int i = 0; i < num; i++)
                        {
                            string item = "Not Started";
                            int num2 = 1 + 2 * i;
                            int num3 = 2 + 2 * i;
                            DateTime result = default(DateTime);
                            if (DateTime.TryParse(item3[num2], out result))
                            {
                                DateTime result2 = default(DateTime);
                                item = ((!DateTime.TryParse(item3[num3], out result2)) ? "Not Finished" : (result2 - result).ToString());
                            }
                            list2.Add(item);
                        }
                        for (int j = 0; j < subProcessNames.Count; j++)
                        {
                            subProcessNames[j] = CleanName(subProcessNames[j]);
                        }
                        InsertOnly(text, subProcessNames.ToArray(), list2.ToArray());
                    }
                    continue;
                }
                throw new InvalidOperationException("Archive Data Manager could not find the start time for workcell process with ID: '" + id + "'");
            }
            RefreshAndSyncProgramTableInfo();
        }

        public void UpdateDataTable()
        {
            if (!string.IsNullOrEmpty(SelectedName))
            {
                DataTable = GetTable(SelectedName);
            }
        }

        private void UpdateGanttChart()
        {
            //if (string.IsNullOrWhiteSpace(SelectedName))
            //{
            //    return;
            //}
            //try
            //{
            //    List<GanttTask> tasks = new List<GanttTask>();
            //    string selectedName = SelectedName;
            //    List<string> list = (from c in GetColumnInfo(selectedName).ToList()
            //                         select c.Name).ToList();
            //    foreach (string[] item in GetAllRows(selectedName, list.ToArray()).ToList())
            //    {
            //        GanttTask ganttTask = new GanttTask();
            //        ganttTask.Title = item[0];
            //        Dictionary<string, string> dictionary = new Dictionary<string, string>();
            //        int num = 0;
            //        foreach (string item2 in list)
            //        {
            //            dictionary.Add(item2, item[num]);
            //            num++;
            //        }
            //        foreach (string key in dictionary.Keys)
            //        {
            //            if (!key.Trim().EndsWith("Start"))
            //            {
            //                continue;
            //            }
            //            string text = dictionary[key];
            //            if (string.IsNullOrWhiteSpace(text) || !DateTime.TryParse(text, out var result))
            //            {
            //                continue;
            //            }
            //            GanttTask ganttTask2 = new GanttTask(result, result.AddSeconds(1.0));
            //            string rootWord = key.Trim().TrimEnd("Start".ToCharArray());
            //            string text2 = dictionary.Keys.Where((string k) => k.Trim().EndsWith("End") && k.Trim().StartsWith(rootWord)).FirstOrDefault();
            //            if (!string.IsNullOrWhiteSpace(text2))
            //            {
            //                DateTime result2 = DateTime.Now;
            //                if (!string.IsNullOrWhiteSpace(dictionary[text2]) && DateTime.TryParse(dictionary[text2], out result2))
            //                {
            //                    ganttTask2.End = result2;
            //                }
            //            }
            //            ganttTask2.Title = rootWord.Trim("_".ToCharArray());
            //            ganttTask.Children.Add(ganttTask2);
            //        }
            //        if (ganttTask.Children.Count > 0)
            //        {
            //            ganttTask.Start = ganttTask.Children[0].Start;
            //            ganttTask.End = ganttTask.Children[0].End;
            //        }
            //        foreach (IGanttTask child in ganttTask.Children)
            //        {
            //            if (child.Start < ganttTask.Start)
            //            {
            //                ganttTask.Start = child.Start;
            //            }
            //            if (child.End > ganttTask.End)
            //            {
            //                ganttTask.End = child.End;
            //            }
            //        }
            //        tasks.Add(ganttTask);
            //    }
            //    Application.Current.Dispatcher.Invoke(delegate
            //    {
            //        AssaySchedule.Clear();
            //        foreach (GanttTask item3 in tasks)
            //        {
            //            AssaySchedule.Add(item3);
            //        }
            //    });
            //    DateTime dateTime = DateTime.Now;
            //    DateTime dateTime2 = DateTime.Now.AddMinutes(15.0);
            //    foreach (GanttTask item4 in tasks)
            //    {
            //        if (item4.Start < dateTime)
            //        {
            //            dateTime = item4.Start;
            //        }
            //        if (item4.End > dateTime2)
            //        {
            //            dateTime2 = item4.End.AddMinutes(2.0);
            //        }
            //    }
            //    GanttVisibleRange = new DateRange(dateTime, dateTime2);
            //}
            //catch (Exception ex)
            //{
            //    Log.WriteLine("Gantt Chart - Error updating: " + ex.Message);
            //}
        }

        public void Intitialize()
        {
        }

        public void Dispose()
        {
        }
    }
}
