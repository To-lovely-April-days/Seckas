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

namespace Bioer.FQD_96APCR.Driver.Processes
{
    public class FQD_96APCRProcess : InstrumentProcess
    {

        //protected override ProcessStatus GetStatusInternal()
        //{
        //    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
        //    return ProcessStatus.NotApplicable;
        //}
        string fqdDefaultName = DateTime.Now.ToString("yyyyMMddHHmm") + ".fqd";
        string xlsDefaultName = DateTime.Now.ToString("yyyyMMddHHmm") + ".xls";
        public FQD_96APCRProcess()
        {
            base.Category = ProcessCategory.Standard;
            base.Name = "QPCR";
            base.ImageSource = "pack://application:,,,/Bioer.FQD_96APCR.Driver;component/Images/FQD_96APCR.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                 new ProcessExecutionStrategy
                    {
                        Name = "QPCR",
                        Description = LanguageManager.Instance.GetLangValue("make sure the door of PCR is opened"),
                        Parameters = new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                
                                new StringVariable(LanguageManager.Instance.GetLangValue("Catalog"),"C:\\Bioer\\Gene9660\\bin")
                                {
                                    HelpText = "If true, system must check the door was opened",
                                },

                                new StringVariable(LanguageManager.Instance.GetLangValue("XmlName"),"")
                                {
                                    HelpText = "If true, system must check the door was opened",
                                    IsFile = true,
                                },
                                new StringVariable(LanguageManager.Instance.GetLangValue("FqdName"), fqdDefaultName)
                                {
                                    HelpText = "If true, system must check the door was opened",
                                },
                                new StringVariable(LanguageManager.Instance.GetLangValue("XlsName") , xlsDefaultName)
                                {
                                    HelpText = "If true, system must check the door was opened",
                                },
                                new NumberVariable(LanguageManager.Instance.GetLangValue("MaxDelay(min)"),true,0,9999,180)
                                {
                                HelpText = "OK,MaxDelay"
                                }
                            }
                        }
                    }
            };
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);

            if (!program.Variables.Any((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("Catalog") ))
            {
                program.Variables.Add(new StringVariable(LanguageManager.Instance.GetLangValue("Catalog"), "C:\\Bioer\\Gene9660\\bin")
                {
                    HelpText = "Catalog withou path"
                });
            }

            if (!program.Variables.Any((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("XmlName")))
            {
                program.Variables.Add(new StringVariable(LanguageManager.Instance.GetLangValue("XmlName"), "")
                {
                    HelpText = "xml name withou path"
                });
            }

            if (!program.Variables.Any((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("FqdName")))
            {
                program.Variables.Add(new StringVariable(LanguageManager.Instance.GetLangValue("FqdName"), fqdDefaultName)
                {
                    HelpText = "fqd name withou path"
                });
            }

            if (!program.Variables.Any((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("XlsName")))
            {
                program.Variables.Add(new StringVariable(LanguageManager.Instance.GetLangValue("XlsName"), xlsDefaultName)
                {
                    HelpText = "XlsName name withou path"
                });
            }

            if (!program.Variables.Any((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("MaxDelay(min)")))
            {
                program.Variables.Add(new NumberVariable(LanguageManager.Instance.GetLangValue("MaxDelay(min)"), true,0,9999,180)
                {
                    HelpText = "XlsName name withou path"
                });
            }

            if (!base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Plate On " + base.InstrumentInstanceName))
            {
                base.ProgramManager.CurrentProgram.Variables.Add(new StringVariable("Plate On " + base.InstrumentInstanceName));
            }
            string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {
                Procedure procedure = Procedure.Create(startProcedureName, program, open: false);
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == LanguageManager.Instance.GetLangValue("Operation PCR")).CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("Catalog")).BaseValue = "{" + LanguageManager.Instance.GetLangValue("Catalog") +"}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("XmlName")).BaseValue = "{" + LanguageManager.Instance.GetLangValue("XmlName") + "}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("FqdName")).BaseValue = "{" + LanguageManager.Instance.GetLangValue("FqdName") + "}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("XlsName")).BaseValue = "{" + LanguageManager.Instance.GetLangValue("XlsName") + "}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("MaxDelay(min)")).BaseValue = "{" + LanguageManager.Instance.GetLangValue("MaxDelay(min)") + "}";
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
