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
using System.Text;
using System.Threading.Tasks;

namespace Test2.LiquidTransferWorkstation.Driver
{
    public class OccpiedProcess : InstrumentProcess
    {
        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
            return ProcessStatus.NotApplicable;
        }

        public OccpiedProcess()
        {
            base.Category = ProcessCategory.NonPlateProcess;
            base.Name = "OccpiedProcess";
            base.ImageSource = "pack://application:,,,/Test2.LiquidTransferWorkstation.Driver;component/Images/Icon.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "Go to Empty",
                    Description = "Executes the Go to Empty",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                     
                             new StringVariable("Time consumption","1000")
                            {
                                HelpText="Variable containing the barcode."
                            }
                        }
                    }
                }
            };
        }


        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);

            string procedureName = InstrumentInstanceName +$".{base.Name}.Start";
            if (!program.Procedures.Any((Procedure p) => p.Title == procedureName))
            {
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Occpied").CreateNewInstance() as InstrumentCommand;
               
                Procedure procedure = base.CreateProcedure(procedureName);


                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });

            }
        }

    }
}
