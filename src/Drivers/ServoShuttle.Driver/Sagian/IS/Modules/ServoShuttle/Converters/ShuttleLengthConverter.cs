
using System;
using System.Globalization;
using System.Windows.Data;

namespace Sagian.IS.Modules.ServoShuttle.Converters
{
  [ValueConversion(typeof (double), typeof (double))]
  public class ShuttleLengthConverter : IValueConverter
  {
    public const double PLATE_WIDTH = 15.24;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      if (value is double && targetType == typeof (double))
        return (object) ((double) value + 15.24);
      throw new ArgumentException("Shuttle length converter can't convert from " + (object) value.GetType() + " to " + (object) targetType);
    }

    public object ConvertBack(
      object value,
      Type targetType,
      object parameter,
      CultureInfo culture)
    {
      if (value is double && targetType == typeof (double))
        return (object) ((double) value - 15.24);
      throw new ArgumentException("Shuttle length converter can't convert from " + (object) value.GetType() + " to " + (object) targetType);
    }
  }
}
