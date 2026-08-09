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

namespace BioFoundry.StorageBaseDrvier.Processes
{
	public class AutomatedStorageIncubateProcess : UniversalIncubateProcess
    {
        private const string StrategyTimeName = "Time (min)"; 
        private const string StrategyShelfName = "Shelf"; 
        private const string StrategyBarcodeName = "Barcode"; 
        private const string StrategyGotPlateName = "Got Plate";

        public override string FindPlateProcedureName
		{
			get
			{
				return base.InstrumentInstanceName + ".Find Plate In Incubation";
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
				return base.InstrumentInstanceName + ".Register Plate In Incubation";
			}
		}

		public override bool ProvidesBarcode
		{
			get
			{
				return true;
			}
		}

		public AutomatedStorageIncubateProcess()
		{
			base.Category = ProcessCategory.Incubate;
			base.Name = "Incubate";
			base.ImageSource = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png";
			this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
			{
				new ProcessExecutionStrategy
				{
					Name = "Wherever",
					Description = "Incubates a plate in incubation for the specified duration, location is automatically assigned based on the available positions and barcode/location history.",
					Parameters = new Parameters
					{
						Variables = new ObservableCollection<VariableBase>
						{
							new NumberVariable("Time (min)", false, 0.0, double.MaxValue, 60.0)
							{
								HelpText = "Time in minutes to hold the plate"
							},
							new StringVariable("Zone", "Zone 1")
							{
								HelpText = "Zone in which to hold the plate. Blank indicates 'any zone'"
							},
							new NumberVariable("Acceptable Deviation (min)", false, 0.0, double.MaxValue, 5.0)
							{
								HelpText = "Number of minutes after desired end of incubation before plate is considered invalid. No effect if Cancel Deviant Plates is unchecked"
							},
							new BooleanVariable("Cancel Deviant Plates", false)
							{
								HelpText = "If true then plates that go over incubation time by more than the 'acceptable deviation' amount will be canceled"
							}
						}
					}
				}
			};
		}

		public override TimeSpan GetIncubationTime()
		{
			return TimeSpan.FromMinutes(this.SelectedStrategy.Parameters.GetValue<double>("Time (min)"));
		}

		public override void OnBeginProgramUpdate(Program program)
		{
			if (!program.Variables.Any((VariableBase v) => v.Name == "Hotel Name"))
			{
				program.Variables.Add(new StringVariable("Hotel Name"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Zone"))
			{
				program.Variables.Add(new StringVariable("Zone"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Shelf"))
			{
				program.Variables.Add(new NumberVariable("Shelf"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Barcode"))
			{
				program.Variables.Add(new StringVariable("Barcode"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Time (min)"))
			{
				program.Variables.Add(new NumberVariable("Time (min)"));
			}
			string procedureName = this.FindPlateProcedureName;
			if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
			{
				Procedure procedure = base.CreateProcedure(procedureName);
				InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Find In Incubation").CreateNewInstance() as InstrumentCommand;
				instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Zone").BaseValue = "{Zone}";
				instrumentCommand.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
				instrumentCommand.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "{Shelf}";
				instrumentCommand.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
				instrumentCommand.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + this.GetNestVariableName() + "}";
				InstrumentCommand instrumentCommand2 = base.CreateCommand("Get Plate", new Dictionary<string, string>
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
				instrumentCommand2.UseProcessTimeForEstimatedDuration = false;
				procedure.AddWorkflow(new WorkflowCommandHandler
				{
					Command = instrumentCommand
				});
				procedure.AddWorkflow(new WorkflowCommandHandler
				{
					Command = instrumentCommand2
				});
			}
			procedureName = this.RegisterPlateProcedureName;
			if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
			{
				Procedure procedure2 = base.CreateProcedure(procedureName);
				InstrumentCommand instrumentCommand3 = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Register Incubation").CreateNewInstance() as InstrumentCommand;
				instrumentCommand3.InputParameters.Variables.First((VariableBase v) => v.Name == "Barcode").BaseValue = "{" + this.GetNestVariableName() + "}";
				instrumentCommand3.InputParameters.Variables.First((VariableBase v) => v.Name == "Zone").BaseValue = "{Zone}";
				instrumentCommand3.InputParameters.Variables.First((VariableBase v) => v.Name == "Incubation Time (min)").BaseValue = "{Time (min)}";
				instrumentCommand3.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
				instrumentCommand3.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "{Shelf}";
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
				procedure2.AddWorkflow(new WorkflowCommandHandler
				{
					Command = instrumentCommand3
				});
				procedure2.AddWorkflow(new WorkflowCommandHandler
				{
					Command = command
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
