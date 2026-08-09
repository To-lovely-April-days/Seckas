using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BioFoundry.StorageBaseDrvier.Processes
{
    public class CarouselGetFromHotelProcess : UniversalGetPlateFromHotelProcess
	{
		public CarouselGetFromHotelProcess()
		{
			base.ExecutionTimeSeconds = 4.0;
		}

		public override void OnBeginProgramUpdate(Program program)
		{
			if (!program.Variables.Any((VariableBase v) => v.Name == "Plate On " + base.InstrumentInstanceName))
			{
				program.Variables.Add(new StringVariable("Plate On " + base.InstrumentInstanceName));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Table Name"))
			{
				program.Variables.Add(new StringVariable("Table Name"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Barcode"))
			{
				program.Variables.Add(new StringVariable("Barcode"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Start Delay (min)"))
			{
				program.Variables.Add(new NumberVariable("Start Delay (min)", false));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Input Throttle (min)"))
			{
				program.Variables.Add(new NumberVariable("Input Throttle (min)", false));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Hotel Name"))
			{
				program.Variables.Add(new StringVariable("Hotel Name"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Any Available"))
			{
				program.Variables.Add(new BooleanVariable("Any Available"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Zone"))
			{
				program.Variables.Add(new StringVariable("Zone"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Shelf"))
			{
				program.Variables.Add(new NumberVariable("Shelf"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Labware"))
			{
				program.Variables.Add(new NumberVariable("Labware"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Plate Data"))
			{
				program.Variables.Add(new StringVariable("Plate Data"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "No Plate Strategy"))
			{
				program.Variables.Add(new StringVariable("No Plate Strategy"));
			}
			if (!program.Variables.Any((VariableBase v) => v.Name == "Batch Variable"))
			{
				program.Variables.Add(new StringVariable("Batch Variable"));
			}
			Instrument instrument = program.Instruments.FirstOrDefault((Instrument i) => i is IRobotInstrument);
			if (instrument == null)
			{
				throw new Exception("No robotic arm was selected in the Layout tab.");
			}
			string baseValue = "Plate On " + instrument.InstanceName;
			string nestVariableName = this.GetNestVariableName();
			if (!program.Procedures.Any((Procedure p) => p.Title == base.FindPlateProcedureName))
			{
				BranchingWorkflow branchingWorkflow = new BranchingWorkflow();
				branchingWorkflow.Evaluation = new VariableEvaluation
				{
					LeftType = Identifier.Variable,
					Left = "Strategy",
					Evaluator = Evaluator.NotEqual,
					RightType = Identifier.Value,
					Right = "From Worklist"
				};
				InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Find In Hotel By Barcode Or Zone").CreateNewInstance() as InstrumentCommand;
				instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Zone").BaseValue = "{Zone}";
				instrumentCommand.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
				instrumentCommand.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
				instrumentCommand.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
				instrumentCommand.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + nestVariableName + "}";
				InstrumentCommand instrumentCommand2 = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Dequeue Barcode From Table").CreateNewInstance() as InstrumentCommand;
				instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Table Name").BaseValue = "{Table Name}";
				instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Any Available").BaseValue = "True";
				instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "No Plate Strategy").BaseValue = "{No Plate Strategy}";
				instrumentCommand2.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + nestVariableName + "}";
				instrumentCommand2.OutputParameters.Get("Data").OutputMappedToGlobalVariable = "{Plate Data}";
				InstrumentCommand instrumentCommand3 = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Find In Hotel By Barcode Or Zone").CreateNewInstance() as InstrumentCommand;
				instrumentCommand3.InputParameters.Variables.First((VariableBase v) => v.Name == "Barcode").BaseValue = "{" + nestVariableName + "}";
				instrumentCommand3.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
				instrumentCommand3.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
				instrumentCommand3.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
				instrumentCommand3.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + nestVariableName + "}";
				LookupLabwareInfo lookupLabwareInfo = new LookupLabwareInfo();
				lookupLabwareInfo.InputParameters.Variables.First((VariableBase v) => v.Name == "Operation").BaseValue = "Set Value";
				lookupLabwareInfo.InputParameters.Variables.First((VariableBase v) => v.Name == "Barcode").BaseValue = "{" + nestVariableName + "}";
				lookupLabwareInfo.InputParameters.Variables.First((VariableBase v) => v.Name == "Property").BaseValue = "Data";
				lookupLabwareInfo.InputParameters.Variables.First((VariableBase v) => v.Name == "Set Value").BaseValue = "{Plate Data}";
				branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
				{
					Command = instrumentCommand
				});
				branchingWorkflow.NoBranch.AddToSequence(new WorkflowCommandHandler
				{
					Command = instrumentCommand2
				});
				branchingWorkflow.NoBranch.AddToSequence(new WorkflowCommandHandler
				{
					Command = instrumentCommand3
				});
				branchingWorkflow.NoBranch.AddToSequence(new WorkflowCommandHandler
				{
					Command = lookupLabwareInfo
				});
				Procedure procedure = base.CreateProcedure(base.FindPlateProcedureName);
				procedure.AddWorkflow(branchingWorkflow);
				InstrumentCommand command = base.CreateCommand("Rotate To", new Dictionary<string, string>
				{
					{
						"Hotel Name",
						"{Hotel Name}"
					}
				});
				procedure.AddWorkflow(new WorkflowCommandHandler
				{
					Command = command
				});
			}
			if (!program.Procedures.Any((Procedure p) => p.Title == this.GetPlateProcedureName))
			{
				Procedure procedure2 = base.CreateProcedure(this.GetPlateProcedureName);
				RecordPlateMoveCommand recordPlateMoveCommand = new RecordPlateMoveCommand();
				recordPlateMoveCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Source Nest").BaseValue = nestVariableName;
				recordPlateMoveCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Destination Nest").BaseValue = baseValue;
				InstrumentCommand instrumentCommand4 = instrument.Commands.First((InstrumentCommand c) => c.Name == "Get From Hotel").CreateNewInstance() as InstrumentCommand;
				instrumentCommand4.InputParameters.Variables.First((VariableBase v) => v.Name == "Hotel").BaseValue = base.InstrumentInstanceName + " Hotel";
				instrumentCommand4.InputParameters.Variables.First((VariableBase v) => v.Name == "Position").BaseValue = "{Shelf}";
				instrumentCommand4.UseProcessTimeForEstimatedDuration = true;
				instrumentCommand4.IsAsyncronous = false;
				procedure2.AddWorkflow(new WorkflowCommandHandler
				{
					Command = instrumentCommand4
				});
				procedure2.AddWorkflow(new WorkflowCommandHandler
				{
					Command = recordPlateMoveCommand
				});
			}
		}
	}
}
