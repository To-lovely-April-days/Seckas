using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Loggers;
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
    public class HiGBalancePlateProcess : InstrumentProcess
    {
        public HiGBalancePlateProcess()
        {
            base.Category = 0;
            base.Name = "Balance Plate";
            base.ImageSource = "pack://application:,,,/Centrifuge.Driver;component/Images/Icon.png";
            ObservableCollection<ProcessExecutionStrategy> observableCollection = new ObservableCollection<ProcessExecutionStrategy>();
            ProcessExecutionStrategy processExecutionStrategy = new ProcessExecutionStrategy();
            processExecutionStrategy.Name = "Default";
            processExecutionStrategy.Description = "Loads the balance plate to the second bucket.  Spin parameters are only needed when the balance plate is being loaded for an odd number of plates with a 'Both Buckets' strategy.";
            Parameters parameters = new Parameters();
            ObservableCollection<VariableBase> observableCollection2 = new ObservableCollection<VariableBase>();
            observableCollection2.Add(new StringVariable("Main Plate Process", "")
            {
                CanBeEmpty = true,
                HelpText = "The name of the plate to tie the balance plate to.  If left empty, will be used for any HiG Spin process."
            });
            observableCollection2.Add(new NumberVariable("Gs", false, 250.0, 5000.0, 1000.0)
            {
                HelpText = "The desired Gs: 250-5000."
            });
            observableCollection2.Add(new NumberVariable("Acceleration", false, 1.0, 100.0, 50.0)
            {
                HelpText = "The desired acceleration: 1-100%."
            });
            observableCollection2.Add(new NumberVariable("Deceleration", false, 1.0, 100.0, 50.0)
            {
                HelpText = "The desired deceleration: 1-100%."
            });
            observableCollection2.Add(new NumberVariable("Duration (sec)", false, 1.0, double.MaxValue, 30.0)
            {
                HelpText = "The duration of the spin, in seconds."
            });
            parameters.Variables = observableCollection2;
            processExecutionStrategy.Parameters = parameters;
            observableCollection.Add(processExecutionStrategy);
            ProcessExecutionStrategy processExecutionStrategy2 = new ProcessExecutionStrategy();
            processExecutionStrategy2.Name = "Balance Filter Plate";
            processExecutionStrategy2.Description = "Loads the balance plate to the second bucket filter nest.  Spin parameters are only needed when the balance plate is being loaded for an odd number of plates with a 'Both Buckets' strategy.";
            Parameters parameters2 = new Parameters();
            ObservableCollection<VariableBase> observableCollection3 = new ObservableCollection<VariableBase>();
            observableCollection3.Add(new StringVariable("Main Plate Process", "")
            {
                CanBeEmpty = true,
                HelpText = "The name of the plate to tie the balance plate to.  If left empty, will be used for any HiG Spin process."
            });
            observableCollection3.Add(new NumberVariable("Gs", false, 250.0, 5000.0, 1000.0)
            {
                HelpText = "The desired Gs: 250-5000."
            });
            observableCollection3.Add(new NumberVariable("Acceleration", false, 1.0, 100.0, 50.0)
            {
                HelpText = "The desired acceleration: 1-100%."
            });
            observableCollection3.Add(new NumberVariable("Deceleration", false, 1.0, 100.0, 50.0)
            {
                HelpText = "The desired deceleration: 1-100%."
            });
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
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Acceleration"))
            {
                program.Variables.Add(new NumberVariable("Acceleration", false, 1.0, 100.0, 50.0)
                {
                    HelpText = "The desired acceleration: 1-100%."
                });
            }
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Deceleration"))
            {
                program.Variables.Add(new NumberVariable("Deceleration", false, 1.0, 100.0, 50.0)
                {
                    HelpText = "The desired deceleration: 1-100%."
                });
            }
            if (!Enumerable.Any<VariableBase>(program.Variables, (VariableBase v) => v.Name == "Duration (sec)"))
            {
                program.Variables.Add(new NumberVariable("Duration (sec)", false, 1.0, double.MaxValue, 30.0)
                {
                    HelpText = "The duration of the spin, in seconds."
                });
            }
            string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
            if (!Enumerable.Any<Procedure>(program.Procedures, (Procedure p) => p.Title == startProcedureName))
            {
                string left = "Plate On " + base.InstrumentInstanceName + " Bucket 1";
                string text = base.InstrumentInstanceName + ".Waiting For Filter";
                InstrumentCommand instrumentCommand = base.CreateCommand("Spin");
                instrumentCommand.IsAsyncronous = true;
                this.SetUseEstimatedProcessTime(instrumentCommand);
                instrumentCommand.InputParameters.SetValue<string>("Gs", "{Gs}");
                instrumentCommand.InputParameters.SetValue<string>("Acceleration", "{Acceleration}");
                instrumentCommand.InputParameters.SetValue<string>("Deceleration", "{Deceleration}");
                instrumentCommand.InputParameters.SetValue<string>("Duration (sec)", "{Duration (sec)}");
                instrumentCommand.UseProcessTimeForEstimatedDuration = true;
                BranchingWorkflow branchingWorkflow = new BranchingWorkflow();
                branchingWorkflow.Evaluation = new VariableEvaluation
                {
                    LeftType =(Identifier)1,
                    Left = "Strategy",
                    RightType = 0,
                    Right = "Balance Filter Plate",
                    Evaluator = 0
                };
                branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });
                SetVariableCommand command = new SetVariableCommand
                {
                    TargetVariable = text,
                    Left = "False",
                    LeftIsVariable = false,
                    IsUnaryOperation = true
                };
                branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = command
                });
                BranchingWorkflow branchingWorkflow2 = new BranchingWorkflow();
                branchingWorkflow2.Evaluation = new VariableEvaluation
                {
                    LeftType = (Identifier)1,
                    Left = text,
                    RightType = 0,
                    Right = "True",
                    Evaluator = 0
                };
                BranchingWorkflow branchingWorkflow3 = new BranchingWorkflow();
                branchingWorkflow3.Evaluation = new VariableEvaluation
                {
                    LeftType = (Identifier)1,
                    Left = left,
                    RightType = 0,
                    Right = "",
                    Evaluator = (Evaluator)1
                };
                branchingWorkflow3.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });
                branchingWorkflow2.NoBranch.AddToSequence(branchingWorkflow3);
                branchingWorkflow.NoBranch.AddToSequence(branchingWorkflow2);
                base.CreateProcedure(startProcedureName).AddWorkflow(branchingWorkflow);
            }
        }

        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatus statusInternal = base.GetStatusInternal();
            string orDefault = this.SelectedStrategy.Parameters.GetOrDefault<string>("Main Plate Process", string.Empty);
            if (statusInternal == null)
            {
                string str;
                string text;
                if (this.CheckIfBalanceIsRequired(orDefault, out str, out text))
                {
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, 0, "Balance plate is required by '" + str + "'.");
                    return 0;
                }
                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "No balance plate required at this time.");
                return ProcessStatus.Busy;
            }
            else
            {
                if (statusInternal != ProcessStatus.ReadyToGivePlate)
                {
                    return statusInternal;
                }
                if (!string.IsNullOrWhiteSpace(Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1").BaseValue))
                {
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Waiting for Bucket 1 plate to be removed.");
                    return ProcessStatus.Busy;
                }
                string str2;
                if (this.CanBalancePlateBeRemoved(orDefault, out str2))
                {
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Balance Plate no longer required.");
                    return ProcessStatus.ReadyToGivePlate;
                }
                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Balance Plate is still required by '" + str2 + "'.");
                return ProcessStatus.Busy;
            }
        }

        public bool CanBalancePlateBeRemoved(string mainPlateProcess, out string processName)
        {
            IEnumerable<InstrumentProcess> enumerable = from p in ((Process)this).ProgramManager.CurrentProgram.Assays
                    .FirstOrDefault((WorkcellProcess a) => ((Process)a).Name == ((InstrumentProcess)this).AssayName)
                    .GetAllInstrumentSubProcesses()
                                                        where p.Instrument == ((InstrumentProcess)this).Instrument
                                                        select p;
            if (!string.IsNullOrEmpty(mainPlateProcess))
            {
                enumerable = enumerable.Where((InstrumentProcess p) => p.PlateProcessName == mainPlateProcess);
            }
            foreach (InstrumentProcess item in enumerable)
            {
                if (item is HiGBalancePlateProcess)
                {
                    continue;
                }
                if (item.SelectedStrategy.Name == "Both Buckets")
                {
                    VariableBase val = ((Process)this).ProgramManager.CurrentProgram.Variables
                        .FirstOrDefault((VariableBase v) => v.Name == "Plate On " + ((InstrumentProcess)this).Instrument.InstanceName + " Bucket 1");
                    if (!string.IsNullOrEmpty(((Process)this).ProgramManager.CurrentProgram.Variables
                        .FirstOrDefault((VariableBase v) => v.Name == "Plate On " + ((InstrumentProcess)this).Instrument.InstanceName + " Bucket 2 Filter")
                        .BaseValue))
                    {
                        if (((InstrumentProcess)this).SelectedStrategy.Name == "Balance Filter Plate")
                        {
                            processName = ((Process)item).Name;
                            return true;
                        }
                        processName = ((Process)item).Name;
                        return false;
                    }
                    if (!string.IsNullOrEmpty(val.BaseValue) && item.IsInProcess(val.BaseValue))
                    {
                        processName = ((Process)item).Name;
                        return false;
                    }
                }
                else if (DoesPreviousProcessHaveAPlateToGive(item))
                {
                    processName = ((Process)item).Name;
                    return false;
                }
            }
            processName = string.Empty;
            return true;
        }

        public bool CheckIfBalanceIsRequired(string mainPlateProcess, out string processName, out string strategy)
        {
            strategy = string.Empty;
            processName = string.Empty;
            IEnumerable<InstrumentProcess> enumerable = from p in ((Process)this).ProgramManager.CurrentProgram.Assays
                    .FirstOrDefault((WorkcellProcess a) => ((Process)a).Name == ((InstrumentProcess)this).AssayName)
                    .GetAllInstrumentSubProcesses()
                                                        where p.Instrument == ((InstrumentProcess)this).Instrument
                                                        select p;
            if (!string.IsNullOrEmpty(mainPlateProcess))
            {
                enumerable = enumerable.Where((InstrumentProcess p) => p.PlateProcessName == mainPlateProcess);
            }
            foreach (InstrumentProcess item in enumerable)
            {
                if (item is HiGBalancePlateProcess)
                {
                    continue;
                }
                bool flag = false;
                bool flag2 = false;
                HiGSpinProcess hiGSpinProcess = item as HiGSpinProcess;
                if (hiGSpinProcess != null && hiGSpinProcess.BalancePlateRequired)
                {
                    flag2 = true;
                }
                HiGSpinWithFilterPlateProcess hiGSpinWithFilterPlateProcess = item as HiGSpinWithFilterPlateProcess;
                if (hiGSpinWithFilterPlateProcess != null)
                {
                    flag = true;
                    if (hiGSpinWithFilterPlateProcess.BalancePlateRequired)
                    {
                        flag2 = true;
                    }
                }
                if (flag2)
                {
                    if (DoesPreviousProcessHaveAPlateToGive(item))
                    {
                        ((Process)this).ProcessStatusRecordManager.AddOrSetStatus((Process)(object)this, (ProcessStatus)0, "Matching process (" + ((Process)item).Name + ") requires a balance plate.");
                        processName = ((Process)item).Name;
                        strategy = item.SelectedStrategy.Name;
                        return true;
                    }
                }
                else
                {
                    if (!(item.SelectedStrategy.Name == "Both Buckets") || DoesPreviousProcessHaveAPlateToGive(item))
                    {
                        continue;
                    }
                    string bucket1VariableName = "Plate On " + ((InstrumentProcess)this).Instrument.InstanceName + " Bucket 1";
                    if (flag && ((Process)item).Name.EndsWith("Second"))
                    {
                        bucket1VariableName += " Filter";
                        if (string.IsNullOrEmpty(((Process)this).ProgramManager.CurrentProgram.Variables
                            .FirstOrDefault((VariableBase v) => v.Name == "Plate On " + ((InstrumentProcess)this).InstrumentInstanceName + " Bucket 2")
                            .BaseValue))
                        {
                            return false;
                        }
                    }
                    if (!string.IsNullOrEmpty(((Process)this).ProgramManager.CurrentProgram.Variables
                        .FirstOrDefault((VariableBase v) => v.Name == bucket1VariableName)
                        .BaseValue))
                    {
                        processName = ((Process)item).Name;
                        strategy = item.SelectedStrategy.Name;
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool DoesPreviousProcessHaveAPlateToGive(InstrumentProcess process)
        {
            bool flag = ((Process)process).Parent is PoolProcess;
            Process obj = (flag ? ((Process)process).Parent.Parent : ((Process)process).Parent);
            PlateProcess val = (PlateProcess)(object)((obj is PlateProcess) ? obj : null);
            if (val == null)
            {
                Log.InstrumentTrace("DoesPreviousProcessHaveAPlateToGive could not identify plate process parent.");
                return false;
            }
            for (int num = (flag ? ((Process)val).SubProcesses.IndexOf(((Process)process).Parent) : ((Process)val).SubProcesses.IndexOf((Process)(object)process)) - 1; num >= 0; num--)
            {
                if (!((Process)val).SubProcesses[num].Finished())
                {
                    return true;
                }
            }
            return false;
        }

        public override string GetBarcodeOfPlate()
        {
            string nestVariableName = "Plate On " + base.InstrumentInstanceName + " Bucket 2";
            if (this.SelectedStrategy.Name == "Balance Filter Plate")
            {
                nestVariableName += " Filter";
            }
            return Enumerable.FirstOrDefault<VariableBase>(base.ProgramManager.CurrentProgram.Variables, (VariableBase v) => v.Name == nestVariableName).BaseValue;
        }

        public override string GetNestVariableName()
        {
            return this.GetNestVariableName(NestVariableNameRequestContex.Unknown);
        }

        public override string GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex context)
        {
            string text = "Plate On " + base.InstrumentInstanceName + " Bucket 2";
            if (this.SelectedStrategy.Name == "Balance Filter Plate")
            {
                text += " Filter";
            }
            return text;
        }

        public override string GetGrabPlateProcedureName()
        {
            string text = "Get Plate From " + base.Instrument.InstanceName + " Bucket 2";
            if (this.SelectedStrategy.Name == "Balance Filter Plate")
            {
                text += " Filter";
            }
            return text;
        }

        public override string GetPutPlateProcedureName()
        {
            string text = "Put Plate On " + base.Instrument.InstanceName + " Bucket 2";
            if (this.SelectedStrategy.Name == "Balance Filter Plate")
            {
                text += " Filter";
            }
            return text;
        }

        private void SetUseEstimatedProcessTime(Command command)
        {
            PropertyInfo propertyInfo = Enumerable.FirstOrDefault<PropertyInfo>(command.GetType().GetProperties(), (PropertyInfo p) => p.Name == "UseProcessTimeForEstimatedDuration");
            if (propertyInfo != null)
            {
                propertyInfo.SetValue(command, true, null);
            }
        }

        public override void UpdateProgram(Program program)
        {
            base.UpdateProgram(program);
            this.UpdateVariableOptions();
        }

        private void UpdateVariableOptions()
        {
            VariableBase val = ((InstrumentProcess)this).SelectedStrategy.Parameters.Variables.FirstOrDefault((VariableBase v) => v.Name == "Main Plate Process");
            if (val == null)
            {
                return;
            }
            List<string> list = new List<string>();
            WorkcellProcess workcellProcess = Enumerable.FirstOrDefault<WorkcellProcess>(base.ProgramManager.CurrentProgram.Assays, (WorkcellProcess a) => a.Name == base.AssayName);
            Enumerable.Select<Process, string>(Enumerable.Where<Process>(workcellProcess.SubProcesses, (Process p) => p.Name != base.PlateProcessName), (Process p) => p.Name);

            foreach (Process subProcess in ((Process)workcellProcess).SubProcesses)
            {
                bool flag = false;
                foreach (Process subProcess2 in subProcess.SubProcesses)
                {
                    if (subProcess2 is PoolProcess)
                    {
                        foreach (Process subProcess3 in subProcess2.SubProcesses)
                        {
                            InstrumentProcess val2 = (InstrumentProcess)(object)((subProcess3 is InstrumentProcess) ? subProcess3 : null);
                            if (val2 != null && val2.InstrumentInstanceName == ((InstrumentProcess)this).InstrumentInstanceName && !(val2 is HiGBalancePlateProcess))
                            {
                                list.Add(subProcess.Name);
                                flag = true;
                                break;
                            }
                        }
                    }
                    else
                    {
                        InstrumentProcess val3 = (InstrumentProcess)(object)((subProcess2 is InstrumentProcess) ? subProcess2 : null);
                        if (val3 != null && val3.InstrumentInstanceName == ((InstrumentProcess)this).InstrumentInstanceName && !(val3 is HiGBalancePlateProcess))
                        {
                            list.Add(subProcess.Name);
                            flag = true;
                            break;
                        }
                    }
                    if (flag)
                    {
                        break;
                    }
                }
            }
        ((StringVariable)((val is StringVariable) ? val : null)).Options=new ObservableCollection<string>(list.Distinct());
        }

        public override void OnAddedToProcess()
        {
            base.OnAddedToProcess();
            this.UpdateVariableOptions();
        }
    }
}
