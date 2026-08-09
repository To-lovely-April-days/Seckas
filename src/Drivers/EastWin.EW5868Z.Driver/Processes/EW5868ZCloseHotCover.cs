using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EastWin.EW5868Z.Driver.Processes
{
    public class EW5868ZCloseHotCover : InstrumentProcess
    {
        public EW5868ZCloseHotCover()
        {
            base.Category = 0;
            base.Name = LanguageManager.Instance.GetLangValue("Close HotCover");
            base.ImageSource = "pack://application:,,,/EastWin.EW5868Z.Driver;component/Images/a4s.png";
            this.Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = LanguageManager.Instance.GetLangValue("Close HotCover"),
                    Description = "Close HotCover",
                }
            };

        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);

            string startProcedureName = base.InstrumentInstanceName +".Close HotCover";

            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {


                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == LanguageManager.Instance.GetLangValue("Close HotCover")).CreateNewInstance() as InstrumentCommand;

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
            string item = InstrumentInstanceName + ".Close HotCover";
            return new List<string>
            {
                item
            };
        }

    }
}
