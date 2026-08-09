using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

namespace Tecan.Infinite200.Driver.Processes
{
    public class PlateOutProcess : InstrumentProcess
    {
        public PlateOutProcess()
        {
            base.Category = 0;
            base.Name = "PlateOut";
            base.ImageSource = "pack://application:,,,/Tecan.Infinite200.Driver;component/Images/a4s.png";
            base.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "PlateOut",
                    Description = "PlateOut",
                }
            };

        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);

            string startProcedureName = base.InstrumentInstanceName +".PlateOut";

            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {


                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "PlateOut").CreateNewInstance() as InstrumentCommand;

                instrumentCommand.IsAsyncronous=false;
                Procedure procedure = base.CreateProcedure(startProcedureName);
                string nestVariableName = this.GetNestVariableName();
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });

            }
        }


        public override List<string> GetRunProcedureNames()
        {
            string item = InstrumentInstanceName + ".PlateOut";
            return new List<string>
            {
                item
            };
        }
    }
}
