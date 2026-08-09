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
namespace BioFoundry.StorageBaseDrvier.Processes
{
    public class EditContentsProcess : InstrumentProcess
    {
        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
            return ProcessStatus.NotApplicable;
        }

        public EditContentsProcess()
        {
            Category = ProcessCategory.NonPlateProcess;
            Name = "Edit Content";
            ImageSource = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png";
            Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Launch Content Editor",
                    Description = "Launches the storage content editor window."
                },
                new ProcessExecutionStrategy
                {
                    Name = "Load From File",
                    Description = "Loads storage content from specified Excel or CSV files.",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Hotel File Name", string.Empty)
                            {
                                IsFile = true,
                                FileExtensionFilter = "Data File (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|All Files (*.*)|*.*",
                                HelpText = "Full path of hotel contents input file, or blank if only loading stacks"
                            },
                            new StringVariable("Stack File Name", string.Empty)
                            {
                                IsFile = true,
                                FileExtensionFilter = "Data File (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|All Files (*.*)|*.*",
                                HelpText = "Full path of stack contents input file, or blank if only loading hotels"
                            }
                        }
                    }
                }
            };
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            string procedureName = InstrumentInstanceName + ".Edit Content";
            if (!program.Procedures.Any((p) => p.Title == procedureName))
            {
                InstrumentCommand command = Instrument.Commands.First((c) => c.Name == "Edit Content").CreateNewInstance() as InstrumentCommand;
                InstrumentCommand instrumentCommand = Instrument.Commands.FirstOrDefault((c) => c.Name == "Import Contents From File");
                if (instrumentCommand != null)
                {
                    instrumentCommand = instrumentCommand.CreateNewInstance() as InstrumentCommand;
                    VariableBase variableBase = instrumentCommand.InputParameters.Variables.FirstOrDefault((v) => v.Name == "Hotel File Name");
                    if (variableBase != null)
                    {
                        if (!program.Variables.Any((v) => v.Name == "Hotel File Name"))
                        {
                            program.Variables.Add(new StringVariable("Hotel File Name"));
                        }
                        variableBase.BaseValue = "{Hotel File Name}";
                    }
                    VariableBase variableBase2 = instrumentCommand.InputParameters.Variables.FirstOrDefault((v) => v.Name == "Stack File Name");
                    if (variableBase2 != null)
                    {
                        if (!program.Variables.Any((v) => v.Name == "Stack File Name"))
                        {
                            program.Variables.Add(new StringVariable("Stack File Name"));
                        }
                        variableBase2.BaseValue = "{Stack File Name}";
                    }
                }
                BranchingWorkflow branchingWorkflow = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Strategy",
                        LeftType = Identifier.Variable,
                        Right = "Launch Content Editor",
                        RightType = Identifier.Value,
                        Evaluator = Evaluator.Equal
                    }
                };
                BranchingWorkflow branchingWorkflow2 = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Strategy",
                        LeftType = Identifier.Variable,
                        Right = "Load From File",
                        RightType = Identifier.Value,
                        Evaluator = Evaluator.Equal
                    }
                };
                branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = command
                });
                branchingWorkflow2.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });
                Procedure procedure = CreateProcedure(procedureName);
                procedure.AddWorkflow(branchingWorkflow);
                procedure.AddWorkflow(branchingWorkflow2);
            }
        }

        public override List<string> GetRunProcedureNames()
        {
            string item = InstrumentInstanceName + ".Edit Content";
            return new List<string>
            {
                item
            };
        }
    }
}
