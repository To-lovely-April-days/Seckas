using BioFoundry.ApplicationManager.Managers;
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
    [Export]
    [Export(typeof(ILogger))]
    public class FileLogger : ILogger, IDisposable
    {
        private object Locker = new object(); 
        public const string SplitFileConfigurationKey = "SplitFiles"; 
        public const string MaxFileLengthInMbConfigurationKey = "MaxFileLength"; 
        public const string UseLegacyLogFormatConfigurationKey = "UseLegacyLogFormat"; 
        private ConfigurationManager ConfigurationManager; 
        private List<EventType> EventTypesPrivate = new List<EventType>(Enum.GetValues(typeof(EventType)).Cast<EventType>()); 
        private int FileCounter = 1; 
        private int SplitCheckCount; 
        private LogMonitor LogMonitor;

        private bool UseLegacyLogFormat
        {
            get
            {
                if (ConfigurationManager == null)
                {
                    ConfigurationManager = BootStrapper.GetInstance<ProgramManager>().GlobalConfigurationManager;
                }
                if (ConfigurationManager != null)
                {
                    if (!ConfigurationManager.ContainsKey("UseLegacyLogFormat"))
                    {
                        ConfigurationManager.Create("UseLegacyLogFormat", value: false);
                    }
                    return ConfigurationManager.GetOrDefault("UseLegacyLogFormat", defaultValue: false);
                }
                return false;
            }
        }

        public bool IsEnabled { get; set; } = true;


        public List<EventType> EventTypes
        {
            get
            {
                return EventTypesPrivate;
            }
            set
            {
                EventTypesPrivate = value;
            }
        }

        public string FileName { get; set; }

        public FileLogger()
        {
            LogMonitor = BootStrapper.GetInstance<LogMonitor>();
        }

        public void Dispose()
        {
        }

        public void Log(LogEvent logEvent)
        {
            if (IsEnabled)
            {
                string text = (UseLegacyLogFormat ? "" : $" - {logEvent.EventType}");
               
                Log(logEvent.TimeStamp.ToString("MM/dd/yyyy HH:mm:ss.fff") + text + " - " + logEvent.Text);
            }
        }

        private void Log(string text)
        {
            LogMonitor.AddToDiagnosticsLog(text);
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
                    SplitCheckCount++;
                    if (SplitCheckCount > 300)
                    {
                        CheckToSeeIfItIsTimeToSplitTheLogFile();
                        SplitCheckCount = 0;
                    }
                   
                    File.AppendAllText(FileName, text);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        private void CheckToSeeIfItIsTimeToSplitTheLogFile()
        {
            if (ConfigurationManager == null)
            {
                ConfigurationManager = BootStrapper.GetInstance<ProgramManager>().GlobalConfigurationManager;
            }
            if (!ConfigurationManager.ContainsKey("SplitFiles"))
            {
                ConfigurationManager.Create("SplitFiles", value: false);
            }
            if (ConfigurationManager.GetOrDefault("SplitFiles", defaultValue: true) && File.Exists(FileName))
            {
                FileInfo fileInfo = new FileInfo(FileName);
                if (!ConfigurationManager.ContainsKey("MaxFileLength"))
                {
                    ConfigurationManager.Create("MaxFileLength", 50);
                }
                if ((double)fileInfo.Length > 1000000.0 * ConfigurationManager.GetOrDefault("MaxFileLength", 50.0))
                {
                    FileName = GetSecondFilePath(FileName);
                }
            }
        }

        private string GetSecondFilePath(string FileName)
        {
            FileCounter++;
            char[] separator = new char[1] { '.' };
            string[] array = FileName.Split(separator);
            if (array.Length == 2)
            {
                FileCounter = 1;
                ref string reference = ref array[0];
                reference = reference + "." + FileCounter;
            }
            else
            {
                array[array.Length - 2] = FileCounter.ToString();
            }
            string text = string.Empty;
            string[] array2 = array;
            foreach (string text2 in array2)
            {
                text = text + text2 + ".";
            }
            return text.Trim('.');
        }
    }
}
