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
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Process = BioFoundry.ApplicationManager.Processes.Process;

namespace BioFoundry.StorageBaseDrvier.Processes
{
    public class UniversalGetPlateFromStackProcess : InstrumentProcess
    {
        private DateTime _initTime;

        public string FindPlateProcedureName => InstrumentInstanceName + ".Find Plate In Stack";

        public string GetPlateProcedureName => "Get Plate From " + InstrumentInstanceName + " Stack";

        public override bool ProvidesBarcode => Instrument.IsBarcodeScanner;

        public UniversalGetPlateFromStackProcess()
        {
            Category = ProcessCategory.GetPlate;
            Name = "Get From Stack";
            ImageSource = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitStack.png";
            Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Sequentially",
                    Description = "Gets plates from specified zone until no plate is found.",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Zone", "Zone 1")
                            {
                                HelpText = "Zone in contents table from which to pull. Blank indicates 'any zone'"
                            },
                            new NumberVariable("Start Delay (min)", isInteger: false, 0.0, double.MaxValue, 0.0)
                            {
                                HelpText = "Number of minutes to wait before feeding any plates from this process"
                            },
                            new NumberVariable("Throttle (min)", isInteger: false, 0.0, double.MaxValue, 0.0)
                            {
                                HelpText = "Minimum interval in minutes between plate releases"
                            },
                            new BooleanVariable("Require All Plates", initialValue: true)
                            {
                                HelpText = "Keeps the process from reporting finished until all plates from zone have been marked as having run"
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
            string baseValue = "Plate On " + instrument.InstanceName;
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
            if (!program.Variables.Any((v) => v.Name == "Labware"))
            {
                program.Variables.Add(new NumberVariable("Labware"));
            }
            if (!program.Variables.Any((v) => v.Name == "Current Labware"))
            {
                program.Variables.Add(new NumberVariable("Current Labware"));
            }
            if (!program.Procedures.Any((p) => p.Title == FindPlateProcedureName))
            {
                InstrumentCommand instrumentCommand = Instrument.Commands.First((c) => c.Name == "Find Next Plate In Stack").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand.OutputParameters.Get("Stack Name").OutputMappedToGlobalVariable = "{Stack}";
                instrumentCommand.OutputParameters.Get("Plate Number").OutputMappedToGlobalVariable = "Plate Number";
                instrumentCommand.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
                instrumentCommand.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + nestVariableName + "}";
                CreateProcedure(FindPlateProcedureName).AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });
            }
            if (!program.Procedures.Any((p) => p.Title == GetPlateProcedureName))
            {
                Procedure procedure = CreateProcedure(GetPlateProcedureName);
                RecordPlateMoveCommand recordPlateMoveCommand = new RecordPlateMoveCommand();
                recordPlateMoveCommand.InputParameters.Variables.First((v) => v.Name == "Source Nest").BaseValue = nestVariableName;
                recordPlateMoveCommand.InputParameters.Variables.First((v) => v.Name == "Destination Nest").BaseValue = baseValue;
                InstrumentCommand instrumentCommand2 = instrument.Commands.First((c) => c.Name == "Get From Stack").CreateNewInstance() as InstrumentCommand;
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Stack").BaseValue = "{Stack}";
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Position").BaseValue = "{Plate Number}";
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Current Labware").BaseValue = "{Current Labware}";
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Motion Profile").BaseValue = "Default";
                instrumentCommand2.UseProcessTimeForEstimatedDuration = true;
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand2
                });
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = recordPlateMoveCommand
                });
            }
        }

        public override bool Finished()
        {
            if (SelectedStrategy.Name == "Sequentially")
            {
                if (!SelectedStrategy.Parameters.GetOrDefault("Require All Plates", value: true))
                {
                    return true;
                }
                string value = SelectedStrategy.Parameters.GetValue<string>("Zone");
                value = Variable.ReplaceVariablesInText(value, ProgramManager.CurrentProgram.Variables);
                if (string.IsNullOrWhiteSpace(value))
                {
                    value = StorageManager.GetAllStackZonesWithPlates(Instrument).FirstOrDefault() ?? "";
                }
                if ((Instrument as UniversalStorageInstrument).StorageManager.FindNextPlateFromStackByZone(value, errorIfNone: false) == null)
                {
                    LogSchedulerTrace("Instrument Process reports finished");
                    return true;
                }
                return false;
            }
            if (SelectedStrategy.Name == "Refillable Cyclic Input")
            {
                return false;
            }
            throw new InvalidOperationException("This process is set up to check for more plates ONLY on a sequential strategy.");
        }

        public override string GetGrabPlateProcedureName()
        {
            return GetPlateProcedureName;
        }

        public override string GetPresentPlateProcedureName()
        {
            return FindPlateProcedureName;
        }

        protected override ProcessStatus GetStatusInternal()
        {
            DateTime startTime = ProgramManager.CurrentProgram.Assays.FirstOrDefault((p) => p.Name.ToLower() == AssayName.ToLower()).StartTime;
            if (SelectedStrategy.Name == "Sequentially")
            {
                _ = Parent.Parent.Name;
                _ = Parent.Name;
                string value = SelectedStrategy.Parameters.GetValue<string>("Zone");
                value = Variable.ReplaceVariablesInText(value, ProgramManager.CurrentProgram.Variables);
                if (string.IsNullOrWhiteSpace(value))
                {
                    value = StorageManager.GetAllStackZonesWithPlates(Instrument).FirstOrDefault() ?? "";
                }
                double orDefault = SelectedStrategy.Parameters.GetOrDefault("Start Delay (min)", 0.0);
                if (orDefault > 0.0)
                {
                    Clock.AdvanceSimulationTime();
                    DateTime dateTime = startTime.AddMinutes(orDefault);
                    DateTime now = Clock.Get().Now;
                    Trace.WriteLine(string.Concat("now= ", now, ", startTime= ", dateTime, ", _initTime= ", startTime));
                    if (now < dateTime)
                    {
                        ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, string.Concat("Storage start time delay of '", dateTime, "' has not expired"));
                        return ProcessStatus.Busy;
                    }
                }
                if ((Instrument as UniversalStorageInstrument).ZoneGetTimes.ContainsKey(value))
                {
                    double value2 = SelectedStrategy.Parameters.GetValue<double>("Throttle (min)");
                    Clock.AdvanceSimulationTime();
                    DateTime dateTime2 = (Instrument as UniversalStorageInstrument).ZoneGetTimes[value].AddMinutes(value2);
                    DateTime now2 = Clock.Get().Now;
                    Trace.WriteLine(string.Concat("now= ", now2, ", getTime= ", dateTime2, ", _initTime= ", startTime));
                    if (now2 < dateTime2)
                    {
                        ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Zone '" + value + "' throttle of '" + value2 + "' has not expired");
                        return ProcessStatus.Busy;
                    }
                }
                if ((Instrument as UniversalStorageInstrument).StorageManager.FindNextPlateFromStackByZone(value, errorIfNone: false) == null)
                {
                    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Zone '" + value + "' does not contain any more plates");
                    return ProcessStatus.Busy;
                }
            }
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Default (more plates, throttle expired)");
            return ProcessStatus.ReadyToGivePlate;
        }

        public override void Initialize(RunType runType)
        {
            base.Initialize(runType);
            _initTime = Clock.Get().Now;
            Trace.WriteLine("Init _initTime= " + _initTime);
            if (runType == RunType.NewStart && !Instrument.HasBeenInitialized)
            {
                (Instrument as UniversalStorageInstrument).StorageManager.SetInitialValuesOnAllStacks();
                (Instrument as UniversalStorageInstrument).StorageManager.DataTableHelper.CreateShelfAndStackRows();
            }
        }

        public override void OnAddedToProcess()
        {
            base.OnAddedToProcess();
            InstrumentProcess editContentProcess = (Instrument as UniversalStorageInstrument).GetEditContentProcess();
            editContentProcess.Instrument = Instrument;
            WorkcellProcess workcellProcess = Parent as WorkcellProcess;
            if (workcellProcess == null && Parent != null)
            {
                workcellProcess = Parent.Parent as WorkcellProcess;
            }
            if (workcellProcess != null)
            {
                InstrumentProcess instProcess = null;
                if (!workcellProcess.StartupProcess.SubProcesses.Any((p) => (instProcess = p as InstrumentProcess) != null && instProcess.Instrument == Instrument))
                {
                    workcellProcess.StartupProcess.SubProcesses.Insert(0, editContentProcess);
                }
            }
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
