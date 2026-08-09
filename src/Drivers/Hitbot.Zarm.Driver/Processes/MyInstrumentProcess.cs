using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.ObjectModel;
using System.Linq; 

namespace Hitbot.Zarm.Driver.Processes
{
	public class MyInstrumentProcess : InstrumentProcess
	{
		public MyInstrumentProcess()
		{
			base.Category = ProcessCategory.Standard;
			base.Name = "Some Process";
			base.ImageSource = "pack://application:,,,/Hitbot.Zarm.Driver;component/Images/Icon.png";
			Strategies = new ObservableCollection<ProcessExecutionStrategy>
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
			InstrumentCommand instrumentCommand = CreateCommand("Send Command");
			instrumentCommand.IsAsyncronous = true;
			instrumentCommand.EstimatedCommandDuration = TimeSpan.FromSeconds(10.0);
			string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
			if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
			{
				CreateProcedure(startProcedureName).AddWorkflow(new WorkflowCommandHandler
				{
					Command = instrumentCommand
				});
			}
		}
	}
}
