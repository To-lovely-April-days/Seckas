using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Loggers;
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
	public class QC40BalancePlateProcess : InstrumentProcess
	{
		public QC40BalancePlateProcess()
		{
			base.Category = ProcessCategory.Standard;
			base.Name = "Balance Plate";
			base.ImageSource = "pack://application:,,,/BioHandler.QC40Centrifuge.Driver;component/Images/Icon-3.png";
			Strategies = new ObservableCollection<ProcessExecutionStrategy>
			{
				new ProcessExecutionStrategy
				{
					Name = "Default",
					Description = "Loads the balance plate to the second bucket.  Spin parameters are only needed when the balance plate is being loaded for an odd number of plates with a 'Both Buckets' strategy.",
					Parameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Main Plate Process", "")
							{
								CanBeEmpty = true,
								HelpText = "The name of the plate to tie the balance plate to.  If left empty, will be used for any QC40 Spin process."
							},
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
				},
				new ProcessExecutionStrategy
				{
					Name = "Balance Filter Plate",
					Description = "Loads the balance plate to the second bucket filter nest.  Spin parameters are only needed when the balance plate is being loaded for an odd number of plates with a 'Both Buckets' strategy.",
					Parameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Main Plate Process", "")
							{
								CanBeEmpty = true,
								HelpText = "The name of the plate to tie the balance plate to.  If left empty, will be used for any QC40 Spin process."
							},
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

		public override void OnBeginProgramUpdate(Program program)
		{
			base.OnBeginProgramUpdate(program);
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
				string left = "Plate On " + base.InstrumentInstanceName + " Bucket 1";
				string text = base.InstrumentInstanceName + ".Waiting For Filter";
				InstrumentCommand instrumentCommand = CreateCommand("Spin");
				instrumentCommand.IsAsyncronous = true;
				SetUseEstimatedProcessTime(instrumentCommand);
				instrumentCommand.InputParameters.SetValue("Gs", "{Gs}");
				instrumentCommand.InputParameters.SetValue("Acceleration", "{Acceleration}");
				instrumentCommand.InputParameters.SetValue("Deceleration", "{Deceleration}");
				instrumentCommand.InputParameters.SetValue("Duration (min)", "{Duration (min)}");
				instrumentCommand.UseProcessTimeForEstimatedDuration = true;
				BranchingWorkflow branchingWorkflow = new BranchingWorkflow();
				branchingWorkflow.Evaluation = new VariableEvaluation
				{
					LeftType = Identifier.Variable,
					Left = "Strategy",
					RightType = Identifier.Value,
					Right = "Balance Filter Plate",
					Evaluator = Evaluator.Equal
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
					LeftType = Identifier.Variable,
					Left = text,
					RightType = Identifier.Value,
					Right = "True",
					Evaluator = Evaluator.Equal
				};
				BranchingWorkflow branchingWorkflow3 = new BranchingWorkflow();
				branchingWorkflow3.Evaluation = new VariableEvaluation
				{
					LeftType = Identifier.Variable,
					Left = left,
					RightType = Identifier.Value,
					Right = "",
					Evaluator = Evaluator.NotEqual
				};
				branchingWorkflow3.YesBranch.AddToSequence(new WorkflowCommandHandler
				{
					Command = instrumentCommand
				});
				branchingWorkflow2.NoBranch.AddToSequence(branchingWorkflow3);
				branchingWorkflow.NoBranch.AddToSequence(branchingWorkflow2);
				CreateProcedure(startProcedureName).AddWorkflow(branchingWorkflow);
			}
		}

		protected override ProcessStatus GetStatusInternal()
		{
			ProcessStatus statusInternal = base.GetStatusInternal();
			string orDefault = SelectedStrategy.Parameters.GetOrDefault("Main Plate Process", string.Empty);
			switch (statusInternal)
			{
			case ProcessStatus.ReadyToTakePlate:
			{
				if (CheckIfBalanceIsRequired(orDefault, out var processName2, out var _))
				{
					base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Balance plate is required by '" + processName2 + "'.");
					return ProcessStatus.ReadyToTakePlate;
				}
				base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "No balance plate required at this time.");
				return ProcessStatus.Busy;
			}
			case ProcessStatus.ReadyToGivePlate:
			{
				if (!string.IsNullOrWhiteSpace(base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1").BaseValue))
				{
					base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Waiting for Bucket 1 plate to be removed.");
					return ProcessStatus.Busy;
				}
				if (CanBalancePlateBeRemoved(orDefault, out var processName))
				{
					base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Balance Plate no longer required.");
					return ProcessStatus.ReadyToGivePlate;
				}
				base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Balance Plate is still required by '" + processName + "'.");
				return ProcessStatus.Busy;
			}
			default:
				return statusInternal;
			}
		}

		public bool CanBalancePlateBeRemoved(string mainPlateProcess, out string processName)
		{
			IEnumerable<InstrumentProcess> enumerable = from p in base.ProgramManager.CurrentProgram.Assays.FirstOrDefault((WorkcellProcess a) => a.Name == base.AssayName).GetAllInstrumentSubProcesses()
				where p.Instrument == base.Instrument
				select p;
			if (!string.IsNullOrEmpty(mainPlateProcess))
			{
				enumerable = enumerable.Where((InstrumentProcess p) => p.PlateProcessName == mainPlateProcess);
			}
			foreach (InstrumentProcess item in enumerable)
			{
				if (item is QC40BalancePlateProcess)
				{
					continue;
				}
				if (item.SelectedStrategy.Name == "Both Buckets")
				{
					VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 1");
					if (!string.IsNullOrEmpty(base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.Instrument.InstanceName + " Bucket 2 Filter").BaseValue))
					{
						if (SelectedStrategy.Name == "Balance Filter Plate")
						{
							processName = item.Name;
							return true;
						}
						processName = item.Name;
						return false;
					}
					if (!string.IsNullOrEmpty(variableBase.BaseValue) && item.IsInProcess(variableBase.BaseValue))
					{
						processName = item.Name;
						return false;
					}
				}
				else if (DoesPreviousProcessHaveAPlateToGive(item))
				{
					processName = item.Name;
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
			IEnumerable<InstrumentProcess> enumerable = from p in base.ProgramManager.CurrentProgram.Assays.FirstOrDefault((WorkcellProcess a) => a.Name == base.AssayName).GetAllInstrumentSubProcesses()
				where p.Instrument == base.Instrument
				select p;
			if (!string.IsNullOrEmpty(mainPlateProcess))
			{
				enumerable = enumerable.Where((InstrumentProcess p) => p.PlateProcessName == mainPlateProcess);
			}
			foreach (InstrumentProcess item in enumerable)
			{
				if (item is QC40BalancePlateProcess)
				{
					continue;
				}
				bool flag = false;
				bool flag2 = false;
				QC40SpinProcess hiGSpinProcess = item as QC40SpinProcess;
				if (hiGSpinProcess != null && hiGSpinProcess.BalancePlateRequired)
				{
					flag2 = true;
				}
				QC40SpinWithFilterPlateProcess hiGSpinWithFilterPlateProcess = item as QC40SpinWithFilterPlateProcess;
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
						base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Matching process (" + item.Name + ") requires a balance plate.");
						processName = item.Name;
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
					string bucket1VariableName = "Plate On " + base.Instrument.InstanceName + " Bucket 1";
					if (flag && item.Name.EndsWith("Second"))
					{
						bucket1VariableName += " Filter";
						if (string.IsNullOrEmpty(base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Plate On " + base.InstrumentInstanceName + " Bucket 2").BaseValue))
						{
							return false;
						}
					}
					if (!string.IsNullOrEmpty(base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == bucket1VariableName).BaseValue))
					{
						processName = item.Name;
						strategy = item.SelectedStrategy.Name;
						return true;
					}
				}
			}
			return false;
		}

		public override string GetBarcodeOfPlate()
		{
			string nestVariableName = "Plate On " + base.InstrumentInstanceName + " Bucket 2";
			if (SelectedStrategy.Name == "Balance Filter Plate")
			{
				nestVariableName += " Filter";
			}
			return base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == nestVariableName).BaseValue;
		}

		public override string GetNestVariableName()
		{
			return GetNestVariableName(NestVariableNameRequestContex.Unknown);
		}

		public override string GetNestVariableName(NestVariableNameRequestContex context)
		{
			string text = "Plate On " + base.InstrumentInstanceName + " Bucket 2";
			if (SelectedStrategy.Name == "Balance Filter Plate")
			{
				text += " Filter";
			}
			return text;
		}

		public override string GetGrabPlateProcedureName()
		{
			string text = "Get Plate From " + base.Instrument.InstanceName + " Bucket 2";
			if (SelectedStrategy.Name == "Balance Filter Plate")
			{
				text += " Filter";
			}
			return text;
		}

		public override string GetPutPlateProcedureName()
		{
			string text = "Put Plate On " + base.Instrument.InstanceName + " Bucket 2";
			if (SelectedStrategy.Name == "Balance Filter Plate")
			{
				text += " Filter";
			}
			return text;
		}

		private void SetUseEstimatedProcessTime(Command command)
		{
			PropertyInfo propertyInfo = command.GetType().GetProperties().FirstOrDefault((PropertyInfo p) => p.Name == "UseProcessTimeForEstimatedDuration");
			if (propertyInfo != null)
			{
				propertyInfo.SetValue(command, true, null);
			}
		}

		public static bool DoesPreviousProcessHaveAPlateToGive(InstrumentProcess process)
		{
			bool flag = process.Parent is PoolProcess;
			PlateProcess plateProcess = (flag ? process.Parent.Parent : process.Parent) as PlateProcess;
			if (plateProcess == null)
			{
				Log.InstrumentTrace("DoesPreviousProcessHaveAPlateToGive could not identify plate process parent.");
				return false;
			}
			for (int num = (flag ? plateProcess.SubProcesses.IndexOf(process.Parent) : plateProcess.SubProcesses.IndexOf(process)) - 1; num >= 0; num--)
			{
				if (!plateProcess.SubProcesses[num].Finished())
				{
					return true;
				}
			}
			return false;
		}

		public override void UpdateProgram(Program program)
		{
			base.UpdateProgram(program);
			UpdateVariableOptions();
		}

		private void UpdateVariableOptions()
		{
			VariableBase variableBase = SelectedStrategy.Parameters.Variables.FirstOrDefault((VariableBase v) => v.Name == "Main Plate Process");
			if (variableBase == null)
			{
				return;
			}
			List<string> list = new List<string>();
			WorkcellProcess workcellProcess = base.ProgramManager.CurrentProgram.Assays.FirstOrDefault((WorkcellProcess a) => a.Name == base.AssayName);
			_ = from p in workcellProcess.SubProcesses
				where p.Name != base.PlateProcessName
				select p.Name;
			foreach (Process subProcess in workcellProcess.SubProcesses)
			{
				bool flag = false;
				foreach (Process subProcess2 in subProcess.SubProcesses)
				{
					if (subProcess2 is PoolProcess)
					{
						foreach (Process subProcess3 in subProcess2.SubProcesses)
						{
							InstrumentProcess instrumentProcess = subProcess3 as InstrumentProcess;
							if (instrumentProcess != null && instrumentProcess.InstrumentInstanceName == base.InstrumentInstanceName && !(instrumentProcess is QC40BalancePlateProcess))
							{
								list.Add(subProcess.Name);
								flag = true;
								break;
							}
						}
					}
					else
					{
						InstrumentProcess instrumentProcess2 = subProcess2 as InstrumentProcess;
						if (instrumentProcess2 != null && instrumentProcess2.InstrumentInstanceName == base.InstrumentInstanceName && !(instrumentProcess2 is QC40BalancePlateProcess))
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
			(variableBase as StringVariable).Options = new ObservableCollection<string>(list.Distinct());
		}

		public override void OnAddedToProcess()
		{
			base.OnAddedToProcess();
			UpdateVariableOptions();
		}
	}
}
