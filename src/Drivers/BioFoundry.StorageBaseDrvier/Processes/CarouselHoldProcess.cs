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
    public class CarouselHoldProcess : UniversalStorageHoldProcess
    {
        public override void OnBeginProgramUpdate(Program program)
        {
            base.BuildVariablesIfTheyDontExist(program);
            Instrument instrument = program.Instruments.FirstOrDefault((Instrument i) => i is IRobotInstrument);
            string text = "Plate On " + instrument.InstanceName;
            string procedureName = base.InstrumentInstanceName + "." + base.Name + ".Register Plate In Hold";
            if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
            {
                Procedure procedure = base.CreateProcedure(procedureName);
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Register Incubation").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Barcode").BaseValue = "{" + text + "}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Incubation Time (min)").BaseValue = "0";
                instrumentCommand.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                InstrumentCommand instrumentCommand2 = instrument.Commands.First((InstrumentCommand c) => c.Name == "Put In Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Hotel").BaseValue = base.InstrumentInstanceName + " Hotel";
                instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Position").BaseValue = "{Shelf}";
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
            procedureName = base.InstrumentInstanceName + "." + base.Name + ".Find Plate In Hold";
            if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
            {
                Procedure procedure2 = base.CreateProcedure(procedureName);
                InstrumentCommand instrumentCommand3 = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Find In Incubation").CreateNewInstance() as InstrumentCommand;
                instrumentCommand3.InputParameters.Variables.First((VariableBase v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand3.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand3.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                instrumentCommand3.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
                instrumentCommand3.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + this.GetNestVariableName() + "}";
                InstrumentCommand instrumentCommand4 = instrument.Commands.First((InstrumentCommand c) => c.Name == "Get From Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand4.InputParameters.Variables.First((VariableBase v) => v.Name == "Hotel").BaseValue = base.InstrumentInstanceName + " Hotel";
                instrumentCommand4.InputParameters.Variables.First((VariableBase v) => v.Name == "Position").BaseValue = "{Shelf}";
                instrumentCommand4.IsAsyncronous = true;
                procedure2.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand3
                });
                InstrumentCommand command2 = base.CreateCommand("Rotate To", new Dictionary<string, string>
                {
                    {
                        "Hotel Name",
                        "{Hotel Name}"
                    }
                });
                procedure2.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = command2
                });
                procedure2.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand4
                });
                RecordPlateMoveCommand recordPlateMoveCommand2 = new RecordPlateMoveCommand();
                recordPlateMoveCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Source Nest").BaseValue = this.GetNestVariableName();
                recordPlateMoveCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Destination Nest").BaseValue = text;
                procedure2.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = recordPlateMoveCommand2
                });
            }
        }
    }
}
