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

namespace FilmSealingMachine.Driver.Process
{
    public class SealingFilmProcess : InstrumentProcess
    {
        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
            return ProcessStatus.NotApplicable;
        }

        public SealingFilmProcess()
        {
            base.Category = ProcessCategory.NonPlateProcess;
            base.Name = "FilmSealing";
            base.ImageSource = "pack://application:,,,/FilmSealingMachine.Driver;component/Images/Icon.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Go to FilmSealing",
                    Description = "Executes the Go to FilmSealing",
                    //Parameters = new Parameters
                    //{
                    //    Variables = new ObservableCollection<VariableBase>
                    //    {
                    //        new StringVariable("param","aa 04 00 00 00 00 00 00 00 00 00 ff")
                    //        {
                    //            HelpText = "The param"
                    //        },
                    //        new StringVariable("Time consumption","5000")
                    //        {
                    //            HelpText="Variable containing the Time consumption."
                    //        }
                    //    }
                    //}
                }
            };
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            if (!program.Variables.Any((v) => v.Name == "param"))
            {
                program.Variables.Add(new StringVariable("param"));
            }
            
            if (!program.Variables.Any((v) => v.Name == "Time consumption"))
            {
                program.Variables.Add(new StringVariable("Time consumption"));
            }

            string procedureName = InstrumentInstanceName + ".FilmSealing";
            if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
            {
                Procedure procedure = base.CreateProcedure(procedureName);
                //string nestVariableName = this.GetNestVariableName();

                BranchingWorkflow branchingWorkflow = new BranchingWorkflow();
                branchingWorkflow.Evaluation = new VariableEvaluation
                {
                    Left = "Strategy",
                    LeftType = Identifier.Variable,
                    Right = "Go to FilmSealing",
                    RightType = Identifier.Value,
                    Evaluator = Evaluator.Equal
                };

                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "FilmSealing").CreateNewInstance() as InstrumentCommand;
                //instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "param").BaseValue = "{param}";
                //instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Time consumption").BaseValue = "{Time consumption}";


                branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });

                procedure.AddWorkflow(branchingWorkflow);
            }
        }

        public override List<string> GetRunProcedureNames()
        {
            string item = InstrumentInstanceName + ".FilmSealing";
            return new List<string>
            {
                item
            };
        }

        //public override void Initialize(RunType runType)
        //{
        //    base.Initialize(runType);
        //}
    }
}
