using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Thermo.MultiDropCombi.Driver.Process
{
    public class MultiDropCombiShakeProcess : InstrumentProcess
    {
        public MultiDropCombiShakeProcess()
        {
            base.Name = "Shake";
            base.ImageSource = "pack://application:,,,/Thermo.MultiDropCombi.Driver;component/Images/MultiDropCombi.png";
            ObservableCollection<ProcessExecutionStrategy> observableCollection = new ObservableCollection<ProcessExecutionStrategy>();
            ProcessExecutionStrategy processExecutionStrategy = new ProcessExecutionStrategy();
            processExecutionStrategy.Name = "Shake Plate";
            processExecutionStrategy.Description = "Mixes liquids in the wells.";
            Parameters parameters = new Parameters();
            ObservableCollection<VariableBase> observableCollection2 = new ObservableCollection<VariableBase>();
            observableCollection2.Add(new NumberVariable("Time (sec)", true, 1.0, 2147483647.0, 3.0)
            {
                HelpText = "How long to mix for."
            });
            observableCollection2.Add(new NumberVariable("Distance (mm)", true, 1.0, 5.0)
            {
                HelpText = "How far the plate will move to during shaking."
            });
            observableCollection2.Add(new NumberVariable("Speed (Hz)", true, 1.0, 20.0)
            {
                HelpText = "The frequency at which the plate will oscillate."
            });
            parameters.Variables = observableCollection2;
            processExecutionStrategy.Parameters = parameters;
            observableCollection.Add(processExecutionStrategy);
            this.Strategies = observableCollection;
        }



        private void SetUseEstimatedProcessTime(Command command)
        {
            PropertyInfo propertyInfo = Enumerable.FirstOrDefault<PropertyInfo>(command.GetType().GetProperties(), (PropertyInfo p) => p.Name == "UseProcessTimeForEstimatedDuration");
            if (propertyInfo != null)
            {
                propertyInfo.SetValue(command, true, null);
            }
        }



        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Time (sec)"))
            {
                program.Variables.Add(new NumberVariable("Time (sec)"));
            }
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Distance (mm)"))
            {
                program.Variables.Add(new NumberVariable("Distance (mm)"));
            }
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Speed (Hz)"))
            {
                program.Variables.Add(new NumberVariable("Speed (Hz)"));
            }
            string instanceName = base.Instrument.InstanceName;
            string startProcedureName = instanceName + "." + base.Name + ".Start";
            if (!Enumerable.Any<Procedure>(program.Procedures, (Procedure p) => p.Title == startProcedureName))
            {
                InstrumentCommand instrumentCommand = Enumerable.First<InstrumentCommand>(base.Instrument.Commands, (InstrumentCommand c) => c.Name == "Shake").CreateNewInstance() as InstrumentCommand;
                Enumerable.First<VariableBase>(instrumentCommand.InputParameters.Variables, (VariableBase v) => v.Name == "Time (sec)").BaseValue = "{Time (sec)}";
                Enumerable.First<VariableBase>(instrumentCommand.InputParameters.Variables, (VariableBase v) => v.Name == "Distance (mm)").BaseValue = "{Distance (mm)}";
                Enumerable.First<VariableBase>(instrumentCommand.InputParameters.Variables, (VariableBase v) => v.Name == "Speed (Hz)").BaseValue = "{Speed (Hz)}";
                instrumentCommand.IsAsyncronous = true;
                instrumentCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(10.0);
                this.SetUseEstimatedProcessTime(instrumentCommand);
                base.CreateProcedure(startProcedureName).AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });
            }
        }
    }
}
