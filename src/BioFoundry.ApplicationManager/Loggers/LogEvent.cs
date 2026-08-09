using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Loggers
{
    [DataContract]
    public class LogEvent
    {
        private static Clock ClockPrivate;

        private static Clock Clock
        {
            get
            {
                if (ClockPrivate == null)
                {
                    if (BootStrapper.HasBeenInitialized)
                    {
                        try
                        {
                            ClockPrivate = BootStrapper.GetInstance<Clock>();
                        }
                        catch
                        {
                            ClockPrivate = new Clock();
                        }
                    }

                    ClockPrivate = new Clock();
                }

                return ClockPrivate;
            }
        }

        [DataMember]
        public EventType EventType { get; private set; }

        [DataMember]
        public DateTime TimeStamp { get; private set; }

        [DataMember]
        public string Text { get; private set; }

        public LogEvent(EventType eventType, string text)
        {
            EventType = eventType;
            TimeStamp = Clock.Now;
            Text = text;
        }

        public override string ToString()
        {
            if (EventType == EventType.Operation)
            {
                return TimeStamp.ToString("MM/dd/yyyy HH:mm:ss.fff") + ": " + Text;
            }

            return TimeStamp.ToString("MM/dd/yyyy HH:mm:ss.fff") + " (" + EventType.ToString() + "): " + Text;
        }
    }
}
