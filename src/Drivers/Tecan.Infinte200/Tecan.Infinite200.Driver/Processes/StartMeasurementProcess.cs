using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

namespace Tecan.Infinite200.Driver.Processes
{
    public class StartMeasurementProcess : InstrumentProcess
    {
        public StartMeasurementProcess()
        {
            base.Category = 0;
            base.Name = "StartMeasurement";
            base.ImageSource = "pack://application:,,,/Tecan.Infinite200.Driver;component/Images/a4s.png";

            ObservableCollection<ProcessExecutionStrategy> strategyCollection = new ObservableCollection<ProcessExecutionStrategy>();
            ProcessExecutionStrategy executionStrategy = new ProcessExecutionStrategy();
            executionStrategy.Name = "Default";
            executionStrategy.Description = "Executes the process.";


            ObservableCollection<VariableBase> varCollection = new ObservableCollection<VariableBase>()
            {
                   new StringVariable("FilePath","C:\\Users\\Public\\Documents\\Tecan\\i-control\\2.0\\Scripts\\ScriptTest.mdfx",false)
                            {
                                HelpText = "Measurement Script FilePath. "
                            },
                            new BooleanVariable("Whether To ExportExcel",true)
                            {
                                HelpText = "If true,Output as an excel file. "
                            },
                            new StringVariable("Excel WorkingMode","New Worksheet",false)
                            {
                                 Options=new ObservableCollection<string>{ "New Worksheet", "New Workbook" },
                                 HelpText = "Supports both New Worksheet and off New Workbook. "
                            },
                            new NumberVariable("Number Of Measurements",true,int.MinValue,int.MaxValue,1)
                            {
                                HelpText="The number of tests required per execution.",
                            },
                            new NumberVariable("Measurement Interval    (Sec)",true,int.MinValue,int.MaxValue,15)
                            {
                                 HelpText="Setting the interval in seconds.",
                            },
                            new NumberVariable("Measurement TimeoutThreshold    (Min)",true,int.MinValue,int.MaxValue,3)
                            {
                                 HelpText="Setting the timeout in minutes.",
                            }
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
            if (!program.Variables.Any((VariableBase v) => v.Name == "FilePath"))
            {
                program.Variables.Add(new StringVariable("FilePath", "C:\\Users\\Public\\Documents\\Tecan\\i-control\\2.0\\Scripts\\ScriptDemo.mdfx", false));
            }

            if (!program.Variables.Any((VariableBase v) => v.Name == "Whether To ExportExcel"))
            {
                program.Variables.Add(new BooleanVariable("Whether To ExportExcel", true)
                {

                    HelpText = "If true,Output as an excel file."
                });
            }

            if (!program.Variables.Any((VariableBase v) => v.Name == "Excel WorkingMode"))
            {
                program.Variables.Add(new StringVariable("Excel WorkingMode", "New Worksheet", false)
                {

                    Options=new ObservableCollection<string> { "New Worksheet", "New Workbook" },
                    HelpText = "Supports both New Worksheet and off New Workbook. "
                });
            }

            if (!program.Variables.Any((VariableBase v) => v.Name == "Number Of Measurements"))
            {
                program.Variables.Add(new NumberVariable("Number Of Measurements", true, int.MinValue, int.MaxValue, 1)
                {
                    HelpText="The number of tests required per execution.",
                });
            }

            if (!program.Variables.Any((VariableBase v) => v.Name == "Measurement Interval    (Sec)"))
            {
                program.Variables.Add(new NumberVariable("Measurement Interval    (Sec)", true, int.MinValue, int.MaxValue, 15)
                {
                    HelpText="Setting the interval in seconds.",
                });
            }
            if (!program.Variables.Any((VariableBase v) => v.Name == "Measurement TimeoutThreshold    (Min)"))
            {
                program.Variables.Add(new NumberVariable("Measurement TimeoutThreshold    (Min)", true, int.MinValue, int.MaxValue, 3)
                {
                    HelpText="Setting the timeout in minutes.",
                });
            }
           
            string startProcedureName = base.InstrumentInstanceName + ".StartMeasurement"; 

          
            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {
               
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "StartMeasurement").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "FilePath").BaseValue = "{FilePath}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Whether To ExportExcel").BaseValue = "{Whether To ExportExcel}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Excel WorkingMode").BaseValue = "{Excel WorkingMode}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Number Of Measurements").BaseValue = "{Number Of Measurements}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Measurement Interval    (Sec)").BaseValue = "{Measurement Interval    (Sec)}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Measurement TimeoutThreshold    (Min)").BaseValue = "{Measurement TimeoutThreshold    (Min)}";
              
                instrumentCommand.IsAsyncronous=false;
                Procedure procedure = base.CreateProcedure(startProcedureName);
                string nestVariableName = this.GetNestVariableName();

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
            string item = base.InstrumentInstanceName +  ".StartMeasurement";
            return new List<string>
            {
                item
            };
        }
    }
}
