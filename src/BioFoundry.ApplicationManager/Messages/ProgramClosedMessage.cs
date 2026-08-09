using BioFoundry.ApplicationManager.Programes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class ProgramClosedMessage : Message
    {
        public Program OldProgram { get; private set; }

        public ProgramClosedMessage(object sender, Program oldProgram)
            : base(sender)
        {
            OldProgram = oldProgram;
        }
    }
}
