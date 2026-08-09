using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class ProgramStopMessage : Message
    {
        public ProgramStopMessage(object sender)
            : base(sender)
        {
        }
    }
}
