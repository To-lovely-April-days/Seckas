using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Processes
{
    public class WorkcellProcessData
    {
        public class SummaryStats
        {
            public string SourceName { get; set; }

            public double Minimum { get; set; }

            public double Maximum { get; set; }

            public double Average { get; set; }

            public double Median { get; set; }

            public SummaryStats()
            {
                SourceName = "";
                Minimum = 0.0;
                Maximum = 0.0;
                Average = 0.0;
                Median = 0.0;
            }
        }

        public class PlateStatusFlags
        {
            public string Barcode { get; set; }

            public string Canceled { get; set; }

            public string LabwareType { get; set; }

            public string Data { get; set; }

            public string Complete { get; set; }
        }

        internal class PlateRawStatusFlags
        {
            public object _canceled;

            public object _labwareType;

            public object _data;

            public object _complete;
        }

        public class PlateProcessData
        {
            public const string DATETIME_FMT = "MM/dd/yy HH:mm:ss";

            public const string TIMESPAN_FMT = "d\\.hh\\:mm\\:ss\\.f";

            private RuntimeDataManager _runtimeDataManager;

            public string Name { get; set; }

            public string TableName { get; set; }

            public List<List<PlateSubprocessData>> SubProcessData { get; set; }

            public DateTime EarliestStart { get; set; }

            public DateTime LatestEnd { get; set; }

            public SummaryStats StartingIntervalSummaryStats { get; set; }

            public SummaryStats EndingIntervalSummaryStats { get; set; }

            public SummaryStats PlateTimeSummaryStats { get; set; }

            public SummaryStats[] IncubationSummaryStats { get; set; }

            public PlateProcessData()
            {
            }

            internal PlateProcessData( Process plateProcess, Dictionary<string, PlateRawStatusFlags> plateStatusFlags, RuntimeDataManager runtimeDataManager, List<ProcessActive> activeTimes)
            {
                Name = plateProcess.Name;
                _runtimeDataManager = runtimeDataManager;
                TableName = runtimeDataManager.CleanName(plateProcess.Parent.Name + " " + plateProcess.Name + "_Runtime");
                DataTable table = runtimeDataManager.GetTable(TableName);
                if (table == null)
                {
                    throw new InvalidOperationException("Error getting plate process data. Table named '" + TableName + "' was not found");
                }
                (from DataColumn c in table.Columns
                 select c.ColumnName into c
                 where c.EndsWith("_Start")
                 select c).ToList();
                List<SummaryStats> list = new List<SummaryStats>();
                SubProcessData = new List<List<PlateSubprocessData>>();
                foreach ( Process subProcess in plateProcess.SubProcesses)
                {
                    List<PlateSubprocessData> list2 = new List<PlateSubprocessData>();
                    SubProcessData.Add(list2);
                    if (subProcess is PoolProcess)
                    {
                        foreach ( Process subProcess2 in subProcess.SubProcesses)
                        {
                            list2.Add(new PlateSubprocessData(subProcess2, _runtimeDataManager.CleanName, isPoolProcess: false));
                        }
                    }
                    else if (subProcess is InstrumentProcess)
                    {
                        list2.Add(new PlateSubprocessData(subProcess, _runtimeDataManager.CleanName, isPoolProcess: false));
                    }
                }
                Trace.WriteLineIf(condition: false, "subProcesses.Count = " + SubProcessData.Count());
                EarliestStart = DateTime.MaxValue;
                LatestEnd = DateTime.MinValue;
                List<string> list3 = PlateSubprocessData.ParseTableRowsForAllBarcodes(table.Rows);
                foreach (List<PlateSubprocessData> subProcessDatum in SubProcessData)
                {
                    foreach (PlateSubprocessData item in (IEnumerable<PlateSubprocessData>)subProcessDatum)
                    {
                        item.ParseTableRows(table.Rows, plateStatusFlags, activeTimes);
                        if (EarliestStart > item.EarliestStart)
                        {
                            EarliestStart = item.EarliestStart;
                        }
                        if (LatestEnd < item.LatestEnd)
                        {
                            LatestEnd = item.LatestEnd;
                        }
                        if (item.NameRoot.Contains("Incubate"))
                        {
                            list.Add(new SummaryStats
                            {
                                SourceName = item.NameRoot,
                                Minimum = item.Minimum.Duration,
                                Maximum = item.Maximum.Duration,
                                Average = item.Average.Duration,
                                Median = item.Median.Duration
                            });
                        }
                    }
                }
                Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
                foreach (PlateSubprocessData item2 in SubProcessData.First())
                {
                    dictionary[item2.StartColumnHeader] = item2.Barcodes.ToList();
                }
                Dictionary<string, List<string>> lastProcessBarcodes = new Dictionary<string, List<string>>();
                foreach (PlateSubprocessData item3 in SubProcessData.Last())
                {
                    lastProcessBarcodes[item3.EndColumnHeader] = item3.Barcodes.ToList();
                }
                List<string> list4 = new List<string>();
                foreach (string barcode2 in list3)
                {
                    if (!dictionary.Any((KeyValuePair<string, List<string>> b) => b.Value.Contains(barcode2)) || !lastProcessBarcodes.Any((KeyValuePair<string, List<string>> b) => b.Value.Contains(barcode2)))
                    {
                        list4.Add(barcode2);
                    }
                }
                IncubationSummaryStats = list.ToArray();
                StartingIntervalSummaryStats = new SummaryStats();
                EndingIntervalSummaryStats = new SummaryStats();
                PlateTimeSummaryStats = new SummaryStats
                {
                    SourceName = "PlateTimeSummaryStats"
                };
                if (SubProcessData.Count == 0)
                {
                    return;
                }
                if (dictionary.Any((KeyValuePair<string, List<string>> b) => !lastProcessBarcodes.Contains(b)))
                {
                    Trace.WriteLine("Mismatch between first and last process barcodes....");
                    Trace.WriteLine("   First: " + string.Join(", ", dictionary));
                    Trace.WriteLine("    Last: " + string.Join(", ", lastProcessBarcodes));
                }
                PlateSubprocessData plateSubprocessData = SubProcessData[0].FirstOrDefault((PlateSubprocessData f) => f.Barcodes.Any());
                PlateSubprocessData plateSubprocessData2 = SubProcessData[SubProcessData.Count - 1].FirstOrDefault((PlateSubprocessData f) => f.Barcodes.Any());
                if (plateSubprocessData != null)
                {
                    StartingIntervalSummaryStats.SourceName = plateSubprocessData.NameRoot;
                    StartingIntervalSummaryStats.Average = plateSubprocessData.Average.StartTimeInterval;
                    StartingIntervalSummaryStats.Minimum = plateSubprocessData.Minimum.StartTimeInterval;
                    StartingIntervalSummaryStats.Maximum = plateSubprocessData.Maximum.StartTimeInterval;
                    StartingIntervalSummaryStats.Median = plateSubprocessData.Median.StartTimeInterval;
                }
                if (plateSubprocessData2 != null)
                {
                    EndingIntervalSummaryStats.SourceName = plateSubprocessData2.NameRoot;
                    EndingIntervalSummaryStats.Average = plateSubprocessData2.Average.EndTimeInterval;
                    EndingIntervalSummaryStats.Minimum = plateSubprocessData2.Minimum.EndTimeInterval;
                    EndingIntervalSummaryStats.Maximum = plateSubprocessData2.Maximum.EndTimeInterval;
                    EndingIntervalSummaryStats.Median = plateSubprocessData2.Median.EndTimeInterval;
                }
                if (list3.Count != 0)
                {
                    list3.First();
                    list3.Last();
                    List<double> list5 = new List<double>();
                    foreach (string barcode in list3)
                    {
                        PlateSubprocessData plateSubprocessData3 = SubProcessData.First().FirstOrDefault((PlateSubprocessData f) => f.Barcodes.Contains(barcode));
                        PlateSubprocessData plateSubprocessData4 = SubProcessData.Last().FirstOrDefault((PlateSubprocessData f) => f.Barcodes.Contains(barcode));
                        PlateTimingData plateTimingData = null;
                        PlateTimingData plateTimingData2 = null;
                        if (plateSubprocessData3 == null || (plateTimingData2 = plateSubprocessData3[barcode]) == null)
                        {
                            string text = ((plateSubprocessData == null) ? "" : (" for the first plate subprocess called '" + plateSubprocessData.ProcessName + "'"));
                            Trace.WriteLine("Orphaned Plate: There was no plate timing data for barcode '" + barcode + "'" + text + ".");
                            if (!list4.Contains(barcode))
                            {
                                list4.Add(barcode);
                            }
                        }
                        else if (plateSubprocessData4 == null || (plateTimingData = plateSubprocessData4[barcode]) == null)
                        {
                            string text2 = ((plateSubprocessData2 == null) ? "" : (" for the last plate subprocess called '" + plateSubprocessData2.ProcessName + " '"));
                            Trace.WriteLine("Orphaned Plate: There was no plate timing data for barcode '" + barcode + "'" + text2 + ".");
                            if (!list4.Contains(barcode))
                            {
                                list4.Add(barcode);
                            }
                        }
                        else
                        {
                            DateTime endTime = plateTimingData.EndTime;
                            DateTime startTime = plateTimingData2.StartTime;
                            list5.Add((endTime - startTime).TotalSeconds);
                        }
                    }
                    if (list5.Count != 0)
                    {
                        PlateTimeSummaryStats.Minimum = list5.Min();
                        PlateTimeSummaryStats.Maximum = list5.Max();
                        PlateTimeSummaryStats.Average = list5.Average();
                        PlateTimeSummaryStats.Median = ComputeMedian(list5);
                    }
                    if (list5.Count != list3.Count)
                    {
                        Trace.WriteLine("Orphaned Plate: The collection of plate makespans (" + list5.Count + ") is not the same length as the set of barcodes (" + list3.Count + ").");
                    }
                }
                foreach (List<PlateSubprocessData> subProcessDatum2 in SubProcessData)
                {
                    foreach (PlateSubprocessData item4 in (IEnumerable<PlateSubprocessData>)subProcessDatum2)
                    {
                        Trace.WriteLine("");
                        item4.OrphanedBarcodes = list4.Distinct().ToArray();
                    }
                }
            }

            public void ParseRobotGetPutTimes(List<GetPutTimes> times)
            {
                foreach (List<PlateSubprocessData> subProcessDatum in SubProcessData)
                {
                    foreach (PlateSubprocessData process in (IEnumerable<PlateSubprocessData>)subProcessDatum)
                    {
                        process.ParseRobotGetPutTimes(times.Where((GetPutTimes t) => process.ProcessName == t.InstrumentProcessName && process.InstrumentInstanceName == t.InstrumentInstanceName).ToList());
                    }
                }
            }

            public static double ComputeMedian(List<double> vals)
            {
                if (vals.Count == 0)
                {
                    return 0.0;
                }
                vals.Sort();
                int num = vals.Count / 2;
                if (vals.Count % 2 == 0)
                {
                    return (vals[num] + vals[num - 1]) / 2.0;
                }
                return vals[num];
            }

            public int GetNumberOfPlates()
            {
                if (SubProcessData[0] == null || !SubProcessData[0].Any())
                {
                    return 0;
                }
                return PlateSubprocessData.GetAllBarcodes(SubProcessData[0]).Length;
            }

            public int GetNumberOfOrphanedPlates()
            {
                if (SubProcessData[0] == null || !SubProcessData[0].Any())
                {
                    return 0;
                }
                return PlateSubprocessData.GetAllOrphanedBarcodes(SubProcessData[0]).Length;
            }

            public string[] GetAllNameRoots()
            {
                List<string> list = new List<string>();
                foreach (List<PlateSubprocessData> subProcessDatum in SubProcessData)
                {
                    list.AddRange(subProcessDatum.Select((PlateSubprocessData r) => r.NameRoot));
                }
                return list.Distinct().ToArray();
            }

            public Dictionary<string, Dictionary<string, double>> GetAllExcelBarcodeTiming()
            {
                Dictionary<string, Dictionary<string, double>> dictionary = new Dictionary<string, Dictionary<string, double>>();
                foreach (List<PlateSubprocessData> subProcessDatum in SubProcessData)
                {
                    foreach (PlateSubprocessData item in (IEnumerable<PlateSubprocessData>)subProcessDatum)
                    {
                        foreach (KeyValuePair<string, Dictionary<string, double>> item2 in item.GetAllExcelBarcodeTiming())
                        {
                            if (!dictionary.ContainsKey(item2.Key))
                            {
                                dictionary.Add(item2.Key, new Dictionary<string, double>());
                            }
                            Dictionary<string, double> dictionary2 = dictionary[item2.Key];
                            foreach (KeyValuePair<string, double> item3 in item2.Value)
                            {
                                dictionary2.Add(item3.Key, item3.Value);
                            }
                        }
                    }
                }
                return dictionary;
            }

            public Dictionary<string, Dictionary<string, double>> GetAllExcelSummaryStats()
            {
                Dictionary<string, Dictionary<string, double>> dictionary = new Dictionary<string, Dictionary<string, double>>();
                foreach (List<PlateSubprocessData> subProcessDatum in SubProcessData)
                {
                    foreach (PlateSubprocessData item in (IEnumerable<PlateSubprocessData>)subProcessDatum)
                    {
                        if (item.TimingData.Length == 0)
                        {
                            continue;
                        }
                        foreach (KeyValuePair<string, Dictionary<string, double>> excelSummaryStat in item.GetExcelSummaryStats())
                        {
                            if (!dictionary.ContainsKey(excelSummaryStat.Key))
                            {
                                dictionary.Add(excelSummaryStat.Key, new Dictionary<string, double>());
                            }
                            Dictionary<string, double> dictionary2 = dictionary[excelSummaryStat.Key];
                            foreach (KeyValuePair<string, double> item2 in excelSummaryStat.Value)
                            {
                                dictionary2.Add(item2.Key, item2.Value);
                            }
                        }
                    }
                }
                return dictionary;
            }

            private IEnumerable<PlateSubprocessData> GetSubprocessData( Process plateProcess, bool isPoolProcess)
            {
                foreach ( Process subProcess in plateProcess.SubProcesses)
                {
                    if (subProcess is PoolProcess)
                    {
                        foreach (PlateSubprocessData subprocessDatum in GetSubprocessData(subProcess, isPoolProcess: true))
                        {
                            yield return subprocessDatum;
                        }
                    }
                    else if (subProcess is InstrumentProcess)
                    {
                        yield return new PlateSubprocessData(subProcess, _runtimeDataManager.CleanName, isPoolProcess);
                    }
                }
            }
        }

        public class TimingDataStats
        {
            public const double INTERVAL_NOT_VALID = -1.0;

            private bool IsValid { get; set; }

            public double StartTimeInterval { get; set; }

            public double EndTimeInterval { get; set; }

            public double Duration { get; set; }

            public double Active { get; set; }

            public double RobotGetTime { get; set; }

            public double RobotPutTime { get; set; }

            public TimingDataStats()
            {
                IsValid = false;
                StartTimeInterval = -1.0;
                EndTimeInterval = -1.0;
                Duration = 0.0;
                Active = 0.0;
                RobotGetTime = -1.0;
                RobotPutTime = -1.0;
            }
        }

        public class PlateTimingData
        {
            public string Barcode { get; set; }

            public DateTime StartTime { get; set; }

            public DateTime EndTime { get; set; }

            public double Duration { get; set; }

            public double Active { get; set; }

            public double RobotGetTime { get; set; }

            public double RobotPutTime { get; set; }

            public PlateTimingData()
            {
                RobotGetTime = -1.0;
                RobotPutTime = -1.0;
            }
        }

        public class PlateSubprocessData
        {
            public const string MINIMUM_TAG = "Minimum";

            public const string MAXIMUM_TAG = "Maximum";

            public const string AVERAGE_TAG = "Average";

            public const string MEDIAN_TAG = "Median";

            public readonly string[] AllStatsLabels = new string[4] { "Minimum", "Maximum", "Average", "Median" };

            private const int SecPerMonth = 2628000;

            public const string DATETIME_FMT = "MM/dd/yy HH:mm:ss";

            public const string TIMESPAN_FMT = "d\\.hh\\:mm\\:ss\\.f";

            public const string START_TAG = "_Start";

            public const string END_TAG = "_End";

            public const string DURATION_TAG = "_Duration";

            public const string ACTIVE_TAG = "_Active";

            public const string ROBOT_GET_TAG = "_RobotGet";

            public const string ROBOT_PUT_TAG = "_RobotPut";

            public const string INCUBATE_TAG = "Incubate";

            public string ProcessName { get; set; }

            public string InstrumentInstanceName { get; set; }

            public double ActiveTime { get; set; }

            public PlateTimingData[] TimingData { get; set; }

            public string[] Barcodes { get; set; }

            public string[] OrphanedBarcodes { get; set; }

            public bool IsRobotGetTimesValid => TimingData.Where((PlateTimingData t) => t.RobotGetTime == -1.0).Count() == 0;

            public bool IsRobotPutTimesValid => TimingData.Where((PlateTimingData t) => t.RobotPutTime == -1.0).Count() == 0;

            public TimingDataStats Minimum { get; set; }

            public TimingDataStats Maximum { get; set; }

            public TimingDataStats Average { get; set; }

            public TimingDataStats Median { get; set; }

            public DateTime EarliestStart { get; set; }

            public DateTime LatestEnd { get; set; }

            public string NameRoot { get; set; }

            public string StartColumnHeader { get; set; }

            public string EndColumnHeader { get; set; }

            public string DurationColumnHeader { get; set; }

            public string ActiveColumnHeader { get; set; }

            public string RobotGetColumnHeader { get; set; }

            public string RobotPutColumnHeader { get; set; }

            public PlateTimingData this[string barcode] => TimingData.FirstOrDefault((PlateTimingData t) => t.Barcode == barcode);

            public PlateSubprocessData()
            {
            }

            public PlateSubprocessData( Process subProcess, Func<string, string> nameGeneratorFunc, bool isPoolProcess)
            {
                InstrumentInstanceName = (subProcess as InstrumentProcess).InstrumentInstanceName;
                ProcessName = subProcess.Name;
                ActiveTime = subProcess.ExecutionTimeSeconds;
                NameRoot = nameGeneratorFunc(InstrumentInstanceName + " " + ProcessName);
                StartColumnHeader = NameRoot + "_Start";
                EndColumnHeader = NameRoot + "_End";
                DurationColumnHeader = NameRoot + "_Duration";
                ActiveColumnHeader = NameRoot + "_Active";
                RobotGetColumnHeader = NameRoot + "_RobotGet";
                RobotPutColumnHeader = NameRoot + "_RobotPut";
                EarliestStart = DateTime.MaxValue;
                LatestEnd = DateTime.MinValue;
            }

            internal static List<string> ParseTableRowsForAllBarcodes(DataRowCollection dataRows)
            {
                List<string> list = new List<string>();
                foreach (DataRow dataRow in dataRows)
                {
                    string text = dataRow["Barcode"].ToString();
                    if (!string.IsNullOrEmpty(text))
                    {
                        list.Add(text);
                    }
                }
                return list;
            }

            internal bool ParseTableRows(DataRowCollection dataRows, Dictionary<string, PlateRawStatusFlags> plateStatusFlags, List<ProcessActive> activeTimes)
            {
                List<string> list = new List<string>();
                Clock clock = Clock.Get();
                List<PlateTimingData> list2 = new List<PlateTimingData>();
                new List<string>();
                List<double> list3 = new List<double>();
                List<double> list4 = new List<double>();
                List<DateTime> list5 = new List<DateTime>();
                List<DateTime> list6 = new List<DateTime>();
                List<double> list7 = new List<double>();
                List<double> list8 = new List<double>();
                EarliestStart = DateTime.MaxValue;
                LatestEnd = DateTime.MinValue;
                bool flag = true;
                Trace.WriteLineIf(condition: false, "Parse " + dataRows.Count + " data table rows");
                Trace.WriteLineIf(condition: false, "  NameRoot = " + NameRoot);
                Trace.WriteLineIf(condition: false, "  StartColumnHeader = " + StartColumnHeader);
                Trace.WriteLineIf(condition: false, "  EndColumnHeader  = " + EndColumnHeader);
                Trace.WriteLineIf(condition: false, "  DurationColumnHeader = " + DurationColumnHeader);
                Trace.WriteLineIf(condition: false, "  ActiveColumnHeader = " + ActiveColumnHeader);
                Trace.WriteLineIf(condition: false, "  RobotGetColumnHeader = " + RobotGetColumnHeader);
                Trace.WriteLineIf(condition: false, "  RobotPutColumnHeader = " + RobotPutColumnHeader);
                foreach (DataRow dataRow in dataRows)
                {
                    string barcode = dataRow["Barcode"].ToString();
                    object obj = dataRow[StartColumnHeader];
                    object obj2 = dataRow[EndColumnHeader];
                    PlateTimingData plateTimingData = null;
                    if (obj == null || string.IsNullOrWhiteSpace(obj.ToString()))
                    {
                        Trace.WriteLineIf(condition: false, "  Could not read the start time under column '" + StartColumnHeader + "' for barcode '" + barcode + "'!");
                    }
                    else if (obj2 == null || string.IsNullOrWhiteSpace(obj2.ToString()))
                    {
                        Trace.WriteLineIf(condition: false, "  Could not read the end time under column '" + EndColumnHeader + "' for barcode '" + barcode + "'!");
                    }
                    else
                    {
                        list.Add(barcode);
                        if (!plateStatusFlags.ContainsKey(barcode))
                        {
                            plateStatusFlags.Add(barcode, new PlateRawStatusFlags
                            {
                                _canceled = dataRow["Canceled"],
                                _labwareType = dataRow["Labware_Type"],
                                _complete = dataRow["Complete"],
                                _data = dataRow["Data"]
                            });
                        }
                        DateTime dateTime = clock.Parse(obj2.ToString());
                        DateTime dateTime2 = clock.Parse(obj.ToString());
                        double active = activeTimes.FirstOrDefault((ProcessActive a) => a.Barcode == barcode && a.ColumnHeader == ActiveColumnHeader)?.GetActiveTime().TotalSeconds ?? 0.0;
                        plateTimingData = new PlateTimingData
                        {
                            Barcode = barcode,
                            StartTime = dateTime2,
                            EndTime = dateTime,
                            Duration = (dateTime - dateTime2).TotalSeconds,
                            Active = active
                        };
                        list2.Add(plateTimingData);
                    }
                    if (plateTimingData != null)
                    {
                        list5.Add(plateTimingData.StartTime);
                        list6.Add(plateTimingData.EndTime);
                        list7.Add(plateTimingData.Duration);
                        list8.Add(plateTimingData.Active);
                        if (list5.Count > 1)
                        {
                            double totalSeconds = (list5[list5.Count - 1] - list5[list5.Count - 2]).TotalSeconds;
                            list3.Add(totalSeconds);
                        }
                        if (list6.Count > 1)
                        {
                            double totalSeconds2 = (list6[list6.Count - 1] - list6[list6.Count - 2]).TotalSeconds;
                            list4.Add(totalSeconds2);
                        }
                        if (EarliestStart > plateTimingData.StartTime || flag)
                        {
                            EarliestStart = plateTimingData.StartTime;
                        }
                        if (LatestEnd < plateTimingData.EndTime || flag)
                        {
                            LatestEnd = plateTimingData.EndTime;
                        }
                        flag = false;
                    }
                }
                Trace.WriteLineIf(condition: false, "barcodes.Count=" + list.Count + ", endTimeIntervalSec.Count=" + list4.Count + ", startTimeIntervalSec.Count= " + list3.Count);
                TimingData = list2.ToArray();
                Barcodes = list.ToArray();
                Minimum = new TimingDataStats();
                Maximum = new TimingDataStats();
                Average = new TimingDataStats();
                Median = new TimingDataStats();
                if (list5.Count != 0)
                {
                    Minimum.Duration = list7.Min();
                    Maximum.Duration = list7.Max();
                    Average.Duration = list7.Average();
                    Median.Duration = PlateProcessData.ComputeMedian(list7);
                    Minimum.Active = list8.Min();
                    Maximum.Active = list8.Max();
                    Average.Active = list8.Average();
                    Median.Active = PlateProcessData.ComputeMedian(list8);
                    if (list3.Count != 0)
                    {
                        Maximum.StartTimeInterval = list3.Max();
                        Minimum.StartTimeInterval = list3.Min();
                        Average.StartTimeInterval = list3.Average();
                        Median.StartTimeInterval = PlateProcessData.ComputeMedian(list3);
                    }
                    if (list4.Count != 0)
                    {
                        Maximum.EndTimeInterval = list4.Max();
                        Minimum.EndTimeInterval = list4.Min();
                        Average.EndTimeInterval = list4.Average();
                        Median.EndTimeInterval = PlateProcessData.ComputeMedian(list4);
                    }
                }
                Trace.WriteLineIf(condition: false, "Minimum.StartTimeInterval=" + Minimum.StartTimeInterval + ", Maximum.StartTimeInterval=" + Maximum.StartTimeInterval + ", Average.StartTimeInterval=" + Average.StartTimeInterval + ", Median.StartTimeInterval=" + Median.StartTimeInterval);
                Trace.WriteLineIf(condition: false, "Minimum.StartTimeInterval=" + Minimum.EndTimeInterval + ", Maximum.StartTimeInterval=" + Maximum.EndTimeInterval + ", Average.StartTimeInterval=" + Average.EndTimeInterval + ", Median.StartTimeInterval=" + Median.EndTimeInterval);
                return TimingData.Length != 0;
            }

            public void ParseRobotGetPutTimes(List<GetPutTimes> times)
            {
                List<double> list = new List<double>();
                List<double> list2 = new List<double>();
                Minimum.RobotGetTime = 2628000.0;
                Minimum.RobotPutTime = 2628000.0;
                Maximum.RobotGetTime = 0.0;
                Maximum.RobotPutTime = 0.0;
                PlateTimingData[] timingData = TimingData;
                foreach (PlateTimingData plateTiming in timingData)
                {
                    GetPutTimes getPutTimes = times.FirstOrDefault((GetPutTimes t) => t.Barcode == plateTiming.Barcode && t.IsGet && t.IsDurationSet);
                    if (getPutTimes != null)
                    {
                        Trace.WriteLineIf(condition: false, "ParseRobotGetPutTimes: " + plateTiming.Barcode + " getTime = " + getPutTimes.ToString());
                        double totalSeconds = (getPutTimes.EndTime - getPutTimes.StartTime).TotalSeconds;
                        list.Add(totalSeconds);
                        plateTiming.RobotGetTime = totalSeconds;
                        if (Maximum.RobotGetTime < totalSeconds)
                        {
                            Maximum.RobotGetTime = totalSeconds;
                        }
                        if (Minimum.RobotGetTime > totalSeconds)
                        {
                            Minimum.RobotGetTime = totalSeconds;
                        }
                    }
                    GetPutTimes getPutTimes2 = times.FirstOrDefault((GetPutTimes t) => t.Barcode == plateTiming.Barcode && !t.IsGet && t.IsDurationSet);
                    if (getPutTimes2 != null)
                    {
                        Trace.WriteLineIf(condition: false, "ParseRobotGetPutTimes: " + plateTiming.Barcode + " putTime = " + getPutTimes2.ToString());
                        double totalSeconds2 = (getPutTimes2.EndTime - getPutTimes2.StartTime).TotalSeconds;
                        list2.Add(totalSeconds2);
                        plateTiming.RobotPutTime = totalSeconds2;
                        if (Maximum.RobotPutTime < totalSeconds2)
                        {
                            Maximum.RobotPutTime = totalSeconds2;
                        }
                        if (Minimum.RobotPutTime > totalSeconds2)
                        {
                            Minimum.RobotPutTime = totalSeconds2;
                        }
                    }
                }
                if (list.Count != 0)
                {
                    list.Sort();
                    Average.RobotGetTime = list.Average();
                    Median.RobotGetTime = PlateProcessData.ComputeMedian(list);
                }
                if (list2.Count != 0)
                {
                    list2.Sort();
                    Average.RobotPutTime = list2.Average();
                    Median.RobotPutTime = PlateProcessData.ComputeMedian(list2);
                }
            }

            public Dictionary<string, double> GetExcelBarcodeTiming(string barcode)
            {
                PlateTimingData plateTimingData = this[barcode];
                if (plateTimingData == null)
                {
                    return null;
                }
                Dictionary<string, double> dictionary = new Dictionary<string, double>
                {
                    {
                        StartColumnHeader,
                        OpenXmlCellStyleManager.ToExcelDays(plateTimingData.StartTime)
                    },
                    {
                        EndColumnHeader,
                        OpenXmlCellStyleManager.ToExcelDays(plateTimingData.EndTime)
                    },
                    {
                        DurationColumnHeader,
                        plateTimingData.Duration / 86400.0
                    },
                    {
                        ActiveColumnHeader,
                        plateTimingData.Active / 86400.0
                    }
                };
                if (plateTimingData.RobotGetTime != -1.0)
                {
                    dictionary.Add(RobotGetColumnHeader, plateTimingData.RobotGetTime / 86400.0);
                }
                if (plateTimingData.RobotPutTime != -1.0)
                {
                    dictionary.Add(RobotPutColumnHeader, plateTimingData.RobotPutTime / 86400.0);
                }
                return dictionary;
            }

            public Dictionary<string, Dictionary<string, double>> GetAllExcelBarcodeTiming()
            {
                Dictionary<string, Dictionary<string, double>> dictionary = new Dictionary<string, Dictionary<string, double>>();
                PlateTimingData[] timingData = TimingData;
                foreach (PlateTimingData plateTimingData in timingData)
                {
                    dictionary.Add(plateTimingData.Barcode, GetExcelBarcodeTiming(plateTimingData.Barcode));
                }
                return dictionary;
            }

            private Dictionary<string, double> GetExcelOperationStats(TimingDataStats timingData)
            {
                return new Dictionary<string, double>
                {
                    {
                        StartColumnHeader,
                        (timingData.StartTimeInterval == -1.0) ? (-1.0) : (timingData.StartTimeInterval / 86400.0)
                    },
                    {
                        EndColumnHeader,
                        (timingData.EndTimeInterval == -1.0) ? (-1.0) : (timingData.EndTimeInterval / 86400.0)
                    },
                    {
                        DurationColumnHeader,
                        timingData.Duration / 86400.0
                    },
                    {
                        ActiveColumnHeader,
                        timingData.Active / 86400.0
                    },
                    {
                        RobotGetColumnHeader,
                        timingData.RobotGetTime / 86400.0
                    },
                    {
                        RobotPutColumnHeader,
                        timingData.RobotPutTime / 86400.0
                    }
                };
            }

            public Dictionary<string, Dictionary<string, double>> GetExcelSummaryStats()
            {
                if (TimingData.Length == 0)
                {
                    throw new InvalidOperationException("There is not TimingData for " + ProcessName);
                }
                return new Dictionary<string, Dictionary<string, double>>
                {
                    {
                        "Minimum",
                        GetExcelOperationStats(Minimum)
                    },
                    {
                        "Maximum",
                        GetExcelOperationStats(Maximum)
                    },
                    {
                        "Average",
                        GetExcelOperationStats(Average)
                    },
                    {
                        "Median",
                        GetExcelOperationStats(Median)
                    }
                };
            }

            public static string[] GetAllBarcodes(IEnumerable<PlateSubprocessData> group)
            {
                return group.SelectMany((PlateSubprocessData s) => s.Barcodes).Distinct().ToArray();
            }

            public static string[] GetAllOrphanedBarcodes(IEnumerable<PlateSubprocessData> group)
            {
                return group.SelectMany((PlateSubprocessData s) => s.OrphanedBarcodes).Distinct().ToArray();
            }
        }

        public class GetPutTimes
        {
            public DateTime StartTime { get; set; }

            public DateTime EndTime { get; set; }

            public string Barcode { get; private set; }

            public string InstrumentProcessName { get; private set; }

            public string PlateProcessName { get; private set; }

            public string WorkcellProcessName { get; private set; }

            public string InstrumentInstanceName { get; private set; }

            public string StartHeaderName { get; private set; }

            public string EndHeaderName { get; private set; }

            public bool IsDurationSet
            {
                get
                {
                    if (StartTime != DateTime.MaxValue)
                    {
                        return EndTime != DateTime.MaxValue;
                    }
                    return false;
                }
            }

            public bool IsGet { get; private set; }

            public GetPutTimes(string workcellProcessName, string plateProcessName, string instrumentInstanceName, string instrumentProcessName, string barcode, bool isGet)
            {
                WorkcellProcessName = workcellProcessName;
                PlateProcessName = plateProcessName;
                InstrumentInstanceName = instrumentInstanceName;
                InstrumentProcessName = instrumentProcessName;
                Barcode = barcode;
                IsGet = isGet;
                StartTime = DateTime.MaxValue;
                EndTime = DateTime.MaxValue;
            }

            public override string ToString()
            {
                return WorkcellProcessName + "." + PlateProcessName + "." + InstrumentInstanceName + "." + InstrumentProcessName + " IsGet=" + IsGet + ", IsDurationSet =" + IsDurationSet + (IsDurationSet ? (StartTime.ToString() + " - " + EndTime.ToString()) : "");
            }

            public static bool IsRobotMessageGet(TimingMessage message)
            {
                if (!(message is PlateGetStartMessage))
                {
                    return message is PlateGetEndMessage;
                }
                return true;
            }

            public static bool IsRobotMessagePut(TimingMessage message)
            {
                if (!(message is PlatePutStartMessage))
                {
                    return message is PlatePutEndMessage;
                }
                return true;
            }

            public static bool IsRobotMessageStart(TimingMessage message)
            {
                if (!(message is PlateGetStartMessage))
                {
                    return message is PlatePutStartMessage;
                }
                return true;
            }

            public static bool IsRobotMessageEnd(TimingMessage message)
            {
                if (!(message is PlateGetEndMessage))
                {
                    return message is PlatePutEndMessage;
                }
                return true;
            }

            public static GetPutTimes FindOrNew(List<GetPutTimes> times, SchedulerFiredTimingMessage message)
            {
                bool isGet = IsRobotMessageGet(message);
                bool isPut = IsRobotMessagePut(message);
                if (!isGet && !isPut)
                {
                    Trace.WriteLineIf(condition: false, "Message is neither Get or Put");
                    return null;
                }
                GetPutTimes getPutTimes = times.FirstOrDefault((GetPutTimes t) => message.WorkcellProcess == t.WorkcellProcessName && message.InstrumentInstanceName == t.InstrumentInstanceName && message.PlateProcess == t.PlateProcessName && message.Barcode == t.Barcode && isGet == t.IsGet && isPut != t.IsGet);
                if (getPutTimes == null)
                {
                    getPutTimes = new GetPutTimes(message.WorkcellProcess, message.PlateProcess, message.InstrumentInstanceName, message.InstrumentProcess, message.Barcode, isGet);
                    times.Add(getPutTimes);
                }
                return getPutTimes;
            }
        }

        public class ProcessActive
        {
            public class BarcodeOnInstrumentStartAndEnd
            {
                public DateTime StartTime { get; private set; }

                public DateTime EndTime { get; private set; }

                public bool IsEndSet { get; private set; }

                public BarcodeOnInstrumentStartAndEnd(InstrumentStartMessage startMessage)
                {
                    StartTime = (EndTime = startMessage.Time);
                    IsEndSet = false;
                }

                public void SetEndTime(InstrumentEndMessage endMessage)
                {
                    if (IsEndSet)
                    {
                        throw new ArgumentException("The end time was already set for this instrument message.");
                    }
                    EndTime = endMessage.Time;
                    IsEndSet = true;
                }
            }

            public string Barcode { get; private set; }

            public string InstrumentProcess { get; private set; }

            public string PlateProcess { get; private set; }

            public string InstrumentInstanceName { get; private set; }

            public bool IsEndSet { get; private set; }

            public DateTime StartTime { get; private set; }

            public DateTime EndTime { get; private set; }

            public string ColumnHeader { get; private set; }

            public List<BarcodeOnInstrumentStartAndEnd> TimingMessages { get; private set; }

            private List<string> GetBarcodes(List<string> platesOnInstrument)
            {
                List<string> list = new List<string>();
                foreach (string item in platesOnInstrument)
                {
                    string[] array = item.Split(':');
                    if (array.Length == 2)
                    {
                        list.Add(array[1].Trim());
                    }
                }
                return list;
            }

            public ProcessActive(ProcessStartMessage startMessage)
            {
                Barcode = startMessage.Barcode;
                InstrumentProcess = startMessage.InstrumentProcess;
                PlateProcess = startMessage.PlateProcess;
                InstrumentInstanceName = startMessage.InstrumentInstanceName;
                ColumnHeader = (InstrumentInstanceName + " " + InstrumentProcess + " Active").Replace(" ", "_");
                TimingMessages = new List<BarcodeOnInstrumentStartAndEnd>();
                StartTime = (EndTime = startMessage.Time);
                IsEndSet = false;
            }

            public bool Matches(SchedulerFiredTimingMessage message)
            {
                if (InstrumentProcess == message.InstrumentProcess && InstrumentProcess == message.InstrumentProcess && InstrumentInstanceName == message.InstrumentInstanceName)
                {
                    return Barcode == message.Barcode;
                }
                return false;
            }

            public bool Matches(InstrumentStartMessage startMessage)
            {
                List<string> barcodes = GetBarcodes(startMessage.PlatesOnInstrument);
                if (InstrumentProcess == startMessage.InstrumentProcess && InstrumentProcess == startMessage.InstrumentProcess && InstrumentInstanceName == startMessage.InstrumentInstanceName)
                {
                    return barcodes.Contains(Barcode);
                }
                return false;
            }

            public bool Matches(InstrumentEndMessage endMessage)
            {
                List<string> barcodes = GetBarcodes(endMessage.PlatesOnInstrument);
                if (InstrumentProcess == endMessage.InstrumentProcess && InstrumentProcess == endMessage.InstrumentProcess && InstrumentInstanceName == endMessage.InstrumentInstanceName)
                {
                    return barcodes.Contains(Barcode);
                }
                return false;
            }

            public void SetEndTime(ProcessEndMessage endMessage)
            {
                if (IsEndSet)
                {
                    throw new ArgumentException("The end time was already set for this process message.");
                }
                if (!Matches(endMessage))
                {
                    throw new ArgumentException("Can't assign end time because the process message does not match.");
                }
                EndTime = endMessage.Time;
                IsEndSet = true;
            }

            public TimeSpan GetActiveTime()
            {
                TimeSpan zero = TimeSpan.Zero;
                foreach (BarcodeOnInstrumentStartAndEnd timingMessage in TimingMessages)
                {
                    if (timingMessage.IsEndSet)
                    {
                        zero += timingMessage.EndTime - timingMessage.StartTime;
                    }
                }
                return zero;
            }

            public static void UpdateTimingMessageState(List<ProcessActive> times, TimingMessage message)
            {
                bool flag = message is InstrumentStartMessage;
                bool flag2 = message is InstrumentEndMessage;
                bool num = message is ProcessStartMessage;
                bool flag3 = message is ProcessEndMessage;
                ProcessActive processActive = null;
                if (num)
                {
                    times.Add(processActive = new ProcessActive(message as ProcessStartMessage));
                }
                else if (flag)
                {
                    InstrumentStartMessage instMessage2 = message as InstrumentStartMessage;
                    times.LastOrDefault((ProcessActive t) => t.Matches(instMessage2) && !t.IsEndSet)?.TimingMessages.Add(new BarcodeOnInstrumentStartAndEnd(instMessage2));
                }
                else if (flag2)
                {
                    InstrumentEndMessage instMessage = message as InstrumentEndMessage;
                    times.LastOrDefault((ProcessActive t) => t.Matches(instMessage) && !t.IsEndSet)?.TimingMessages.LastOrDefault((BarcodeOnInstrumentStartAndEnd t) => !t.IsEndSet)?.SetEndTime(instMessage);
                }
                else if (flag3)
                {
                    ProcessEndMessage procMessage = message as ProcessEndMessage;
                    times.LastOrDefault((ProcessActive t) => t.Matches(procMessage) && !t.IsEndSet)?.SetEndTime(procMessage);
                }
            }
        }

        private const bool TRACE = false;

        public const double SecPerDay = 86400.0;

        public string Name { get; set; }

        public string ProgramName { get; set; }

        public PlateProcessData[] ExportPlateProcesses { get; set; }

        public PlateStatusFlags[] StatusFlags { get; set; }

        public DateTime ExportDate { get; set; }

        public bool RobotGetPutTimesValid { get; set; }

        public WorkcellProcessData()
        {
            ProgramName = "";
        }

        public WorkcellProcessData(WorkcellProcess workcellProcess, RuntimeDataManager runtimeDataManager, StartAndEndMessageManager startAndEndMessageManager)
        {
            ProgramName = workcellProcess.ProgramManager.CurrentProgram.DisplayName;
            Name = workcellProcess.Name;
            ExportDate = DateTime.Now;
            List<GetPutTimes> list = new List<GetPutTimes>();
            foreach (SchedulerFiredTimingMessage armGetAndPutMessage in startAndEndMessageManager.ArmGetAndPutMessages)
            {
                if (armGetAndPutMessage is PlateGetStartMessage || armGetAndPutMessage is PlatePutStartMessage)
                {
                    GetPutTimes.FindOrNew(list, armGetAndPutMessage).StartTime = armGetAndPutMessage.Time;
                }
                else if (armGetAndPutMessage is PlateGetEndMessage || armGetAndPutMessage is PlatePutEndMessage)
                {
                    GetPutTimes.FindOrNew(list, armGetAndPutMessage).EndTime = armGetAndPutMessage.Time;
                }
            }
            RobotGetPutTimesValid = list.Count != 0;
            List<ProcessActive> list2 = new List<ProcessActive>();
            foreach (TimingMessage item in startAndEndMessageManager.TimingMessages.Where((TimingMessage t) => t.WorkcellProcess == workcellProcess.Name))
            {
                Trace.WriteLineIf(condition: false, item.ToString());
                ProcessActive.UpdateTimingMessageState(list2, item);
            }
            foreach (ProcessActive item2 in list2)
            {
                Trace.WriteLineIf(condition: false, item2.Barcode + ", " + item2.ColumnHeader + ", " + item2.GetActiveTime().TotalSeconds);
            }
            List<PlateProcessData> list3 = new List<PlateProcessData>();
            Dictionary<string, PlateRawStatusFlags> dictionary = new Dictionary<string, PlateRawStatusFlags>();
             Process[] array = workcellProcess.SubProcesses.ToArray();
            foreach ( Process plateProcess in array)
            {
                list3.Add(new PlateProcessData(plateProcess, dictionary, runtimeDataManager, list2));
            }
            ExportPlateProcesses = list3.ToArray();
            List<PlateStatusFlags> list4 = new List<PlateStatusFlags>();
            foreach (KeyValuePair<string, PlateRawStatusFlags> item3 in dictionary)
            {
                list4.Add(new PlateStatusFlags
                {
                    Barcode = item3.Key,
                    Canceled = item3.Value._canceled.ToString(),
                    Complete = item3.Value._complete.ToString(),
                    Data = item3.Value._data.ToString(),
                    LabwareType = item3.Value._labwareType.ToString()
                });
            }
            StatusFlags = list4.ToArray();
            PlateProcessData[] exportPlateProcesses = ExportPlateProcesses;
            foreach (PlateProcessData procData in exportPlateProcesses)
            {
                Trace.WriteLineIf(condition: false, "Call ParseRobotGetPutTimes for " + procData.Name);
                procData.ParseRobotGetPutTimes(list.Where((GetPutTimes t) => procData.Name == t.PlateProcessName).ToList());
            }
        }
    }
}
