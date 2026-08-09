using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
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
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace BioFoundry.StorageBaseDrvier.Processes
{
    public class UniversalStorageHoldProcess : InstrumentProcess
    {
        public virtual string FindPlateProcedureName => InstrumentInstanceName + "." + Name + ".Find Plate In Hold";

        public virtual string GetPlateProcedureName => "Get Plate From " + InstrumentInstanceName;

        public virtual string PutPlateProcedureName => "Put Plate On " + InstrumentInstanceName;

        private string RegisterProcedureName => InstrumentInstanceName + "." + Name + ".Register Plate In Hold";

        public override bool ProvidesBarcode => true;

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

        public UniversalStorageHoldProcess()
        {
            Category = ProcessCategory.Incubate;
            Name = "Hold";
            ImageSource = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png";
            Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Until Variable = True",
                    Description = "Holds all plates until the specified True/False variable is set to true. 'Trigger Variable' must contain the name of a True/False (Boolean) variable",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Zone", "Zone 1")
                            {
                                HelpText = "Zone in which to hold the plate. Blank indicates 'any zone'"
                            },
                            new StringVariable("Trigger Variable", "Release Hold")
                            {
                                HelpText = "Name of a True/False variable. When variable is set to 'True' the plates will be released"
                            }
                        }
                    }
                },
                new ProcessExecutionStrategy
                {
                    Name = "Wait For Time",
                    Description = "Holds all plates until the specified time",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Zone", "Zone 1")
                            {
                                HelpText = "Zone in which to hold the plate. Blank indicates 'any zone'"
                            },
                            new StringVariable("Time", "12:00:00")
                            {
                                HelpText = "Holds plates until specified local computer time"
                            }
                        }
                    }
                }
            };
        }

        public override TimeSpan GetIncubationTime()
        {
            return TimeSpan.FromMinutes(0.0);
        }

        protected void BuildVariablesIfTheyDontExist(Program program)
        {
            if (!program.Variables.Any((v) => v.Name == "Trigger Variable"))
            {
                program.Variables.Add(new StringVariable("Trigger Variable"));
            }
            if (!program.Variables.Any((v) => v.Name == "Release Hold"))
            {
                program.Variables.Add(new BooleanVariable("Release Hold"));
            }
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
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            BuildVariablesIfTheyDontExist(program);
            Instrument instrument = program.Instruments.FirstOrDefault((i) => i is IRobotInstrument);
            string text = "Plate On " + instrument.InstanceName;
            if (!program.Procedures.Any((p) => p.Title == RegisterProcedureName))
            {
                InstrumentCommand instrumentCommand = null;
                instrumentCommand = Instrument.Commands.First((c) => c.Name == "Register Incubation").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Barcode").BaseValue = "{" + text + "}";
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Incubation Time (min)").BaseValue = "0";
                instrumentCommand.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                InstrumentCommand instrumentCommand2 = null;
                instrumentCommand2 = instrument.Commands.First((c) => c.Name == "Put In Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Hotel").BaseValue = "{Hotel Name}";
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Position").BaseValue = "{Shelf}";
                InstrumentCommand obj = Instrument.Commands.First((c) => c.Name == "Find In Incubation").CreateNewInstance() as InstrumentCommand;
                obj.InputParameters.Variables.First((v) => v.Name == "Zone").BaseValue = "{Zone}";
                obj.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                obj.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                obj.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
                obj.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + GetNestVariableName() + "}";
                Procedure procedure = CreateProcedure(RegisterProcedureName);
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
            if (!program.Procedures.Any((p) => p.Title == FindPlateProcedureName))
            {
                Procedure procedure2 = CreateProcedure(FindPlateProcedureName);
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
            if (!program.Procedures.Any((p) => p.Title == FindPlateProcedureName))
            {
                Procedure procedure3 = CreateProcedure(FindPlateProcedureName);
                InstrumentCommand instrumentCommand4 = instrument.Commands.First((c) => c.Name == "Get From Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand4.InputParameters.Variables.First((v) => v.Name == "Hotel").BaseValue = "{Hotel Name}";
                instrumentCommand4.InputParameters.Variables.First((v) => v.Name == "Position").BaseValue = "{Shelf}";
                instrumentCommand4.IsAsyncronous = true;
                InstrumentCommand instrumentCommand5 = Instrument.Commands.First((c) => c.Name == "Find In Incubation").CreateNewInstance() as InstrumentCommand;
                instrumentCommand5.InputParameters.Variables.First((v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand5.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand5.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                instrumentCommand5.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
                instrumentCommand5.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + GetNestVariableName() + "}";
                procedure3.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand5
                });
                procedure3.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand4
                });
                RecordPlateMoveCommand recordPlateMoveCommand2 = new RecordPlateMoveCommand();
                recordPlateMoveCommand2.InputParameters.Variables.First((v) => v.Name == "Source Nest").BaseValue = GetNestVariableName();
                recordPlateMoveCommand2.InputParameters.Variables.First((v) => v.Name == "Destination Nest").BaseValue = text;
                procedure3.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = recordPlateMoveCommand2
                });
            }
            if (!program.Procedures.Any((p) => p.Title == PutPlateProcedureName))
            {
                Procedure procedure4 = CreateProcedure(PutPlateProcedureName);
                InstrumentCommand instrumentCommand6 = null;
                instrumentCommand6 = Instrument.Commands.First((c) => c.Name == "Register Incubation").CreateNewInstance() as InstrumentCommand;
                instrumentCommand6.InputParameters.Variables.First((v) => v.Name == "Barcode").BaseValue = "{" + text + "}";
                instrumentCommand6.InputParameters.Variables.First((v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand6.InputParameters.Variables.First((v) => v.Name == "Incubation Time (min)").BaseValue = "0";
                instrumentCommand6.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand6.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                InstrumentCommand instrumentCommand7 = null;
                instrumentCommand7 = instrument.Commands.First((c) => c.Name == "Put In Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand7.InputParameters.Variables.First((v) => v.Name == "Hotel").BaseValue = "{Hotel Name}";
                instrumentCommand7.InputParameters.Variables.First((v) => v.Name == "Position").BaseValue = "{Shelf}";
                procedure4.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand6
                });
                procedure4.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand7
                });
                RecordPlateMoveCommand recordPlateMoveCommand3 = new RecordPlateMoveCommand();
                recordPlateMoveCommand3.InputParameters.Variables.First((v) => v.Name == "Source Nest").BaseValue = text;
                recordPlateMoveCommand3.InputParameters.Variables.First((v) => v.Name == "Destination Nest").BaseValue = GetNestVariableName();
                procedure4.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = recordPlateMoveCommand3
                });
            }
            if (!program.Procedures.Any((p) => p.Title == GetPlateProcedureName))
            {
                Procedure procedure5 = CreateProcedure(GetPlateProcedureName);
                RecordPlateMoveCommand recordPlateMoveCommand4 = new RecordPlateMoveCommand();
                recordPlateMoveCommand4.InputParameters.Variables.First((v) => v.Name == "Source Nest").BaseValue = GetNestVariableName();
                recordPlateMoveCommand4.InputParameters.Variables.First((v) => v.Name == "Destination Nest").BaseValue = text;
                InstrumentCommand instrumentCommand8 = instrument.Commands.First((c) => c.Name == "Get From Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand8.InputParameters.Variables.First((v) => v.Name == "Hotel").BaseValue = "{Hotel Name}";
                instrumentCommand8.InputParameters.Variables.First((v) => v.Name == "Position").BaseValue = "{Shelf}";
                instrumentCommand8.UseProcessTimeForEstimatedDuration = true;
                instrumentCommand8.IsAsyncronous = false;
                procedure5.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand8
                });
                procedure5.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = recordPlateMoveCommand4
                });
            }
        }

        private void RethrowProcessException(string message)
        {
            throw new InvalidOperationException(message)
            {
                Data = {
                {
                    "RETHROW",
                    null
                } }
            };
        }

        protected override ProcessStatus GetStatusInternal()
        {
            bool flag = false;
            bool flag2 = false;
            string zone = SelectedStrategy.Parameters.GetValue<string>("Zone");
            zone = Variable.ReplaceVariablesInText(zone, ProgramManager.CurrentProgram.Variables);
            bool enoughRoom;
            Dictionary<string, List<ShelfRow>> allHotelZonesWithRoom = StorageManager.GetAllHotelZonesWithRoom(Instrument, out enoughRoom);
            if (string.IsNullOrWhiteSpace(zone) && enoughRoom)
            {
                zone = allHotelZonesWithRoom.ElementAt(0).Value[0].Zone;
            }
            ObservableCollection<ShelfRow> allShelves = (Instrument as UniversalStorageInstrument).StorageManager.AllShelves;
            if (!allShelves.Any((shelf) => shelf.Zone == zone))
            {
                throw new InvalidOperationException(Instrument.InstanceName + "' contains no random access hotels set to zone '" + zone + "' which is set as the hold zone");
            }
            flag2 = allShelves.Where((shelf) => shelf.Zone == zone && string.IsNullOrWhiteSpace(shelf.Barcode)).FirstOrDefault() != null;
            if (SelectedStrategy.Name == "Until Variable = True")
            {
                string variableName = SelectedStrategy.Parameters.GetValue<string>("Trigger Variable");
                VariableBase variableBase = ProgramManager.CurrentProgram.Variables.FirstOrDefault((v) => v.Name == variableName);
                BooleanVariable booleanVariable = variableBase as BooleanVariable;
                if (variableBase == null)
                {
                    RethrowProcessException("Hold process could not find a 'Trigger Variable' called '" + variableName + "'");
                }
                if (booleanVariable == null)
                {
                    RethrowProcessException("Hold process could not find a 'Trigger Variable' of the type True/False called '" + variableName + "'");
                }
                if (booleanVariable.GetValue())
                {
                    string providingProcess = AssayName + "." + PlateProcessName + "." + Name;
                    if ((Instrument as UniversalStorageInstrument).StorageManager.FindPlateToRemoveFromHold(SelectedStrategy.Parameters.GetValue<string>("Zone"), providingProcess) != null)
                    {
                        flag = true;
                    }
                }
            }
            else if (SelectedStrategy.Name == "Wait For Time")
            {
                DateTime releaseTime = GetReleaseTime();
                if (DateTime.Now > releaseTime)
                {
                    string providingProcess2 = AssayName + "." + PlateProcessName + "." + Name;
                    if ((Instrument as UniversalStorageInstrument).StorageManager.FindPlateToRemoveFromHold(zone, providingProcess2) != null)
                    {
                        flag = true;
                    }
                }
            }
            if (flag && flag2)
            {
                ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakeOrGivePlate, "Release triggered. Available shelf also found");
                return ProcessStatus.ReadyToTakeOrGivePlate;
            }
            if (flag)
            {
                ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Release triggered");
                return ProcessStatus.ReadyToGivePlate;
            }
            if (flag2)
            {
                ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Available shelf found");
                return ProcessStatus.ReadyToTakePlate;
            }
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "No release triggered or available shelf found");
            return ProcessStatus.Busy;
        }

        private DateTime GetReleaseTime()
        {
            string text = Variable.ReplaceVariablesInText(SelectedStrategy.Parameters.GetValue<string>("Time"), ProgramManager.CurrentProgram.Variables);
            DateTime result = DateTime.MinValue;
            DateTime.TryParseExact(text, Clock.Get().DateTimeFormat, null, DateTimeStyles.None, out result);
            if (result == DateTime.MinValue)
            {
                DateTime.TryParse(text, out result);
            }
            if (result == DateTime.MinValue)
            {
                throw new InvalidOperationException("Hold process could not parse release time from '" + text + "'");
            }
            return result;
        }

        public override bool Finished()
        {
            string value = SelectedStrategy.Parameters.GetValue<string>("Zone");
            value = Variable.ReplaceVariablesInText(value, ProgramManager.CurrentProgram.Variables);
            string providingProcess = AssayName + "." + PlateProcessName + "." + Name;
            return !(Instrument as UniversalStorageInstrument).StorageManager.MoreHoldPlatesInZone(value, providingProcess);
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
    }
}
