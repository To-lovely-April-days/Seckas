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

namespace BioFoundry.S100Sealer.Driver.Processes
{
	public class S100SealerSealProcess : InstrumentProcess
	{
		public S100SealerSealProcess()
		{
			base.Category = 0;
			base.Name = "Seal";
			base.ImageSource = "pack://application:,,,/BioFoundry.S100Sealer.Driver;component/Images/a4s.png";
			this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
			{
				new ProcessExecutionStrategy
				{
					Name = "Current Setting",
					Description = "Seals the current plate.",
					Parameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new NumberVariable("Timeout (sec)", false, 30.0, double.MaxValue)
							{
								HelpText = "The amount of time in seconds that is allotted to the Seal command before a timeout error is thrown."
							}
						}
					}
				},
				new ProcessExecutionStrategy
				{
					Name = "Fixed Time and Temp",
					Description = "Seals a plate using the time and temp specified.",
					Parameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new NumberVariable("Time in Seconds", false, 0.5, 12.0, 1.2)
							{
								HelpText = "The time in seconds to seal the plate for."
							},
							new NumberVariable("Temperature in Celsius", true, 20.0, 235.0, 172.0)
							{
								HelpText = "The temperature in Celsius at which to seal the plate."
							},
							new NumberVariable("Timeout (sec)", false, 30.0, double.MaxValue)
							{
								HelpText = "The amount of time in seconds that is allotted to the Seal command before a timeout error is thrown."
							}
						}
					}
				}
			};
		}

		public override void OnBeginProgramUpdate(Program program)
		{
			base.OnBeginProgramUpdate(program);
			if (!program.Variables.Any((VariableBase v) => v.Name == "Timeout (sec)"))
			{
				program.Variables.Add(new NumberVariable("Timeout (sec)", true));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Time in Seconds"))
			{
				program.Variables.Add(new NumberVariable("Time in Seconds", false, 0.5, 12.0, 1.2)
				{
					InitialValue = 1.2.ToString()
				});
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Temperature in Celsius"))
			{
				program.Variables.Add(new NumberVariable("Temperature in Celsius", true, 20.0, 235.0, 172.0)
				{
					InitialValue = 172.ToString()
				});
			}
			string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
			if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
			{
				InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Set Temperature").CreateNewInstance() as InstrumentCommand;
				instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Temp").BaseValue = "{Temperature in Celsius}";
				InstrumentCommand instrumentCommand2 = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Set Seal Time").CreateNewInstance() as InstrumentCommand;
				instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Time").BaseValue = "{Time in Seconds}";
				BranchingWorkflow branchingWorkflow = new BranchingWorkflow
				{
					Evaluation = new VariableEvaluation
					{
						Left = "Strategy",
						Right = "Fixed Time and Temp",
						Evaluator = 0,
						LeftType = Identifier.Variable,
						RightType = 0
					}
				};
				InstrumentCommand instrumentCommand3 = base.CreateCommand("Seal");
				instrumentCommand3.IsAsyncronous = true;
				instrumentCommand3.InputParameters.SetValue<string>("Timeout (sec)", "{Timeout (sec)}");
				instrumentCommand3.EstimatedCommandDuration = TimeSpan.FromSeconds(10.0);
				this.SetUseEstimatedProcessTime(instrumentCommand3);
				branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
				{
					Command = instrumentCommand
				});
				branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
				{
					Command = instrumentCommand2
				});
				Procedure procedure = base.CreateProcedure(startProcedureName);
				procedure.AddWorkflow(branchingWorkflow);
				procedure.AddWorkflow(new WorkflowCommandHandler
				{
					Command = instrumentCommand3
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
