using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Conveyor.Driver.Process
{ 
    public class OuterProcess : InstrumentProcess
    {
        public OuterProcess()
        {
            base.Category = 0;
            base.Name = "Outer";
            base.ImageSource = "pack://application:,,,/Conveyor.Driver;component/Images/Icon.png";

            ObservableCollection<ProcessExecutionStrategy> strategyCollection = new ObservableCollection<ProcessExecutionStrategy>();
            ProcessExecutionStrategy executionStrategy = new ProcessExecutionStrategy();
            executionStrategy.Name = "Default";
            executionStrategy.Description = "Executes the process.";


            ObservableCollection<VariableBase> varCollection = new ObservableCollection<VariableBase>()
            {
                new NumberVariable("Timeout (sec)", false, 2.0, double.MaxValue, 3)
                {
                    HelpText = "The amount of time in seconds that is allotted to the Inner command before a timeout error is thrown."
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
            if (!program.Variables.Any((VariableBase v) => v.Name == "Timeout (sec)"))
            {
                program.Variables.Add(new NumberVariable("Timeout (sec)", false, 2, double.MaxValue, 3));
            }

            string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Outer").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Timeout (sec)").BaseValue = "{Timeout (sec)}";
                instrumentCommand.IsAsyncronous = false;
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

