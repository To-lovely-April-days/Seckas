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

namespace LiquidTransferWorkstation.Driver.Processes
{
    /// <summary>
    /// 加载项目
    /// </summary>
    public class LoadProjectProcess: InstrumentProcess
    {
        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
            return ProcessStatus.NotApplicable;
        }

        public LoadProjectProcess()
        {
            base.Category = ProcessCategory.NonPlateProcess;
            base.Name = "LoadProtocol";
            base.ImageSource = "pack://application:,,,/LiquidTransferWorkstation.Driver;component/Images/正视图biohandler.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Go to LoadProtocol",
                    Description = "Executes the Go to LoadProtocol",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("param1","LoadProtocol:")
                            {
                                HelpText = "The param1"
                            },
                            new StringVariable("param2")
                            {
                                HelpText = "The param2",
                                IsFile=true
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

            if (!program.Variables.Any((v) => v.Name == "param1"))
            {
                program.Variables.Add(new StringVariable("param1"));
            }
            if (!program.Variables.Any((v) => v.Name == "param2"))
            {
                program.Variables.Add(new StringVariable("param2"));
            }
            //if (!program.Variables.Any((v) => v.Name == "param3"))
            //{
            //    program.Variables.Add(new StringVariable("param3"));
            //}
            if (!program.Variables.Any((v) => v.Name == "Time consumption"))
            {
                program.Variables.Add(new StringVariable("Time consumption"));
            }

            string procedureName = InstrumentInstanceName + ".LoadProtocol";
            if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
            {
                Procedure procedure = base.CreateProcedure(procedureName);
                string nestVariableName = this.GetNestVariableName();

                BranchingWorkflow branchingWorkflow = new BranchingWorkflow();
                branchingWorkflow.Evaluation = new VariableEvaluation
                {
                    Left = "Strategy",
                    LeftType = Identifier.Variable,
                    Right = "Go to LoadProtocol",
                    RightType = Identifier.Value,
                    Evaluator = Evaluator.Equal
                };

                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "LoadProtocol").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "param1").BaseValue = "{param1}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "param2").BaseValue = "{param2}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Time consumption").BaseValue = "{Time consumption}";
                //instrumentCommand.OutputParameters.Get("param3").OutputMappedToGlobalVariable = "{param3}";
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
            string item = InstrumentInstanceName + ".LoadProtocol";
            return new List<string>
            {
                item
            };
        }
    }
}
