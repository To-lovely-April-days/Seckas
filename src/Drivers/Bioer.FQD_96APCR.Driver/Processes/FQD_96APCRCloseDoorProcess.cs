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
using BioFoundry.Controls.Languages;

namespace Bioer.FQd_96APCR.Driver.Processes
{  
    public class FQD_96APCRCloseDoorProcess : InstrumentProcess
	{ 
        public string closeDoorName => InstrumentInstanceName + "."+ LanguageManager.Instance.GetLangValue("Close Door");
        protected override ProcessStatus GetStatusInternal()
        {
            ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
            return ProcessStatus.NotApplicable;
        }

        public FQD_96APCRCloseDoorProcess()
		{ 
            base.Category = ProcessCategory.NonPlateProcess; 
			base.Name = LanguageManager.Instance.GetLangValue("Close Door");
			base.ImageSource = "pack://application:,,,/Bioer.FQD_96APCR.Driver;component/Images/FQD_96APCR.png";
			this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
			{
                 new ProcessExecutionStrategy
                    {
                        Name = LanguageManager.Instance.GetLangValue("Close Door"),
                        Description = "make sure the door of PCR is closed",
                        Parameters = new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                
                                new BooleanVariable("Need Close", initialValue: true)
                                {
                                    HelpText = "If true, system must check the door was Closed"
                                }
                            
                            }
                        }
                    }

            };



           
            
        }

		public override void OnBeginProgramUpdate(Program program)
		{ 
            if (!program.Procedures.Any((Procedure p) => p.Title == closeDoorName))
			{
				InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == LanguageManager.Instance.GetLangValue("Close Door")).CreateNewInstance() as InstrumentCommand;
				

				Procedure procedure = base.CreateProcedure(closeDoorName);
				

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
                closeDoorName
            };
        }

    }
}
