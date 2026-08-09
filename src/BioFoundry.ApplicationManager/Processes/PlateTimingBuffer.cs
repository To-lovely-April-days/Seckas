using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Processes
{
    public class PlateTimingBuffer : BindableBase
    {
        private Process _subProcess;

        private double _robotGetTimeInSeconds;

        private double _robotPutTimeInSeconds;

        private double _executionTimeSeconds;

        private static string _csvHeader = "Plate Process, Estimated Time, Robot Put Time, Robot Get Time";

        private static string _csvWorkcellHeader = "Workcell Process, " + _csvHeader;

        public bool DisallowRobotGet { get; private set; }

        public bool DisallowRobotPut { get; private set; }

        public string PlateProcessName { get; private set; }

        public string WorkcellName { get; private set; }

        public string InstrumentInstanceName { get; private set; }

        public string SubprocessName { get; private set; }

        public string Name { get; private set; }

        public double RobotGetTimeInSeconds
        {
            get
            {
                if (!DisallowRobotGet)
                {
                    return _robotGetTimeInSeconds;
                }
                return -1.9;
            }
            set
            {
                _robotGetTimeInSeconds = value;
                RaisePropertyChanged("RobotGetTimeInSeconds");
            }
        }

        public double RobotPutTimeInSeconds
        {
            get
            {
                if (!DisallowRobotPut)
                {
                    return _robotPutTimeInSeconds;
                }
                return -1.9;
            }
            set
            {
                _robotPutTimeInSeconds = value;
                RaisePropertyChanged("RobotPutTimeInSeconds");
            }
        }

        public double ExecutionTimeSeconds
        {
            get
            {
                return _executionTimeSeconds;
            }
            set
            {
                _executionTimeSeconds = value;
                RaisePropertyChanged("ExecutionTimeSeconds");
            }
        }

        public PlateTimingBuffer(string workcellName, string plateProcessName, Process subProcess, bool fromPool, bool disallowRobotGet, bool disallowRobotPut, int defaultWhenRobotGetPutIsZero)
        {
            WorkcellName = workcellName;
            PlateProcessName = plateProcessName;
            _subProcess = subProcess;
            DisallowRobotGet = disallowRobotGet;
            DisallowRobotPut = disallowRobotPut;
            SubprocessName = _subProcess.Name;
            RobotGetTimeInSeconds = ((_subProcess.RobotGetTimeInSeconds == 0.0) ? ((double)defaultWhenRobotGetPutIsZero) : _subProcess.RobotGetTimeInSeconds);
            RobotPutTimeInSeconds = ((_subProcess.RobotPutTimeInSeconds == 0.0) ? ((double)defaultWhenRobotGetPutIsZero) : _subProcess.RobotPutTimeInSeconds);
            ExecutionTimeSeconds = _subProcess.ExecutionTimeSeconds;
            string text = SubprocessName;
            InstrumentProcess instrumentProcess = subProcess as InstrumentProcess;
            if (instrumentProcess != null)
            {
                InstrumentInstanceName = instrumentProcess.InstrumentInstanceName;
                text = text + " (" + instrumentProcess.InstrumentInstanceName + (fromPool ? ", pool" : "") + ")";
            }
            Name = text;
        }

        public void CommitChanges()
        {
            _subProcess.RobotGetTimeInSeconds = Math.Max(RobotGetTimeInSeconds, 0.0);
            _subProcess.RobotPutTimeInSeconds = Math.Max(RobotPutTimeInSeconds, 0.0);
            _subProcess.ExecutionTimeSeconds = ExecutionTimeSeconds;
        }

        public static string[] ToCsv(ObservableCollection<PlateTimingBuffer> plateTimingData, bool processIsWorkcell)
        {
            List<string> list = new List<string>();
            list.Add(processIsWorkcell ? _csvWorkcellHeader : _csvHeader);
            foreach (PlateTimingBuffer plateTimingDatum in plateTimingData)
            {
                list.Add((processIsWorkcell ? (plateTimingDatum.PlateProcessName + ",") : "") + plateTimingDatum.Name + "," + plateTimingDatum.ExecutionTimeSeconds + "," + plateTimingDatum.RobotPutTimeInSeconds + "," + plateTimingDatum.RobotGetTimeInSeconds);
            }
            return list.ToArray();
        }

        public static bool FromCsv(ObservableCollection<PlateTimingBuffer> plateTimingData, string[] fileLines, bool processIsWorkcell, List<string> errors)
        {
            errors.Clear();
            if (fileLines.Length < 2)
            {
                errors.Add("File does not contain data.");
                return false;
            }
            if (fileLines[0].StartsWith(processIsWorkcell ? _csvHeader : _csvWorkcellHeader))
            {
                errors.Add("The file is the wrong type, it contains data for " + (processIsWorkcell ? "a single subprocess, not an entire workcell." : "an entire workcell, not a single subprocess."));
                return false;
            }
            if (!fileLines[0].StartsWith(processIsWorkcell ? _csvWorkcellHeader : _csvHeader))
            {
                errors.Add("File header is missing or incorrect.");
                return false;
            }
            try
            {
                for (int i = 1; i < fileLines.Length; i++)
                {
                    int plateProcessNameIndex = ((!processIsWorkcell) ? (-1) : 0);
                    int subprocessIndex = (processIsWorkcell ? 1 : 0);
                    int num = ((!processIsWorkcell) ? 1 : 2);
                    int num2 = (processIsWorkcell ? 3 : 2);
                    int num3 = (processIsWorkcell ? 4 : 3);
                    int num4 = (processIsWorkcell ? 5 : 4);
                    PlateTimingBuffer plateTimingBuffer = null;
                    string[] elems = fileLines[i].Split(',');
                    if (elems.Length == num4 && (plateTimingBuffer = plateTimingData.FirstOrDefault((PlateTimingBuffer p) => p.Name == elems[subprocessIndex] && (!processIsWorkcell || p.PlateProcessName == elems[plateProcessNameIndex]))) != null && double.TryParse(elems[num], out var result) && double.TryParse(elems[num2], out var result2) && double.TryParse(elems[num3], out var result3))
                    {
                        plateTimingBuffer.ExecutionTimeSeconds = result;
                        plateTimingBuffer.RobotPutTimeInSeconds = result2;
                        plateTimingBuffer.RobotGetTimeInSeconds = result3;
                    }
                    else
                    {
                        errors.Add("Could not parse line " + i + ".");
                    }
                }
            }
            catch (Exception ex)
            {
                errors.Clear();
                errors.Add(ex.Message);
                return false;
            }
            return true;
        }

        internal static bool FromWorkcellProcessData(ObservableCollection<PlateTimingBuffer> plateTimingData, WorkcellProcessData workcellProcessData, bool processIsWorkcell, string headProcessName, Dictionary<PlateTimingBuffer, WorkcellProcessTimingData> resultPairs, out string error)
        {
            error = "";
            resultPairs.Clear();
            WorkcellProcessData.PlateProcessData[] array = null;
            try
            {
                if (processIsWorkcell)
                {
                    if (headProcessName != workcellProcessData.Name)
                    {
                        error = "The WorkcellProcess names '" + headProcessName + "' and '" + workcellProcessData.Name + "' do not match.";
                        return false;
                    }
                    array = workcellProcessData.ExportPlateProcesses;
                }
                else
                {
                    WorkcellProcessData.PlateProcessData plateProcessData = workcellProcessData.ExportPlateProcesses.FirstOrDefault((WorkcellProcessData.PlateProcessData p) => p.Name == headProcessName);
                    if (plateProcessData == null)
                    {
                        error = "The Plate Process '" + headProcessName + "' is not part of the Workcell Data '" + workcellProcessData.Name + "'.";
                        return false;
                    }
                    array = new WorkcellProcessData.PlateProcessData[1] { plateProcessData };
                }
                WorkcellProcessData.PlateProcessData[] array2 = array;
                foreach (WorkcellProcessData.PlateProcessData plateProcess in array2)
                {
                    foreach (List<WorkcellProcessData.PlateSubprocessData> subProcessDatum in plateProcess.SubProcessData)
                    {
                        foreach (WorkcellProcessData.PlateSubprocessData subprocess in (IEnumerable<WorkcellProcessData.PlateSubprocessData>)subProcessDatum)
                        {
                            PlateTimingBuffer plateTimingBuffer = plateTimingData.FirstOrDefault((PlateTimingBuffer p) => p.SubprocessName == subprocess.ProcessName && p.PlateProcessName == plateProcess.Name);
                            if (plateTimingBuffer != null)
                            {
                                WorkcellProcessTimingData workcellProcessTimingData = new WorkcellProcessTimingData
                                {
                                    ExecutionTime = new WorkcellProcessData.SummaryStats
                                    {
                                        SourceName = "Duration of " + plateTimingBuffer.InstrumentInstanceName,
                                        Average = subprocess.Average.Duration,
                                        Minimum = subprocess.Minimum.Duration,
                                        Maximum = subprocess.Maximum.Duration,
                                        Median = subprocess.Median.Duration
                                    },
                                    RobotGetTime = null,
                                    RobotPutTime = null
                                };
                                if (subprocess.IsRobotGetTimesValid)
                                {
                                    workcellProcessTimingData.RobotGetTime = new WorkcellProcessData.SummaryStats
                                    {
                                        SourceName = "Robot Get Time of " + plateTimingBuffer.InstrumentInstanceName,
                                        Average = subprocess.Average.RobotGetTime,
                                        Minimum = subprocess.Minimum.RobotGetTime,
                                        Maximum = subprocess.Maximum.RobotGetTime,
                                        Median = subprocess.Median.RobotGetTime
                                    };
                                }
                                if (subprocess.IsRobotPutTimesValid)
                                {
                                    workcellProcessTimingData.RobotPutTime = new WorkcellProcessData.SummaryStats
                                    {
                                        SourceName = "Robot Put Time of " + plateTimingBuffer.InstrumentInstanceName,
                                        Average = subprocess.Average.RobotPutTime,
                                        Minimum = subprocess.Minimum.RobotPutTime,
                                        Maximum = subprocess.Maximum.RobotPutTime,
                                        Median = subprocess.Median.RobotPutTime
                                    };
                                }
                                resultPairs.Add(plateTimingBuffer, workcellProcessTimingData);
                            }
                        }
                    }
                }
                foreach (PlateTimingBuffer plateTimingDatum in plateTimingData)
                {
                    if (!resultPairs.ContainsKey(plateTimingDatum))
                    {
                        resultPairs.Add(plateTimingDatum, null);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            return false;
        }
    }
}
