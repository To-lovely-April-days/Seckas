using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public static class ExceptionExtensions
    {
        private static string FormatExceptionPrivate(Exception exception, string notes = "")
        {
            string fullName = Assembly.GetEntryAssembly().FullName;
            string version = Assembly.GetEntryAssembly().GetName().Version.ToString();
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("\r\n *************** " + exception.GetType().Name + " ***************");
            if (string.IsNullOrEmpty(notes))
            {
                stringBuilder.Append("\r\nNotes: " + notes);
            }

            stringBuilder.Append("\r\nName::\"" + fullName + " " + version + "\"");
            stringBuilder.Append("\r\nDateTime:\"" + DateTime.Now.ToString() + "\"");
            stringBuilder.Append("\r\nMessage:\"" + exception.Message + "\"");
            stringBuilder.Append("\r\nStackTrace:\"" + exception.StackTrace + "\"");
            stringBuilder.Append("\r\nSource:\"" + exception.Source + "\"");
            stringBuilder.Append("\r\nTargetSite:\"" + exception.TargetSite?.ToString() + "\"");
            stringBuilder.Append("\r\nException StackTrace:\"" + exception.StackTrace + "\"");
            stringBuilder.Append("\r\nEnvironment.StackTrace:\"" + new StackTrace()?.ToString() + "\"");
            if (exception is AggregateException && (exception as AggregateException).InnerExceptions != null)
            {
                foreach (Exception innerException in (exception as AggregateException).InnerExceptions)
                {
                    _ = innerException;
                    stringBuilder.Append("\r\n ***************   Inner   ***************");
                    stringBuilder.Append(exception.InnerException.FormatException());
                }
            }
            else if (exception.InnerException != null)
            {
                stringBuilder.Append("\r\n ***************   Inner   ***************");
                stringBuilder.Append(FormatExceptionPrivate(exception.InnerException));
            }

            if (exception is ReflectionTypeLoadException)
            {
                ReflectionTypeLoadException ex = exception as ReflectionTypeLoadException;
                if (ex.LoaderExceptions != null)
                {
                    Exception[] loaderExceptions = ex.LoaderExceptions;
                    foreach (Exception exception2 in loaderExceptions)
                    {
                        stringBuilder.Append("\r\n ***************   Type Load Exception   ***************");
                        stringBuilder.Append(FormatExceptionPrivate(exception2));
                    }
                }
            }

            return stringBuilder.ToString();
        }

        public static string FormatException(this Exception exception)
        {
            return FormatExceptionPrivate(exception);
        }

        public static string FormatException(this Exception exception, string notes)
        {
            return FormatExceptionPrivate(exception, notes);
        }
    }
}
