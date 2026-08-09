using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

namespace BioTek.Washer.Driver.Processes
{
    public class TS50WashProcess : InstrumentProcess
    {
        public TS50WashProcess()
        {
            base.Category = 0;
            base.Name = "Wash";
            base.ImageSource = "pack://application:,,,/BioTek.Washer.Driver;component/Images/50TS.jpg";

            ObservableCollection<ProcessExecutionStrategy> strategyCollection = new ObservableCollection<ProcessExecutionStrategy>();
            ProcessExecutionStrategy executionStrategy = new ProcessExecutionStrategy();
            executionStrategy.Name = "Default";
            executionStrategy.Description = "Executes the process.";


            ObservableCollection<VariableBase> varCollection = new ObservableCollection<VariableBase>()
            {
                 new StringVariable("Protocol", string.Empty, false)
                {
                    HelpText = "The LHC File In Machine"
                }
            };

            Parameters parameters = new Parameters();
            parameters.Variables = varCollection;
            executionStrategy.Parameters = parameters;

            strategyCollection.Add(executionStrategy);
            this.Strategies = strategyCollection;
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);
            if (!program.Variables.Any((VariableBase v) => v.Name == "Protocol"))
            {
                program.Variables.Add(new StringVariable("Protocol", string.Empty, false)
                {
                    HelpText = "The LHC File In Machine"
                });
            }

            string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Run Protocol").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Protocol").BaseValue = "{Protocol}";
                //   this.SetUseEstimatedProcessTime(instrumentCommand);
                instrumentCommand.IsAsyncronous=true; 
                Procedure procedure = base.CreateProcedure(startProcedureName);


                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });

            }
        }

        protected override ProcessStatus GetStatusInternal()
        {
            return base.GetStatusInternal();
        }

        private void SetUseEstimatedProcessTime(Command command)
        {
            PropertyInfo propertyInfo = command.GetType().GetProperties().FirstOrDefault((PropertyInfo p) => p.Name == "UseProcessTimeForEstimatedDuration");
            if (propertyInfo != null)
            {
                propertyInfo.SetValue(command, true, null);
            }
        }
    }
}
