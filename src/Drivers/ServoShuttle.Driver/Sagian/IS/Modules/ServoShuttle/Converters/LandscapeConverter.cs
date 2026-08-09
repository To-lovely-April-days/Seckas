
using System;
using System.Globalization;
using System.Windows.Data;

namespace Sagian.IS.Modules.ServoShuttle.Converters
{
  [ValueConversion(typeof (bool), typeof (double))]
  public class LandscapeConverter : IValueConverter
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      if (value is bool && targetType == typeof (double))
      {
        int num = (bool) value ? 1 : 0;
        return (bool) value ? (object) 90.0 : (object) 0;
      }
      throw new ArgumentException("Landscape converter can't convert from " + (object) value.GetType() + " to " + (object) targetType);
    }

    public object ConvertBack(
      object value,
      Type targetType,
      object parameter,
      CultureInfo culture)
    {
      return (object) null;
    }
  }
}
