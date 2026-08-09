using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Loggers
{
    [Export(typeof(ILogger))]
    public class InstrumentTraceLog : ILogger, IDisposable, IPartImportsSatisfiedNotification
    {
        [Import]
        private LogMonitor LogMonitor;

        [Import]
        private ConfigurationManager ConfigurationManager;

        private object Locker = new object();

        private List<EventType> EventTypesPrivate = new List<EventType> { EventType.InstrumentTrace };

        private bool IsEnabledPrivate = true;

        public string FileName { get; set; }

        public List<EventType> EventTypes => EventTypesPrivate;

        public bool IsEnabled
        {
            get
            {
                return IsEnabledPrivate;
            }
            set
            {
                IsEnabledPrivate = value;
            }
        }

        public void Dispose()
        {
        }

        public void Log(LogEvent logEvent)
        {
            Log(logEvent.TimeStamp.ToString("MM/dd/yyyy HH:mm:ss.fff") + "," + logEvent.EventType.ToString() + "," + logEvent.Text);
        }

        private void Log(string text)
        {
            LogMonitor.AddToInstrumentTraceLog(text);
            if (string.IsNullOrEmpty(FileName))
            {
                return;
            }
            lock (Locker)
            {
                int num = 0;
                while (!TryLog(text) && num < 11)
                {
                    num++;
                }
            }
        }

        private bool TryLog(string text)
        {
            try
            {
                if (!string.IsNullOrEmpty(FileName))
                {
                    File.AppendAllText(FileName, text);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        public void OnImportsSatisfied()
        {
            string orDefault = ConfigurationManager.GetOrDefault("DiagnosticsLogFilePath", Program.DefaultDiagnosticLogsFolder);
            FileName = orDefault + "\\InstrumentTrace.csv";
        }
    }
}
