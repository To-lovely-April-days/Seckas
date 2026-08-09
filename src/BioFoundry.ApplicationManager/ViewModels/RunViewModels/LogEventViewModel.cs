using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.ViewModels
{
    [Export]
    public class LogEventViewModel : BindableBase, IPartImportsSatisfiedNotification
    {
        [Import]
        private IMessagingService MessagingService;

        private ConcurrentQueue<LogEvent> LogEventsPrivate = new ConcurrentQueue<LogEvent>();

        private bool ShowTracePrivate = true;

        private bool ShowOperationPrivate = true;

        private bool ShowErrorPrivate = true;

        private bool DisplayTimestampPrivate = true;

        private bool DisplayErrorIconsPrivate;

        private string TraceTextColorPrivate = "Black";

        private string OperationTextColorPrivate = "Black";

        private string ErrorTextColorPrivate = "Red";

        public ConcurrentQueue<LogEvent> LogEvents => SortEvents(LogEventsPrivate);

        public bool ShowTrace
        {
            get
            {
                return ShowTracePrivate;
            }
            set
            {
                if (ShowTracePrivate != value)
                {
                    SetProperty(ref ShowTracePrivate, value);
                    RaisePropertyChanged("LogEvents");
                }
            }
        }

        public bool ShowOperation
        {
            get
            {
                return ShowOperationPrivate;
            }
            set
            {
                if (ShowOperationPrivate != value)
                {
                    SetProperty(ref ShowOperationPrivate, value);
                    RaisePropertyChanged("LogEvents");
                }
            }
        }

        public bool ShowError
        {
            get
            {
                return ShowErrorPrivate;
            }
            set
            {
                if (ShowErrorPrivate != value)
                {
                    SetProperty(ref ShowErrorPrivate, value);
                    RaisePropertyChanged("LogEvents");
                }
            }
        }

        public bool DisplayTimestamp
        {
            get
            {
                return DisplayTimestampPrivate;
            }
            set
            {
                if (DisplayTimestampPrivate != value)
                {
                    SetProperty(ref DisplayTimestampPrivate, value);
                    RaisePropertyChanged("LogEvents");
                }
            }
        }

        public bool DisplayErrorIcons
        {
            get
            {
                return DisplayErrorIconsPrivate;
            }
            set
            {
                if (DisplayErrorIconsPrivate != value)
                {
                    SetProperty(ref DisplayErrorIconsPrivate, value);
                    RaisePropertyChanged("LogEvents");
                }
            }
        }

        public string TraceTextColor
        {
            get
            {
                return TraceTextColorPrivate;
            }
            set
            {
              SetProperty(ref TraceTextColorPrivate, value);
            }
        }

        public string OperationTextColor
        {
            get
            {
                return OperationTextColorPrivate;
            }
            set
            {
              SetProperty(ref OperationTextColorPrivate, value);
            }
        }

        public string ErrorTextColor
        {
            get
            {
                return ErrorTextColorPrivate;
            }
            set
            {
              SetProperty(ref ErrorTextColorPrivate, value);
            }
        }

        private ConcurrentQueue<LogEvent> SortEvents(ConcurrentQueue<LogEvent> logEvents)
        {
            ConcurrentQueue<LogEvent> concurrentQueue = new ConcurrentQueue<LogEvent>();
            foreach (LogEvent logEvent in logEvents)
            {
                if (ShowTrace && logEvent.EventType == EventType.Trace)
                {
                    concurrentQueue.Enqueue(logEvent);
                }
                else if (ShowOperation && logEvent.EventType == EventType.Operation)
                {
                    concurrentQueue.Enqueue(logEvent);
                }
                else if (ShowError && logEvent.EventType == EventType.Error)
                {
                    concurrentQueue.Enqueue(logEvent);
                }
            }
            return concurrentQueue;
        }

        public void OnImportsSatisfied()
        {
            MessagingService.Subscribe(delegate (EventLogMessage m)
            {
                LogEventsPrivate.Enqueue(m.LogEvent);
                while (LogEventsPrivate.Count > 100)
                {
                    LogEventsPrivate.TryDequeue(out var _);
                }
                RaisePropertyChanged("LogEvents");
            });
        }
    }
}
