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

namespace Tecan.Infinite200.Driver.Processes
{
    public class SetTemperatureProcess:InstrumentProcess
    {
        public SetTemperatureProcess()
        {
            base.Category = ProcessCategory.Standard;
            base.Name = "SetTemperature";
            base.ImageSource = "pack://application:,,,/Tecan.Infinite200.Driver;component/Images/a4s.png";

            ObservableCollection<ProcessExecutionStrategy> strategyCollection = new ObservableCollection<ProcessExecutionStrategy>();
            ProcessExecutionStrategy executionStrategy = new ProcessExecutionStrategy();
            executionStrategy.Name = "Default";
            executionStrategy.Description = "Executes the process.";


            ObservableCollection<VariableBase> varCollection = new ObservableCollection<VariableBase>()
            {
                   new NumberVariable("Temperature (℃)", false, 18.0, 42.0,22.2)
                            {
                                HelpText = "Setting the temperature in degrees Celsius."
                            },
            };

            Parameters parameters = new Parameters();
            parameters.Variables = varCollection;
            executionStrategy.Parameters = parameters;

            strategyCollection.Add(executionStrategy);
            base.Strategies = strategyCollection;
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);
            if (!program.Variables.Any((VariableBase v) => v.Name == "Temperature (℃)"))
            {
                program.Variables.Add(new NumberVariable("Temperature (℃)", false, 18.0, 42.0, 22.2));
            }

           
            string startProcedureName = base.InstrumentInstanceName + ".SetTemperature";


            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "SetTemperature").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Temperature (℃)").BaseValue = "{Temperature (℃)}";
             
                instrumentCommand.IsAsyncronous=false;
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
        public override List<string> GetRunProcedureNames()
        {
            string item = InstrumentInstanceName + ".SetTemperature";
            return new List<string>
            {
                item
            };
        }
    }
}
