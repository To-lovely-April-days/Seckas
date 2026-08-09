using BioFoundry.ApplicationManager.Programes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class ProgramLoadedMessage : Message
    {
        public Program Program { get; private set; }

        public ProgramLoadedMessage(object sender, Program program)
            : base(sender)
        {
            Program = program;
        }
    }
}
