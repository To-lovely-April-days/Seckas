using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class ProgramPauseMessage : Message
    {
        public DateTime PauseTime { get; set; }

        public ProgramPauseMessage(object sender)
            : base(sender)
        {
            PauseTime = DateTime.UtcNow;
        }
    }
}
