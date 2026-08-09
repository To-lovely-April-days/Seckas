using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows;

namespace BioFoundry.ApplicationManager.Converts
{
    public class DimensionAndScaleConverter : IMultiValueConverter, IValueConverter
    {
        public static double Scale = 10.0;

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Any((object v) => v == DependencyProperty.UnsetValue))
            {
                return DependencyProperty.UnsetValue;
            }
            if (!BootStrapper.HasBeenInitialized)
            {
                return 50;
            }
            double measurement = (double)values[0];
            Dimension dimension = (Dimension)values[1];
            return CalculatePixels(measurement, dimension);
        }

        public static double CalculatePixels(double measurement, Dimension dimension)
        {
            double num = (dimension == Dimension.Inches) ? 1.0 : 0.03937007874015748;
            return measurement * num * Scale;
        }

        public static double CalculateDimension(double pixels, Dimension dimension)
        {
            double num = (dimension == Dimension.Inches) ? 1.0 : 0.03937007874015748;
            return pixels / (num * Scale);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!BootStrapper.HasBeenInitialized)
            {
                return 50;
            }
            double measurement = (double)value;
            Dimension dimension = Dimension.mm;
            return CalculatePixels(measurement, dimension);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
