using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BioFoundry.StorageBaseDrvier.Processes
{
    public class CarouselPutInHotelProcess : UniversalPutPlateInHotelProcess
    {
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
            Instrument instrument = program.Instruments.FirstOrDefault((Instrument i) => i is IRobotInstrument);
            string text = "Plate On " + instrument.InstanceName;
            string nestVariableName = this.GetNestVariableName();
            if (!program.Procedures.Any((Procedure p) => p.Title == base.PutPlateProcedureName))
            {
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Register Plate In Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Barcode").BaseValue = "{" + text + "}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Prefer Original Location").BaseValue = "{Prefer Original Location}";
                instrumentCommand.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                InstrumentCommand instrumentCommand2 = instrument.Commands.First((InstrumentCommand c) => c.Name == "Put In Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Hotel").BaseValue = base.InstrumentInstanceName + " Hotel";
                instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Position").BaseValue = "{Shelf}";
                instrumentCommand2.UseProcessTimeForEstimatedDuration = true;
                Procedure procedure = base.CreateProcedure(base.PutPlateProcedureName);
                InstrumentCommand command = base.CreateCommand("Rotate To", new Dictionary<string, string>
                {
                    {
                        "Hotel Name",
                        "{Hotel Name}"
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
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand2
                });
                RecordPlateMoveCommand recordPlateMoveCommand = new RecordPlateMoveCommand();
                recordPlateMoveCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Source Nest").BaseValue = text;
                recordPlateMoveCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Destination Nest").BaseValue = nestVariableName;
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = recordPlateMoveCommand
                });
            }
        }

    }
}
