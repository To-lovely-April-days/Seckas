using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace BioFoundry.StorageBaseDrvier.Editor.Basic
{
	public class ColorContrastConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is SolidColorBrush)
			{
				Color color = (value as SolidColorBrush).Color;
				return new SolidColorBrush(( (color.R + color.G + color.B) > 382.0) ? Colors.Black : Colors.White);
			}
			return DependencyProperty.UnsetValue;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return DependencyProperty.UnsetValue;
		}
	}
}
