using System;
using System.Collections.ObjectModel;
using System.Linq;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;

namespace PeakRobotics.KX2.Driver.Processes
{
	public class MyInstrumentProcess : InstrumentProcess
	{
		public MyInstrumentProcess()
		{
			base.Category = 0;
			base.Name = "Some Process";
			base.ImageSource = "pack://application:,,,/PeakRobotics.KX2.Driver;component/Images/Icon.png";
			this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
			{
				new ProcessExecutionStrategy
				{
					Name = "Default",
					Description = "Executes the process.",
					Parameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Protocol")
							{
								HelpText = "The Protocol"
							}
						}
					}
				}
			};
		}

		public override void OnBeginProgramUpdate(Program program)
		{
			base.OnBeginProgramUpdate(program);
			InstrumentCommand instrumentCommand = base.CreateCommand("Send Command");
			instrumentCommand.IsAsyncronous = true;
			instrumentCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(10.0);
			string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
			if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
			{
				base.CreateProcedure(startProcedureName).AddWorkflow(new WorkflowCommandHandler
				{
					Command = instrumentCommand
				});
			}
		}
	}
}
