using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class ProgramRunMessage : Message
    {
        public DateTime RunTime { get; set; }

        public ProgramRunMessage(object sender)
            : base(sender)
        {
            RunTime = DateTime.UtcNow;
        }
    }
}
