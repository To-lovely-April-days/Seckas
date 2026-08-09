using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class RequestProgramStopMessage : Message
    {
        public RequestProgramStopMessage(object sender)  : base(sender)
        {
        }
    }
}
