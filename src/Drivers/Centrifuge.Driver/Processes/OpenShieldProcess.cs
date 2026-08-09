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

namespace Centrifuge.Driver.Processes
{
    /// <summary>
    /// 开门
    /// </summary>
    public class OpenShieldProcess : InstrumentProcess
    {
        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
            return ProcessStatus.NotApplicable;
        }

        public OpenShieldProcess()
        {
            base.Category = ProcessCategory.NonPlateProcess;
            base.Name = "OpenShield";
            base.ImageSource = "pack://application:,,,/Centrifuge.Driver;component/Images/Icon.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Go to OpenShield",
                    Description = "Executes the Go to OpenShield",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                             new StringVariable("Rotateto","")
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
            base.OnBeginProgramUpdate(program);
            string procedureName = InstrumentInstanceName + ".OpenShield";
            if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
            {
                Procedure procedure = base.CreateProcedure(procedureName);

                BranchingWorkflow branchingWorkflow = new BranchingWorkflow();
                branchingWorkflow.Evaluation = new VariableEvaluation
                {
                    Left = "Strategy",
                    LeftType = Identifier.Variable,
                    Right = "Go to OpenShield",
                    RightType = Identifier.Value,
                    Evaluator = Evaluator.Equal
                };

                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "OpenShield").CreateNewInstance() as InstrumentCommand;

                branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });

                procedure.AddWorkflow(branchingWorkflow);
            }
        }

        public override List<string> GetRunProcedureNames()
        {
            string item = InstrumentInstanceName + ".OpenShield";
            return new List<string>
            {
                item
            };
        }
    }
}
