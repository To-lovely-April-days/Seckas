using BioFoundry.ApplicationManager.Loggers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows;
using BioFoundry.Base.Common;

namespace BioFoundry.ApplicationManager.Converts
{
    public class LogEventErrorToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            LogEvent logEvent = value as LogEvent;
            if (logEvent != null && logEvent.EventType == EventType.Error)
            {
                return Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
