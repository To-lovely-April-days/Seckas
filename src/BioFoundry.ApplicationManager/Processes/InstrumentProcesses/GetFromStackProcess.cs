using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Drivers;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Processes
{
    public class GetFromStackProcess : InstrumentProcess
    {
        private const string StrategyHotelName = "Hotel"; 
        private const string StrategyShelfName = "Shelf"; 
        private const string StrategyBarcodeName = "Barcode";

        public override bool ProvidesBarcode => base.Instrument.IsBarcodeScanner;

        public GetFromStackProcess()
        {
            base.Category = ProcessCategory.GetPlate;
            base.Name = "Get From Stack";
            base.ImageSource = "pack://application:,,,/Universal.PlateStorage.Driver;component/Images/PortraitHotel.png";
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
                            new StringVariable("Zone", "Zone 1"),
                            new NumberVariable("Input Throttle (min)", isInteger: false, 0.0, double.MaxValue, 0.0)
                        }
                    }
                }
            };
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            _ = base.Parent.Parent.Name;
            _ = base.Parent.Name;
            string instrumentInstanceName = base.InstrumentInstanceName;
            if (!base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Zone"))
            {
                base.ProgramManager.CurrentProgram.Variables.Add(new StringVariable("Zone"));
            }

            if (!program.Variables.Any((VariableBase v) => v.Name == "Input Throttle (min)"))
            {
                program.Variables.Add(new NumberVariable("Input Throttle (min)", isInteger: true));
            }

            if (!program.Variables.Any((VariableBase v) => v.Name == "Current Labware"))
            {
                program.Variables.Add(new StringVariable("Current Labware"));
            }

            if (!base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == base.InstrumentInstanceName + ".Position"))
            {
                base.ProgramManager.CurrentProgram.Variables.Add(new NumberVariable(base.InstrumentInstanceName + ".Position"));
            }

            if (!base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == base.InstrumentInstanceName + ".Plates In Stack"))
            {
                base.ProgramManager.CurrentProgram.Variables.Add(new NumberVariable(base.InstrumentInstanceName + ".Plates In Stack", isInteger: true, -1.0, 200.0, 0.0));
            }

            if (!base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Plate On " + base.InstrumentInstanceName))
            {
                base.ProgramManager.CurrentProgram.Variables.Add(new StringVariable("Plate On " + base.InstrumentInstanceName));
            }

            if (!base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Stack"))
            {
                base.ProgramManager.CurrentProgram.Variables.Add(new StringVariable("Stack"));
            }

            Instrument instrument = program.Instruments.FirstOrDefault((Instrument i) => i is IRobotInstrument);
            if (instrument != null)
            {
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Find Output In Zone").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand.OutputParameters.Get("Stack").OutputMappedToGlobalVariable = base.InstrumentInstanceName + ".Position";
                instrumentCommand.OutputParameters.Get("Plates").OutputMappedToGlobalVariable = base.InstrumentInstanceName + ".Plates In Stack";
                instrumentCommand.OutputParameters.Get("Current Labware").OutputMappedToGlobalVariable = "{Current Labware}";
                InstrumentCommand instrumentCommand2 = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Get Stack/Hotel Name").CreateNewInstance() as InstrumentCommand;
                instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Stack/Hotel").BaseValue = "{" + base.InstrumentInstanceName + ".Position}";
                instrumentCommand2.OutputParameters.Get("Stack/Hotel Name").OutputMappedToGlobalVariable = "{Stack}";
                string nestVariableName = GetNestVariableName();
                InstrumentCommand instrumentCommand3 = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Generate Barcode").CreateNewInstance() as InstrumentCommand;
                instrumentCommand3.InputParameters.Variables.First((VariableBase v) => v.Name == "Nest Variable Name").BaseValue = "{" + nestVariableName + "}";
                InstrumentCommand instrumentCommand4 = instrument.Commands.First((InstrumentCommand c) => c.Name == "Get From Stack").CreateNewInstance() as InstrumentCommand;
                instrumentCommand4.InputParameters.Variables.First((VariableBase v) => v.Name == "Stack").BaseValue = "{Stack}";
                instrumentCommand4.InputParameters.Variables.First((VariableBase v) => v.Name == "Position").BaseValue = "{" + instrumentInstanceName + ".Plates In Stack}";
                instrumentCommand4.InputParameters.Variables.First((VariableBase v) => v.Name == "Current Labware").BaseValue = "{Current Labware}";
                instrumentCommand4.InputParameters.Variables.First((VariableBase v) => v.Name == "Motion Profile").BaseValue = "Default";
                InstrumentCommand instrumentCommand5 = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Update Stack Count").CreateNewInstance() as InstrumentCommand;
                instrumentCommand5.InputParameters.Variables.First((VariableBase v) => v.Name == "Stack").BaseValue = "{" + instrumentInstanceName + ".Position}";
                instrumentCommand5.InputParameters.Variables.First((VariableBase v) => v.Name == "Plates").BaseValue = "{" + instrumentInstanceName + ".Plates In Stack}";
                string targetVariable = "Plate On " + instrument.InstanceName;
                BranchingWorkflow branchingWorkflow = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = instrumentInstanceName + ".Plates In Stack",
                        LeftType = Identifier.Variable,
                        Right = "0",
                        RightType = Identifier.Value,
                        Evaluator = Evaluator.LessThan
                    }
                };
                SetVariableCommand command = new SetVariableCommand
                {
                    TargetVariable = base.InstrumentInstanceName + ".Plates In Stack",
                    LeftIsVariable = true,
                    Left = base.InstrumentInstanceName + ".Plates In Stack",
                    IsUnaryOperation = false,
                    RightIsVariable = false,
                    Right = "1",
                    Operation = Operator.Subtract
                };
                InstrumentCommand instrumentCommand6 = instrument.Commands.First((InstrumentCommand c) => c.Name == "Count Plates In Stack").CreateNewInstance() as InstrumentCommand;
                instrumentCommand6.InputParameters.Variables.First((VariableBase v) => v.Name == "Current Labware").BaseValue = "{Current Labware}";
                instrumentCommand6.InputParameters.Variables.First((VariableBase v) => v.Name == "Motion Profile").BaseValue = "Default";
                instrumentCommand6.InputParameters.Variables.First((VariableBase v) => v.Name == "Stack").BaseValue = "{Stack}";
                instrumentCommand6.OutputParameters.Variables.First((VariableBase v) => v.Name == "Plates").OutputMappedToGlobalVariable = instrumentInstanceName + ".Plates In Stack";
                branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand6
                });
                string procedureName = base.InstrumentInstanceName + ".Get Plate From Stack";
                if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
                {
                    Procedure procedure = CreateProcedure(procedureName);
                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = instrumentCommand
                    });
                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = instrumentCommand3
                    });
                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = instrumentCommand2
                    });
                    procedure.AddWorkflow(branchingWorkflow);
                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = instrumentCommand4
                    });
                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = command
                    });
                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = instrumentCommand5
                    });
                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = new SetVariableCommand
                        {
                            TargetVariable = targetVariable,
                            Left = nestVariableName,
                            LeftIsVariable = true
                        }
                    });
                    procedure.AddWorkflow(new WorkflowCommandHandler
                    {
                        Command = new SetVariableCommand
                        {
                            TargetVariable = "Plate On " + instrumentInstanceName,
                            Left = string.Empty,
                            LeftIsVariable = false
                        }
                    });
                }

                if (!program.Procedures.Any((Procedure p) => p.Title == "Get Plate From " + instrumentInstanceName))
                {
                    CreateProcedure("Get Plate From " + instrumentInstanceName);
                }
            }
        }

        public override bool Finished()
        {
            if (SelectedStrategy.Name == "Sequentially")
            {
                if (base.Instrument.ContentManager.GetNextLifoOutput(SelectedStrategy.Parameters.GetValue<string>("Zone")) == null)
                {
                    LogSchedulerTrace("Instrument Process reports finished");
                    return true;
                }

                return false;
            }

            throw new InvalidOperationException("This process is set up to check for more plates ONLY on a sequential strategy.");
        }

        public override string GetGrabPlateProcedureName()
        {
            return "Get Plate From " + base.InstrumentInstanceName;
        }

        public override string GetPresentPlateProcedureName()
        {
            return base.InstrumentInstanceName + ".Get Plate From Stack";
        }

        protected override ProcessStatus GetStatusInternal()
        {
            if (SelectedStrategy.Name == "Sequentially")
            {
                _ = base.Parent.Parent.Name;
                _ = base.Parent.Name;
                if (Finished())
                {
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Finished evaluated to true");
                    return ProcessStatus.Busy;
                }

                double value = Strategies.Where((ProcessExecutionStrategy s) => s.Name == "Sequentially").FirstOrDefault().Parameters.GetValue<double>("Input Throttle (min)");
                DateTime dateTime = (base.Instrument as UniversalStorageInstrument).LastPlateGet.AddMinutes(value);
                if (Clock.Get().Now < dateTime)
                {
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Throttle has not expired");
                    return ProcessStatus.Busy;
                }
            }

            base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Default (not finished, throttle expired)");
            return ProcessStatus.ReadyToGivePlate;
        }

        public override void Initialize(RunType runType)
        {
            base.Initialize(runType);
            if (runType == RunType.NewStart)
            {
                base.Instrument.ContentManager.CreateGetStackIndexVariable(base.AssayName, base.PlateProcessName);
            }
        }

        public override void OnAddedToProcess()
        {
        }
    }
}
