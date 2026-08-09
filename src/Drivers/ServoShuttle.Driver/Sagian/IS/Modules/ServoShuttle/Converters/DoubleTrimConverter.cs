

using System;
using System.Globalization;
using System.Windows.Data;

namespace Sagian.IS.Modules.ServoShuttle.Converters
{
  [ValueConversion(typeof (double), typeof (double))]
  [ValueConversion(typeof (double), typeof (string))]
  public class DoubleTrimConverter : IValueConverter
  {
    private int _DecimalPlaces = 2;

    public int DecimalPlaces
    {
      get => this._DecimalPlaces;
      set
      {
        if (value < -1)
          return;
        this._DecimalPlaces = value;
      }
    }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      switch (value)
      {
        case double _:
        case Decimal _:
          if (targetType != typeof (Decimal) && targetType != typeof (double) && targetType != typeof (string))
            throw new ArgumentException("Cannot trim value of type " + (object) value.GetType() + " to " + (object) targetType);
          if (this.DecimalPlaces == -1)
            return value;
          Decimal num1 = Math.Round(!(value is double num2) ? (Decimal) value : (Decimal) num2, this.DecimalPlaces);
          if (targetType == typeof (double))
            return (object) (double) num1;
          return targetType == typeof (Decimal) ? (object) num1 : (object) num1.ToString();
        default:
          throw new ArgumentException("Cannot trim value of type " + (object) value.GetType() + " to " + (object) targetType);
      }
    }

    public object ConvertBack(
      object value,
      Type targetType,
      object parameter,
      CultureInfo culture)
    {
      switch (value)
      {
        case string _ when targetType == typeof (double):
          return (object) double.Parse(value as string);
        case string _ when targetType == typeof (Decimal):
          return (object) Decimal.Parse(value as string);
        case Decimal _ when targetType == typeof (double):
          return (object) (double) (Decimal) value;
        case string _:
        case Decimal _:
        case double _ when targetType == typeof (object):
          return value;
        default:
          throw new ApplicationException("Double trim converter cannot convert from " + (object) value.GetType() + " to " + (object) targetType);
      }
    }
  }
}
