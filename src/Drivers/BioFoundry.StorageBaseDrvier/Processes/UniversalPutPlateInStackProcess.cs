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
    public class UniversalPutPlateInStackProcess : InstrumentProcess
    {
        public string PutPlateProcedureName => "Put Plate In " + InstrumentInstanceName + " Stack";

        public UniversalPutPlateInStackProcess()
        {
            Category = ProcessCategory.ReturnPlate;
            Name = "Put In Stack";
            ImageSource = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitStack.png";
            Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Sequentially",
                    Description = "Puts plates in the specified Zone.",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Zone", "Zone 1")
                            {
                                HelpText = "Zone in contents table in which to put plate. Blank indicates 'any zone'"
                            },
                            new BooleanVariable("Error if Full", initialValue: true)
                            {
                                HelpText = "If false and storage is full the process will report busy"
                            }
                        }
                    }
                }
            };
            ExecutionTimeSeconds = 6.0;
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            Instrument instrument = program.Instruments.FirstOrDefault((i) => i is IRobotInstrument);
            string text = "Plate On " + instrument.InstanceName;
            string nestVariableName = GetNestVariableName();
            if (!program.Variables.Any((v) => v.Name == "Zone"))
            {
                program.Variables.Add(new StringVariable("Zone"));
            }
            if (!program.Variables.Any((v) => v.Name == "Stack"))
            {
                program.Variables.Add(new StringVariable("Stack"));
            }
            if (!program.Variables.Any((v) => v.Name == "Barcode"))
            {
                program.Variables.Add(new StringVariable("Barcode"));
            }
            if (!program.Variables.Any((v) => v.Name == "Plate Number"))
            {
                program.Variables.Add(new NumberVariable("Plate Number"));
            }
            if (!program.Procedures.Any((p) => p.Title == PutPlateProcedureName))
            {
                InstrumentCommand instrumentCommand = Instrument.Commands.First((c) => c.Name == "Register Plate In Stack").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Labware").BaseValue = "{Current Labware}";
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Barcode").BaseValue = "{" + text + "}";
                instrumentCommand.OutputParameters.Get("Stack Name").OutputMappedToGlobalVariable = "{Stack}";
                instrumentCommand.OutputParameters.Get("Plate Number").OutputMappedToGlobalVariable = "Plate Number";
                InstrumentCommand instrumentCommand2 = instrument.Commands.First((c) => c.Name == "Put In Stack").CreateNewInstance() as InstrumentCommand;
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Stack").BaseValue = "{Stack}";
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Position").BaseValue = "{Plate Number}";
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Current Labware").BaseValue = "{Current Labware}";
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Motion Profile").BaseValue = "Default";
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
            if (!program.Procedures.Any((p) => p.Title == "Put Plate On " + InstrumentInstanceName))
            {
                CreateProcedure("Put Plate On " + InstrumentInstanceName);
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

        protected override ProcessStatus GetStatusInternal()
        {
            if (SelectedStrategy.Name == "Put In Stack")
            {
                string zone = SelectedStrategy.Parameters.GetValue<string>("Zone");
                zone = Variable.ReplaceVariablesInText(zone, ProgramManager.CurrentProgram.Variables);
                bool enoughRoom;
                Dictionary<string, List<StackContentRow>> allStackZonesWithRoom = StorageManager.GetAllStackZonesWithRoom(Instrument, out enoughRoom);
                if (string.IsNullOrWhiteSpace(zone) && enoughRoom)
                {
                    zone = allStackZonesWithRoom.ElementAt(0).Value[0].Zone;
                }
                IEnumerable<StackContentRow> source = (Instrument as UniversalStorageInstrument).StorageManager.AllStackContents.Where((s) => s.Zone == zone && s.Plates_In_Stack < s.GetStackCapacity(null));
                if (SelectedStrategy.Parameters.GetOrDefault("Error if Full", value: true))
                {
                    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Can accept more plates, stacks with available room found in zone " + zone);
                    return ProcessStatus.ReadyToTakePlate;
                }
                if (source.Any())
                {
                    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Can accept more plates, stacks with available room found in zone " + zone);
                    return ProcessStatus.ReadyToTakePlate;
                }
                ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "No stacks with available room found in zone " + zone);
                return ProcessStatus.Busy;
            }
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Only option for this process");
            return ProcessStatus.ReadyToTakePlate;
        }

        public override void Initialize(RunType runType)
        {
            base.Initialize(runType);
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
                    string item = "[" + InstrumentInstanceName + " Stack Zones]";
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
