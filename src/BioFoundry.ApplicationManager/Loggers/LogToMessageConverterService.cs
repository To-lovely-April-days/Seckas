using BioFoundry.ApplicationManager.Messages;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Loggers
{
    [Export(typeof(ILogger))]
    public class LogToMessageConverterService : ILogger, IDisposable
    {
        private IMessagingService MessagingService;

        private List<EventType> EventTypesPrivate = new List<EventType>(Enum.GetValues(typeof(EventType)).Cast<EventType>());

        public bool IsEnabled { get; set; }

        public ObservableCollection<LogEvent> LogEvents { get; private set; }

        public List<EventType> EventTypes => EventTypesPrivate;

        public LogToMessageConverterService()
        {
            LogEvents = new ObservableCollection<LogEvent>();
        }

        public void Dispose()
        {
        }

        public void Log(LogEvent logEvent)
        {
            if (MessagingService == null)
            {
                MessagingService = BootStrapper.GetInstance<IMessagingService>();
            }
            MessagingService.Publish(new EventLogMessage(this, logEvent));
        }
    }
}
