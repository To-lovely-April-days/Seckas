using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class ProcedureCompleteMessage : Message
    {
        public string ProcedureName { get; set; }

        public DateTime Time { get; set; }

        public ProcedureCompleteMessage(object sender, string procedureName, DateTime time)
            : base(sender)
        {
            ProcedureName = procedureName;
            Time = time;
        }
    }
}
