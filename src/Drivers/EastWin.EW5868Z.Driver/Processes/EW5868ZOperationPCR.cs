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
using System.Text;
using System.Threading.Tasks;

namespace EastWin.EW5868Z.Driver.Processes
{
    public class EW5868ZOperationPCR:InstrumentProcess
    {
        public EW5868ZOperationPCR()
        {
            base.Category = 0;
            base.Name = LanguageManager.Instance.GetLangValue("Operation PCR");
            base.ImageSource = "pack://application:,,,/EastWin.EW5868Z.Driver;component/Images/a4s.png";

            ObservableCollection<ProcessExecutionStrategy> strategyCollection = new ObservableCollection<ProcessExecutionStrategy>();
            ProcessExecutionStrategy executionStrategy = new ProcessExecutionStrategy();
            executionStrategy.Name = "Default";
            executionStrategy.Description = "Executes the process.";


            ObservableCollection<VariableBase> varCollection = new ObservableCollection<VariableBase>()
            {
                   new StringVariable(LanguageManager.Instance.GetLangValue("FilePath"),"D:\\ProgramFiles\\eATC-S\\Config\\Config",false)
                   {
                         HelpText = "Operation PCR Script FilePath. ",
                         IsFile = true,
                   }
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
            if (!program.Variables.Any((VariableBase v) => v.Name == LanguageManager.Instance.GetLangValue("FilePath")))
            {
                program.Variables.Add(new StringVariable(LanguageManager.Instance.GetLangValue("FilePath"), "D:\\ProgramFiles\\eATC-S\\Config\\Config", false));
            }

            string startProcedureName = base.InstrumentInstanceName + ".OperationPCR";


            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {

                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name ==LanguageManager.Instance.GetLangValue("Operation PCR")).CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name ==  LanguageManager.Instance.GetLangValue("FilePath")).BaseValue = "{"+ LanguageManager.Instance.GetLangValue("FilePath")+"}";
              

                instrumentCommand.IsAsyncronous=false;
                Procedure procedure = base.CreateProcedure(startProcedureName);
                string nestVariableName = this.GetNestVariableName();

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
            string item = base.InstrumentInstanceName +  ".OperationPCR";
            return new List<string>
            {
                item
            };
        }
    }
}
