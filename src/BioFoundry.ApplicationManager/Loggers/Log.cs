using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Base.Common; 
using System;
using System.Collections.Generic; 
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Loggers
{
    /// <summary>
    /// 记录日志
    /// </summary>
    public static class Log
    { 
        public static bool SkipLogging { get; set; } 
        public static bool LogGuids { get; set; }
        public static bool LogTraceEvents { get; set; }

        public static List<ILogger> Loggers { get; set; } 
        public static string ProgramChangeLogContext { get; set; }
         
        private static LogMonitor _LogMonitor;
        public static LogMonitor LogMonitor
        {
            get
            {
                if (_LogMonitor == null)
                {
                    _LogMonitor = BootStrapper.GetInstance<LogMonitor>();
                } 
                return _LogMonitor;
            }
        }

        static Log()
        {
            ProgramChangeLogContext = "";
            Loggers = new List<ILogger>();
        }

        internal static void Dispose()
        {
            if (Loggers == null)
            {
                return;
            }

            foreach (ILogger logger in Loggers)
            {
                logger.Dispose();
            }

            Loggers.Clear();
        }

        public static void RegisterLogger(ILogger logger)
        {
            if (!Loggers.Contains(logger))
            {
                Loggers.Add(logger);
            }
        }

        public static void Write(EventType eventType, string text)
        {
            if (SkipLogging || (!LogTraceEvents && (eventType == EventType.Trace || eventType == EventType.Debug)))
            {
                return;
            }

            LogEvent logEvent = new LogEvent(eventType, text);
            foreach (ILogger logger in Loggers)
            {
                if (logger.EventTypes.Contains(eventType))
                {
                    logger.Log(logEvent);
                }
            }
        }

        public static void WriteLine(EventType eventType, string text)
        {
            if (!SkipLogging)
            {
                Write(eventType, text + Environment.NewLine);
            }
        }
        #region MyRegion
         
        public static void WriteLine(EventType eventType, WorkFlow workflow, string text)
        {
            if (!SkipLogging && (workflow is ActionWorkflow || !workflow.SkipLogging))
            {
                if (LogGuids)
                {
                    Write(eventType, $"{workflow.Guid} - {text}{Environment.NewLine}");
                }
                else
                {
                    Write(eventType, text + Environment.NewLine);
                }
            }
        }

        public static void WriteLine(EventType eventType, Command command, string text)
        {
            if (!SkipLogging && !command.SkipLogging)
            {
                if (LogGuids)
                {
                    Write(eventType, $"{command.Guid} - {text}{Environment.NewLine}");
                }
                else
                {
                    Write(eventType, text + Environment.NewLine);
                }
            }
        }
        #endregion

        public static void WriteLine(string text)
        {
            if (!SkipLogging)
            {
                Write(EventType.Operation, text + Environment.NewLine);
            }
        }

        public static void Trace(string text)
        {
            if (!SkipLogging)
            {
                Write(EventType.Trace, text + Environment.NewLine);
            }
        }

        public static void Debug(string text)
        {
            if (!SkipLogging)
            {
                Write(EventType.Debug, text + Environment.NewLine);
            }
        }

        public static void Debug(string item, string guid, string text)
        {
            if (!SkipLogging)
            {
                Write(EventType.Debug, item + "," + (LogGuids ? ("," + guid + ",") : ",") + text + Environment.NewLine);
            }
        }

        public static void InstrumentTrace(string text)
        {
            if (!SkipLogging)
            {
                Write(EventType.InstrumentTrace, text + Environment.NewLine);
            }
        }

        public static void LogError(string item, string guid, string text)
        {
            if (!SkipLogging)
            {
                Write(EventType.Error, item + "," + (LogGuids ? ("," + guid + ",") : ",") + text + Environment.NewLine);
            }
        }

        public static void LogProgram(string text)
        {
            if (!SkipLogging)
            {
                Write(EventType.Program, "BioFoundry" + (LogGuids ? ",0," : ",") + text + Environment.NewLine);
            }
        }

        public static void LogProcess(string item, string guid, string text)
        {
            if (!SkipLogging)
            {
                Write(EventType.Process, item + "," + (LogGuids ? ("," + guid + ",") : ",") + text + Environment.NewLine);
            }
        }

        public static void LogWorkflow(string item, string guid, string text)
        {
            if (!SkipLogging)
            {
                Write(EventType.Workflow, item + "," + (LogGuids ? ("," + guid + ",") : ",") + text + Environment.NewLine);
            }
        }

        public static void LogProgramChange(string item, string oldValue, string newValue)
        {
            _ = SkipLogging;
        }

        public static void LogProgramChangeContext(string item, string oldValue, string newValue)
        { 
            if (!SkipLogging && BootStrapCache.ProgramManager.CurrentProgram != null)
            {
                Write(EventType.ProgramChange, BootStrapCache.ProgramManager.CurrentProgram.DisplayName + " - " + ProgramChangeLogContext + " - " + (item ?? "NULL") + " changed from " + (oldValue ?? "NULL") + " to " + (newValue ?? "NULL"));
            }
        }

        public static void LogProgramChange(string change)
        {
            if (!SkipLogging)
            { 
                 Write(EventType.ProgramChange, BootStrapCache.ProgramManager.CurrentProgram.DisplayName + " - " + change);
            }
        }

        public static void LogException(Exception exception, string notes)
        {
            if (!SkipLogging)
            {
                try
                {
                    string text = exception.FormatException(notes) + Environment.NewLine;
                    LogMonitor.AddToExceptionsLog(text);
                    File.AppendAllText(ConfigurationManager.AppDataFolder + "\\ExceptionLog.txt", text);
                }
                catch (Exception)
                {
                }
            }
        }
    }

}
