using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    public class RecoveryHelper
    {
        private RuntimeDataManager RuntimeDataManagerPrivate; 
        private ArchiveDataManager ArchiveDataManagerPrivate; 
        private ProgramManager ProgramManagerPrivate; 
        private static RuntimeDataManager RuntimeDataManagerStaticPrivate;

        public WorkcellProcessStatusManager WorkcellProcessStatusManager { get; set; }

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

        public ArchiveDataManager ArchiveDataManager
        {
            get
            {
                if (ArchiveDataManagerPrivate == null)
                {
                    ArchiveDataManagerPrivate = BootStrapper.GetInstance<ArchiveDataManager>();
                }
                return ArchiveDataManagerPrivate;
            }
        }

        public ProgramManager ProgramManager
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

        private static RuntimeDataManager RuntimeDataManagerStatic
        {
            get
            {
                if (RuntimeDataManagerStaticPrivate == null)
                {
                    RuntimeDataManagerStaticPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                }
                return RuntimeDataManagerStaticPrivate;
            }
        }

        public RecoveryHelper(WorkcellProcessStatusManager myManager)
        {
            WorkcellProcessStatusManager = myManager;
        }

        public RecoveryHelper()
        {
            WorkcellProcessStatusManager = null;
        }

        public void CancelLastRecord(WorkcellProcess processToCancel)
        {
            string scheduleTableName = ProgramManager.CurrentProgram.ScheduleDataTableManager.ScheduleTableName;
            string text = (ProgramManager.CurrentProgram.UseJobDataTable ? "WorkcellProcess" : "Name");
            List<string[]> table = RuntimeDataManager.GetAllRows(scheduleTableName, new string[3] { text, "Status", "rowid" }).ToList();
            List<string[]> list = new List<string[]>();
            int x;
            for (x = table.Count - 1; x >= 0; x--)
            {
                if (!list.Any((string[] sa) => sa[0] == table[x][0]))
                {
                    list.Add(table[x]);
                    string obj = table[x][0];
                    string value = table[x][2];
                    if (obj == processToCancel.Name && !string.IsNullOrWhiteSpace(value))
                    {
                        RuntimeDataManager.UpdateRowByID(scheduleTableName, table[x][2], "Status", AssayStatus.Canceled.ToString());
                    }
                }
            }
        }

        public static WorkcellProcessRunState GetLastWorkcellProcessState(WorkcellProcess processToRecover, Program currentProgram)
        {
            WorkcellProcessRunState result = WorkcellProcessRunState.Startup;
            string scheduleTableName = currentProgram.ScheduleDataTableManager.ScheduleTableName;
            string text = (currentProgram.UseJobDataTable ? "WorkcellProcess" : "Name");
            string text2 = (from r in currentProgram.ScheduleDataTableManager.GetAllRows(scheduleTableName, new string[3] { text, "Status", "RunState" })
                            where r[0] == processToRecover.Name
                            select r).ToList().Last()[2];
            if (!Enum.TryParse<WorkcellProcessRunState>(text2, out result))
            {
                throw new InvalidOperationException("Workcell process status manager could not determine the state of process " + processToRecover.Name + " from the recorded state of " + text2);
            }
            return result;
        }

        public void ShowRecoveryPrompt(WorkcellProcess processToRecover, List<PlateRecoveryItem> recoveryItems)
        {
            switch (GetLastWorkcellProcessState(processToRecover, ProgramManager.CurrentProgram))
            {
                case WorkcellProcessRunState.Startup:
                    throw new InvalidOperationException("Workcell process status manager can not recover from the Startup state at this time.");
                case WorkcellProcessRunState.PlateProcesses:
                    ProgramManager.CurrentProgram.RestoreVariableState(processToRecover);
                    foreach (PlateProcess subProcess in processToRecover.SubProcesses)
                    {
                        RecoverUsingVariables(subProcess, recoveryItems);
                    }
                    break;
                case WorkcellProcessRunState.Shutdown:
                    ProgramManager.CurrentProgram.RestoreVariableState(processToRecover);
                    RecoverUsingVariables(processToRecover.ShutdownProcess, recoveryItems);
                    break;
            }
        }

        private void RecoverUsingVariables(PlateProcess plateProcess, List<PlateRecoveryItem> recoveryItems)
        {
            string text = RuntimeDataManager.CleanName(plateProcess.Parent.Name + " " + plateProcess.Name + " Runtime");
            DataTable table = RuntimeDataManager.GetTable(text);
            if (table == null)
            {
                throw new InvalidOperationException("Recovery Helper could not locate the runtime table named '" + text + "' for plate process '" + plateProcess.Name + "'");
            }
            List<string> allColumns = (from DataColumn c in table.Columns
                                       select c.ColumnName).ToList();
            InstrumentProcess instrumentProcess = plateProcess.SubProcesses[0] as InstrumentProcess;
            if (instrumentProcess == null)
            {
                throw new InvalidOperationException("Recovery Helper could not establish a starting process for plate process '" + plateProcess.Name + " '");
            }
            if (((plateProcess.Parent is PoolProcess && plateProcess.Parent != null) ? (plateProcess.Parent.Parent as WorkcellProcess) : (plateProcess.Parent as WorkcellProcess)) == null)
            {
                throw new InvalidOperationException("Could not recover plate process '" + plateProcess.Name + "' as its workcell process could not be identified");
            }
            List<InstrumentProcess> allInstrumentProcesses = plateProcess.GetAllInstrumentProcesses();
            instrumentProcess.GetNestVariableName();
            foreach (InstrumentProcess item in allInstrumentProcesses)
            {
                string variableName = item.GetNestVariableName();
                List<InstrumentProcess> list = allInstrumentProcesses.Where((InstrumentProcess p) => p.GetNestVariableName() == variableName).ToList();
                VariableBase variableBase = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == variableName).FirstOrDefault();
                if (variableBase == null || !(variableName != VariableNameHelper.BarcodeOfPlateInProcess))
                {
                    continue;
                }
                string barcode2 = variableBase.BaseValue;
                if (string.IsNullOrWhiteSpace(barcode2))
                {
                    continue;
                }
                InstrumentProcess instrumentProcess2 = null;
                InstrumentProcess instrumentProcess3 = null;
                DataRow dataRow = (from r in table.AsEnumerable()
                                   where r.ItemArray[0].ToString() == barcode2
                                   select r).FirstOrDefault();
                if (dataRow != null)
                {
                    DateTime dateTime = default(DateTime);
                    int index = -1;
                    for (int j = 0; j < dataRow.ItemArray.Length; j++)
                    {
                        DateTime result = default(DateTime);
                        if (DateTime.TryParse(dataRow.ItemArray[j].ToString(), out result) && result > dateTime)
                        {
                            index = j;
                            dateTime = result;
                        }
                    }
                    instrumentProcess2 = FindProcessFromColumn(table.Columns[index].ColumnName, allInstrumentProcesses);
                    if (instrumentProcess2 != null)
                    {
                        int num = allInstrumentProcesses.IndexOf(instrumentProcess2);
                        for (int num2 = list.Count - 1; num2 >= 0; num2--)
                        {
                            if (allInstrumentProcesses.IndexOf(list[num2]) < num)
                            {
                                list.RemoveAt(num2);
                            }
                        }
                        if (list.Any())
                        {
                            instrumentProcess3 = list.First();
                            foreach (InstrumentProcess item2 in list)
                            {
                                int num3 = allInstrumentProcesses.IndexOf(instrumentProcess3);
                                if (allInstrumentProcesses.IndexOf(item2) < num3)
                                {
                                    instrumentProcess3 = item2;
                                }
                            }
                        }
                    }
                }
                int timesThrough = FindTimesThrough(instrumentProcess, barcode2, text, allColumns);
                string startColumnToSet = GetStartColumnToSet(barcode2, item, timesThrough, allColumns, text);
                bool returnToStorage = item == instrumentProcess;
                PlateRecoveryItem plateRecoveryItem = recoveryItems.Where((PlateRecoveryItem i) => i.Barcode == barcode2).FirstOrDefault();
                if (instrumentProcess3 != null)
                {
                    if (item == instrumentProcess3)
                    {
                        if (plateRecoveryItem != null)
                        {
                            plateRecoveryItem.ProcessesWithThisBarcode.Clear();
                            plateRecoveryItem.ProcessesWithThisBarcode.Add(item);
                            plateRecoveryItem.ReturnToStorage = returnToStorage;
                            plateRecoveryItem.NameOfStartColumnToLog = startColumnToSet;
                            plateRecoveryItem.TableName = text;
                        }
                        else
                        {
                            PlateRecoveryItem plateRecoveryItem2 = new PlateRecoveryItem();
                            plateRecoveryItem2.Barcode = barcode2;
                            plateRecoveryItem2.ProcessesWithThisBarcode.Add(item);
                            plateRecoveryItem2.RecoverySituation = PlateRecoverySituation.Normal;
                            plateRecoveryItem2.ReturnToStorage = returnToStorage;
                            plateRecoveryItem2.NameOfStartColumnToLog = startColumnToSet;
                            plateRecoveryItem2.TableName = text;
                            recoveryItems.Add(plateRecoveryItem2);
                        }
                    }
                }
                else if (plateRecoveryItem != null)
                {
                    plateRecoveryItem.ProcessesWithThisBarcode.Add(item);
                    plateRecoveryItem.ReturnToStorage = returnToStorage;
                    plateRecoveryItem.NameOfStartColumnToLog = startColumnToSet;
                    plateRecoveryItem.TableName = text;
                }
                else
                {
                    PlateRecoveryItem plateRecoveryItem3 = new PlateRecoveryItem();
                    plateRecoveryItem3.Barcode = barcode2;
                    plateRecoveryItem3.ProcessesWithThisBarcode.Add(item);
                    plateRecoveryItem3.RecoverySituation = PlateRecoverySituation.Normal;
                    plateRecoveryItem3.ReturnToStorage = returnToStorage;
                    plateRecoveryItem3.NameOfStartColumnToLog = startColumnToSet;
                    plateRecoveryItem3.TableName = text;
                    recoveryItems.Add(plateRecoveryItem3);
                }
            }
            Instrument robot = ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument).FirstOrDefault();
            if (robot == null)
            {
                return;
            }
            VariableBase variableBase2 = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == "Plate On " + robot.InstanceName).FirstOrDefault();
            if (variableBase2 == null || string.IsNullOrWhiteSpace(variableBase2.BaseValue))
            {
                return;
            }
            string barcode = variableBase2.BaseValue;
            if (FindTimesThrough(instrumentProcess, barcode, text, allColumns) == 0)
            {
                return;
            }
            DataRow dataRow2 = (from r in table.AsEnumerable()
                                where r.ItemArray[0].ToString() == barcode
                                select r).FirstOrDefault();
            if (dataRow2 == null)
            {
                return;
            }
            DateTime dateTime2 = default(DateTime);
            int index2 = -1;
            for (int k = 0; k < dataRow2.ItemArray.Length; k++)
            {
                DateTime result2 = default(DateTime);
                if (DateTime.TryParse(dataRow2.ItemArray[k].ToString(), out result2) && result2 > dateTime2)
                {
                    index2 = k;
                    dateTime2 = result2;
                }
            }
            string columnName = table.Columns[index2].ColumnName;
            InstrumentProcess instrumentProcess4 = FindProcessFromColumn(columnName, allInstrumentProcesses);
            if (instrumentProcess4 != null)
            {
                PlateRecoveryItem plateRecoveryItem4 = recoveryItems.Where((PlateRecoveryItem i) => i.Barcode == barcode).FirstOrDefault();
                if (plateRecoveryItem4 != null)
                {
                    plateRecoveryItem4.RecoverySituation = PlateRecoverySituation.GripperAndInstrumentInVariables;
                    if (!plateRecoveryItem4.ProcessesWithThisBarcode.Contains(instrumentProcess4))
                    {
                        plateRecoveryItem4.ProcessesWithThisBarcode.Add(instrumentProcess4);
                    }
                    plateRecoveryItem4.ReturnToStorage = instrumentProcess4 == instrumentProcess;
                    if (columnName.Trim().EndsWith("_End"))
                    {
                        plateRecoveryItem4.NameOfEndColumnToClear = columnName;
                        plateRecoveryItem4.TableName = text;
                    }
                }
                else
                {
                    PlateRecoveryItem plateRecoveryItem5 = new PlateRecoveryItem();
                    plateRecoveryItem5.Barcode = barcode;
                    plateRecoveryItem5.ProcessesWithThisBarcode.Add(instrumentProcess4);
                    plateRecoveryItem5.RecoverySituation = PlateRecoverySituation.GripperAndInstrumentInVariables;
                    plateRecoveryItem5.ReturnToStorage = instrumentProcess4 == instrumentProcess;
                    plateRecoveryItem5.TableName = text;
                    if (columnName.Trim().EndsWith("_End"))
                    {
                        plateRecoveryItem5.NameOfEndColumnToClear = columnName;
                    }
                    recoveryItems.Add(plateRecoveryItem5);
                }
                columnName.Trim().EndsWith("_End");
            }
            else
            {
                PlateRecoveryItem plateRecoveryItem6 = recoveryItems.Where((PlateRecoveryItem i) => i.Barcode == barcode).FirstOrDefault();
                if (plateRecoveryItem6 != null)
                {
                    plateRecoveryItem6.RecoverySituation = PlateRecoverySituation.NoProcessFound;
                    return;
                }
                recoveryItems.Add(new PlateRecoveryItem
                {
                    RecoverySituation = PlateRecoverySituation.NoProcessFound
                });
            }
        }

        private string GetStartColumnToSet(string barcode, InstrumentProcess instProcess, int timesThrough, List<string> allColumns, string tableName)
        {
            string columnName = RuntimeDataManager.CleanName(instProcess.InstrumentInstanceName + " " + instProcess.Name + " Start");
            if (timesThrough > 1)
            {
                columnName = RuntimeDataManager.CleanName(instProcess.InstrumentInstanceName + " " + instProcess.Name + " Pass " + timesThrough + " Start");
            }
            if (!allColumns.Any((string c) => c == columnName))
            {
                throw new InvalidOperationException("Recovery Helper could not locate a column named '" + columnName + "' in order the check whether a start value had been recorded for process '" + instProcess.Name + "'");
            }
            if (!RuntimeDataManager.GetAllRows(tableName, new string[1] { "Barcode" }).Any((string[] r) => r[0] == barcode))
            {
                return string.Empty;
            }
            string value = RuntimeDataManager.GetValue2(tableName, "Barcode", barcode, columnName);
            DateTime result = default(DateTime);
            if (string.IsNullOrWhiteSpace(value) || value.Trim().ToUpper() == "NULL")
            {
                return columnName;
            }
            if (DateTime.TryParse(value, out result))
            {
                return string.Empty;
            }
            throw new InvalidOperationException("Recovery helper could not parse value '" + value + "' to a valid starting date-time.");
        }

        public static InstrumentProcess FindProcessFromColumn(string columnName, List<InstrumentProcess> processes)
        {
            string text = string.Empty;
            if (columnName.Contains("Pass"))
            {
                int length = columnName.IndexOf("Pass");
                text = columnName.Substring(0, length).Trim().Trim('_');
            }
            else if (columnName.EndsWith("_Start"))
            {
                text = columnName.Substring(0, columnName.Length - 6);
            }
            else if (columnName.EndsWith("_End"))
            {
                text = columnName.Substring(0, columnName.Length - 4);
            }
            if (!string.IsNullOrWhiteSpace(text))
            {
                foreach (InstrumentProcess process in processes)
                {
                    if (RuntimeDataManagerStatic.CleanName(process.InstrumentInstanceName + " " + process.Name) == text)
                    {
                        return process;
                    }
                }
            }
            return null;
        }

        private int FindTimesThrough(InstrumentProcess startingProcess, string barcode, string ppTableName, List<string> allColumns)
        {
            string text = RuntimeDataManager.CleanName(startingProcess.InstrumentInstanceName + "_" + startingProcess.Name);
            int num = 0;
            bool flag = false;
            while (!flag)
            {
                string text2 = ((num == 0) ? (text + "_Start") : (text + "_Pass_" + (num + 1) + "_Start"));
                if (!allColumns.Contains(text2))
                {
                    flag = true;
                }
                else if (string.IsNullOrWhiteSpace(RuntimeDataManager.GetValue2(ppTableName, "Barcode", barcode, text2)))
                {
                    flag = true;
                }
                else
                {
                    num++;
                }
            }
            return num;
        }

        private void RecoverPlateProcess(PlateProcess plateProcess, Dictionary<string, InstrumentProcess> barcodeProcessPairs)
        {
            if (plateProcess == null || plateProcess.SubProcesses.Count == 0)
            {
                return;
            }
            string text = RuntimeDataManager.CleanName(plateProcess.Parent.Name + " " + plateProcess.Name + " Runtime");
            DataTable table = RuntimeDataManager.GetTable(text);
            List<string[]> list = RuntimeDataManager.GetAllRows(text, new string[1] { "Barcode" }).ToList();
            List<string> list2 = new List<string>();
            foreach (string[] item in list)
            {
                if (item.Length < 1)
                {
                    throw new InvalidOperationException("Recovery Helper could not parse barcodes from the table '" + text + ". One of the barcodes may have been blank or null.");
                }
                list2.Add(item[0]);
            }
            List<string> list3 = (from DataColumn c in table.Columns
                                  select c.ColumnName).ToList();
            foreach (string item2 in list2)
            {
                InstrumentProcess instrumentProcess = plateProcess.SubProcesses[0] as InstrumentProcess;
                if (instrumentProcess == null)
                {
                    throw new InvalidOperationException("Recovery Helper could not establish a starting process for barcode " + item2);
                }
                string text2 = RuntimeDataManager.CleanName(instrumentProcess.InstrumentInstanceName + "_" + instrumentProcess.Name);
                int num = 0;
                bool flag = false;
                while (!flag)
                {
                    string text3 = ((num == 0) ? (text2 + "_Start") : (text2 + "_Pass_" + (num + 1) + "_Start"));
                    if (!list3.Contains(text3))
                    {
                        flag = true;
                    }
                    else if (string.IsNullOrWhiteSpace(RuntimeDataManager.GetValue2(text, "Barcode", item2, text3)))
                    {
                        flag = true;
                    }
                    else
                    {
                        num++;
                    }
                }
                if (num == 0)
                {
                    continue;
                }
                foreach (Process subProcess in plateProcess.SubProcesses)
                {
                    if (subProcess is PoolProcess || !(subProcess is InstrumentProcess))
                    {
                        continue;
                    }
                    string text4 = ((num == 1) ? RuntimeDataManager.CleanName((subProcess as InstrumentProcess).InstrumentInstanceName + "_" + subProcess.Name + "_Start") : RuntimeDataManager.CleanName((subProcess as InstrumentProcess).InstrumentInstanceName + "_" + subProcess.Name + "_Pass_" + (num + 1) + "_Start"));
                    if (!list3.Contains(text4))
                    {
                        continue;
                    }
                    string value = RuntimeDataManager.GetValue2(text, "Barcode", item2, text4);
                    if (!string.IsNullOrWhiteSpace(value) && value != "NULL")
                    {
                        if (barcodeProcessPairs.Keys.Contains(item2))
                        {
                            barcodeProcessPairs[item2] = subProcess as InstrumentProcess;
                        }
                        else
                        {
                            barcodeProcessPairs.Add(item2, subProcess as InstrumentProcess);
                        }
                    }
                }
            }
        }

        private void RecoverPlateProcess(PlateProcess plateProcess, List<string> barcodes, List<string> locations)
        {
            List<string> runtimeHeaders = new List<string>();
            foreach (string[] item2 in GetPlateProcessRuntimeTable(plateProcess, out runtimeHeaders))
            {
                string item = item2[0];
                string text = string.Empty;
                for (int i = 1; i < item2.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(item2[i]) && string.IsNullOrWhiteSpace(text))
                    {
                        text = runtimeHeaders[i];
                    }
                }
                if (!string.IsNullOrWhiteSpace(text))
                {
                    barcodes.Add(item);
                    locations.Add(text);
                }
            }
        }

        public static List<string[]> GetPlateProcessRuntimeTable(PlateProcess plateProcess, out List<string> runtimeHeaders)
        {
            RuntimeDataManager instance = BootStrapper.GetInstance<RuntimeDataManager>();
            string tableName = instance.CleanName(plateProcess.Parent.Name + " " + plateProcess.Name + " Runtime");
            List<string> subProcessNames = ProcessDataHelper.GetSubProcessNames(plateProcess);
            runtimeHeaders = new List<string>();
            foreach (string item in subProcessNames)
            {
                runtimeHeaders.Add(instance.CleanName(item + " Start"));
                runtimeHeaders.Add(instance.CleanName(item + " End"));
            }
            runtimeHeaders.Insert(0, "Barcode");
            return instance.GetAllRows(tableName, runtimeHeaders.ToArray()).ToList();
        }

        private string SetPlatePosition(InstrumentProcess process, string plateName, List<VariableBase> variables, List<string> values)
        {
            if (process == null)
            {
                throw new InvalidOperationException("Recovery helper could not set recovery information as one of the necessary processes was null");
            }
            string variableName = process.GetNestVariableName();
            VariableBase variableBase = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == variableName).FirstOrDefault();
            if (variableBase != null)
            {
                variables.Add(variableBase);
                values.Add(plateName);
            }
            return variableName;
        }

        private string SetPlatePosition(string location, string plateName, List<VariableBase> variables, List<string> values)
        {
            InstrumentProcess instrumentProcess = null;
            foreach (WorkcellProcess assay in ProgramManager.CurrentProgram.Assays)
            {
                if (instrumentProcess == null)
                {
                    instrumentProcess = GetInstrumentProcessToRecover(assay.StartupProcess, location);
                }
                foreach (PlateProcess subProcess in assay.SubProcesses)
                {
                    if (instrumentProcess == null)
                    {
                        instrumentProcess = GetInstrumentProcessToRecover(subProcess, location);
                    }
                }
                if (instrumentProcess == null)
                {
                    instrumentProcess = GetInstrumentProcessToRecover(assay.ShutdownProcess, location);
                }
            }
            if (instrumentProcess == null)
            {
                throw new InvalidOperationException("Recovery helper could not find a process based on the location '" + location + "'");
            }
            string variableName = instrumentProcess.GetNestVariableName();
            VariableBase variableBase = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == variableName).FirstOrDefault();
            if (variableBase != null)
            {
                variables.Add(variableBase);
                values.Add(plateName);
            }
            return variableName;
        }

        private InstrumentProcess GetInstrumentProcessToRecover(PlateProcess plateProcess, string location)
        {
            InstrumentProcess instrumentProcess = plateProcess.SubProcesses.Where((Process sp) => location.Contains(RuntimeDataManager.CleanName(sp.Name)) && sp is InstrumentProcess).FirstOrDefault() as InstrumentProcess;
            foreach (Process subProcess in plateProcess.SubProcesses)
            {
                if (subProcess is PoolProcess && instrumentProcess == null)
                {
                    instrumentProcess = (subProcess as PoolProcess).SubProcesses.Where((Process sp) => location.Contains(RuntimeDataManager.CleanName(sp.Name)) && sp is InstrumentProcess).FirstOrDefault() as InstrumentProcess;
                }
            }
            return instrumentProcess;
        }
    }
}
