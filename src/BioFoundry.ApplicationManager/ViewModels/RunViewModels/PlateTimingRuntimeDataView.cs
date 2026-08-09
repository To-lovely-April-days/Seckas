using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Gantts;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.ViewModels
{
    [Export(typeof(IRuntimeDataView))]
    public class PlateTimingRuntimeDataView : BindableBase, IRuntimeDataView
    {
        private DataTableDescription SelectedTable;

        private RuntimeDataManager RuntimeDataManagerPrivate;

        private PlateTimingView ViewPrivate;

        public RunTimingSummary TimingSummary { get; set; } = new RunTimingSummary();


        [Import]
        public ProgramManager ProgramManager { get; set; }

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

        public ObservableCollection<PlateTimingData> TimingData { get; set; }

        public object View => ViewPrivate;

        public string Name => "Plate Timing";

        public PlateTimingRuntimeDataView()
        {
            TimingData = new ObservableCollection<PlateTimingData>();
            ViewPrivate = new PlateTimingView
            {
                DataContext = this
            };
            BootStrapper.GetInstance<IMessagingService>().Subscribe<ProgramClosedMessage>(delegate
            {
                if (TimingData != null)
                {
                    TimingData.Clear();
                }
            });
        }

        public void UpdateSelectedTable(DataTableDescription dataTableDescription)
        {
            SelectedTable = dataTableDescription;
        }

        private bool PlateProcessMatchesTableName(WorkcellProcess assay, PlateProcess plateProcessToMatch)
        {
            if (SelectedTable == null)
            {
                throw new InvalidOperationException("Could not match plate process to selected table as selected table was null");
            }
            string text = RuntimeDataManager.CleanName(assay.Name + " " + plateProcessToMatch.Name + " Runtime");
            if (SelectedTable.Name == text)
            {
                return true;
            }
            return false;
        }

        private PlateProcess FindPlateProcessFromSelectedTable()
        {
            if (SelectedTable == null)
            {
                throw new InvalidOperationException("Could not match plate process to selected table as selected table was null");
            }
            foreach (WorkcellProcess assay in ProgramManager.CurrentProgram.Assays)
            {
                if (PlateProcessMatchesTableName(assay, assay.StartupProcess))
                {
                    return assay.StartupProcess;
                }
                if (PlateProcessMatchesTableName(assay, assay.ShutdownProcess))
                {
                    return assay.ShutdownProcess;
                }
                foreach (Process subProcess in assay.SubProcesses)
                {
                    if (subProcess is PlateProcess && PlateProcessMatchesTableName(assay, subProcess as PlateProcess))
                    {
                        return subProcess as PlateProcess;
                    }
                }
            }
            return null;
        }

        public void ClearAssaySchedule()
        {
            TimingData?.Clear();
        }

        public void Refresh()
        {
            if (SelectedTable == null)
            {
                return;
            }
            new List<double>();
            try
            {
                List<PlateTimingData> data = new List<PlateTimingData>();
                string name = SelectedTable.Name;
                if (FindPlateProcessFromSelectedTable() == null || ProgramManager.CurrentProgram == null)
                {
                    return;
                }
                List<string> list = (from c in RuntimeDataManager.GetColumnInfo(name).ToList()
                                     select c.Name).ToList();
                List<string[]> list2 = RuntimeDataManager.GetAllRows(name, list.ToArray()).ToList();
                int num = 0;
                foreach (string[] item3 in list2)
                {
                    PlateTimingData plateTimingData = new PlateTimingData();
                    plateTimingData.Barcode = item3[0];
                    data.Add(plateTimingData);
                    Dictionary<string, string> dictionary = new Dictionary<string, string>();
                    int num2 = 0;
                    foreach (string item4 in list)
                    {
                        dictionary.Add(item4, item3[num2]);
                        num2++;
                    }
                    int num3 = 0;
                    int num4 = 0;
                    foreach (string key3 in dictionary.Keys)
                    {
                        if (key3.Trim().EndsWith("Start"))
                        {
                            string text = dictionary[key3];
                            if (!string.IsNullOrWhiteSpace(text) && DateTime.TryParse(text, out var result))
                            {
                                if (!plateTimingData.Start.HasValue)
                                {
                                    plateTimingData.Start = result;
                                }
                                if (plateTimingData.Start.Value > result)
                                {
                                    plateTimingData.Start = result;
                                }
                                num3++;
                            }
                        }
                        else if (key3.Trim().EndsWith("End"))
                        {
                            string text2 = dictionary[key3];
                            if (!string.IsNullOrWhiteSpace(text2) && DateTime.TryParse(text2, out var result2))
                            {
                                if (!plateTimingData.End.HasValue)
                                {
                                    plateTimingData.End = result2;
                                }
                                if (plateTimingData.End.Value < result2)
                                {
                                    plateTimingData.End = result2;
                                }
                                num4++;
                            }
                        }
                        else
                        {
                            if (!key3.Trim().EndsWith("Duration"))
                            {
                                continue;
                            }
                            string key = key3.Trim().Replace("Duration", "Start");
                            string key2 = key3.Trim().Replace("Duration", "End");
                            DateTime result3 = DateTime.MinValue;
                            DateTime result4 = DateTime.MinValue;
                            if (dictionary.ContainsKey(key))
                            {
                                string text3 = dictionary[key];
                                if (!string.IsNullOrWhiteSpace(text3))
                                {
                                    DateTime.TryParse(text3, out result3);
                                }
                            }
                            if (dictionary.ContainsKey(key2))
                            {
                                string text4 = dictionary[key2];
                                if (!string.IsNullOrWhiteSpace(text4))
                                {
                                    DateTime.TryParse(text4, out result4);
                                }
                            }
                            if (result3 != DateTime.MinValue && result4 != DateTime.MinValue)
                            {
                                plateTimingData.Incubations.Add(new KeyValuePair<string, TimeSpan>(key3.Trim(), result4 - result3));
                            }
                        }
                    }
                    if (num4 > num)
                    {
                        num = num4;
                    }
                    plateTimingData.CompletedProcesses = num4;
                    if (num3 > 0 && num4 == num3)
                    {
                        plateTimingData.Complete = true;
                    }
                }
                TimeSpan zero = TimeSpan.Zero;
                int num5 = 0;
                foreach (PlateTimingData item5 in data)
                {
                    if (item5.CompletedProcesses < num)
                    {
                        item5.Complete = false;
                    }
                    if (!item5.Start.HasValue)
                    {
                        item5.Start = Clock.Get().Now;
                    }
                    if (!item5.End.HasValue)
                    {
                        item5.End = Clock.Get().Now;
                    }
                    if (item5.Start.HasValue && item5.End.HasValue)
                    {
                        item5.Time = item5.End.Value - item5.Start.Value;
                    }
                    else
                    {
                        item5.Time = TimeSpan.Zero;
                    }
                    if (item5.Complete)
                    {
                        zero += item5.Time;
                        num5++;
                    }
                }
                if (num5 == 0)
                {
                    num5 = 1;
                }
                double num6 = zero.TotalSeconds / (double)num5;
                if (double.IsInfinity(num6) || double.IsNaN(num6))
                {
                    num6 = 0.0;
                }
                TimeSpan timeSpan = TimeSpan.FromSeconds(Math.Round(num6));
                foreach (PlateTimingData item6 in data)
                {
                    item6.Deviation = timeSpan - item6.Time;
                }
                PlateTimingData[] array = TimingData.Where((PlateTimingData t) => !data.Any((PlateTimingData d) => d.Barcode == t.Barcode)).ToArray();
                foreach (PlateTimingData item2 in array)
                {
                    TimingData.Remove(item2);
                }
                foreach (PlateTimingData item in data)
                {
                    PlateTimingData plateTimingData2 = TimingData.FirstOrDefault((PlateTimingData i) => i.Barcode == item.Barcode);
                    if (plateTimingData2 == null)
                    {
                        plateTimingData2 = item;
                        TimingData.Add(item);
                    }
                    plateTimingData2.Start = item.Start;
                    plateTimingData2.End = item.End;
                    plateTimingData2.Time = item.Time;
                    double num7 = -1.0 * item.Deviation.TotalSeconds;
                    if (double.IsInfinity(num7) || double.IsNaN(num7))
                    {
                        num7 = 0.0;
                    }
                    plateTimingData2.Deviation = TimeSpan.FromSeconds(num7);
                    double num8 = plateTimingData2.Time.TotalSeconds / timeSpan.TotalSeconds * 100.0;
                    if (num8 > 100.0 || item.Complete)
                    {
                        num8 = 100.0;
                    }
                    plateTimingData2.Percentage = num8;
                }
                TimingSummary.Calculate(data);
            }
            catch (Exception ex)
            {
                Log.WriteLine("Plate Timing - Error updating: " + ex.Message);
            }
        }
    }
}
