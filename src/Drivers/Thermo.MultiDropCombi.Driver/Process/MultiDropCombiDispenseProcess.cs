using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Thermo.MultiDropCombi.Driver.Driver;

namespace Thermo.MultiDropCombi.Driver.Process
{
    public class MultiDropCombiDispenseProcess : InstrumentProcess
    {
        public MultiDropCombiDispenseProcess()
        {
            base.Name = "Dispense";
            base.ImageSource = "pack://application:,,,/Thermo.MultiDropCombi.Driver;component/Images/MultiDropCombi.png";
            ObservableCollection<ProcessExecutionStrategy> observableCollection = new ObservableCollection<ProcessExecutionStrategy>();
            ProcessExecutionStrategy processExecutionStrategy = new ProcessExecutionStrategy();
            processExecutionStrategy.Name = "Run Protocol";
            processExecutionStrategy.Description = "Run an existing dispense protocol.";
            Parameters parameters = new Parameters();
            ObservableCollection<VariableBase> observableCollection2 = new ObservableCollection<VariableBase>();
            StringVariable stringVariable = new StringVariable("Plate Type", Enumerable.First<CombiPlateType>(CombiDriver.PlateTypes).Name, false);
            stringVariable.HelpText = "The type of plate being used.";
            stringVariable.Options = new ObservableCollection<string>(Enumerable.Select<CombiPlateType, string>(CombiDriver.PlateTypes, (CombiPlateType p) => p.Name));
            stringVariable.ConstrainToOptions = true;
            observableCollection2.Add(stringVariable);
            observableCollection2.Add(new StringVariable("Protocol Name", string.Empty, false)
            {
                HelpText = "The name of the protocol to be run."
            });
            parameters.Variables = observableCollection2;
            processExecutionStrategy.Parameters = parameters;
            observableCollection.Add(processExecutionStrategy);
            ProcessExecutionStrategy processExecutionStrategy2 = new ProcessExecutionStrategy();
            processExecutionStrategy2.Name = "Full Plate";
            processExecutionStrategy2.Description = "Fills every well with the specified volume.";
            Parameters parameters2 = new Parameters();
            ObservableCollection<VariableBase> observableCollection3 = new ObservableCollection<VariableBase>();
            observableCollection3.Add(new NumberVariable("Volume (uL)", true, 5.0, 1500.0, 5.0)
            {
                HelpText = "How much liquid each well will be filled with."
            });
            observableCollection3.Add(new NumberVariable("Dispense Height (mm)", false, 5.0, 100.0, 30.0)
            {
                HelpText = "The height to dispense from."
            });
            parameters2.Variables = observableCollection3;
            processExecutionStrategy2.Parameters = parameters2;
            observableCollection.Add(processExecutionStrategy2);
            ProcessExecutionStrategy processExecutionStrategy3 = new ProcessExecutionStrategy();
            processExecutionStrategy3.Name = "Columns";
            processExecutionStrategy3.Description = "Fills the selected columns with the specified volume.";
            Parameters parameters3 = new Parameters();
            ObservableCollection<VariableBase> observableCollection4 = new ObservableCollection<VariableBase>();
            observableCollection4.Add(new NumberVariable("Volume (uL)", true, 5.0, 1500.0, 5.0)
            {
                HelpText = "The amount of liquid to fill each well with."
            });
            observableCollection4.Add(new NumberVariable("Start Column", true, 1.0, 24.0, 1.0)
            {
                HelpText = "The column number to start filling at."
            });
            observableCollection4.Add(new NumberVariable("Columns", true, 1.0, 24.0, 12.0)
            {
                HelpText = "The amount of columns to fill."
            });
            observableCollection4.Add(new NumberVariable("Dispense Height (mm)", false, 5.0, 100.0, 30.0)
            {
                HelpText = "The height to dispense from."
            });
            parameters3.Variables = observableCollection4;
            processExecutionStrategy3.Parameters = parameters3;
            observableCollection.Add(processExecutionStrategy3);
            this.Strategies = observableCollection;
            base.ExecutionTimeSeconds = 15.0;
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
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Volume (uL)"))
            {
                program.Variables.Add(new NumberVariable("Volume (uL)"));
            }
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Columns"))
            {
                program.Variables.Add(new NumberVariable("Columns"));
            }
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Start Column"))
            {
                program.Variables.Add(new NumberVariable("Start Column"));
            }
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Plate Type"))
            {
                program.Variables.Add(new StringVariable("Plate Type"));
            }
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Protocol Name"))
            {
                program.Variables.Add(new StringVariable("Protocol Name"));
            }
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Dispense Height (mm)"))
            {
                program.Variables.Add(new NumberVariable("Dispense Height (mm)"));
            }
            string instanceName = base.Instrument.InstanceName;
            string startProcedureName = Enumerable.First<string>(this.GetRunProcedureNames());
            if (!Enumerable.Any<Procedure>(program.Procedures, (Procedure p) => p.Title == startProcedureName))
            {
                InstrumentCommand instrumentCommand = Enumerable.First<InstrumentCommand>(base.Instrument.Commands, (InstrumentCommand c) => c.Name == "Run Protocol").CreateNewInstance() as InstrumentCommand;
                Enumerable.First<VariableBase>(instrumentCommand.InputParameters.Variables, (VariableBase v) => v.Name == "Plate Type").BaseValue = "{Plate Type}";
                Enumerable.First<VariableBase>(instrumentCommand.InputParameters.Variables, (VariableBase v) => v.Name == "Protocol Name").BaseValue = "{Protocol Name}";
                instrumentCommand.IsAsyncronous = true;
                instrumentCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(5.0);
                this.SetUseEstimatedProcessTime(instrumentCommand);
                InstrumentCommand instrumentCommand2 = Enumerable.First<InstrumentCommand>(base.Instrument.Commands, (InstrumentCommand c) => c.Name == "Dispense Plate").CreateNewInstance() as InstrumentCommand;
                Enumerable.First<VariableBase>(instrumentCommand2.InputParameters.Variables, (VariableBase v) => v.Name == "Volume (uL)").BaseValue = "{Volume (uL)}";
                Enumerable.First<VariableBase>(instrumentCommand2.InputParameters.Variables, (VariableBase v) => v.Name == "Labware").BaseValue = "{Current Labware}";
                Enumerable.First<VariableBase>(instrumentCommand2.InputParameters.Variables, (VariableBase v) => v.Name == "Dispense Height (mm)").BaseValue = "{Dispense Height (mm)}";
                instrumentCommand2.IsAsyncronous = true;
                instrumentCommand2.EstimatedCommandDuration = TimeSpan.FromSeconds(5.0);
                this.SetUseEstimatedProcessTime(instrumentCommand2);
                InstrumentCommand instrumentCommand3 = Enumerable.First<InstrumentCommand>(base.Instrument.Commands, (InstrumentCommand c) => c.Name == "Dispense Columns").CreateNewInstance() as InstrumentCommand;
                Enumerable.First<VariableBase>(instrumentCommand3.InputParameters.Variables, (VariableBase v) => v.Name == "Volume (uL)").BaseValue = "{Volume (uL)}";
                Enumerable.First<VariableBase>(instrumentCommand3.InputParameters.Variables, (VariableBase v) => v.Name == "Start Column").BaseValue = "{Start Column}";
                Enumerable.First<VariableBase>(instrumentCommand3.InputParameters.Variables, (VariableBase v) => v.Name == "Columns").BaseValue = "{Columns}";
                Enumerable.First<VariableBase>(instrumentCommand3.InputParameters.Variables, (VariableBase v) => v.Name == "Labware").BaseValue = "{Current Labware}";
                Enumerable.First<VariableBase>(instrumentCommand3.InputParameters.Variables, (VariableBase v) => v.Name == "Dispense Height (mm)").BaseValue = "{Dispense Height (mm)}";
                instrumentCommand3.IsAsyncronous = true;
                instrumentCommand3.EstimatedCommandDuration = TimeSpan.FromSeconds(5.0);
                this.SetUseEstimatedProcessTime(instrumentCommand3);
                BranchingWorkflow branchingWorkflow = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Strategy",
                        Right = "Run Protocol",
                        Evaluator = 0,
                        LeftType = (BioFoundry.Base.Common.Identifier)1,
                        RightType = 0
                    }
                };
                branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand,
                    IsAsyncronous = true
                });
                BranchingWorkflow branchingWorkflow2 = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Strategy",
                        Right = "Full Plate",
                        Evaluator = 0,
                        LeftType = (BioFoundry.Base.Common.Identifier)1,
                        RightType = 0
                    }
                };
                branchingWorkflow2.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand2,
                    IsAsyncronous = true
                });
                BranchingWorkflow branchingWorkflow3 = new BranchingWorkflow
                {
                    Evaluation = new VariableEvaluation
                    {
                        Left = "Strategy",
                        Right = "Columns",
                        Evaluator = 0,
                        LeftType = (BioFoundry.Base.Common.Identifier)1,
                        RightType = 0
                    }
                };
                branchingWorkflow3.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand3,
                    IsAsyncronous = true
                });
                Procedure procedure = base.CreateProcedure(startProcedureName);
                procedure.AddWorkflow(branchingWorkflow);
                procedure.AddWorkflow(branchingWorkflow2);
                procedure.AddWorkflow(branchingWorkflow3);
                base.ProcedureNames.Add(startProcedureName);
            }
        }
    }
}
