using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BioFoundry.StorageBaseDrvier.Processes
{
	public class AutomatedStorageHoldProcess : UniversalStorageHoldProcess
	{
		public override string FindPlateProcedureName
		{
			get
			{
				return base.InstrumentInstanceName + ".Find Plate In Hold";
			}
		}

		public override string GetPlateProcedureName
		{
			get
			{
				return "Get Plate From " + base.InstrumentInstanceName;
			}
		}

		public override string PutPlateProcedureName
		{
			get
			{
				return "Put Plate On " + base.InstrumentInstanceName;
			}
		}

		public string RegisterPlateProcedureName
		{
			get
			{
				return base.InstrumentInstanceName + ".Register Plate In Hold";
			}
		}

		public override void OnBeginProgramUpdate(Program program)
		{
			base.BuildVariablesIfTheyDontExist(program);
			string procedureName = this.RegisterPlateProcedureName;
			if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
			{
				Procedure procedure = base.CreateProcedure(procedureName);
				InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Register Incubation").CreateNewInstance() as InstrumentCommand;
				instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Barcode").BaseValue = "{" + this.GetNestVariableName() + "}";
				instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Zone").BaseValue = "{Zone}";
				instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Incubation Time (min)").BaseValue = "0";
				instrumentCommand.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
				instrumentCommand.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "{Shelf}";
				InstrumentCommand command = base.CreateCommand("Load Plate", new Dictionary<string, string>
				{
					{
						"Hotel Name",
						"{Hotel Name}"
					},
					{
						"Shelf",
						"{Shelf}"
					}
				});
				procedure.AddWorkflow(new WorkflowCommandHandler
				{
					Command = instrumentCommand
				});
				procedure.AddWorkflow(new WorkflowCommandHandler
				{
					Command = command
				});
			}
			procedureName = this.FindPlateProcedureName;
			if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
			{
				Procedure procedure2 = base.CreateProcedure(procedureName);
				InstrumentCommand instrumentCommand2 = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Find In Incubation").CreateNewInstance() as InstrumentCommand;
				instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Zone").BaseValue = "{Zone}";
				instrumentCommand2.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
				instrumentCommand2.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
				instrumentCommand2.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
				instrumentCommand2.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + this.GetNestVariableName() + "}";
				InstrumentCommand instrumentCommand3 = base.CreateCommand("Get Plate", new Dictionary<string, string>
				{
					{
						"Hotel Name",
						"{Hotel Name}"
					},
					{
						"Shelf",
						"{Shelf}"
					}
				});
				instrumentCommand3.UseProcessTimeForEstimatedDuration = true;
				procedure2.AddWorkflow(new WorkflowCommandHandler
				{
					Command = instrumentCommand2
				});
				procedure2.AddWorkflow(new WorkflowCommandHandler
				{
					Command = instrumentCommand3
				});
			}
		}

		public override List<string> GetRunProcedureNames()
		{
			string registerPlateProcedureName = this.RegisterPlateProcedureName;
			return new List<string>
			{
				registerPlateProcedureName
			};
		}

		public override string GetRunProcedureName()
		{
			return this.RegisterPlateProcedureName;
		}

		public override string GetGrabPlateProcedureName()
		{
			return this.GetPlateProcedureName;
		}

		public override string GetPresentPlateProcedureName()
		{
			return this.FindPlateProcedureName;
		}

		public override string GetPutPlateProcedureName()
		{
			return this.PutPlateProcedureName;
		}
	}
}
