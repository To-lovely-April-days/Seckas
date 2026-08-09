

using System;
using System.Globalization;
using System.Windows.Data;

namespace Sagian.IS.Modules.ServoShuttle.Converters
{
  [ValueConversion(typeof (Decimal), typeof (string))]
  [ValueConversion(typeof (Decimal), typeof (Decimal))]
  public class DecimalTrimConverter : IValueConverter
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
      if (!(value is Decimal))
        throw new ArgumentException("Cannot trim value of type " + (object) value.GetType() + " to " + (object) targetType);
      if (targetType != typeof (Decimal) && targetType != typeof (string))
        throw new ArgumentException("Cannot trim value of type " + (object) value.GetType() + " to " + (object) targetType);
      if (this.DecimalPlaces == -1)
        return value;
      Decimal num = Math.Round((Decimal) value, this.DecimalPlaces);
      return targetType != typeof (Decimal) ? (object) num.ToString() : (object) num;
    }

    public object ConvertBack(
      object value,
      Type targetType,
      object parameter,
      CultureInfo culture)
    {
      if (value is string)
      {
        if (targetType == typeof (double))
        {
          try
          {
            return (object) double.Parse(value as string);
          }
          catch (Exception ex)
          {
            int length = (value as string).IndexOf('.');
            return (object) double.Parse((value as string).Substring(0, length));
          }
        }
      }
      if (value is string)
      {
        if (targetType == typeof (Decimal))
        {
          try
          {
            return (object) Decimal.Parse(value as string);
          }
          catch (Exception ex)
          {
            int length = (value as string).IndexOf('.');
            return (object) Decimal.Parse((value as string).Substring(0, length));
          }
        }
      }
      return (value is string || value is Decimal || value is double) && targetType == typeof (object) ? value : throw new ApplicationException("Decimal trim converter cannot convert from " + (object) value.GetType() + " to " + (object) targetType);
    }
  }
}
