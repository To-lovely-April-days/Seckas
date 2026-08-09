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
    public class CloseDoorcoverProcess : InstrumentProcess
    {
        public CloseDoorcoverProcess()
        {
            base.Category = 0;
            base.Name = "Close Doorcover";
            base.ImageSource = "pack://application:,,,/Iomics.Centrifuge.Driver;component/Images/a4s.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Close Doorcover",
                    Description = "Close Doorcover",
                }
            };
           
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);
          
            string startProcedureName = base.InstrumentInstanceName +".Close Doorcover";
           
            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {
               
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Close Doorcover").CreateNewInstance() as InstrumentCommand;
               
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
            string item = InstrumentInstanceName + ".Close Doorcover";
            return new List<string>
            {
                item
            };
        }
       
    }
}
