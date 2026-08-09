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
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

namespace BioFoundry.StorageBaseDrvier.Processes
{
    public class UniversalPutPlateInHotelProcess : InstrumentProcess
    {
        public string PutPlateProcedureName => "Put Plate In " + InstrumentInstanceName + " Hotel";

        public UniversalPutPlateInHotelProcess()
        {
            Category = ProcessCategory.ReturnPlate;
            Name = "Put In Hotel";
            ImageSource = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png";
            Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Put In Hotel",
                    Description = "Puts plates back on shelf where they originated.",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Zone", "Zone 1")
                            {
                                HelpText = "Zone in contents table in which to put plate. Blank indicates 'any zone'."
                            },
                            new BooleanVariable("Prefer Original Location", initialValue: true)
                            {
                                HelpText = "If true, system will prioritize previous shelf over first available."
                            },
                            new BooleanVariable("Error if Full", initialValue: true)
                            {
                                HelpText = "If false and storage is full the process will report busy."
                            }
                        }
                    }
                }
            };
            ExecutionTimeSeconds = 3.0;
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            if (!program.Variables.Any((v) => v.Name == "Zone"))
            {
                program.Variables.Add(new StringVariable("Zone"));
            }
            if (!program.Variables.Any((v) => v.Name == "Barcode"))
            {
                program.Variables.Add(new StringVariable("Barcode"));
            }
            if (!program.Variables.Any((v) => v.Name == "Hotel Name"))
            {
                program.Variables.Add(new StringVariable("Hotel Name"));
            }
            if (!program.Variables.Any((v) => v.Name == "Shelf"))
            {
                program.Variables.Add(new NumberVariable("Shelf"));
            }
            if (!program.Variables.Any((v) => v.Name == "Prefer Original Location"))
            {
                program.Variables.Add(new BooleanVariable("Prefer Original Location"));
            }
            Instrument instrument = program.Instruments.FirstOrDefault((i) => i is IRobotInstrument);
            string text = "Plate On " + instrument.InstanceName;
            string nestVariableName = GetNestVariableName();
            if (!program.Procedures.Any((p) => p.Title == PutPlateProcedureName))
            {
                InstrumentCommand instrumentCommand = Instrument.Commands.First((c) => c.Name == "Register Plate In Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Barcode").BaseValue = "{" + text + "}";
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Prefer Original Location").BaseValue = "{Prefer Original Location}";
                instrumentCommand.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                InstrumentCommand instrumentCommand2 = instrument.Commands.First((c) => c.Name == "Put In Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Hotel").BaseValue = "{Hotel Name}";
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Position").BaseValue = "{Shelf}";
                instrumentCommand2.UseProcessTimeForEstimatedDuration = true;
                Procedure procedure = CreateProcedure(PutPlateProcedureName);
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
                recordPlateMoveCommand.InputParameters.Variables.First((v) => v.Name == "Destination Nest").BaseValue = nestVariableName;
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = recordPlateMoveCommand
                });
            }
        }

        public override string GetPutPlateProcedureName()
        {
            return PutPlateProcedureName;
        }

        public override List<string> GetRunProcedureNames()
        {
            return new List<string>();
        }

        public override string GetRunProcedureName()
        {
            return GetRunProcedureNames().FirstOrDefault();
        }

        protected override ProcessStatus GetStatusInternal()
        {
            if (SelectedStrategy.Name == "Put In Hotel")
            {
                string zone = SelectedStrategy.Parameters.GetValue<string>("Zone");
                zone = Variable.ReplaceVariablesInText(zone, ProgramManager.CurrentProgram.Variables);
                bool enoughRoom;
                Dictionary<string, List<ShelfRow>> allHotelZonesWithRoom = StorageManager.GetAllHotelZonesWithRoom(Instrument, out enoughRoom);
                if (string.IsNullOrWhiteSpace(zone) && enoughRoom)
                {
                    zone = allHotelZonesWithRoom.ElementAt(0).Value[0].Zone;
                }
                IEnumerable<ShelfRow> source = (Instrument as UniversalStorageInstrument).StorageManager.AllShelves.Where((s) => s.Zone == zone && string.IsNullOrEmpty(s.Barcode));
                if (SelectedStrategy.Parameters.GetOrDefault("Error if Full", value: true))
                {
                    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Can accept more plates, empty shelves found in zone " + zone);
                    return ProcessStatus.ReadyToTakePlate;
                }
                if (source.Any())
                {
                    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Can accept more plates, empty shelves found in zone " + zone);
                    return ProcessStatus.ReadyToTakePlate;
                }
                ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "No empty shelves found in zone " + zone);
                return ProcessStatus.Busy;
            }
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Can accept more plates");
            return ProcessStatus.ReadyToTakePlate;
        }

        public override void Initialize(RunType runType)
        {
            base.Initialize(runType);
            (Instrument as UniversalStorageInstrument).StorageManager.DataTableHelper.CreateShelfAndStackRows();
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


    }
}
