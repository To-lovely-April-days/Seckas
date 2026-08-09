using BioFoundry.ApplicationManager.Programes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class ProgramSavedMessage : Message
    {
        public Program Program { get; set; }

        public string ProgramName { get; set; }

        public ProgramSavedMessage(object sender, Program program)
            : base(sender)
        {
            Program = program;
            ProgramName = program.DisplayName;
        }
    }
}
