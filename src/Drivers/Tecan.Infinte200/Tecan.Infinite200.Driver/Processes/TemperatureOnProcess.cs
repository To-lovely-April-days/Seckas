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
using System.Text;
using System.Threading.Tasks;

namespace Tecan.Infinite200.Driver.Processes
{
    public class TemperatureOnProcess:InstrumentProcess
    {

        public TemperatureOnProcess()
        {
            base.Category = 0;
            base.Name = "TemperatureOn";
            base.ImageSource = "pack://application:,,,/Tecan.Infinite200.Driver;component/Images/a4s.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "TemperatureOn",
                    Description = "TemperatureOn",
                }
            };

        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);

            string startProcedureName = base.InstrumentInstanceName +".TemperatureOn";

            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {


                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "TemperatureOn").CreateNewInstance() as InstrumentCommand;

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
            string item = InstrumentInstanceName + ".TemperatureOn";
            return new List<string>
            {
                item
            };
        }
    }
}
