using System;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection; 

namespace BioHandler.QC40Centrifuge.Driver.Processes
{
	public class QC40SpinWithFilterPlateProcess : MultiPlateInstrumentProcess
	{
		public bool BalancePlateRequired { get; set; }

		public QC40SpinWithFilterPlateProcess()
		{
			base.Category = ProcessCategory.MultiPlate;
			base.Name = "Spin with Filter";
			base.ImageSource = "pack://application:,,,/BioHandler.QC40Centrifuge.Driver;component/Images/Icon-3.png";
			Strategies = new ObservableCollection<ProcessExecutionStrategy>
			{
				new ProcessExecutionStrategy
				{
					Name = "Bucket 1 Only",
					Description = "Loads and spins a single bucket using the specified parameters.  Assumes a balance plate is loaded",
					Parameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new NumberVariable("Gs", isInteger: false, 250.0, 5000.0, 1000.0)
							{
								HelpText = "The desired Gs: 250-5000."
							},
							new NumberVariable("Acceleration", isInteger: false, 1.0, 100.0, 50.0)
							{
								HelpText = "The desired acceleration: 1-100%."
							},
							new NumberVariable("Deceleration", isInteger: false, 1.0, 100.0, 50.0)
							{
								HelpText = "The desired deceleration: 1-100%."
							},
							new NumberVariable("Duration (min)", isInteger: false, 1.0, double.MaxValue, 30.0)
							{
								HelpText = "The duration of the spin, in seconds."
							},
							new BooleanVariable("Require Balance Plate")
							{
								HelpText = "If true, will return busy unless the variable value of Bucket 2 Filter is not empty."
							}
						}
					}
				},
				new ProcessExecutionStrategy
				{
					Name = "Both Buckets",
					Description = "Loads both buckets before spinning using the specified parameters.",
					Parameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new NumberVariable("Gs", isInteger: false, 250.0, 5000.0, 1000.0)
							{
								HelpText = "The desired Gs: 250-5000."
							},
							new NumberVariable("Acceleration", isInteger: false, 1.0, 100.0, 50.0)
							{
								HelpText = "The desired acceleration: 1-100%."
							},
							new NumberVariable("Deceleration", isInteger: false, 1.0, 100.0, 50.0)
							{
								HelpText = "The desired deceleration: 1-100%."
							},
							new NumberVariable("Duration (min)", isInteger: false, 1.0, double.MaxValue, 30.0)
							{
								HelpText = "The duration of the spin, in seconds."
							}
						}
					}
				}
			};
			base.ExecutionTimeSeconds = 30.0;
			base.RobotGetTimeInSeconds = 3.0;
			base.RobotPutTimeInSeconds = 3.0;
		}

		public override void OnAddedToProcess()
		{
			if (base.Name != "Spin with Filter")
			{
				return;
			}
			string name;
			string text = (name = "Spin with Filter ");
			int num = 2;
			while (base.Parent.SubProcesses.Any((Process p) => p != this && p.Name == name + "First"))
			{
				name = text + num + " ";
				num++;
			}
			base.Name = name + "First";
			string name2 = name + "Second";
			if (SelectedStrategy == null)
			{
				SelectedStrategy = Strategies.FirstOrDefault();
			}
			MultiPlateInstrumentProcess multiPlateInstrumentProcess = (MultiPlateInstrumentProcess)Clone(isMove: true);
			base.IsPrimary = true;
			multiPlateInstrumentProcess.IsPrimary = false;
			multiPlateInstrumentProcess.Key = base.Key;
			multiPlateInstrumentProcess.Strategies = new ObservableCollection<ProcessExecutionStrategy>();
			multiPlateInstrumentProcess.Name = name2;
			multiPlateInstrumentProcess.Strategies.Clear();
			multiPlateInstrumentProcess.Strategies.Add(new ProcessExecutionStrategy
			{
				Name = "None",
				Description = "Parameters can be changed on First plate properties."
			});
			multiPlateInstrumentProcess.SelectedStrategy = multiPlateInstrumentProcess.Strategies.FirstOrDefault();
			Process parent = base.Parent;
			bool flag = false;
			if (parent is PoolProcess)
			{
				flag = true;
				parent = parent.Parent;
			}
			if (parent.Parent.SubProcesses.Count < 2)
			{
				(parent.Parent as WorkcellProcess).NewPlateProcess();
			}
			Process process = parent.Parent.SubProcesses.First((Process p) => p != parent);
			PoolProcess poolProcess = null;
			if (flag)
			{
				if (base.Parent.SubProcesses.Count((Process p) => p is MultiPlateInstrumentProcess && p != this) > 0)
				{
					IEnumerable<string> otherProcessKeys = from MultiPlateInstrumentProcess p in base.Parent.SubProcesses.Where((Process p) => p is MultiPlateInstrumentProcess)
						select p.Key;
					poolProcess = (from PoolProcess p in process.SubProcesses.Where((Process p) => p is PoolProcess)
						where p.SubProcesses.Any((Process m) => m is MultiPlateInstrumentProcess)
						select p).FirstOrDefault((PoolProcess p) => p.SubProcesses.Where((Process s) => s is MultiPlateInstrumentProcess).Cast<MultiPlateInstrumentProcess>().Any((MultiPlateInstrumentProcess m) => otherProcessKeys.Contains(m.Key)));
				}
				if (poolProcess == null)
				{
					poolProcess = new PoolProcess();
					poolProcess.Strategies.Clear();
					poolProcess.Strategies.Add(new ProcessExecutionStrategy
					{
						Name = "None",
						Description = "Parameters can be changed on Source plate pool."
					});
					poolProcess.IsPrimary = false;
					int num2 = parent.SubProcesses.IndexOf(base.Parent);
					if (process.SubProcesses.Count < num2)
					{
						process.SubProcesses.Add(poolProcess);
					}
					else
					{
						process.SubProcesses.Insert(num2, poolProcess);
					}
				}
				int num3 = base.Parent.SubProcesses.IndexOf(this);
				if (poolProcess.SubProcesses.Count < num3)
				{
					poolProcess.SubProcesses.Add(multiPlateInstrumentProcess);
				}
				else
				{
					poolProcess.SubProcesses.Insert(num3, multiPlateInstrumentProcess);
				}
				return;
			}
			int num4 = base.Parent.SubProcesses.IndexOf(this);
			if (process.SubProcesses.Count < num4)
			{
				process.SubProcesses.Add(multiPlateInstrumentProcess);
				return;
			}
			process.SubProcesses.Insert(num4, multiPlateInstrumentProcess);
			if (!parent.Parent.SubProcesses.Any((Process sp) => sp.Name == "Filter"))
			{
				process.Name = "Filter";
			}
		}

		public override void OnBeginProgramUpdate(Program program)
		{
			base.OnBeginProgramUpdate(program);
			if (!program.Variables.Any((VariableBase v) => v.Name == base.InstrumentInstanceName + ".Waiting For Filter"))
			{
				program.Variables.Add(new BooleanVariable(base.InstrumentInstanceName + ".Waiting For Filter", initialValue: false)
				{
					HelpText = "Indicates if the centrifuge is waiting for a filter plate to be loaded."
				});
			}
			if (base.Name.Contains("First"))
			{
				SetVariableCommand command = new SetVariableCommand
				{
					TargetVariable = base.InstrumentInstanceName + ".Waiting For Filter",
					Left = "True",
					LeftIsVariable = false,
					IsUnaryOperation = true
				};
				string startProcedureName2 = base.InstrumentInstanceName + "." + base.Name + ".Start";
				if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName2))
				{
					CreateProcedure(startProcedureName2).AddWorkflow(new WorkflowCommandHandler
					{
						Command = command
					});
				}
				return;
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Gs"))
			{
				program.Variables.Add(new NumberVariable("Gs", isInteger: false, 250.0, 5000.0, 1000.0)
				{
					HelpText = "The desired Gs: 250-5000."
				});
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Acceleration"))
			{
				program.Variables.Add(new NumberVariable("Acceleration", isInteger: false, 1.0, 100.0, 50.0)
				{
					HelpText = "The desired acceleration: 1-100%."
				});
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Deceleration"))
			{
				program.Variables.Add(new NumberVariable("Deceleration", isInteger: false, 1.0, 100.0, 50.0)
				{
					HelpText = "The desired deceleration: 1-100%."
				});
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Duration (min)"))
			{
				program.Variables.Add(new NumberVariable("Duration (min)", isInteger: false, 1.0, double.MaxValue, 30.0)
				{
					HelpText = "The duration of the spin, in seconds."
				});
			}
			string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
			if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
			{
				SetVariableCommand command2 = new SetVariableCommand
				{
					TargetVariable = base.InstrumentInstanceName + ".Waiting For Filter",
					Left = "False",
					LeftIsVariable = false,
					IsUnaryOperation = true
				};
				string left = "Plate On " + base.InstrumentInstanceName + " Bucket 2 Filter";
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
				branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
				{
					Command = command2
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
				branchingWorkflow2.NoBranch.AddToSequence(new WorkflowCommandHandler
				{
					Command = new SetVariableCommand
					{
						TargetVariable = base.InstrumentInstanceName + ".Waiting For Filter",
						Left = "False",
						LeftIsVariable = false,
						IsUnaryOperation = true
					}
				});
				branchingWorkflow2.YesBranch.AddToSequence(branchingWorkflow);
				CreateProcedure(startProcedureName).AddWorkflow(branchingWorkflow2);
			}
		}

		protected override ProcessStatus GetStatusInternal()
		{
			ProcessStatus statusInternal = base.GetStatusInternal();
			BalancePlateRequired = false;
			if (statusInternal == ProcessStatus.ReadyToTakeOrGivePlate || statusInternal == ProcessStatus.ReadyToTakePlate || statusInternal == ProcessStatus.ReadyToGivePlate)
			{
				VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
				VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2");
				VariableBase variableBase3 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1 Filter");
				VariableBase variableBase4 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2 Filter");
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
					if (SelectedStrategy.Parameters.GetOrDefault("Require Balance Plate", value: false) && string.IsNullOrEmpty(variableBase4.BaseValue))
					{
						BalancePlateRequired = true;
						base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Waiting for balance plate(s).");
						return ProcessStatus.Busy;
					}
					if (base.Name.EndsWith("First"))
					{
						if (string.IsNullOrEmpty(variableBase.BaseValue))
						{
							base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Instrument reports ready, nest variable Empty");
							return ProcessStatus.ReadyToTakePlate;
						}
						string waitingForFilterVariableName = base.InstrumentInstanceName + ".Waiting For Filter";
						if (base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == waitingForFilterVariableName) == null)
						{
							throw new InvalidOperationException("Could not find a variable named " + waitingForFilterVariableName);
						}
						if (base.ProgramManager.CurrentProgram.Parameters.GetValue<bool>(waitingForFilterVariableName) || !string.IsNullOrEmpty(variableBase3.BaseValue))
						{
							base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Waiting for filter plate, nest variable occupied by '" + variableBase.BaseValue + "'");
							return ProcessStatus.Busy;
						}
						base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Nest variable occupied by '" + variableBase.BaseValue + "'");
						return ProcessStatus.ReadyToGivePlate;
					}
					if (string.IsNullOrEmpty(variableBase.BaseValue))
					{
						base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Instrument reports ready, bucket 1 nest variable Empty, so can not load filter plate");
						return ProcessStatus.Busy;
					}
					string waitingForFilterVariableName2 = base.InstrumentInstanceName + ".Waiting For Filter";
					if (base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == waitingForFilterVariableName2) == null)
					{
						throw new InvalidOperationException("Could not find a variable named " + waitingForFilterVariableName2);
					}
					if (base.ProgramManager.CurrentProgram.Parameters.GetValue<bool>(waitingForFilterVariableName2))
					{
						base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Waiting for filter plate");
						return ProcessStatus.ReadyToTakePlate;
					}
					if (!string.IsNullOrEmpty(variableBase3.BaseValue))
					{
						base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Filter plate needs to be unloaded");
						return ProcessStatus.ReadyToGivePlate;
					}
					base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Waiting for first plate to be unloaded and the next run to start");
					return ProcessStatus.Busy;
				}
				string waitingForFilterVariableName3 = base.InstrumentInstanceName + ".Waiting For Filter";
				if (base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == waitingForFilterVariableName3) == null)
				{
					throw new InvalidOperationException("Could not find a variable named " + waitingForFilterVariableName3);
				}
				bool value = base.ProgramManager.CurrentProgram.Parameters.GetValue<bool>(waitingForFilterVariableName3);
				bool flag = !string.IsNullOrEmpty(variableBase.BaseValue);
				bool flag2 = !string.IsNullOrEmpty(variableBase3.BaseValue);
				bool flag3 = !string.IsNullOrEmpty(variableBase2.BaseValue);
				bool flag4 = !string.IsNullOrEmpty(variableBase4.BaseValue);
				if (base.Name.EndsWith("First"))
				{
					if ((!flag && !flag3) || (value && !flag3))
					{
						base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Instrument reports ready, nest variable Empty");
						return ProcessStatus.ReadyToTakePlate;
					}
					if ((flag || flag3) && !value)
					{
						if (flag2 || (!flag && flag4))
						{
							base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Waiting for filter plate to be unloaded first");
							return ProcessStatus.Busy;
						}
						if (flag && !flag2)
						{
							base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Ready to unload plate");
							return ProcessStatus.ReadyToGivePlate;
						}
						if (!flag && flag3 && !flag4)
						{
							base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Ready to unload plate");
							return ProcessStatus.ReadyToGivePlate;
						}
						base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Waiting for filter plate to be unloaded first");
						return ProcessStatus.Busy;
					}
					base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Waiting for filter plates or run");
					return ProcessStatus.Busy;
				}
				if (value)
				{
					if (flag && !flag2)
					{
						base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Ready for filter plate 1 to be loaded");
						return ProcessStatus.ReadyToTakePlate;
					}
					if (flag && flag2 && flag3 && !flag4)
					{
						base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Ready for filter plate 2 to be loaded");
						return ProcessStatus.ReadyToTakePlate;
					}
					base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Waiting for plate 2 to be loaded before filter plate 2 can be loaded.");
					return ProcessStatus.Busy;
				}
				if (flag2)
				{
					base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Ready to for filter plate 1 to be removed");
					return ProcessStatus.ReadyToGivePlate;
				}
				if (flag4 && !flag)
				{
					base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Ready to for filter plate 2 to be removed");
					return ProcessStatus.ReadyToGivePlate;
				}
				base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Waiting for plate 1 to be unloaded");
				return ProcessStatus.Busy;
			}
			return statusInternal;
		}

		public override string GetBarcodeOfPlate()
		{
			string filter = (base.Name.EndsWith("Second") ? " Filter" : string.Empty);
			VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1" + filter);
			VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2" + filter);
			if (variableBase == null)
			{
				throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 1" + filter);
			}
			if (variableBase2 == null)
			{
				throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 2" + filter);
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

		public override string GetNestVariableName()
		{
			return GetNestVariableName(NestVariableNameRequestContex.Unknown);
		}

		public override string GetNestVariableName(NestVariableNameRequestContex context)
		{
			string filter = (base.Name.EndsWith("Second") ? " Filter" : string.Empty);
			VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1" + filter);
			VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2" + filter);
			if (variableBase == null)
			{
				throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 1" + filter);
			}
			if (variableBase2 == null)
			{
				throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 2" + filter);
			}
			if (SelectedStrategy.Name == "Bucket 1 Only")
			{
				return variableBase.Name;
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
			string text = (base.Name.EndsWith("Second") ? " Filter" : string.Empty);
			if (SelectedStrategy.Name == "Bucket 1 Only")
			{
				return "Get Plate From " + base.Instrument.InstanceName + " Bucket 1" + text;
			}
			if (SelectedStrategy.Name == "Bucket 2 Only")
			{
				return "Get Plate From " + base.Instrument.InstanceName + " Bucket 2" + text;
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
				return "Get Plate From " + base.Instrument.InstanceName + " Bucket 1" + text;
			}
			return "Get Plate From " + base.Instrument.InstanceName + " Bucket 2" + text;
		}

		public override string GetPutPlateProcedureName()
		{
			string filter = (base.Name.EndsWith("Second") ? " Filter" : string.Empty);
			if (SelectedStrategy.Name == "Bucket 1 Only")
			{
				return "Put Plate On " + base.Instrument.InstanceName + " Bucket 1" + filter;
			}
			if (SelectedStrategy.Name == "Bucket 2 Only")
			{
				return "Put Plate On " + base.Instrument.InstanceName + " Bucket 2" + filter;
			}
			VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1" + filter);
			VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2" + filter);
			if (variableBase == null)
			{
				throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 1" + filter);
			}
			if (variableBase2 == null)
			{
				throw new InvalidOperationException("Could not find variable named Plate On " + base.Instrument.InstanceName + " Bucket 2" + filter);
			}
			if (string.IsNullOrEmpty(variableBase.BaseValue))
			{
				return "Put Plate On " + base.Instrument.InstanceName + " Bucket 1" + filter;
			}
			return "Put Plate On " + base.Instrument.InstanceName + " Bucket 2" + filter;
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
