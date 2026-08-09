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

namespace Liquid.Biomek.Fxp.Driver.Processes
{  
    public class BiomekFxpExcuteProcess : InstrumentProcess
	{ 
        public string openDoorName => InstrumentInstanceName + ".Open Door";
        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
            return ProcessStatus.NotApplicable;
        }

        public BiomekFxpExcuteProcess()
		{ 
            base.Category = ProcessCategory.NonPlateProcess; 
			base.Name = "BiomekFxpExcute";
			base.ImageSource = "pack://application:,,,/Odo.007Sealer.Driver;component/Images/a4s.png";
			this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
			{
                 new ProcessExecutionStrategy
                    {
                        Name = "BiomekFxpExcute",
                        Description = "make sure the door of sealer is opened",
                        Parameters = new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                
                                new BooleanVariable("Need Open", initialValue: true)
                                {
                                    HelpText = "If true, system must check the door was opened"
                                }
                            
                            }
                        }
                    }
            };
		}

		public override void OnBeginProgramUpdate(Program program)
		{ 
            if (!program.Procedures.Any((Procedure p) => p.Title == openDoorName))
			{
				InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Motor Shuttle Open").CreateNewInstance() as InstrumentCommand;
				

				Procedure procedure = base.CreateProcedure(openDoorName);
				

                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });
              
			}

        }

        public override List<string> GetRunProcedureNames()
        { 
            return new List<string>
            {
                openDoorName
            };
        }

    }
}
