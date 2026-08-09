using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Commands
{
    [Export(typeof(Command))]
    public class EndProgramCommand : Command
    {
        public EndProgramCommand()
        {
            base.Name = "End Program";
            base.ImageLocation = "/BioFoundry.ApplicationManager;component/Images/EndProgram.png";
            PaletteIndex = double.MaxValue;
            base.Info = "Ends the currently executing program. Similar to hitting the Stop button.";
        }

        public override void Execute()
        {
            Log.WriteLine(EventType.Operation, this, "Ending Program");
            ProgramManager instance = BootStrapper.GetInstance<ProgramManager>();
            if (instance == null || instance.CurrentProgram == null)
            {
                return;
            }
            foreach (WorkcellProcess assay in instance.CurrentProgram.Assays)
            {
                AssayStatus workcellProcessStatus = WorkcellProcessStatusManager.GetWorkcellProcessStatus(assay);
                if (workcellProcessStatus == AssayStatus.Running || workcellProcessStatus == AssayStatus.Suspended || workcellProcessStatus == AssayStatus.Postponed)
                {
                    instance.CurrentProgram.ScheduleDataTableManager.SetStatus(assay, AssayStatus.Complete);
                }
            }
        }

        public override void SimulateExecution()
        {
            Execute();
        }

        public override Command CreateNewInstance()
        {
            return new EndProgramCommand();
        }
    }
}
