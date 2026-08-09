using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class DeletionHelper
    {
        public static void DeleteWorkcellProcessFile(WorkcellProcess workcellProcess)
        {
            Program currentProgram = BootStrapper.GetInstance<ProgramManager>().CurrentProgram;
            currentProgram.ResetAssayFolderIfProcessFolderDoesNotExist();
            string text = currentProgram.RootFilePath + currentProgram.AssaysFolder + workcellProcess.Name + currentProgram.AssayExtension;
            try
            {
                File.Delete(text);
            }
            catch (Exception exception)
            {
                Log.LogException(exception, "DeletionHelper.DeleteWorkcellProcessFile(" + workcellProcess.Name + ") Error deleting Workcell Process file " + text);
            }
        }

        public static void DeleteWorkcellProcessTables(WorkcellProcess workcellProcess)
        {
            Program currentProgram = BootStrapCache.ProgramManager.CurrentProgram;
            string name = DatabaseManager.CleanNameStatic(workcellProcess.Name + " Startup Runtime");
            DataTableDescription dataTableDescription = currentProgram.DataTables.FirstOrDefault((DataTableDescription t) => t.Name == name);
            if (dataTableDescription != null)
            {
                currentProgram.DataTables.Remove(dataTableDescription);
            }
            BootStrapCache.RuntimeDataManager.DeleteTable(name);
            name = DatabaseManager.CleanNameStatic(workcellProcess.Name + " Shutdown Runtime");
            dataTableDescription = currentProgram.DataTables.FirstOrDefault((DataTableDescription t) => t.Name == name);
            if (dataTableDescription != null)
            {
                currentProgram.DataTables.Remove(dataTableDescription);
            }
            BootStrapCache.RuntimeDataManager.DeleteTable(name);
            name = DatabaseManager.CleanNameStatic(workcellProcess.Name + " Variables");
            dataTableDescription = currentProgram.DataTables.FirstOrDefault((DataTableDescription t) => t.Name == name);
            if (dataTableDescription != null)
            {
                currentProgram.DataTables.Remove(dataTableDescription);
            }
            BootStrapCache.RuntimeDataManager.DeleteTable(name);
            foreach (PlateProcess item in workcellProcess.SubProcesses.Cast<PlateProcess>())
            {
                string tableName = item.GetDataTableName();
                BootStrapCache.RuntimeDataManager.DeleteTable(tableName);
                dataTableDescription = currentProgram.DataTables.FirstOrDefault((DataTableDescription t) => t.Name == tableName);
                if (dataTableDescription != null)
                {
                    currentProgram.DataTables.Remove(dataTableDescription);
                }
            }
        }

        public static void DeleteVariables(Instrument instrument, Program program)
        {
            foreach (string nest in instrument.Nests)
            {
                VariableBase variableBase = program.Variables.FirstOrDefault((VariableBase v) => v.Name == CompositionHelper.PlateOnNestVariableName(instrument, nest));
                if (variableBase != null)
                {
                    program.Parameters.Variables.Remove(variableBase);
                }
            }
            VariableBase variableBase2 = program.Variables.FirstOrDefault((VariableBase v) => v.Name == instrument.InstanceName + ".Status");
            if (variableBase2 != null)
            {
                program.Parameters.Variables.Remove(variableBase2);
            }
        }

        public static void DeleteProcedures(Instrument instrument, Program program)
        {
            foreach (string nest in instrument.Nests)
            {
                string getName = CompositionHelper.GetPlateProcedureName(instrument, nest);
                Procedure procedure = program.Procedures.FirstOrDefault((Procedure p) => p.Title == getName);
                if (procedure != null)
                {
                    program.Procedures.Remove(procedure);
                }
                string putName = CompositionHelper.PutPlateProcedureName(instrument, nest);
                Procedure procedure2 = program.Procedures.FirstOrDefault((Procedure p) => p.Title == putName);
                if (procedure2 != null)
                {
                    program.Procedures.Remove(procedure2);
                }
            }
            InstrumentProcess[] array = program.Assays.SelectMany((WorkcellProcess a) => a.StartupProcess.GetAllInstrumentProcesses()).ToArray();
            foreach (InstrumentProcess instrumentProcess in array)
            {
                if (instrumentProcess.Instrument == instrument)
                {
                    string runName3 = instrumentProcess.GetRunProcedureName();
                    Procedure procedure3 = program.Procedures.FirstOrDefault((Procedure p) => p.Title == runName3);
                    if (procedure3 != null)
                    {
                        program.Procedures.Remove(procedure3);
                    }
                }
            }
            array = program.Assays.SelectMany((WorkcellProcess a) => a.ShutdownProcess.GetAllInstrumentProcesses()).ToArray();
            foreach (InstrumentProcess instrumentProcess2 in array)
            {
                if (instrumentProcess2.Instrument == instrument)
                {
                    string runName2 = instrumentProcess2.GetRunProcedureName();
                    Procedure procedure4 = program.Procedures.FirstOrDefault((Procedure p) => p.Title == runName2);
                    if (procedure4 != null)
                    {
                        program.Procedures.Remove(procedure4);
                    }
                }
            }
            foreach (InstrumentProcess item in program.Assays.SelectMany((WorkcellProcess a) => a.SubProcesses.SelectMany((Process p) => (p as PlateProcess).GetAllInstrumentProcesses()).ToArray()))
            {
                if (item.Instrument == instrument)
                {
                    string runName = item.GetRunProcedureName();
                    Procedure procedure5 = program.Procedures.FirstOrDefault((Procedure p) => p.Title == runName);
                    if (procedure5 != null)
                    {
                        program.Procedures.Remove(procedure5);
                    }
                }
            }
        }

        public static void DeleteTeachPoints(Instrument instrument, Program program)
        {
            if (instrument is IRobotInstrument || instrument.DoesNotAcceptPlates)
            {
                return;
            }
            if (instrument.Nests.Count > 1)
            {
                foreach (string nest in instrument.Nests)
                {
                    DeleteTeachPoint(instrument.InstanceName + " " + nest + " Safe", program);
                    DeleteTeachPoint(instrument.InstanceName + " " + nest + " Nest", program);
                }
            }
            else if (instrument.Nests.Count == 1)
            {
                DeleteTeachPoint(instrument.InstanceName + " Safe", program);
                DeleteTeachPoint(instrument.InstanceName + " Nest", program);
            }
        }

        private static void DeleteTeachPoint(string name, Program program)
        {
            foreach (IRobot item in from IRobotInstrument r in program.Instruments.Where((Instrument i) => i is IRobotInstrument)
                                    select r.Robot)
            {
                Location location = item.TeachPoints.FirstOrDefault((Location t) => t.Name == name);
                if (location != null)
                {
                    item.TeachPoints.Remove(location);
                }
            }
        }

        public static void DeleteSequences(Instrument instrument, Program program)
        {
            if (instrument is IRobotInstrument || instrument.DoesNotAcceptPlates)
            {
                return;
            }
            foreach (string nest in instrument.Nests)
            {
                string text = instrument.InstanceName + ((nest == "Default") ? "" : (" " + nest));
                string name = "Get Plate From " + text;
                string name2 = "Put Plate On " + text;
                DeleteSeqauence(name, program);
                DeleteSeqauence(name2, program);
            }
        }

        private static void DeleteSeqauence(string name, Program program)
        {
            foreach (IRobot item in from IRobotInstrument r in program.Instruments.Where((Instrument i) => i is IRobotInstrument)
                                    select r.Robot)
            {
                Sequence sequence = item.Sequences.FirstOrDefault((Sequence s) => s.Name == name);
                if (sequence != null)
                {
                    item.Sequences.Remove(sequence);
                }
            }
        }

        public static void DeleteCommands(Instrument instrument, Program program)
        {
            WorkFlow[] array = program.Procedures.SelectMany((Procedure p) => p.WorkFlow.GetChildrenRecursive()).ToArray();
            foreach (WorkFlow workFlow in array)
            {
                Command command = ((workFlow is WorkflowCommandHandler) ? (workFlow as WorkflowCommandHandler).Command : null);
                if (command != null)
                {
                    InstrumentCommand instrumentCommand = command as InstrumentCommand;
                    if (instrumentCommand != null && (instrumentCommand.Instrument == instrument || instrumentCommand.InstrumentInstanceName == instrument.InstanceName))
                    {
                        workFlow.Delete();
                    }
                }
            }
        }

        public static void DeleteDataTables(Instrument instrument, Program program)
        {
        }

        public static void DeleteProcesses(Instrument instrument, Program program)
        {
            InstrumentProcess[] array = program.Assays.SelectMany((WorkcellProcess a) => a.StartupProcess.GetAllInstrumentProcesses()).ToArray();
            foreach (InstrumentProcess instrumentProcess in array)
            {
                if (instrumentProcess.Instrument == instrument)
                {
                    DeleteProcess(instrumentProcess);
                }
            }
            array = program.Assays.SelectMany((WorkcellProcess a) => a.ShutdownProcess.GetAllInstrumentProcesses()).ToArray();
            foreach (InstrumentProcess instrumentProcess2 in array)
            {
                if (instrumentProcess2.Instrument == instrument)
                {
                    DeleteProcess(instrumentProcess2);
                }
            }
            foreach (InstrumentProcess item in program.Assays.SelectMany((WorkcellProcess a) => a.SubProcesses.SelectMany((Process p) => (p as PlateProcess).GetAllInstrumentProcesses()).ToArray()))
            {
                if (item.Instrument == instrument)
                {
                    DeleteProcess(item);
                }
            }
        }

        private static void DeleteProcess(Process process)
        {
            if (process.Parent != null)
            {
                process.Parent.SubProcesses.Remove(process);
            }
            SelectionManager instance = BootStrapper.GetInstance<SelectionManager>();
            if (instance.CurrentlySelectedItems.Contains(process))
            {
                instance.ClearSelecedItems();
            }
        }
    }
}
