using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Loggers
{
    public interface ILogger : IDisposable
    {
        bool IsEnabled { get; set; }

        List<EventType> EventTypes { get; }

        void Log(LogEvent logEvent);
    }
}
