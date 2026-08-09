
using Sagian.IS.Modules.ServoShuttle.Model;
using System;
using System.Globalization;
using System.Windows.Data;

namespace Sagian.IS.Modules.ServoShuttle.Converters
{
  [ValueConversion(typeof (double), typeof (double))]
  public class PositionDistanceConverterConverter : IValueConverter
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      if (!(value is ShuttlePosition shuttlePosition))
        throw new ArgumentException("PositionDistanceConverter can only convert ShuttlePositions.");
      return (object) (shuttlePosition.Distance + shuttlePosition.MovementCorrection);
    }

    public object ConvertBack(
      object value,
      Type targetType,
      object parameter,
      CultureInfo culture)
    {
      return Binding.DoNothing;
    }
  }
}
