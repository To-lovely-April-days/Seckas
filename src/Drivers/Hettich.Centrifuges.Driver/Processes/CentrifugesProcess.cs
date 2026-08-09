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
using System.Text;
using System.Threading.Tasks;

namespace Hettich.Centrifuges.Driver.Processes
{
    public class CentrifugesProcess : InstrumentProcess
    {
        public CentrifugesProcess()
        {
            base.Category = ProcessCategory.Standard;
            base.Name = "Centrifuges";
            base.ImageSource = "pack://application:,,,/Hettich.Centrifuges.Driver;component/Images/Centrifuges.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                 new ProcessExecutionStrategy
                    {
                        Name = "Centrifuges",
                        Description = LanguageManager.Instance.GetLangValue("make sure the door of Centrifuges is opened"),
                        Parameters = new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new NumberVariable(LanguageManager.Instance.GetLangValue("programNumber"),true,1,89)
                                {
                                    HelpText = "OK",
                                },
                                new NumberVariable(LanguageManager.Instance.GetLangValue("PlacementMode"),true,1,3)
                                {
                                    HelpText = "1: Position1 & Position3 ;2: Position2 & Position4;3:Position1 & Position2 & Position3 & Position4",
                                }, 
                            }
                           
                        }
                    }
            };
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);

            
            if (!base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Plate On " + base.InstrumentInstanceName))
            {
                base.ProgramManager.CurrentProgram.Variables.Add(new StringVariable("Plate On " + base.InstrumentInstanceName));
            }
            string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {
                Procedure procedure = Procedure.Create(startProcedureName, program, open: false);
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == LanguageManager.Instance.GetLangValue("Centrifuges")).CreateNewInstance() as InstrumentCommand;

                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("Run Time(s)")).BaseValue = "{" + LanguageManager.Instance.GetLangValue("Run Time(s)") + "}";
                instrumentCommand.IsAsyncronous = true;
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
                   base.InstrumentInstanceName + "." + base.Name + ".Start"
        };
        }
    }
}
