using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Loggers
{
    public class ProgramLog
    {
        public static Action<string> LogAction { get; set; }

        public static Func<Exception, string> ExceptionFormatter { get; set; }

        public static void LogError(string error)
        {
            if (LogAction != null)
            {
                LogAction(DateTime.Now.ToString() + ",Error:" + error);
            }
        }

        public static void LogError(Exception exception)
        {
            string error = exception.Message;
            if (ExceptionFormatter != null)
            {
                error = ExceptionFormatter(exception);
            }

            LogError(error);
        }

        public static void LogError(string notes, Exception exception)
        {
            string text = exception.Message;
            if (ExceptionFormatter != null)
            {
                text = ExceptionFormatter(exception);
            }

            LogError(notes + " " + text);
        }

        public static void LogOperation(string operation)
        {
            try
            {
                if (LogAction != null)
                {
                    LogAction(DateTime.Now.ToString() + "," + operation);
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
