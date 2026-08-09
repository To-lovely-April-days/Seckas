using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

namespace Bioer.FQd_96APCR.Driver.Processes
{  
    public class FQD_96APCROpenDoorProcess : InstrumentProcess
	{ 
        public string openDoorName => InstrumentInstanceName + "."+ LanguageManager.Instance.GetLangValue("Open Door");
        //protected override ProcessStatus GetStatusInternal()
        //{
        //    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
        //    return ProcessStatus.NotApplicable;
        //}

        public FQD_96APCROpenDoorProcess()
		{ 
            base.Category = ProcessCategory.NonPlateProcess; 
			base.Name = LanguageManager.Instance.GetLangValue("Open Door");
			base.ImageSource = "pack://application:,,,/Bioer.FQD_96APCR.Driver;component/Images/FQD_96APCR.png";
			this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
			{
                 new ProcessExecutionStrategy
                    {
                        Name = LanguageManager.Instance.GetLangValue("Open Door"),
                        Description = LanguageManager.Instance.GetLangValue("make sure the door of PCR is opened"),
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
				InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == LanguageManager.Instance.GetLangValue("Open Door")).CreateNewInstance() as InstrumentCommand;
				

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
