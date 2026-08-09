using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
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
    public class ProgramChangeLog : ILogger, IDisposable, IPartImportsSatisfiedNotification
    {
        [Import]
        private LogMonitor LogMonitor;

        [Import]
        private ConfigurationManager ConfigurationManager;

        [Import]
        private IMessagingService MessagingService;

        private object Locker = new object();

        private List<EventType> EventTypesPrivate = new List<EventType> { EventType.ProgramChange };

        private bool IsEnabledPrivate;

        private string DateTimeFormat = "yyyyMMdd HHmmss";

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
            if (BootStrapCache.ProgramManager.CurrentProgram != null)
            {
                Log(logEvent.TimeStamp.ToString("MM/dd/yyyy HH:mm:ss.fff") + "," + logEvent.EventType.ToString() + "," + BootStrapCache.ProgramManager.CurrentProgram.DisplayName + "," + BootStrapCache.ProgramManager.User?.Name + ",\"" + logEvent.Text + "\"");
            }
        }

        private void Log(string text)
        {
            LogMonitor.AddToProgramChangeLog(text);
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
                    File.AppendAllText(FileName, text + Environment.NewLine);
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
            MessagingService.Subscribe(delegate (ProgramLoadedMessage m)
            {
                SetNewFileName(m.Program);
            });
            MessagingService.Subscribe(delegate (ProgramSavedMessage m)
            {
                SetNewFileName(m.Program);
            });
            string orDefault = ConfigurationManager.GetOrDefault("DiagnosticsLogFilePath", Program.DefaultDiagnosticLogsFolder);
            FileName = orDefault + "\\ProgramChangeLog.csv";
        }

        private void SetNewFileName(Program program)
        {
            string text = program.RootFilePath + program.DataFolder + "\\Change Logs\\";
            if (!Directory.Exists(text))
            {
                Directory.CreateDirectory(text);
            }
            FileName = text + "\\Change Log - " + program.DisplayName + " - " + DateTime.Now.ToString(DateTimeFormat) + ".csv";
        }
    }
}
