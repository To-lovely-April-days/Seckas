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
using System.Text;
using System.Threading.Tasks;

namespace NucleicAcidExtractor.Driver.Processes
{
    /// <summary>
    /// 开始实验
    /// </summary>
    public class NaeStartExperimentProcess : InstrumentProcess
    {
        //protected override ProcessStatus GetStatusInternal()
        //{
        //    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
        //    return ProcessStatus.NotApplicable;
        //}

        public NaeStartExperimentProcess()
        {
            base.Category = ProcessCategory.NonPlateProcess;
            base.Name = "Start experiment";
            base.ImageSource = "pack://application:,,,/NucleicAcidExtractor.Driver;component/Images/Icon.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Go to Start experiment",
                    Description = "Executes the Go to Start the experiment",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("text1","RO-")
                            {
                                HelpText = "The text1"
                            },
                            new StringVariable("text2")
                            {
                                HelpText = "The text2"
                            },
                            new StringVariable("Time consumption","5000")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    }
                }
            };
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            if (!program.Variables.Any((v) => v.Name == "text1"))
            {
                program.Variables.Add(new StringVariable("text1"));
            }
            if (!program.Variables.Any((v) => v.Name == "text2"))
            {
                program.Variables.Add(new StringVariable("text2"));
            }
            if (!program.Variables.Any((v) => v.Name == "text3"))
            {
                program.Variables.Add(new StringVariable("text3"));
            }
            if (!program.Variables.Any((v) => v.Name == "Time consumption"))
            {
                program.Variables.Add(new StringVariable("Time consumption"));
            }

            string procedureName = InstrumentInstanceName + ".Start experiment";
            if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
            {
                Procedure procedure = base.CreateProcedure(procedureName);
                string nestVariableName = this.GetNestVariableName();

                BranchingWorkflow branchingWorkflow = new BranchingWorkflow();
                branchingWorkflow.Evaluation = new VariableEvaluation
                {
                    Left = "Strategy",
                    LeftType = Identifier.Variable,
                    Right = "Go to Start experiment",
                    RightType = Identifier.Value,
                    Evaluator = Evaluator.Equal
                };

                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Start experiment").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "text1").BaseValue = "{text1}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "text2").BaseValue = "{text2}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Time consumption").BaseValue = "{Time consumption}";
                instrumentCommand.OutputParameters.Get("text3").OutputMappedToGlobalVariable = "{text3}";
                //instrumentCommand.OutputParameters.Variables.First((VariableBase v) => v.Name == "text3").BaseValue = "{text3}";


                branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });

                procedure.AddWorkflow(branchingWorkflow);
            }
        }

        public override List<string> GetRunProcedureNames()
        {
            string item = InstrumentInstanceName + ".Start experiment";
            return new List<string>
            {
                item
            };
        }
    }
}
