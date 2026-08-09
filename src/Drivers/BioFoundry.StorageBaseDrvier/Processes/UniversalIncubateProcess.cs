using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using BioFoundry.ApplicationManager.Instruments;
using Process = BioFoundry.ApplicationManager.Processes.Process;

namespace BioFoundry.StorageBaseDrvier.Processes
{
    public class UniversalIncubateProcess : InstrumentProcess
    {
        private const string StrategyTimeName = "Time (min)";

        private const string StrategyShelfName = "Shelf";

        private const string StrategyBarcodeName = "Barcode";

        private const string StrategyGotPlateName = "Got Plate";

        public virtual string FindPlateProcedureName => InstrumentInstanceName + ".Find Plate In Incubation";

        public virtual string GetPlateProcedureName => "Get Plate From " + InstrumentInstanceName + " Incubation";

        public virtual string PutPlateProcedureName => "Put Plate In " + InstrumentInstanceName + " Incubation";

        public override bool ProvidesBarcode => true;

        public UniversalIncubateProcess()
        {
            Category = ProcessCategory.Incubate;
            Name = "Incubate";
            ImageSource = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png";
            Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Wherever",
                    Description = "Incubates a plate in incubation for the specified duration, location is automatically assigned based on the available positions and barcode/location history.",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Time (min)", isInteger: false, 0.0, double.MaxValue, 60.0)
                            {
                                HelpText = "Time in minutes to hold the plate"
                            },
                            new StringVariable("Zone", "Zone 1")
                            {
                                HelpText = "Zone in which to hold the plate. Blank indicates 'any zone'"
                            },
                            new NumberVariable("Acceptable Deviation (min)", isInteger: false, 0.0, double.MaxValue, 5.0)
                            {
                                HelpText = "Number of minutes after desired end of incubation before plate is considered invalid. No effect if Cancel Deviant Plates is unchecked"
                            },
                            new BooleanVariable("Cancel Deviant Plates", initialValue: false)
                            {
                                HelpText = "If true then plates that go over incubation time by more than the 'acceptable deviation' amount will be canceled"
                            }
                        }
                    }
                }
            };
        }

        public override TimeSpan GetIncubationTime()
        {
            return TimeSpan.FromMinutes(SelectedStrategy.Parameters.GetValue<double>("Time (min)"));
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            if (!program.Variables.Any((v) => v.Name == "Hotel Name"))
            {
                program.Variables.Add(new StringVariable("Hotel Name"));
            }
            if (!program.Variables.Any((v) => v.Name == "Zone"))
            {
                program.Variables.Add(new StringVariable("Zone"));
            }
            if (!program.Variables.Any((v) => v.Name == "Shelf"))
            {
                program.Variables.Add(new NumberVariable("Shelf"));
            }
            if (!program.Variables.Any((v) => v.Name == "Barcode"))
            {
                program.Variables.Add(new StringVariable("Barcode"));
            }
            if (!program.Variables.Any((v) => v.Name == "Time (min)"))
            {
                program.Variables.Add(new NumberVariable("Time (min)"));
            }
            Instrument instrument = program.Instruments.FirstOrDefault((i) => i is IRobotInstrument);
            string text = "Plate On " + instrument.InstanceName;
            string procedureName = PutPlateProcedureName;
            if (!program.Procedures.Any((p) => p.Title == procedureName))
            {
                InstrumentCommand instrumentCommand = Instrument.Commands.First((c) => c.Name == "Register Incubation").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Barcode").BaseValue = "{" + text + "}";
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Incubation Time (min)").BaseValue = "{Time (min)}";
                instrumentCommand.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                InstrumentCommand instrumentCommand2 = instrument.Commands.First((c) => c.Name == "Put In Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Hotel").BaseValue = "{Hotel Name}";
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Position").BaseValue = "{Shelf}";
                instrumentCommand2.UseProcessTimeForEstimatedDuration = true;
                InstrumentCommand obj = Instrument.Commands.First((c) => c.Name == "Find In Incubation").CreateNewInstance() as InstrumentCommand;
                obj.InputParameters.Variables.First((v) => v.Name == "Zone").BaseValue = "{Zone}";
                obj.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                obj.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                obj.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
                obj.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + GetNestVariableName() + "}";
                Procedure procedure = CreateProcedure(procedureName);
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand2
                });
                RecordPlateMoveCommand recordPlateMoveCommand = new RecordPlateMoveCommand();
                recordPlateMoveCommand.InputParameters.Variables.First((v) => v.Name == "Source Nest").BaseValue = text;
                recordPlateMoveCommand.InputParameters.Variables.First((v) => v.Name == "Destination Nest").BaseValue = GetNestVariableName();
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = recordPlateMoveCommand
                });
            }
            procedureName = FindPlateProcedureName;
            if (!program.Procedures.Any((p) => p.Title == procedureName))
            {
                Procedure procedure2 = CreateProcedure(procedureName);
                InstrumentCommand instrumentCommand3 = Instrument.Commands.First((c) => c.Name == "Find In Incubation").CreateNewInstance() as InstrumentCommand;
                instrumentCommand3.InputParameters.Variables.First((v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand3.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand3.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                instrumentCommand3.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
                instrumentCommand3.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + GetNestVariableName() + "}";
                procedure2.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand3
                });
            }
            if (!program.Procedures.Any((p) => p.Title == GetPlateProcedureName))
            {
                Procedure procedure3 = CreateProcedure(GetPlateProcedureName);
                RecordPlateMoveCommand recordPlateMoveCommand2 = new RecordPlateMoveCommand();
                recordPlateMoveCommand2.InputParameters.Variables.First((v) => v.Name == "Source Nest").BaseValue = GetNestVariableName();
                recordPlateMoveCommand2.InputParameters.Variables.First((v) => v.Name == "Destination Nest").BaseValue = text;
                InstrumentCommand instrumentCommand4 = instrument.Commands.First((c) => c.Name == "Get From Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand4.InputParameters.Variables.First((v) => v.Name == "Hotel").BaseValue = "{Hotel Name}";
                instrumentCommand4.InputParameters.Variables.First((v) => v.Name == "Position").BaseValue = "{Shelf}";
                instrumentCommand4.UseProcessTimeForEstimatedDuration = true;
                instrumentCommand4.IsAsyncronous = false;
                procedure3.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand4
                });
                procedure3.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = recordPlateMoveCommand2
                });
            }
        }

        public override void OnAddedToProcess()
        {
            base.OnAddedToProcess();
            if (!ProgramManager.CurrentProgram.GetType().GetProperties().Any((p) => p.Name == "DynamicStringOptionsProvider"))
            {
                return;
            }
            foreach (VariableBase item2 in from v in Strategies.SelectMany((s) => s.Parameters.Variables)
                                           where v.Name == "Zone"
                                           select v)
            {
                if (item2 is StringVariable)
                {
                    string item = "[" + InstrumentInstanceName + " Hotel Zones]";
                    StringVariable stringVariable = item2 as StringVariable;
                    if (stringVariable.Options == null)
                    {
                        stringVariable.Options = new ObservableCollection<string> { item };
                    }
                    else if (!stringVariable.Options.Contains(item))
                    {
                        stringVariable.Options.Insert(0, item);
                    }
                }
            }
        }

        public override List<string> GetRunProcedureNames()
        {
            return new List<string>();
        }

        public override string GetGrabPlateProcedureName()
        {
            return GetPlateProcedureName;
        }

        public override string GetPresentPlateProcedureName()
        {
            return FindPlateProcedureName;
        }

        public override string GetPutPlateProcedureName()
        {
            return PutPlateProcedureName;
        }

        protected override ProcessStatus GetStatusInternal()
        {
            return GetStatusInternal(this);
        }

        public static ProcessStatus GetStatusInternal(InstrumentProcess instProcess)
        {
            _ = string.Empty;
            string text = "-1";
            bool flag = false;
            bool flag2 = false;
            bool orDefault = instProcess.SelectedStrategy.Parameters.GetOrDefault("Cancel Deviant Plates", value: false);
            double orDefault2 = instProcess.SelectedStrategy.Parameters.GetOrDefault("Acceptable Deviation (min)", 5.0);
            string zone = instProcess.SelectedStrategy.Parameters.GetValue<string>("Zone");
            zone = Variable.ReplaceVariablesInText(zone, instProcess.ProgramManager.CurrentProgram.Variables);
            bool enoughRoom;
            Dictionary<string, List<ShelfRow>> allHotelZonesWithRoom = StorageManager.GetAllHotelZonesWithRoom(instProcess.Instrument, out enoughRoom);
            if (string.IsNullOrWhiteSpace(zone) && allHotelZonesWithRoom.Count != 0 || allHotelZonesWithRoom.ContainsKey(zone))
            {
                flag2 = true;
            }
            if (!string.IsNullOrWhiteSpace(zone) && !(instProcess.Instrument as UniversalStorageInstrument).StorageManager.AllShelves.Any((shelf) => shelf.Zone == zone))
            {
                throw new InvalidOperationException(instProcess.Instrument.InstanceName + "' contains no random access hotels set to zone '" + zone + "' which is set as the incubation zone");
            }
            string providingProcess = instProcess.AssayName + "." + instProcess.PlateProcessName + "." + instProcess.Name;
            (instProcess.Instrument as UniversalStorageInstrument).StorageManager.AnyIncubatingPlates(zone, providingProcess, orDefault, orDefault2, out var mostOverduePlateLocation, out var _);
            if (mostOverduePlateLocation != null)
            {
                flag = true;
                text = mostOverduePlateLocation.Barcode;
            }
            if (flag && text != "-1" && !instProcess.CurrentInstrumentProcessIsNotComplete(text))
            {
                flag = false;
            }
            ProcessStatus processStatus = ProcessStatus.Error;
            if (flag && flag2)
            {
                instProcess.ProcessStatusRecordManager.AddOrSetStatus(instProcess, ProcessStatus.ReadyToTakeOrGivePlate, "Ready plate of '" + text + "' found. Available shelf also found");
                return ProcessStatus.ReadyToTakeOrGivePlate;
            }
            if (flag)
            {
                instProcess.ProcessStatusRecordManager.AddOrSetStatus(instProcess, ProcessStatus.ReadyToGivePlate, "Ready plate of '" + text + "' found");
                return ProcessStatus.ReadyToGivePlate;
            }
            if (flag2)
            {
                instProcess.ProcessStatusRecordManager.AddOrSetStatus(instProcess, ProcessStatus.ReadyToTakePlate, "Available shelf found");
                return ProcessStatus.ReadyToTakePlate;
            }
            instProcess.ProcessStatusRecordManager.AddOrSetStatus(instProcess, ProcessStatus.Busy, "No ready plate or available shelf found");
            return ProcessStatus.Busy;
        }

        public override string GetBarcodeOfPlate()
        {
            bool orDefault = SelectedStrategy.Parameters.GetOrDefault("Cancel Deviant Plates", value: false);
            double orDefault2 = SelectedStrategy.Parameters.GetOrDefault("Acceptable Deviation (min)", 5.0);
            string zone = SelectedStrategy.Parameters.GetValue<string>("Zone");
            zone = Variable.ReplaceVariablesInText(zone, ProgramManager.CurrentProgram.Variables);
            if (!string.IsNullOrWhiteSpace(zone) && !(Instrument as UniversalStorageInstrument).StorageManager.AllShelves.Any((shelf) => shelf.Zone == zone))
            {
                throw new InvalidOperationException(Instrument.InstanceName + "' contains no random access hotels set to zone '" + zone + "' which is set as the incubation zone");
            }
            string providingProcess = AssayName + "." + PlateProcessName + "." + Name;
            (Instrument as UniversalStorageInstrument).StorageManager.AnyIncubatingPlates(zone, providingProcess, orDefault, orDefault2, out var mostOverduePlateLocation, out var _);
            if (mostOverduePlateLocation != null)
            {
                return mostOverduePlateLocation.Barcode;
            }
            return string.Empty;
        }

        public override bool Finished()
        {
            return Finished(this);
        }

        public static bool Finished(InstrumentProcess instrumentProcess)
        {
            if (instrumentProcess.SelectedStrategy.Name == "Wherever")
            {
                bool orDefault = instrumentProcess.SelectedStrategy.Parameters.GetOrDefault("Cancel Deviant Plates", value: false);
                double orDefault2 = instrumentProcess.SelectedStrategy.Parameters.GetOrDefault("Acceptable Deviation (min)", 5.0);
                string value = instrumentProcess.SelectedStrategy.Parameters.GetValue<string>("Zone");
                value = Variable.ReplaceVariablesInText(value, instrumentProcess.ProgramManager.CurrentProgram.Variables);
                string providingProcess = instrumentProcess.AssayName + "." + instrumentProcess.PlateProcessName + "." + instrumentProcess.Name;
                ShelfRow mostOverduePlateLocation;
                TimeSpan mostOverduePlateTime;
                return !(instrumentProcess.Instrument as UniversalStorageInstrument).StorageManager.AnyIncubatingPlates(value, providingProcess, orDefault, orDefault2, out mostOverduePlateLocation, out mostOverduePlateTime);
            }
            return true;
        }

        public override void Initialize(RunType runType)
        {
            base.Initialize(runType);
            if (runType == RunType.NewStart && !Instrument.HasBeenInitialized)
            {
                (Instrument as UniversalStorageInstrument).StorageManager.SetInitialValuesOnAll();
                (Instrument as UniversalStorageInstrument).StorageManager.DataTableHelper.CreateShelfAndStackRows();
                (Instrument as UniversalStorageInstrument).StorageManager.UpdateAllShelves();
            }
        }

        public static bool FindMostOverdueIncubateShelf(string zone, out ShelfRow mostOverduePlateLocation, out TimeSpan mostOverduePlateTime, out InstrumentProcess mostOverduePlateInstProcess, out string providingProcess, UniversalStorageInstrument specificInstrument = null)
        {
            mostOverduePlateLocation = null;
            mostOverduePlateTime = TimeSpan.Zero;
            mostOverduePlateInstProcess = null;
            providingProcess = null;
            string text = null;
            Process process = null;
            string name = FindCurrentWorkcellProcess().Name;
            List<string> list = new List<string>();
            Process process2 = FindCurrentInstrumentProcess();
            PlateProcess plateProcess = FindCurrentPlateProcess();
            Trace.WriteLineIf(condition: true, "FindLastIncubateShelf(" + zone + "): currentInstProcess=" + process2.Name + ", plateProcess=" + plateProcess.Name);
            Trace.WriteLineIf(condition: true, "  specificInstrument (ie. calling instrument) " + (specificInstrument == null ? " was not specified" : "=" + specificInstrument.Name));
            while (process2.Parent is PoolProcess)
            {
                process2 = process2.Parent;
            }
            InstrumentProcess instrumentProcess = null;
            InstrumentProcess sourceProcess = BootStrapper.GetInstance<ProgramManager>().CurrentProgram.ActivePlateTransition.SourceProcess;
            instrumentProcess = sourceProcess;
            int num = plateProcess.SubProcesses.IndexOf(process2) - 1;
            while (true)
            {
                if (num < 0)
                {
                    throw new InvalidOperationException("'Find In Incubation' evaluated an invalid index for the providing process");
                }
                process = plateProcess.SubProcesses[num];
                if (process == null)
                {
                    throw new InvalidOperationException("Plate Process '" + plateProcess.Name + "' has a null command element.");
                }
                PoolProcess poolProcess = process as PoolProcess;
                if (sourceProcess != null)
                {
                    UniversalStorageInstrument universalStorageInstrument = sourceProcess.Instrument as UniversalStorageInstrument;
                    if (universalStorageInstrument != null && (specificInstrument == null || universalStorageInstrument.InstanceName == specificInstrument.InstanceName))
                    {
                        text = "'" + universalStorageInstrument.InstanceName + "'";
                        list = universalStorageInstrument.StorageManager.AllShelves.Select((s) => s.Zone).Distinct().ToList();
                        providingProcess = name + "." + plateProcess.Name + "." + sourceProcess.Name;
                        universalStorageInstrument.StorageManager.AnyIncubatingPlates(zone, providingProcess, out mostOverduePlateLocation, out mostOverduePlateTime);
                        mostOverduePlateInstProcess = sourceProcess;
                        break;
                    }
                }
                else if (process is WorkflowProcess)
                {
                    Trace.WriteLineIf(condition: true, "  skipping workflow process");
                }
                else
                {
                    if (poolProcess != null)
                    {
                        Trace.WriteLineIf(condition: true, "  search " + poolProcess.SubProcesses.Count + " processes in a pool process");
                        foreach (Process item in poolProcess.SubProcesses.Reverse())
                        {
                            instrumentProcess = item as InstrumentProcess;
                            if (instrumentProcess == null)
                            {
                                continue;
                            }
                            UniversalStorageInstrument universalStorageInstrument2 = instrumentProcess.Instrument as UniversalStorageInstrument;
                            if (universalStorageInstrument2 == null || specificInstrument != null && !(universalStorageInstrument2.InstanceName == specificInstrument.InstanceName))
                            {
                                continue;
                            }
                            text = "'" + universalStorageInstrument2.InstanceName + "' in the incubation pool";
                            list.AddRange(universalStorageInstrument2.StorageManager.AllShelves.Select((s) => s.Zone).Distinct().ToList());
                            string text2 = name + "." + plateProcess.Name + "." + item.Name;
                            universalStorageInstrument2.StorageManager.AnyIncubatingPlates(zone, text2, out var mostOverduePlateLocation2, out var mostOverduePlateTime2);
                            if (mostOverduePlateLocation2 != null)
                            {
                                Trace.WriteLineIf(condition: true, string.Concat("  longest overdue in '", item.Name, "' on shelf ", mostOverduePlateLocation2, "     ", mostOverduePlateTime2.TotalMinutes.ToString("F3")));
                                if (mostOverduePlateTime < mostOverduePlateTime2)
                                {
                                    mostOverduePlateTime = mostOverduePlateTime2;
                                    mostOverduePlateLocation = mostOverduePlateLocation2;
                                    mostOverduePlateTime = mostOverduePlateTime2;
                                    mostOverduePlateInstProcess = instrumentProcess;
                                    providingProcess = text2;
                                }
                            }
                        }
                        break;
                    }
                    if (instrumentProcess == null)
                    {
                        instrumentProcess = process as InstrumentProcess;
                    }
                    if (instrumentProcess != null)
                    {
                        UniversalStorageInstrument universalStorageInstrument3 = instrumentProcess.Instrument as UniversalStorageInstrument;
                        if (universalStorageInstrument3 != null && (specificInstrument == null || universalStorageInstrument3.InstanceName == specificInstrument.InstanceName))
                        {
                            text = "'" + universalStorageInstrument3.InstanceName + "'";
                            list = universalStorageInstrument3.StorageManager.AllShelves.Select((s) => s.Zone).Distinct().ToList();
                            providingProcess = name + "." + plateProcess.Name + "." + instrumentProcess.Name;
                            universalStorageInstrument3.StorageManager.AnyIncubatingPlates(zone, providingProcess, out mostOverduePlateLocation, out mostOverduePlateTime);
                            mostOverduePlateInstProcess = instrumentProcess;
                            break;
                        }
                    }
                }
                num--;
            }
            if (!string.IsNullOrWhiteSpace(zone) && !list.Contains(zone))
            {
                throw new InvalidOperationException(text + " contains no random access hotels set to zone '" + zone + "' which is set as the incubation zone");
            }
            if (mostOverduePlateTime <= TimeSpan.Zero)
            {
                Trace.WriteLineIf(condition: true, "  no overdue incubations found.");
                return false;
            }
            Trace.WriteLineIf(condition: true, "  overdue incubation found in " + providingProcess + " in shelf " + mostOverduePlateLocation);
            return true;
        }
    }
}
