using BioFoundry.ApplicationManager.Loggers;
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
    public class EndProcedureCommand : Command
    {
        public EndProcedureCommand()
        {
            base.Name = "Exit Procedure";
            base.ImageLocation = "/BioFoundry.ApplicationManager;component/Images/EndProcedure.png";
            PaletteIndex = double.MaxValue;
            base.Info = "Ends the currently executing procedure. Used to leave a procedure before the end is reached.";
        }

        public override void Execute()
        {
            Log.WriteLine(EventType.Operation, this, "Ending Procedure");
        }

        public override void SimulateExecution()
        {
            Execute();
        }

        public override Command CreateNewInstance()
        {
            return new EndProcedureCommand();
        }
    }
}
