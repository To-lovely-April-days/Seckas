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
    public class CarouselIncubateProcess : UniversalIncubateProcess
    {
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
            Instrument instrument = program.Instruments.FirstOrDefault((Instrument i) => i is IRobotInstrument);
            string text = "Plate On " + instrument.InstanceName;
            string procedureName = this.PutPlateProcedureName;
            if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
            {
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Register Incubation").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Barcode").BaseValue = "{" + text + "}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Incubation Time (min)").BaseValue = "{Time (min)}";
                instrumentCommand.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                InstrumentCommand instrumentCommand2 = instrument.Commands.First((InstrumentCommand c) => c.Name == "Put In Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Hotel").BaseValue = base.InstrumentInstanceName + " Hotel";
                instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Position").BaseValue = "{Shelf}";
                instrumentCommand2.UseProcessTimeForEstimatedDuration = true;
                InstrumentCommand instrumentCommand3 = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Find In Incubation").CreateNewInstance() as InstrumentCommand;
                instrumentCommand3.InputParameters.Variables.First((VariableBase v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand3.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand3.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                instrumentCommand3.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
                instrumentCommand3.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + this.GetNestVariableName() + "}";
                Procedure procedure = base.CreateProcedure(procedureName);
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });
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
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand2
                });
                RecordPlateMoveCommand recordPlateMoveCommand = new RecordPlateMoveCommand();
                recordPlateMoveCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Source Nest").BaseValue = text;
                recordPlateMoveCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Destination Nest").BaseValue = this.GetNestVariableName();
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = recordPlateMoveCommand
                });
            }
            procedureName = this.FindPlateProcedureName;
            if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
            {
                Procedure procedure2 = base.CreateProcedure(procedureName);
                InstrumentCommand instrumentCommand4 = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Find In Incubation").CreateNewInstance() as InstrumentCommand;
                instrumentCommand4.InputParameters.Variables.First((VariableBase v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand4.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand4.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                instrumentCommand4.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
                instrumentCommand4.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + this.GetNestVariableName() + "}";
                procedure2.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand4
                });
            }
            if (!program.Procedures.Any((Procedure p) => p.Title == this.GetPlateProcedureName))
            {
                Procedure procedure3 = base.CreateProcedure(this.GetPlateProcedureName);
                RecordPlateMoveCommand recordPlateMoveCommand2 = new RecordPlateMoveCommand();
                recordPlateMoveCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Source Nest").BaseValue = this.GetNestVariableName();
                recordPlateMoveCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Destination Nest").BaseValue = text;
                InstrumentCommand instrumentCommand5 = instrument.Commands.First((InstrumentCommand c) => c.Name == "Get From Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand5.InputParameters.Variables.First((VariableBase v) => v.Name == "Hotel").BaseValue = base.InstrumentInstanceName + " Hotel";
                instrumentCommand5.InputParameters.Variables.First((VariableBase v) => v.Name == "Position").BaseValue = "{Shelf}";
                instrumentCommand5.UseProcessTimeForEstimatedDuration = true;
                instrumentCommand5.IsAsyncronous = false;
                InstrumentCommand command2 = base.CreateCommand("Rotate To", new Dictionary<string, string>
                {
                    {
                        "Hotel Name",
                        "{Hotel Name}"
                    }
                });
                procedure3.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = command2
                });
                procedure3.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand5
                });
                procedure3.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = recordPlateMoveCommand2
                });
            }
        }
    }
}
