using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Tecan.Infinite200.Driver.Processes
{
    public class StartProcess:InstrumentProcess
    {
        public StartProcess()
        {
            base.Category = ProcessCategory.Standard;
            base.Name = "Start";
            base.ImageSource = "pack://application:,,,/Iomics.Centrifuge.Driver;component/Images/a4s.png";

            ObservableCollection<ProcessExecutionStrategy> strategyCollection = new ObservableCollection<ProcessExecutionStrategy>();
            ProcessExecutionStrategy executionStrategy = new ProcessExecutionStrategy();
            executionStrategy.Name = "Default";
            executionStrategy.Description = "Executes the process.";


            ObservableCollection<VariableBase> varCollection = new ObservableCollection<VariableBase>()
            {
                             new  NumberVariable(LanguageManager.Instance.GetLangValue("CentriMode"),true,0,1,0)
                            {

                              HelpText = "Mode of operation of centrifuges ",

                            },
                            new  NumberVariable(LanguageManager.Instance.GetLangValue("CentriSec (Sec)"),true,0,int.MaxValue,60)
                            {
                                   HelpText = "Centrifuge execution time ",

                            },
                            new  NumberVariable(LanguageManager.Instance.GetLangValue("CentriSpeed (rpm)"),true,0,4200,60)
                            {
                                   HelpText = "Centrifuge execution Speed ",

                            },
                             new  NumberVariable(LanguageManager.Instance.GetLangValue("CentriRamp (rpm)"),true,0,4200,10)
                            {
                                   HelpText = "Centrifuge execution accelerations ",

                            },
                              new  NumberVariable(LanguageManager.Instance.GetLangValue("CentriTimeout (Min)"),true, 0, int.MaxValue, 120)
                            {
                                   HelpText = "Centrifuge execution accelerations ",

                            },
            };

            Parameters parameters = new Parameters();
            parameters.Variables = varCollection;
            executionStrategy.Parameters = parameters;

            strategyCollection.Add(executionStrategy);
            base.Strategies = strategyCollection;
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);
            //if (!program.Variables.Any((VariableBase v) => v.Name ==LanguageManager.Instance.GetLangValue("CentriMode")))
            //{
            //    program.Variables.Add(new NumberVariable(LanguageManager.Instance.GetLangValue("CentriMode"), true, 0, 1, 0));
            //}
            if (!program.Variables.Any((VariableBase v) => v.Name ==LanguageManager.Instance.GetLangValue("CentriSec (Sec)")))
            {
                program.Variables.Add(new NumberVariable(LanguageManager.Instance.GetLangValue("CentriSec (Sec)"), true, 0, int.MaxValue, 60));
            }
            if (!program.Variables.Any((VariableBase v) => v.Name ==LanguageManager.Instance.GetLangValue("CentriSpeed (rpm)")))
            {
                program.Variables.Add(new NumberVariable(LanguageManager.Instance.GetLangValue("CentriSpeed (rpm)"), true, 0, 4200, 60));
            }
            if (!program.Variables.Any((VariableBase v) => v.Name ==LanguageManager.Instance.GetLangValue("CentriRamp (rpm)")))
            {
                program.Variables.Add(new NumberVariable(LanguageManager.Instance.GetLangValue("CentriRamp (rpm)"), true, 0, 150, 10));
            }
            if (!program.Variables.Any((VariableBase v) => v.Name ==LanguageManager.Instance.GetLangValue("CentriTimeout (Min)")))
            {
                program.Variables.Add(new NumberVariable(LanguageManager.Instance.GetLangValue("CentriTimeout (Min)"), true, 0, int.MaxValue, 120));
            }
            string startProcedureName = base.InstrumentInstanceName + ".Start";


            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name ==  LanguageManager.Instance.GetLangValue("Start")).CreateNewInstance() as InstrumentCommand;
                //instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("CentriMode")).BaseValue = "{"+LanguageManager.Instance.GetLangValue("CentriMode")+"}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("CentriSec (Sec)")).BaseValue = "{"+LanguageManager.Instance.GetLangValue("CentriSec (Sec)")+"}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("CentriSpeed (rpm)")).BaseValue = "{"+LanguageManager.Instance.GetLangValue("CentriSpeed (rpm)")+"}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("CentriRamp (rpm)")).BaseValue = "{"+LanguageManager.Instance.GetLangValue("CentriRamp (rpm)")+"}";
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("CentriTimeout (Min)")).BaseValue = "{"+LanguageManager.Instance.GetLangValue("CentriTimeout (Min)")+"}";
                instrumentCommand.IsAsyncronous=false;
                Procedure procedure = base.CreateProcedure(startProcedureName);


                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });

            }
        }

        protected override ProcessStatus GetStatusInternal()
        {
            return base.GetStatusInternal();
        }
        public override List<string> GetRunProcedureNames()
        {
            string item = InstrumentInstanceName + ".Start";
            return new List<string>
            {
                item
            };
        }
    }
}
