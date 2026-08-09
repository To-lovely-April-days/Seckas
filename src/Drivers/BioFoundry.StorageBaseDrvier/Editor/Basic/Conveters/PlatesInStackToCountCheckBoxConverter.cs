using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace BioFoundry.StorageBaseDrvier.Editor.Basic
{
    public class PlatesInStackToCountCheckBoxConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (int)value < 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool && (bool)value)
            {
                return -1;
            }
            return 0;
        }
    }
}
