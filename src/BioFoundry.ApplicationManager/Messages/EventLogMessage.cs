using BioFoundry.ApplicationManager.Loggers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class EventLogMessage : Message
    {
        public LogEvent LogEvent { get; private set; }

        public EventLogMessage(object sender, LogEvent logEvent)
            : base(sender)
        {
            LogEvent = logEvent;
        }
    }
}
