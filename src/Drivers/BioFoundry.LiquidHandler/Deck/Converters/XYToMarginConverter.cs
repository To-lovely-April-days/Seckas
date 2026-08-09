using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BioFoundry.LiquidHandler.Deck.Converters
{
    public class XYToMarginConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Nest nest = value as Nest;
            return (object)new Thickness(nest.X, nest.Y, 0.0, 0.0);
        }

        public object ConvertBack(
          object value,
          Type targetType,
          object parameter,
          CultureInfo culture)
        {
            return (object)null;
        }
    }
}
