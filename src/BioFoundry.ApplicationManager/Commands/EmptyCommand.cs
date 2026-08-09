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
    public class EmptyCommand : Command, IViewable
    {
        public EmptyCommand()
        {
            base.ShowInPalette = false;
            base.Name = "";
            base.ImageLocation = "pack://application:,,,/BioFoundry.Controls;component/Images/blank.png";
        }

        public override void Execute()
        {
        }

        public override void SimulateExecution()
        {
            Execute();
        }

        public override Command CreateNewInstance()
        {
            return new EmptyCommand();
        }

        public object GetView(ViewContext context)
        {
            return string.Empty;
        }
    }
}
