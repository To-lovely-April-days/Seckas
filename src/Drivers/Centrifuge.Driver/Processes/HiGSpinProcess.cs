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
    public class HiGSpinProcess : InstrumentProcess
    {

        public bool BalancePlateRequired { get; set; }

        public HiGSpinProcess()
        {
            base.Category = 0;
            base.Name = "Spin";
            base.ImageSource = "pack://application:,,,/Centrifuge.Driver;component/Images/Icon.png";
            ObservableCollection<ProcessExecutionStrategy> observableCollection = new ObservableCollection<ProcessExecutionStrategy>();
            ProcessExecutionStrategy processExecutionStrategy = new ProcessExecutionStrategy();
            processExecutionStrategy.Name = "Bucket 1 Only";
            processExecutionStrategy.Description = "Spins the plate using the specified parameters.";
            Parameters parameters = new Parameters();
            ObservableCollection<VariableBase> observableCollection2 = new ObservableCollection<VariableBase>();
            observableCollection2.Add(new NumberVariable("Gs", false, 250.0, 5000.0, 1000.0)
            {
                HelpText = "The desired Gs: 250-5000."
            });
            //observableCollection2.Add(new NumberVariable("Acceleration", false, 1.0, 100.0, 50.0)
            //{
            //    HelpText = "The desired acceleration: 1-100%."
            //});
            //observableCollection2.Add(new NumberVariable("Deceleration", false, 1.0, 100.0, 50.0)
            //{
            //    HelpText = "The desired deceleration: 1-100%."
            //});
            observableCollection2.Add(new NumberVariable("Duration (sec)", false, 1.0, double.MaxValue, 30.0)
            {
                HelpText = "The duration of the spin, in seconds."
            });
            observableCollection2.Add(new BooleanVariable("Require Balance Plate")
            {
                HelpText = "If true, will return busy unless the variable value for the plate on Bucket 2 is not empty."
            });
            parameters.Variables = observableCollection2;
            processExecutionStrategy.Parameters = parameters;
            observableCollection.Add(processExecutionStrategy);
            ProcessExecutionStrategy processExecutionStrategy2 = new ProcessExecutionStrategy();
            processExecutionStrategy2.Name = "Both Buckets";
            processExecutionStrategy2.Description = "Spins two plate at a time using the specified parameters.";
            Parameters parameters2 = new Parameters();
            ObservableCollection<VariableBase> observableCollection3 = new ObservableCollection<VariableBase>();
            observableCollection3.Add(new NumberVariable("Gs", false, 250.0, 5000.0, 1000.0)
            {
                HelpText = "The desired Gs: 250-5000."
            });
            //observableCollection3.Add(new NumberVariable("Acceleration", false, 1.0, 100.0, 50.0)
            //{
            //    HelpText = "The desired acceleration: 1-100%."
            //});
            //observableCollection3.Add(new NumberVariable("Deceleration", false, 1.0, 100.0, 50.0)
            //{
            //    HelpText = "The desired deceleration: 1-100%."
            //});
            observableCollection3.Add(new NumberVariable("Duration (sec)", false, 1.0, double.MaxValue, 30.0)
            {
                HelpText = "The duration of the spin, in seconds."
            });
            parameters2.Variables = observableCollection3;
            processExecutionStrategy2.Parameters = parameters2;
            observableCollection.Add(processExecutionStrategy2);
            this.Strategies = observableCollection;
            base.ExecutionTimeSeconds = 30.0;
            base.RobotGetTimeInSeconds = 3.0;
            base.RobotPutTimeInSeconds = 3.0;
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Gs"))
            {
                program.Variables.Add(new NumberVariable("Gs", false, 250.0, 5000.0, 1000.0)
                {
                    HelpText = "The desired Gs: 250-5000."
                });
            }
            //if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Acceleration"))
            //{
            //    program.Variables.Add(new NumberVariable("Acceleration", false, 1.0, 100.0, 50.0)
            //    {
            //        HelpText = "The desired acceleration: 1-100%."
            //    });
            //}
            //if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Deceleration"))
            //{
            //    program.Variables.Add(new NumberVariable("Deceleration", false, 1.0, 100.0, 50.0)
            //    {
            //        HelpText = "The desired deceleration: 1-100%."
            //    });
            //}
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Duration (sec)"))
            {
                program.Variables.Add(new NumberVariable("Duration (sec)", false, 1.0, double.MaxValue, 30.0)
                {
                    HelpText = "The duration of the spin, in seconds."
                });
            }
            string left = "Plate On " + base.InstrumentInstanceName + " Bucket 2";
            string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
            if (!Enumerable.Any<Procedure>(program.Procedures, (Procedure p) => p.Title == startProcedureName))
            {
                InstrumentCommand instrumentCommand = base.CreateCommand("Spin");
                instrumentCommand.IsAsyncronous = true;
                this.SetUseEstimatedProcessTime(instrumentCommand);
                instrumentCommand.InputParameters.SetValue<string>("Gs", "{Gs}");
                //instrumentCommand.InputParameters.SetValue<string>("Acceleration", "{Acceleration}");
                //instrumentCommand.InputParameters.SetValue<string>("Deceleration", "{Deceleration}");
                instrumentCommand.InputParameters.SetValue<string>("Duration (sec)", "{Duration (sec)}");
                instrumentCommand.UseProcessTimeForEstimatedDuration = true;
                InstrumentCommand instrumentCommand2 = base.CreateCommand("Spin");
                instrumentCommand2.IsAsyncronous = true;
                this.SetUseEstimatedProcessTime(instrumentCommand2);
                instrumentCommand2.InputParameters.SetValue<string>("Gs", "{Gs}");
                //instrumentCommand2.InputParameters.SetValue<string>("Acceleration", "{Acceleration}");
                //instrumentCommand2.InputParameters.SetValue<string>("Deceleration", "{Deceleration}");
                instrumentCommand2.InputParameters.SetValue<string>("Duration (sec)", "{Duration (sec)}");
                instrumentCommand2.UseProcessTimeForEstimatedDuration = true;
                BranchingWorkflow branchingWorkflow = new BranchingWorkflow();
                branchingWorkflow.Evaluation = new VariableEvaluation
                {
                    LeftType = Identifier.Variable,
                    Left = left,
                    RightType = 0,
                    Right = "",
                    Evaluator = Evaluator.NotEqual
                };
                branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand2
                });
                BranchingWorkflow branchingWorkflow2 = new BranchingWorkflow();
                branchingWorkflow2.Evaluation = new VariableEvaluation
                {
                    LeftType = Identifier.Variable,
                    Left = "Strategy",
                    RightType = 0,
                    Right = "Both Buckets"
                };
                branchingWorkflow2.NoBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });
                branchingWorkflow2.YesBranch.AddToSequence(branchingWorkflow);
                base.CreateProcedure(startProcedureName).AddWorkflow(branchingWorkflow2);
            }
        }

        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatus statusInternal = base.GetStatusInternal();
            this.BalancePlateRequired = false;
            if (statusInternal != ProcessStatus.ReadyToTakeOrGivePlate && statusInternal != null && statusInternal != ProcessStatus.ReadyToGivePlate)
            {
                return statusInternal;
            }
            VariableBase variableBase = Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
            VariableBase variableBase2 = Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
            if (variableBase == null)
            {
                throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 1");
            }
            if (variableBase2 == null)
            {
                throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 2");
            }
            if (this.SelectedStrategy.Name == "Bucket 1 Only")
            {
                bool orDefault = this.SelectedStrategy.Parameters.GetOrDefault<bool>("Require Balance Plate", false);
                if (string.IsNullOrEmpty(variableBase.BaseValue))
                {
                    if (orDefault && string.IsNullOrEmpty(variableBase2.BaseValue))
                    {
                        this.BalancePlateRequired = true;
                        base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Waiting for balance plate.");
                        return ProcessStatus.Busy;
                    }
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, 0, "Instrument reports ready, nest variable Empty");
                    return 0;
                }
                else
                {
                    if (base.IsInProcess(variableBase.BaseValue) && this.CurrentInstrumentProcessIsNotComplete(variableBase.BaseValue))
                    {
                        base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Instrument reports ready, nest variable occupied by '" + variableBase.BaseValue + "'");
                        return ProcessStatus.ReadyToGivePlate;
                    }
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Instrument occupied but plate does not belong to this process. Barcode: '" + variableBase.BaseValue + "'");
                    return ProcessStatus.Busy;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(variableBase.BaseValue) && !base.IsInProcess(variableBase.BaseValue))
                {
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Instrument occupied but plate on Bucket 1 does not belong to this process. Barcode: '" + variableBase.BaseValue + "'");
                    return ProcessStatus.Busy;
                }
                if (!string.IsNullOrEmpty(variableBase.BaseValue))
                {
                    if (!string.IsNullOrEmpty(variableBase2.BaseValue))
                    {
                        base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Instrument reports ready, both buckets full");
                        return ProcessStatus.ReadyToGivePlate;
                    }
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, 0, "Instrument reports ready, bucket 2 Empty");
                    return 0;
                }
                else
                {
                    if (string.IsNullOrEmpty(variableBase2.BaseValue))
                    {
                        if (base.Parent is PoolProcess)
                        {
                            foreach (HiGSpinProcess hiGSpinProcess in Enumerable.Cast<HiGSpinProcess>(Enumerable.Where<Process>((base.Parent as PoolProcess).SubProcesses, (Process p) => p.Name != base.Name && p is HiGSpinProcess)))
                            {
                                if (hiGSpinProcess.Instrument.Status != InstrumentStatus.Error && hiGSpinProcess.Instrument.Status != InstrumentStatus.Locked)
                                {
                                    Tuple<string, string> platesOnNests = hiGSpinProcess.GetPlatesOnNests();
                                    if (!string.IsNullOrEmpty(platesOnNests.Item1) && string.IsNullOrEmpty(platesOnNests.Item2) && hiGSpinProcess.GetStatus() == null)
                                    {
                                        base.ProcessStatusRecordManager.AddOrSetStatus(this, (ProcessStatus)1, "Other centrifuge is waiting for second plate. Instrument reports ready, bucket 1 Empty");
                                        return (ProcessStatus)1;
                                    }
                                }
                            }
                        }
                        base.ProcessStatusRecordManager.AddOrSetStatus(this, 0, "Instrument reports ready, bucket 1 Empty");
                        return 0;
                    }
                    if (!base.IsInProcess(variableBase2.BaseValue))
                    {
                        base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Instrument occupied but plate on Bucket 2 does not belong to this process. Barcode: '" + variableBase2.BaseValue + "'");
                        return ProcessStatus.Busy;
                    }
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Instrument reports ready, ready to unload bucket 2");
                    return ProcessStatus.ReadyToGivePlate;
                }
            }
        }


        public override string GetBarcodeOfPlate()
        {
            VariableBase variableBase = Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
            VariableBase variableBase2 = Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
            if (variableBase == null)
            {
                throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 1");
            }
            if (variableBase2 == null)
            {
                throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 2");
            }
            if (this.SelectedStrategy.Name == "Bucket 1 Only")
            {
                return variableBase.BaseValue;
            }
            if (this.SelectedStrategy.Name == "Bucket 2 Only")
            {
                return variableBase2.BaseValue;
            }
            if (!string.IsNullOrEmpty(variableBase.BaseValue))
            {
                return variableBase.BaseValue;
            }
            return variableBase2.BaseValue;
        }


        public Tuple<string, string> GetPlatesOnNests()
        {
            VariableBase variableBase = Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
            VariableBase variableBase2 = Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
            if (variableBase == null)
            {
                throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 1");
            }
            if (variableBase2 == null)
            {
                throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 2");
            }
            return new Tuple<string, string>(variableBase.BaseValue, variableBase2.BaseValue);
        }


        public override string GetNestVariableName()
        {
            return this.GetNestVariableName(NestVariableNameRequestContex.Unknown);
        }


        public override string GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex context)
        {
            VariableBase variableBase = Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
            VariableBase variableBase2 = Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
            if (variableBase == null)
            {
                throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 1");
            }
            if (variableBase2 == null)
            {
                throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 2");
            }
            if (this.SelectedStrategy.Name == "Bucket 1 Only")
            {
                return variableBase.Name;
            }
            if (this.SelectedStrategy.Name == "Bucket 2 Only")
            {
                return variableBase2.Name;
            }
            if (string.IsNullOrEmpty(variableBase.BaseValue) && string.IsNullOrEmpty(variableBase2.BaseValue))
            {
                if (context == NestVariableNameRequestContex.LogProcessEnd)
                {
                    return variableBase2.Name;
                }
                return variableBase.Name;
            }
            else if (!string.IsNullOrEmpty(variableBase.BaseValue) && string.IsNullOrEmpty(variableBase2.BaseValue))
            {
                if (this.CurrentInstrumentProcessIsNotComplete(variableBase.BaseValue) && context == null)
                {
                    return variableBase2.Name;
                }
                return variableBase.Name;
            }
            else
            {
                if (string.IsNullOrEmpty(variableBase.BaseValue) && !string.IsNullOrEmpty(variableBase2.BaseValue))
                {
                    return variableBase2.Name;
                }
                if (!string.IsNullOrEmpty(variableBase.BaseValue) && !string.IsNullOrEmpty(variableBase2.BaseValue))
                {
                    bool flag = this.CurrentInstrumentProcessIsNotComplete(variableBase.BaseValue);
                    this.CurrentInstrumentProcessIsNotComplete(variableBase2.BaseValue);
                    if (flag && context == NestVariableNameRequestContex.LogProcessEnd)
                    {
                        return variableBase.Name;
                    }
                    if (flag && context == null)
                    {
                        return variableBase2.Name;
                    }
                    return variableBase.Name;
                }
                else
                {
                    if (string.IsNullOrEmpty(variableBase.BaseValue))
                    {
                        return variableBase2.Name;
                    }
                    return variableBase.Name;
                }
            }
        }


        public override string GetGrabPlateProcedureName()
        {
            if (this.SelectedStrategy.Name == "Bucket 1 Only")
            {
                return "Get Plate From " + base.Instrument.InstanceName + " Bucket 1";
            }
            if (this.SelectedStrategy.Name == "Bucket 2 Only")
            {
                return "Get Plate From " + base.Instrument.InstanceName + " Bucket 2";
            }
            VariableBase variableBase = Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
            VariableBase variableBase2 = Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
            if (variableBase == null)
            {
                throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 1");
            }
            if (variableBase2 == null)
            {
                throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 2");
            }
            if (!string.IsNullOrEmpty(variableBase.BaseValue))
            {
                return "Get Plate From " + base.Instrument.InstanceName + " Bucket 1";
            }
            return "Get Plate From " + base.Instrument.InstanceName + " Bucket 2";
        }


        public override string GetPutPlateProcedureName()
        {
            if (this.SelectedStrategy.Name == "Bucket 1 Only")
            {
                return "Put Plate On " + base.Instrument.InstanceName + " Bucket 1";
            }
            if (this.SelectedStrategy.Name == "Bucket 2 Only")
            {
                return "Put Plate On " + base.Instrument.InstanceName + " Bucket 2";
            }
            VariableBase variableBase = Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
            VariableBase variableBase2 = Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
            if (variableBase == null)
            {
                throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 1");
            }
            if (variableBase2 == null)
            {
                throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 2");
            }
            if (string.IsNullOrEmpty(variableBase.BaseValue))
            {
                return "Put Plate On " + base.Instrument.InstanceName + " Bucket 1";
            }
            return "Put Plate On " + base.Instrument.InstanceName + " Bucket 2";
        }


        private void SetUseEstimatedProcessTime(Command command)
        {
            PropertyInfo propertyInfo = Enumerable.FirstOrDefault<PropertyInfo>(command.GetType().GetProperties(), (PropertyInfo p) => p.Name == "UseProcessTimeForEstimatedDuration");
            if (propertyInfo != null)
            {
                propertyInfo.SetValue(command, true, null);
            }
        }
    }
}
