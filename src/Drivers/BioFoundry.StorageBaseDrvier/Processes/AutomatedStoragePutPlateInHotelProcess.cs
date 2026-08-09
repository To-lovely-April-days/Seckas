using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

namespace BioFoundry.StorageBaseDrvier.Processes
{
	public class AutomatedStoragePutPlateInHotelProcess : InstrumentProcess
	{
		public string RegisterProcedureName
		{
			get
			{
				return base.InstrumentInstanceName + ".Register Plate";
			}
		}

		public AutomatedStoragePutPlateInHotelProcess()
		{
			base.Category = ProcessCategory.ReturnPlate;
			base.Name = "Put In Hotel";
			base.ImageSource = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png";
			this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
			{
				new ProcessExecutionStrategy
				{
					Name = "Put In Hotel",
					Description = "Puts plates back on shelf where they originated.",
					Parameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new StringVariable("Zone", "Zone 1")
							{
								HelpText = "Zone in contents table in which to put plate. Blank indicates 'any zone'"
							},
							new BooleanVariable("Prefer Original Location", true)
							{
								HelpText = "If true, system will prioritize previous shelf over first available"
							},
							new BooleanVariable("Error if Full", true)
							{
								HelpText = "If false and storage is full the process will report busy"
							}
						}
					}
				}
			};
			base.ExecutionTimeSeconds = 12.0;
		}

		public override void OnBeginProgramUpdate(Program program)
		{
			if (!program.Variables.Any((VariableBase v) => v.Name == "Zone"))
			{
				program.Variables.Add(new StringVariable("Zone"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Barcode"))
			{
				program.Variables.Add(new StringVariable("Barcode"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Hotel Name"))
			{
				program.Variables.Add(new StringVariable("Hotel Name"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Shelf"))
			{
				program.Variables.Add(new NumberVariable("Shelf"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Prefer Original Location"))
			{
				program.Variables.Add(new BooleanVariable("Prefer Original Location"));
			}
			if (!program.Procedures.Any((Procedure p) => p.Title == this.RegisterProcedureName))
			{
				Procedure procedure = base.CreateProcedure(this.RegisterProcedureName);
				string nestVariableName = this.GetNestVariableName();
				InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Register Plate In Hotel").CreateNewInstance() as InstrumentCommand;
				instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Barcode").BaseValue = "{" + nestVariableName + "}";
				instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Zone").BaseValue = "{Zone}";
				instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Prefer Original Location").BaseValue = "{Prefer Original Location}";
				instrumentCommand.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
				instrumentCommand.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "{Shelf}";
				InstrumentCommand instrumentCommand2 = base.CreateCommand("Load Plate", new Dictionary<string, string>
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
				instrumentCommand2.UseProcessTimeForEstimatedDuration = true;
				procedure.AddWorkflow(new WorkflowCommandHandler
				{
					Command = instrumentCommand
				});
				procedure.AddWorkflow(new WorkflowCommandHandler
				{
					Command = instrumentCommand2
				});
			}
		}

		public override List<string> GetRunProcedureNames()
		{
			return new List<string>
			{
				this.RegisterProcedureName
			};
		}

		public override string GetRunProcedureName()
		{
			return this.RegisterProcedureName;
		}

		protected override ProcessStatus GetStatusInternal()
		{
			if (!(this.SelectedStrategy.Name == "Put In Hotel"))
			{
				base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Can accept more plates");
				return ProcessStatus.ReadyToTakePlate;
			}
			string zone = this.SelectedStrategy.Parameters.GetValue<string>("Zone");
			zone = Variable.ReplaceVariablesInText(zone, base.ProgramManager.CurrentProgram.Variables);
			bool flag;
			Dictionary<string, List<ShelfRow>> allHotelZonesWithRoom = StorageManager.GetAllHotelZonesWithRoom(base.Instrument, out flag, 1);
			if (string.IsNullOrWhiteSpace(zone) && flag)
			{
				zone = allHotelZonesWithRoom.ElementAt(0).Value[0].Zone;
			}
			IEnumerable<ShelfRow> source = from s in (base.Instrument as UniversalStorageInstrument).StorageManager.AllShelves
			where s.Zone == zone && string.IsNullOrEmpty(s.Barcode)
			select s;
			if (this.SelectedStrategy.Parameters.GetOrDefault<bool>("Error if Full", true))
			{
				base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Can accept more plates, empty shelves found in zone " + zone);
				return ProcessStatus.ReadyToTakePlate;
			}
			if (source.Any<ShelfRow>())
			{
				base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToTakePlate, "Can accept more plates, empty shelves found in zone " + zone);
				return ProcessStatus.ReadyToTakePlate;
			}
			base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "No empty shelves found in zone " + zone);
			return ProcessStatus.Busy;
		}

		public override void Initialize(RunType runType)
		{
			base.Initialize(runType);
			(base.Instrument as UniversalStorageInstrument).StorageManager.DataTableHelper.CreateShelfAndStackRows();
		}

		public override void OnAddedToProcess()
		{
			base.OnAddedToProcess();
			if (base.ProgramManager.CurrentProgram.GetType().GetProperties().Any((PropertyInfo p) => p.Name == "DynamicStringOptionsProvider"))
			{
				foreach (VariableBase variableBase in from v in this.Strategies.SelectMany((ProcessExecutionStrategy s) => s.Parameters.Variables)
				where v.Name == "Zone"
				select v)
				{
					if (variableBase is StringVariable)
					{
						string item = "[" + base.InstrumentInstanceName + " Hotel Zones]";
						StringVariable stringVariable = variableBase as StringVariable;
						if (stringVariable.Options == null)
						{
							stringVariable.Options = new ObservableCollection<string>
							{
								item
							};
						}
						else if (!stringVariable.Options.Contains(item))
						{
							stringVariable.Options.Insert(0, item);
						}
					}
				}
			}
		}


	}
}
