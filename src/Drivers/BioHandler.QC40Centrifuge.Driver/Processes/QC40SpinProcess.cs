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

namespace BioHandler.QC40Centrifuge.Driver.Processes
{
	public class QC40SpinProcess : InstrumentProcess
	{
		public bool BalancePlateRequired { get; set; }

		public QC40SpinProcess()
		{
			base.Category = ProcessCategory.Standard;
			base.Name = "Spin";
			base.ImageSource = "pack://application:,,,/BioHandler.QC40Centrifuge.Driver;component/Images/Icon-3.png";
			Strategies = new ObservableCollection<ProcessExecutionStrategy>
			{
				new ProcessExecutionStrategy
				{
					Name = "Bucket 1 Only",
					Description = "Spins the plate using the specified parameters.",
					Parameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new NumberVariable("Gs", isInteger: true, 250.0, 4000.0, 1000.0)
							{
								HelpText = "The desired Gs: 250-4000."
							},
							new NumberVariable("Acceleration", isInteger: true, 1.0, 50.0, 40.0)
							{
								HelpText = "The desired acceleration: 1-50."
							},
							new NumberVariable("Deceleration", isInteger: false, 1.0, 50.0, 40.0)
                            {
                                HelpText = "The desired deceleration: 1-50."
                            },
                            new NumberVariable("Duration (min)", isInteger: false, 1.0, 99, 5)
							{
								HelpText = "The duration of the spin, in seconds."
							},
							new BooleanVariable("Require Balance Plate")
							{
								HelpText = "If true, will return busy unless the variable value for the plate on Bucket 2 is not empty."
							}
						}
					}
				},
				new ProcessExecutionStrategy
				{
					Name = "Both Buckets",
					Description = "Spins two plate at a time using the specified parameters.",
					Parameters = new Parameters
					{
                            Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Gs", isInteger: true, 250.0, 4000.0, 1000.0)
                            {
                                HelpText = "The desired Gs: 250-4000."
                            },
                            new NumberVariable("Acceleration", isInteger: true, 1.0, 50.0, 40.0)
                            {
                                HelpText = "The desired acceleration: 1-50."
                            },
                             new NumberVariable("Deceleration", isInteger: false, 1.0, 50.0, 40.0)
                            {
                                HelpText = "The desired deceleration: 1-50."
                            },
                            new NumberVariable("Duration (min)", isInteger: false, 1.0, 99, 5)
                            {
                                HelpText = "The duration of the spin, in seconds."
                            },
                            new BooleanVariable("Require Balance Plate")
                            {
                                HelpText = "If true, will return busy unless the variable value for the plate on Bucket 2 is not empty."
                            }
                        }
                    }
				}
			};
			base.ExecutionTimeSeconds = 30.0;
			base.RobotGetTimeInSeconds = 3.0;
			base.RobotPutTimeInSeconds = 3.0;
		}

		public override void OnBeginProgramUpdate(Program program)
		{
			base.OnBeginProgramUpdate(program);
			if (!program.Variables.Any((VariableBase v) => v.Name == "Gs"))
			{
				program.Variables.Add(new NumberVariable("Gs", isInteger: true, 250.0, 4000.0, 1000.0)
				{
					HelpText = "The desired Gs: 250-4000."
				});
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Acceleration"))
			{
				program.Variables.Add(new NumberVariable("Acceleration", isInteger: true, 1.0, 50.0, 40.0)
				{
					HelpText = "The desired acceleration: 1-50."
				});
			}
            if (!program.Variables.Any((VariableBase v) => v.Name == "Deceleration"))
            {
                program.Variables.Add(new NumberVariable("Deceleration", isInteger: true, 1.0, 50.0, 40.0)
                {
                    HelpText = "The desired acceleration: 1-50."
                });
            } 
			if (!program.Variables.Any((VariableBase v) => v.Name == "Duration (min)"))
			{
				program.Variables.Add(new NumberVariable("Duration (min)", isInteger: false, 1.0, 99, 5)
				{
					HelpText = "The duration of the spin, in seconds."
				});
			}
			string left = "Plate On " + base.InstrumentInstanceName + " Bucket 2";
			string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
			if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
			{
				InstrumentCommand instrumentCommand = CreateCommand("Spin");
				instrumentCommand.IsAsyncronous = true;
				SetUseEstimatedProcessTime(instrumentCommand);
				instrumentCommand.InputParameters.SetValue("Gs", "{Gs}");
				instrumentCommand.InputParameters.SetValue("Acceleration", "{Acceleration}");
				instrumentCommand.InputParameters.SetValue("Deceleration", "{Deceleration}");
				instrumentCommand.InputParameters.SetValue("Duration (min)", "{Duration (min)}");
				instrumentCommand.UseProcessTimeForEstimatedDuration = true;
				InstrumentCommand instrumentCommand2 = CreateCommand("Spin");
				instrumentCommand2.IsAsyncronous = true;
				SetUseEstimatedProcessTime(instrumentCommand2);
				instrumentCommand2.InputParameters.SetValue("Gs", "{Gs}");
				instrumentCommand2.InputParameters.SetValue("Acceleration", "{Acceleration}");
				instrumentCommand2.InputParameters.SetValue("Deceleration", "{Deceleration}");
				instrumentCommand2.InputParameters.SetValue("Duration (min)", "{Duration (min)}");
				instrumentCommand2.UseProcessTimeForEstimatedDuration = true;
				BranchingWorkflow branchingWorkflow = new BranchingWorkflow();
				branchingWorkflow.Evaluation = new VariableEvaluation
				{
					LeftType = Identifier.Variable,
					Left = left,
					RightType = Identifier.Value,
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
					RightType = Identifier.Value,
					Right = "Both Buckets"
				};
				branchingWorkflow2.NoBranch.AddToSequence(new WorkflowCommandHandler
				{
					Command = instrumentCommand
				});
				branchingWorkflow2.YesBranch.AddToSequence(branchingWorkflow);
				CreateProcedure(startProcedureName).AddWorkflow(branchingWorkflow2);
			}
		}

		public override string GetBarcodeOfPlate()
		{
			VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
			VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
			if (variableBase == null)
			{
				throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 1");
			}
			if (variableBase2 == null)
			{
				throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 2");
			}
			if (SelectedStrategy.Name == "Bucket 1 Only")
			{
				return variableBase.BaseValue;
			}
			if (SelectedStrategy.Name == "Bucket 2 Only")
			{
				return variableBase2.BaseValue;
			}
			if (!string.IsNullOrEmpty(variableBase.BaseValue))
			{
				return variableBase.BaseValue;
			}
			return variableBase2.BaseValue;
		}
        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatus statusInternal = base.GetStatusInternal();
            BalancePlateRequired = false;
            if (statusInternal == ProcessStatus.ReadyToTakeOrGivePlate || statusInternal == ProcessStatus.ReadyToTakePlate || statusInternal == ProcessStatus.ReadyToGivePlate)
            {
                VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
                VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
                if (variableBase == null)
                {
                    throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 1");
                }
                if (variableBase2 == null)
                {
                    throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 2");
                }
                if (SelectedStrategy.Name == "Bucket 1 Only")
                {
                    bool orDefault = SelectedStrategy.Parameters.GetOrDefault("Require Balance Plate", value: false);
                    if (string.IsNullOrEmpty(variableBase.BaseValue))
                    {
                        if (orDefault && string.IsNullOrEmpty(variableBase2.BaseValue))
                        {
                            BalancePlateRequired = true;
                            base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Waiting for balance plate.");
                            return ProcessStatus.Busy;
                        }
                        base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Instrument reports ready, nest variable Empty");
                        return ProcessStatus.ReadyToTakePlate;
                    }
                    if (IsInProcess(variableBase.BaseValue) && CurrentInstrumentProcessIsNotComplete(variableBase.BaseValue))
                    {
                        base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Instrument reports ready, nest variable occupied by '" + variableBase.BaseValue + "'");
                        return ProcessStatus.ReadyToGivePlate;
                    }
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Instrument occupied but plate does not belong to this process. Barcode: '" + variableBase.BaseValue + "'");
                    return ProcessStatus.Busy;
                }
                if (!string.IsNullOrEmpty(variableBase.BaseValue) && !IsInProcess(variableBase.BaseValue))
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
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Instrument reports ready, bucket 2 Empty");
                    return ProcessStatus.ReadyToTakePlate;   
                }
                if (!string.IsNullOrEmpty(variableBase2.BaseValue))
                {
                    if (!IsInProcess(variableBase2.BaseValue))
                    {
                        base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Instrument occupied but plate on Bucket 2 does not belong to this process. Barcode: '" + variableBase2.BaseValue + "'");
                        return ProcessStatus.Busy;
                    }
                    base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Instrument reports ready, ready to unload bucket 2");
                    return ProcessStatus.ReadyToGivePlate;  
                }
                if (base.Parent is PoolProcess)
                {
                    foreach (QC40SpinProcess item in (base.Parent as PoolProcess).SubProcesses.Where((Process p) => p.Name != base.Name && p is QC40SpinProcess).Cast<QC40SpinProcess>())
                    {
                        if (item.Instrument.Status != InstrumentStatus.Error && item.Instrument.Status != InstrumentStatus.Locked)
                        {
                            Tuple<string, string> platesOnNests = item.GetPlatesOnNests();
                            if (!string.IsNullOrEmpty(platesOnNests.Item1) && string.IsNullOrEmpty(platesOnNests.Item2) && item.GetStatus() == ProcessStatus.ReadyToTakePlate)
                            {
                                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Other centrifuge is waiting for second plate. Instrument reports ready, bucket 1 Empty");
                                return ProcessStatus.Busy;
                            }
                        }
                    }
                }
                base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Instrument reports ready, bucket 1 Empty");
                return ProcessStatus.ReadyToTakePlate;  
            }
            return statusInternal;
        }

        public Tuple<string, string> GetPlatesOnNests()
		{
			VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
			VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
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
			return GetNestVariableName(NestVariableNameRequestContex.Unknown);
		}

		public override string GetNestVariableName(NestVariableNameRequestContex context)
		{
			VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
			VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
			if (variableBase == null)
			{
				throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 1");
			}
			if (variableBase2 == null)
			{
				throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 2");
			}
			if (SelectedStrategy.Name == "Bucket 1 Only")
			{
				return variableBase.Name;
			}
			if (SelectedStrategy.Name == "Bucket 2 Only")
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
			if (!string.IsNullOrEmpty(variableBase.BaseValue) && string.IsNullOrEmpty(variableBase2.BaseValue))
			{
				if (CurrentInstrumentProcessIsNotComplete(variableBase.BaseValue) && context == NestVariableNameRequestContex.LogProcessStart)
				{
					return variableBase2.Name;
				}
				return variableBase.Name;
			}
			if (string.IsNullOrEmpty(variableBase.BaseValue) && !string.IsNullOrEmpty(variableBase2.BaseValue))
			{
				return variableBase2.Name;
			}
			if (!string.IsNullOrEmpty(variableBase.BaseValue) && !string.IsNullOrEmpty(variableBase2.BaseValue))
			{
				bool flag = CurrentInstrumentProcessIsNotComplete(variableBase.BaseValue);
				CurrentInstrumentProcessIsNotComplete(variableBase2.BaseValue);
				if (flag && context == NestVariableNameRequestContex.LogProcessEnd)
				{
					return variableBase.Name;
				}
				if (flag && context == NestVariableNameRequestContex.LogProcessStart)
				{
					return variableBase2.Name;
				}
				return variableBase.Name;
			}
			if (string.IsNullOrEmpty(variableBase.BaseValue))
			{
				return variableBase2.Name;
			}
			return variableBase.Name;
		}

		public override string GetGrabPlateProcedureName()
		{
			if (SelectedStrategy.Name == "Bucket 1 Only")
			{
				return "Get Plate From " + base.Instrument.InstanceName + " Bucket 1";
			}
			if (SelectedStrategy.Name == "Bucket 2 Only")
			{
				return "Get Plate From " + base.Instrument.InstanceName + " Bucket 2";
			}
			VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
			VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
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
			if (SelectedStrategy.Name == "Bucket 1 Only")
			{
				return "Put Plate On " + base.Instrument.InstanceName + " Bucket 1";
			}
			if (SelectedStrategy.Name == "Bucket 2 Only")
			{
				return "Put Plate On " + base.Instrument.InstanceName + " Bucket 2";
			}
			VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
			VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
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
			PropertyInfo propertyInfo = command.GetType().GetProperties().FirstOrDefault((PropertyInfo p) => p.Name == "UseProcessTimeForEstimatedDuration");
			if (propertyInfo != null)
			{
				propertyInfo.SetValue(command, true, null);
			}
		}
	}
}
