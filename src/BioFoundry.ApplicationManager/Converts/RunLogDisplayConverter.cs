using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace BioFoundry.ApplicationManager.Converts
{
    public class RunLogDisplayConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string text = string.Empty;
            LogEvent logEvent = value as LogEvent;
            if (logEvent != null)
            {
                text = logEvent.Text.Replace("\r", "").Replace("\n", "");
                if (BootStrapper.GetInstance<LogEventViewModel>().DisplayTimestamp && !text.Contains("======"))
                {
                    text = text.Insert(0, logEvent.TimeStamp.ToString() + " - ");
                }
            }
            return text;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
