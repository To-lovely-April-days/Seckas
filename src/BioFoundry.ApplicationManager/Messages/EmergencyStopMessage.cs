using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class EmergencyStopMessage : Message
    {
        public EstopLevel EstopLevel { get; set; }

        public string Message { get; set; }

        public EmergencyStopMessage(object sender, EstopLevel estopLevel, string message)
            : base(sender)
        {
            EstopLevel = estopLevel;
            Message = message;
        }
    }
}
