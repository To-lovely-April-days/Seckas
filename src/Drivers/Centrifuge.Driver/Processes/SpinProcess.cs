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
using System.Text;
using System.Threading.Tasks;

namespace Centrifuge.Driver.Processes
{
    public class SpinProcess : InstrumentProcess
    {
        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
            return ProcessStatus.NotApplicable;
        }

        public SpinProcess()
        {
            base.Category = 0;
            base.Name = "Spin";
            base.ImageSource = "pack://application:,,,/Centrifuge.Driver;component/Images/Icon.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name="Both Buckets",
                    Description = "Spins two plate at a time using the specified parameters",
                    Parameters=new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            //new NumberVariable("Gs", false, 250.0, 5000.0, 1000.0)
                            //{
                            //    HelpText = "The desired Gs: 250-5000."
                            //},
                            // new NumberVariable("Acceleration", false, 1.0, 100.0, 50.0)
                            //{
                            //    HelpText = "The desired acceleration: 1-100%."
                            //},
                            //  new NumberVariable("Deceleration", false, 1.0, 100.0, 50.0)
                            //{
                            //    HelpText = "The desired deceleration: 1-100%."
                            //},
                            //   new NumberVariable("Duration (sec)", false, 1.0, double.MaxValue, 30.0)
                            //{
                            //    HelpText = "The duration of the spin, in seconds"
                            //},
                        }
                    }
                }
            };
            //base.ExecutionTimeSeconds = 30.0;
            //base.RobotGetTimeInSeconds = 3.0;
            //base.RobotPutTimeInSeconds = 3.0;
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);
           

            string left = "Plate On " + base.InstrumentInstanceName + " Spin";
            string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {
                Procedure procedure = base.CreateProcedure(startProcedureName);

                BranchingWorkflow branchingWorkflow = new BranchingWorkflow();
                branchingWorkflow.Evaluation = new VariableEvaluation
                {
                    Left = "Strategy",
                    LeftType = Identifier.Variable,
                    Right = "Go to Spin",
                    RightType = Identifier.Value,
                    Evaluator = Evaluator.Equal
                };

                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Spin").CreateNewInstance() as InstrumentCommand;

                branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });

                procedure.AddWorkflow(branchingWorkflow);
            }
        }




        public override List<string> GetRunProcedureNames()
        {
            string item = InstrumentInstanceName + ".Spin";
            return new List<string>
            {
                item
            };
        }
    }
}
