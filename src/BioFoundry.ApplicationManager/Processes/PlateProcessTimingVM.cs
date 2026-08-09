using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.ViewModels;
using Prism.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
using Prism.Mvvm;
using Prism.Commands;
using Microsoft.Win32;
using System.Diagnostics;
using BioFoundry.Base.Common;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Controls.Languages;

namespace BioFoundry.ApplicationManager.Processes
{
    public class PlateProcessTimingVM : BindableBase
    {
        public static string _msgboxTitle = "Plate Process Timing";

        private const bool TRACE = true;

        private string _processName;

        private bool _processIsWorkcell;

        private DataGridCellInfo _cellInfo;

        private SelectedColumnEnum _lastSelectedCell;

        private PlateTimingBuffer _lastSelectedBuffer;

        public Visibility ShowPlateProcessColumn { get; private set; }

        public DataGridCellInfo CellInfo
        {
            get
            {
                return _cellInfo;
            }
            set
            {
                _cellInfo = value;
                Trace.WriteLineIf(condition: true, "  _cellInfo valid = " + CellInfo.IsValid);
                UpdateSelectedColumn(_cellInfo);
                RaisePropertyChanged("ApplyToAllButtonCommand");
                RaisePropertyChanged("CellInfo");
            }
        }

        public string Title { get; private set; }

        public ObservableCollection<PlateTimingBuffer> PlateTimingData { get; private set; }

        public XRelayCommand OKButtonCommand { get; private set; }

        public XRelayCommand ImportFromSpreadsheet { get; private set; }

        public XRelayCommand ImportFromCSV { get; private set; }

        public XRelayCommand ImportFromDatabase { get; private set; }

        public XRelayCommand ExportButtonCommand { get; private set; }

        public XRelayCommand UseHistoryButtonCommand { get; private set; }

        public XRelayCommand ApplyToAllButtonCommand { get; private set; }

        public void UpdateSelectedColumn(DataGridCellInfo cellInfo)
        {
            SelectedColumnEnum selectedColumnEnum = SelectedColumnEnum.Other;
            PlateTimingBuffer plateTimingBuffer = null;
            Trace.WriteLineIf(condition: true, "  cellInfo.IsValid = " + cellInfo.IsValid);
            if (cellInfo.Column != null)
            {
                string text = cellInfo.Column.Header.ToString();
                Trace.WriteLineIf(condition: true, "  cellInfo.Column.Header = " + text);
                if (text.Contains("Put Time"))
                {
                    selectedColumnEnum = SelectedColumnEnum.PutRobotTime;
                    _lastSelectedBuffer = cellInfo.Item as PlateTimingBuffer;
                }
                else if (text.Contains("Get Time"))
                {
                    selectedColumnEnum = SelectedColumnEnum.GetRobotTime;
                    _lastSelectedBuffer = cellInfo.Item as PlateTimingBuffer;
                }
                else
                {
                    selectedColumnEnum = SelectedColumnEnum.Other;
                }
                if (plateTimingBuffer != null)
                {
                    _lastSelectedBuffer = plateTimingBuffer;
                }
                if (_lastSelectedCell != selectedColumnEnum)
                {
                    _lastSelectedCell = selectedColumnEnum;
                    Trace.WriteLineIf(condition: true, "  _lastSelectedCell = " + _lastSelectedCell);
                    ApplyToAllButtonCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public PlateProcessTimingVM(WorkcellProcess workcellProcess)     : this(workcellProcess, processIsWorkcell: true)
        {
        }

        public PlateProcessTimingVM(Process swimlaneProcess)   : this(swimlaneProcess, processIsWorkcell: false)
        {
        }

        private PlateProcessTimingVM(Process plateOrWorkcellProcess, bool processIsWorkcell)
        {
            int orDefault = BootStrapCache.ProgramManager.CurrentProgram.LocalConfigurationManager.GetOrDefault("DefaultRobotGetAndPutTimes", 3);
            _processIsWorkcell = processIsWorkcell;
            Process[] obj = (_processIsWorkcell ? plateOrWorkcellProcess.SubProcesses.ToArray() : new Process[1] { plateOrWorkcellProcess });
            string workcellName = (_processIsWorkcell ? plateOrWorkcellProcess.Name : string.Empty);
            Title = GetTypeLabel() + " Timing: " + (_processName = plateOrWorkcellProcess.Name);
            PlateTimingData = new ObservableCollection<PlateTimingBuffer>();
            Process[] array = obj;
            foreach (Process process in array)
            {
                int num = 0;
                int num2 = process.SubProcesses.Count - 1;
                foreach (Process subProcess in process.SubProcesses)
                {
                    PoolProcess poolProcess = subProcess as PoolProcess;
                    if (poolProcess != null)
                    {
                        foreach (Process subProcess2 in poolProcess.SubProcesses)
                        {
                            PlateTimingData.Add(new PlateTimingBuffer(workcellName, process.Name, subProcess2, fromPool: true, num == num2, num == 0, orDefault));
                        }
                    }
                    else
                    {
                        PlateTimingData.Add(new PlateTimingBuffer(workcellName, process.Name, subProcess, fromPool: false, num == num2, num == 0, orDefault));
                    }
                    num++;
                }
            }
            Trace.WriteLineIf(condition: true, "++ Setting ShowPlateProcessColumn visibility now.");
            ShowPlateProcessColumn = ((!_processIsWorkcell) ? Visibility.Hidden : Visibility.Visible);
            OKButtonCommand = new XRelayCommand(delegate
            {
                foreach (PlateTimingBuffer plateTimingDatum in PlateTimingData)
                {
                    plateTimingDatum.CommitChanges();
                }
            });
            ExportButtonCommand = new XRelayCommand(delegate
            {
                CsvExport();
            });
            ImportFromCSV = new XRelayCommand(delegate
            {
                CsvImport();
            });
            ImportFromSpreadsheet = new XRelayCommand(delegate
            {
                BioFoundrySpreadsheetImport();
            } );
            UseHistoryButtonCommand = new XRelayCommand(delegate
            {
                MessageBox.Show("mine history...");
            }, ( ) => _lastSelectedBuffer != null);
            ApplyToAllButtonCommand = new XRelayCommand(delegate
            {
                double num3 = 0.0;
                if (_lastSelectedCell == SelectedColumnEnum.GetRobotTime)
                {
                    num3 = _lastSelectedBuffer.RobotGetTimeInSeconds;
                    foreach (PlateTimingBuffer plateTimingDatum2 in PlateTimingData)
                    {
                        plateTimingDatum2.RobotGetTimeInSeconds = num3;
                    }
                }
                else if (_lastSelectedCell == SelectedColumnEnum.PutRobotTime)
                {
                    num3 = _lastSelectedBuffer.RobotPutTimeInSeconds;
                    foreach (PlateTimingBuffer plateTimingDatum3 in PlateTimingData)
                    {
                        plateTimingDatum3.RobotPutTimeInSeconds = num3;
                    }
                }
            }, () => _lastSelectedCell == SelectedColumnEnum.GetRobotTime || _lastSelectedCell == SelectedColumnEnum.PutRobotTime);
        }

        private string GetTypeLabel()
        {
            if (!_processIsWorkcell)
            {
                return "Plate";
            }
            return "Workcell";
        }

        private string GetDefaultCsvFilename()
        {
            return _processName + "." + GetTypeLabel() + "ProcessTimingData.CSV";
        }

        private void CsvImport()
        {
            string text = GetDefaultCsvFilename();
            List<string> list = new List<string>();
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                openFileDialog.FileName = text;
                bool? flag = openFileDialog.ShowDialog();
                if (!flag.HasValue || !flag.Value)
                {
                    return;
                }
                text = openFileDialog.FileName;
                if (!PlateTimingBuffer.FromCsv(PlateTimingData, File.ReadLines(text).ToArray(), _processIsWorkcell, list))
                {
                    MessageBox.Show("Could not parse " + GetTypeLabel().ToLower() + " process timing data table from '" + text + "'. " + list[0], _msgboxTitle);
                }
                else
                {
                    if (list.Count() == 0)
                    {
                        return;
                    }
                    string text2 = "";
                    foreach (string item in list)
                    {
                        text2 = text2 + Environment.NewLine + "   " + item;
                    }
                    MessageBox.Show(GetTypeLabel() + " process timing was parsed from '" + text + "' with issues: " + text2, _msgboxTitle);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not import") + GetTypeLabel().ToLower() + LanguageManager.Instance.GetLangValue("process timing data table from") + text + "': " + ex.Message, _msgboxTitle);
            }
        }

        private void CsvExport()
        {
            string text = GetDefaultCsvFilename();
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                saveFileDialog.FileName = text;
                bool? flag = saveFileDialog.ShowDialog();
                if (flag.HasValue && flag.Value)
                {
                    text = saveFileDialog.FileName;
                    File.WriteAllLines(text, PlateTimingBuffer.ToCsv(PlateTimingData, _processIsWorkcell));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not export") + GetTypeLabel().ToLower() + LanguageManager.Instance.GetLangValue("process timing data table to") + text + "': " + ex.Message, _msgboxTitle);
            }
        }

        private void BioFoundryDatabaseImport()
        {
            MessageBox.Show("mine history...");
        }

        private void BioFoundrySpreadsheetImport()
        {
            bool? flag = null;
            string text = "";
            OpenFileDialog obj = new OpenFileDialog
            {
                DefaultExt = "xlsx",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal),
                Filter = "Excel Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*"
            };
            flag = obj.ShowDialog();
            text = obj.FileName;
            Dictionary<PlateTimingBuffer, WorkcellProcessTimingData> dictionary = null;
            if (!flag.HasValue || !flag.Value)
            {
                return;
            }
            WorkcellProcessData workcellProcessData = null;
            try
            {
                workcellProcessData = WorkcellProcessDataExport.Import(text);
            }
            catch (IOException ex)
            {
                MessageBox.Show(LanguageManager.Instance.GetLangValue("The file could not be accessed:") + ex.Message, LanguageManager.Instance.GetLangValue("Import Workcell Timing"));
                return;
            }
            string caption = "Import Workcell Timing";
            if (workcellProcessData != null)
            {
                ProgramManager instance = BootStrapper.GetInstance<ProgramManager>();
                caption = "Import Workcell Timing: " + workcellProcessData.Name;
                if (instance.CurrentProgram != null && instance.CurrentProgram.DisplayName != null && instance.CurrentProgram.DisplayName == workcellProcessData.ProgramName)
                {
                    dictionary = new Dictionary<PlateTimingBuffer, WorkcellProcessTimingData>();
                    if (PlateTimingBuffer.FromWorkcellProcessData(PlateTimingData, workcellProcessData, _processIsWorkcell, _processName, dictionary, out var error))
                    {
                        List<string> list = (from r in dictionary
                                             where r.Value == null
                                             select r into k
                                             select k.Key.Name).ToList();
                        if (list.Count == dictionary.Count)
                        {
                            MessageBox.Show("Timing data was not found for any current plate process. Possibly the plate processes have changed or this timing data does not apply to this program.", caption);
                            return;
                        }
                        string text2;
                        if (list.Count == 0)
                        {
                            text2 = "Timing data was found for all plate process." + Environment.NewLine;
                        }
                        else
                        {
                            string text3 = "";
                            foreach (string item in list)
                            {
                                text3 = text3 + "  " + item + Environment.NewLine;
                            }
                            text2 = "Timing data was found for some but not all plate process, data is missing for the following (" + list.Count + "/" + dictionary.Count + "):" + Environment.NewLine + text3;
                        }
                        text2 = text2 + "The data " + (workcellProcessData.RobotGetPutTimesValid ? "contains " : "does not contain ") + "values for RobotGet and RobotPut times." + Environment.NewLine;
                        text2 = text2 + Environment.NewLine + "Select the type of timing statistic to apply to the Plate Processes." + Environment.NewLine;
                        PlateProcessTimingImportPromptView plateProcessTimingImportPromptView = new PlateProcessTimingImportPromptView();
                        PlateProcessTimingImportPromptVM plateProcessTimingImportPromptVM = (PlateProcessTimingImportPromptVM)(plateProcessTimingImportPromptView.DataContext = new PlateProcessTimingImportPromptVM
                        {
                            Message = text2,
                            DlgTitle = caption
                        });
                        plateProcessTimingImportPromptView.Owner = Application.Current.MainWindow;
                        plateProcessTimingImportPromptView.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                        plateProcessTimingImportPromptView.ShowDialog();
                        PlateProcessTimingImportPromptVM.ApplyTimingEnum applyTiming = plateProcessTimingImportPromptVM.ApplyTiming;
                        foreach (KeyValuePair<PlateTimingBuffer, WorkcellProcessTimingData> item2 in dictionary)
                        {
                            if (item2.Value != null)
                            {
                                item2.Key.ExecutionTimeSeconds = WorkcellProcessTimingData.GetValidOrDefault(applyTiming, item2.Value.ExecutionTime, item2.Key.ExecutionTimeSeconds);
                                item2.Key.RobotGetTimeInSeconds = WorkcellProcessTimingData.GetValidOrDefault(applyTiming, item2.Value.RobotGetTime, item2.Key.RobotGetTimeInSeconds);
                                item2.Key.RobotPutTimeInSeconds = WorkcellProcessTimingData.GetValidOrDefault(applyTiming, item2.Value.RobotPutTime, item2.Key.RobotPutTimeInSeconds);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("The specified file '" + text + "' contains timing data for Workcell '" + workcellProcessData.Name + "' which can not be applied to this Workcell." + Environment.NewLine + "Additional errors: " + error, caption);
                    }
                }
                else
                {
                    if (instance.CurrentProgram != null && instance.CurrentProgram.DisplayName != null)
                    {
                        _ = instance.CurrentProgram.DisplayName;
                    }
                    MessageBox.Show("Unable to use this timing data as it comes from a different program" + (string.IsNullOrEmpty(workcellProcessData.ProgramName) ? "." : (" '" + workcellProcessData.ProgramName + "'.")), caption);
                }
            }
            else
            {
                MessageBox.Show("The specified file '" + text + "' does not contain timing data.", caption);
            }
        }
    }
}
