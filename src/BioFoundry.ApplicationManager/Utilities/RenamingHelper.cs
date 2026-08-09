using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class RenamingHelper
    {
        public static void RenameVariables(string oldInstrumentName, string newInstrumentName, Program program)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            foreach (VariableBase item in program.Variables.Where((VariableBase v) => v.Name.StartsWith(oldInstrumentName + ".")))
            {
                string name = item.Name;
                string value = (item.Name = item.Name.Replace(oldInstrumentName + ".", newInstrumentName + "."));
                dictionary.TryAdd(name, value);
            }
            Instrument instrument = program.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == newInstrumentName);
            if (instrument != null)
            {
                if (instrument.Nests.Count <= 1)
                {
                    string oldName = "Plate On " + oldInstrumentName;
                    string text2 = "Plate On " + newInstrumentName;
                    VariableBase variableBase = program.Variables.FirstOrDefault((VariableBase v) => v.Name == oldName);
                    if (variableBase != null)
                    {
                        variableBase.Name = text2;
                        dictionary.TryAdd(oldName, text2);
                    }
                }
                else
                {
                    foreach (string nest in instrument.Nests)
                    {
                        string oldName2 = "Plate On " + oldInstrumentName + " " + nest;
                        string text3 = "Plate On " + newInstrumentName + " " + nest;
                        VariableBase variableBase2 = program.Variables.FirstOrDefault((VariableBase v) => v.Name == oldName2);
                        if (variableBase2 != null)
                        {
                            variableBase2.Name = text3;
                            dictionary.TryAdd(oldName2, text3);
                        }
                    }
                }
            }
            RenameAllVariableReferences(dictionary, program);
        }

        private static void RenameAllVariableReferences(Dictionary<string, string> variableChanges, Program program)
        {
            foreach (WorkFlow item in program.Procedures.SelectMany((Procedure p) => p.WorkFlow.GetChildrenRecursive()))
            {
                foreach (KeyValuePair<string, string> variableChange in variableChanges)
                {
                    item.RenameVariableReferences(variableChange.Key, variableChange.Value);
                }
            }
            //foreach (Screen screen in program.Screens)
            //{
            //    foreach (KeyValuePair<string, string> variableChange2 in variableChanges)
            //    {
            //        screen.RenameVariableReferences(variableChange2.Key, variableChange2.Value);
            //    }
            //}
            //foreach (Script script in program.Scripts)
            //{
            //    foreach (KeyValuePair<string, string> variableChange3 in variableChanges)
            //    {
            //        script.RenameVariableReferences(variableChange3.Key, variableChange3.Value);
            //    }
            //}
        }

        public static void RenameTeachPoints(string oldInstrumentName, string newInstrumentName, Program program)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            Instrument instrument = program.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == newInstrumentName);
            if (instrument != null)
            {
                IEnumerable<Location> source = program.Instruments.Where((Instrument i) => i is IRobotInstrument).SelectMany((Instrument r) => (r as IRobotInstrument).Robot.TeachPoints);
                IEnumerable<Sequence> source2 = program.Instruments.Where((Instrument i) => i is IRobotInstrument).SelectMany((Instrument r) => (r as IRobotInstrument).Robot.Sequences);
                if (instrument.Nests.Count <= 1)
                {
                    string oldNest2 = oldInstrumentName + " Nest";
                    string newNest2 = newInstrumentName + " Nest";
                    foreach (Location item in source.Where((Location t) => t.Name == oldNest2))
                    {
                        item.Name = newNest2;
                        source2.ForEach(delegate (Sequence s)
                        {
                            s.RenameTeachPoint(oldNest2, newNest2);
                        });
                        dictionary.TryAdd(oldNest2, newNest2);
                    }
                    string oldSafe2 = oldInstrumentName + " Safe";
                    string newSafe2 = newInstrumentName + " Safe";
                    foreach (Location item2 in source.Where((Location t) => t.Name == oldSafe2))
                    {
                        item2.Name = newSafe2;
                        source2.ForEach(delegate (Sequence s)
                        {
                            s.RenameTeachPoint(oldSafe2, newSafe2);
                        });
                        dictionary.TryAdd(oldSafe2, newSafe2);
                    }
                }
                else
                {
                    foreach (string nest in instrument.Nests)
                    {
                        string oldNest = oldInstrumentName + " " + nest + " Nest";
                        string newNest = newInstrumentName + " " + nest + " Nest";
                        foreach (Location item3 in source.Where((Location t) => t.Name == oldNest))
                        {
                            item3.Name = newNest;
                            source2.ForEach(delegate (Sequence s)
                            {
                                s.RenameTeachPoint(oldNest, newNest);
                            });
                            dictionary.TryAdd(oldNest, newNest);
                        }
                        string oldSafe = oldInstrumentName + " " + nest + " Safe";
                        string newSafe = newInstrumentName + " " + nest + " Safe";
                        foreach (Location item4 in source.Where((Location t) => t.Name == oldSafe))
                        {
                            item4.Name = newSafe;
                            source2.ForEach(delegate (Sequence s)
                            {
                                s.RenameTeachPoint(oldSafe, newSafe);
                            });
                            dictionary.TryAdd(oldSafe, newSafe);
                        }
                    }
                }
            }
            RenameRobotCommandProperties(dictionary, program);
        }

        public static void RenameSequences(string oldInstrumentName, string newInstrumentName, Program program)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            Instrument instrument = program.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == newInstrumentName);
            if (instrument != null)
            {
                IEnumerable<Sequence> source = program.Instruments.Where((Instrument i) => i is IRobotInstrument).SelectMany((Instrument r) => (r as IRobotInstrument).Robot.Sequences);
                if (instrument.Nests.Count <= 1)
                {
                    string oldGet2 = "Get Plate From " + oldInstrumentName;
                    string text = "Get Plate From " + newInstrumentName;
                    Sequence[] array = source.Where((Sequence t) => t.Name == oldGet2).ToArray();
                    for (int j = 0; j < array.Length; j++)
                    {
                        array[j].Name = text;
                        if (!dictionary.ContainsKey(oldGet2))
                        {
                            dictionary.TryAdd(oldGet2, text);
                        }
                    }
                    string oldPut2 = "Put Plate On " + oldInstrumentName;
                    string text2 = "Put Plate On " + newInstrumentName;
                    array = source.Where((Sequence t) => t.Name == oldPut2).ToArray();
                    for (int j = 0; j < array.Length; j++)
                    {
                        array[j].Name = text2;
                        if (!dictionary.ContainsKey(oldPut2))
                        {
                            dictionary.TryAdd(oldPut2, text2);
                        }
                    }
                }
                else
                {
                    foreach (string nest in instrument.Nests)
                    {
                        string oldGet = "Get Plate From " + oldInstrumentName + " " + nest;
                        string text3 = "Get Plate From " + newInstrumentName + " " + nest;
                        Sequence[] array = source.Where((Sequence t) => t.Name == oldGet).ToArray();
                        for (int j = 0; j < array.Length; j++)
                        {
                            array[j].Name = text3;
                            if (!dictionary.ContainsKey(oldGet))
                            {
                                dictionary.TryAdd(oldGet, text3);
                            }
                        }
                        string oldPut = "Put Plate On " + oldInstrumentName + " " + nest;
                        string text4 = "Put Plate On " + newInstrumentName + " " + nest;
                        array = source.Where((Sequence t) => t.Name == oldPut).ToArray();
                        for (int j = 0; j < array.Length; j++)
                        {
                            array[j].Name = text4;
                            if (!dictionary.ContainsKey(oldPut))
                            {
                                dictionary.TryAdd(oldPut, text4);
                            }
                        }
                    }
                }
            }
            RenameRobotCommandProperties(dictionary, program);
        }

        private static void RenameRobotCommandProperties(Dictionary<string, string> propertyChanges, Program program)
        {
            foreach (InstrumentCommand item in (from w in program.Procedures.SelectMany((Procedure p) => p.WorkFlow.GetChildren())
                                                where w is WorkflowCommandHandler
                                                select (w as WorkflowCommandHandler).Command into c
                                                where c is InstrumentCommand
                                                select c).Cast<InstrumentCommand>())
            {
                if (!(item.Instrument is IRobotInstrument))
                {
                    continue;
                }
                foreach (VariableBase variable in item.InputParameters.Variables)
                {
                    foreach (KeyValuePair<string, string> propertyChange in propertyChanges)
                    {
                        if (variable.BaseValue == propertyChange.Key)
                        {
                            variable.BaseValue = propertyChange.Value;
                        }
                    }
                }
            }
        }

        public static void RenameProcedures(string oldInstrumentName, string newInstrumentName, Program program)
        {
            Instrument instrument = program.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == newInstrumentName);
            if (instrument == null)
            {
                return;
            }
            if (instrument.Nests.Count <= 1)
            {
                string oldGet = "Get Plate From " + oldInstrumentName;
                string newName = "Get Plate From " + newInstrumentName;
                foreach (Procedure item in program.Procedures.Where((Procedure p) => p.Title == oldGet))
                {
                    item.Rename(newName);
                }
                string oldPut = "Put Plate On " + oldInstrumentName;
                string newName2 = "Put Plate On " + newInstrumentName;
                foreach (Procedure item2 in program.Procedures.Where((Procedure p) => p.Title == oldPut))
                {
                    item2.Rename(newName2);
                }
                return;
            }
            foreach (string nest in instrument.Nests)
            {
                string oldGet2 = "Get Plate From " + oldInstrumentName + " " + nest;
                string newName3 = "Get Plate From " + newInstrumentName + " " + nest;
                foreach (Procedure item3 in program.Procedures.Where((Procedure p) => p.Title == oldGet2))
                {
                    item3.Rename(newName3);
                }
                string oldPut2 = "Put Plate On " + oldInstrumentName + " " + nest;
                string newName4 = "Put Plate On " + newInstrumentName + " " + nest;
                foreach (Procedure item4 in program.Procedures.Where((Procedure p) => p.Title == oldPut2))
                {
                    item4.Rename(newName4);
                }
            }
        }

        public static void RenameCommands(string oldInstrumentName, string newInstrumentName, Program program)
        {
            foreach (WorkFlow item in program.Procedures.SelectMany((Procedure p) => p.WorkFlow.GetChildren()))
            {
                Command command = ((item is WorkflowCommandHandler) ? (item as WorkflowCommandHandler).Command : null);
                if (command != null)
                {
                    InstrumentCommand instrumentCommand = command as InstrumentCommand;
                    if (instrumentCommand != null && instrumentCommand.InstrumentInstanceName == oldInstrumentName)
                    {
                        instrumentCommand.InstrumentInstanceName = newInstrumentName;
                    }
                }
            }
        }

        public static void RenameProcesses(string oldInstrumentName, string newInstrumentName, Program program)
        {
            foreach (Process item in program.Assays.SelectMany((WorkcellProcess a) => a.SubProcesses).SelectMany((Process p) => p.SubProcesses).Concat(program.Assays.SelectMany((WorkcellProcess a) => a.StartupProcess.SubProcesses))
                .Concat(program.Assays.SelectMany((WorkcellProcess a) => a.StartupProcess.SubProcesses)))
            {
                InstrumentProcess instrumentProcess = item as InstrumentProcess;
                if (instrumentProcess != null && instrumentProcess.InstrumentInstanceName == oldInstrumentName)
                {
                    instrumentProcess.InstrumentInstanceName = newInstrumentName;
                }
                if (!(item is PoolProcess))
                {
                    continue;
                }
                foreach (Process subProcess in (item as PoolProcess).SubProcesses)
                {
                    _ = subProcess;
                    InstrumentProcess instrumentProcess2 = item as InstrumentProcess;
                    if (instrumentProcess2 != null && instrumentProcess2.InstrumentInstanceName == oldInstrumentName)
                    {
                        instrumentProcess2.InstrumentInstanceName = newInstrumentName;
                    }
                }
            }
        }

        public static void RenameDataTables(string oldInstrumentName, string newInstrumentName, Program program)
        {
        }
    }
}
