using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

namespace MINDEO.ES3600BarReader.Driver
{
    public class BarcodeReaderProcess : InstrumentProcess
    {
        public BarcodeReaderProcess()
        {
            base.Category = ProcessCategory.Standard;
            base.Name = "Scan Barcode";
            base.ImageSource = "pack://application:,,,/MINDEO.ES3600BarReader.Driver;component/Images/Icon.png";
            Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Set",
                    Description = "Scans the barcode and sets the ID of the plate based on the barcode scan.",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Retry Count", isInteger: true, 1.0, 2147483647.0, 3.0)
                            {
                                HelpText = "How many times to retry scanning."
                            },
                            new BooleanVariable("Ignore Barcode Errors", initialValue: false)
                            {
                                HelpText = "Whether or not to ignore errors that could occur during scanning."
                            },
                            new BooleanVariable("Use Nest as Buffer", initialValue: true)
                            {
                                HelpText = "Whether or not to use this nest as a buffer.  When set to false, this process will only evaluate to Ready To Take Plate when the next process is ready. ."
                            }
                        }
                    }
                },
                new ProcessExecutionStrategy
                {
                    Name = "Verify",
                    Description = "Scans the barcode and verifies that the barcode matches the expected barcode.",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Retry Count", isInteger: true, 1.0, 2147483647.0, 3.0)
                            {
                                HelpText = "How many times to retry scanning."
                            },
                            new BooleanVariable("Use Nest as Buffer", initialValue: true)
                            {
                                HelpText = "Whether or not to use this nest as a buffer.  When set to false, this process will only evaluate to Ready To Take Plate when the next process is ready. ."
                            }
                        }
                    }
                }
            };
        }

        private void SetUseEstimatedProcessTime(Command command)
        {
            PropertyInfo propertyInfo = command.GetType().GetProperties().FirstOrDefault((p) => p.Name == "UseProcessTimeForEstimatedDuration");
            if (propertyInfo != null)
            {
                propertyInfo.SetValue(command, true, null);
            }
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);
            _ = base.Parent.Parent.Name;
            _ = base.Parent.Name;
            string instrumentInstanceName = base.InstrumentInstanceName;
            if (!program.Parameters.Variables.Any((VariableBase v) => v.Name == "Barcode"))
            {
                program.Parameters.Variables.Add(new StringVariable("Barcode"));
            }
            if (!program.Variables.Any((VariableBase v) => v.Name == "Retry Count"))
            {
                program.Variables.Add(new NumberVariable("Retry Count", isInteger: true, 1.0, 2147483647.0, 1.0));
            }
            if (!program.Variables.Any((VariableBase v) => v.Name == "Ignore Barcode Errors"))
            {
                program.Variables.Add(new BooleanVariable("Ignore Barcode Errors"));
            }
            string startProcedureName = instrumentInstanceName + "." + base.Name + ".Start";
            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {
                Procedure procedure = CreateProcedure(startProcedureName);
                InstrumentCommand instrumentCommand = CreateCommand("Scan Barcode", new Dictionary<string, string>(), new Dictionary<string, string> { { "Barcode", "{Barcode}" } });
                instrumentCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(1.0);
                InstrumentCommand instrumentCommand2 = CreateCommand("Scan Barcode", new Dictionary<string, string>
                {
                    { "Timeout Seconds", "5" },
                    { "Error if Not Scanned", "False" }
                }, new Dictionary<string, string> { { "Barcode", "{Barcode}" } });
                instrumentCommand2.EstimatedCommandDuration = TimeSpan.FromSeconds(1.0);
                BranchingWorkflow branchingWorkflow = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Strategy",
                        LeftType = Identifier.Variable,
                        Right = "Set",
                        RightType = Identifier.Value,
                        Evaluator = Evaluator.Equal
                    }
                };
                WhileLoopWorkflow whileLoopWorkflow = new WhileLoopWorkflow
                {
                    LoopType = TypeOfLoop.Forever
                };
                WhileLoopWorkflow whileLoopWorkflow2 = new WhileLoopWorkflow
                {
                    LoopCount = "{Retry Count}"
                };
                whileLoopWorkflow.Sequence.AddToSequence(whileLoopWorkflow2);
                whileLoopWorkflow2.Sequence.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand2
                });
                BranchingWorkflow branchingWorkflow2 = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Barcode",
                        LeftType = Identifier.Variable,
                        Right = "NO READ",
                        RightType = Identifier.Value,
                        Evaluator = Evaluator.NotEqual
                    }
                };
                InstrumentCommand command = CreateCommand("Update Barcode Data", new Dictionary<string, string>
                {
                    {
                        "Old Value",
                        "{Plate On " + base.Instrument.InstanceName + "}"
                    },
                    { "New Value", "{Barcode}" }
                }, new Dictionary<string, string>());
                SetVariableCommand command2 = new SetVariableCommand
                {
                    IsUnaryOperation = true,
                    LeftIsVariable = true,
                    TargetVariable = "Plate On " + base.Instrument.InstanceName,
                    Left = "Barcode"
                };
                branchingWorkflow2.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = command
                });
                branchingWorkflow2.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = command2
                });
                branchingWorkflow2.YesBranch.AddToSequence(new EndLoopWorkflow());
                whileLoopWorkflow2.Sequence.AddToSequence(branchingWorkflow2);
                BranchingWorkflow branchingWorkflow3 = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Barcode",
                        LeftType = Identifier.Variable,
                        Right = "NO READ",
                        RightType = Identifier.Value,
                        Evaluator = Evaluator.Equal
                    }
                };
                branchingWorkflow3.NoBranch.AddToSequence(new EndLoopWorkflow());
                BranchingWorkflow branchingWorkflow4 = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Ignore Barcode Errors",
                        LeftType = Identifier.Variable,
                        Right = "False",
                        RightType = Identifier.Value,
                        Evaluator = Evaluator.Equal
                    }
                };
                branchingWorkflow4.NoBranch.AddToSequence(new EndLoopWorkflow());
                RaiseErrorCommand raiseErrorCommand = new RaiseErrorCommand
                {
                    Name = "Barcode Error"
                };
                raiseErrorCommand.InputParameters.SetValue("Message", "Unable to scan barcode. Please check the barcode, then press 'Continue' and follow the prompt.");
                branchingWorkflow4.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = raiseErrorCommand
                });
             
                BranchingWorkflow branchingWorkflow5 = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Barcode",
                        LeftType = Identifier.Variable,
                        Right = "",
                        RightType = Identifier.Value,
                        Evaluator = Evaluator.Equal
                    }
                };
                branchingWorkflow4.YesBranch.AddToSequence(branchingWorkflow5);
                branchingWorkflow5.NoBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = command
                });
                branchingWorkflow5.NoBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = command2
                });
                branchingWorkflow5.NoBranch.AddToSequence(new EndLoopWorkflow());
              
                branchingWorkflow3.YesBranch.AddToSequence(branchingWorkflow4);
                branchingWorkflow.YesBranch.AddToSequence(whileLoopWorkflow);
                whileLoopWorkflow.Sequence.AddToSequence(branchingWorkflow3);
                BranchingWorkflow branchingWorkflow6 = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Strategy",
                        LeftType = Identifier.Variable,
                        Right = "Verify",
                        RightType = Identifier.Value,
                        Evaluator = Evaluator.Equal
                    }
                };
                WhileLoopWorkflow whileLoopWorkflow3 = new WhileLoopWorkflow
                {
                    LoopType = TypeOfLoop.Forever
                };
                WhileLoopWorkflow whileLoopWorkflow4 = new WhileLoopWorkflow
                {
                    LoopCount = "{Retry Count}"
                };
                whileLoopWorkflow4.Sequence.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });
                BranchingWorkflow branchingWorkflow7 = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Barcode",
                        LeftType = Identifier.Variable,
                        Right = GetNestVariableName(),
                        RightType = Identifier.Variable,
                        Evaluator = Evaluator.Equal
                    }
                };
                branchingWorkflow7.YesBranch.AddToSequence(new EndLoopWorkflow());
                whileLoopWorkflow4.Sequence.AddToSequence(branchingWorkflow7);
                BranchingWorkflow branchingWorkflow8 = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Barcode",
                        LeftType = Identifier.Variable,
                        Right = GetNestVariableName(),
                        RightType = Identifier.Variable,
                        Evaluator = Evaluator.NotEqual
                    }
                };
                RaiseErrorCommand raiseErrorCommand2 = new RaiseErrorCommand
                {
                    Name = "Barcode Error"
                };
                raiseErrorCommand2.InputParameters.SetValue("Message", "Barcode {Barcode} does not match the expected value {" + GetNestVariableName() + "}" + Environment.NewLine + Environment.NewLine + "Press 'Continue', then select if you would like to retry the scan.");
                branchingWorkflow8.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = raiseErrorCommand2
                });
           
                BranchingWorkflow branchingWorkflow9 = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Result",
                        LeftType = Identifier.Variable,
                        Right = "True",
                        RightType = Identifier.Value,
                        Evaluator = Evaluator.Equal
                    }
                };
                branchingWorkflow9.NoBranch.AddToSequence(new EndLoopWorkflow());
                branchingWorkflow8.YesBranch.AddToSequence(branchingWorkflow9);
                whileLoopWorkflow3.Sequence.AddToSequence(whileLoopWorkflow4);
                branchingWorkflow6.YesBranch.AddToSequence(whileLoopWorkflow3);
                whileLoopWorkflow3.Sequence.AddToSequence(branchingWorkflow8);
                procedure.AddWorkflow(branchingWorkflow);
                procedure.AddWorkflow(branchingWorkflow6);
            }
        }

        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatus statusInternal = base.GetStatusInternal();
            if (statusInternal == ProcessStatus.ReadyToTakePlate && !SelectedStrategy.Parameters.GetOrDefault("Use Nest as Buffer", value: true))
            {
                int num = base.Parent.SubProcesses.IndexOf(this) + 1;
                if (base.Parent.SubProcesses.Count > num && base.Parent.SubProcesses[num].GetStatus() != 0)
                {
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Next process is not ready for plate, and Use Nest as Buffer is set to false");
                    return ProcessStatus.Busy;
                }
            }
            return statusInternal;
        }

        public override List<string> GetRunProcedureNames()
        {
            return new List<string> { base.InstrumentInstanceName + "." + base.Name + ".Start" };
        }

        public override void Initialize(RunType runType)
        {
            base.Initialize(runType);
            if (runType == RunType.NewStart)
            {
                (base.Instrument as BarcodeReaderInstrument).BarcodeSimulationIndexes.Clear();
            }
        }
    }
}
