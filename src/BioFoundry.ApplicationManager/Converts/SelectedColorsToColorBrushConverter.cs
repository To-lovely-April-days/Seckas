using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace BioFoundry.ApplicationManager.Converts
{
    public class SelectedColorsToColorBrushConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            LogEvent logEvent = values[0] as LogEvent;
            if (logEvent != null)
            {
                switch (logEvent.EventType)
                {
                    case EventType.Trace:
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString(values[1].ToString()));
                    case EventType.Operation:
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString(values[2].ToString()));
                    case EventType.Error:
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString(values[3].ToString()));
                }
            }
            return new SolidColorBrush(Colors.Black);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
