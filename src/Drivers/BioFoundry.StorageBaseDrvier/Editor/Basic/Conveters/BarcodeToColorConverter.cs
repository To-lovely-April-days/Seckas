using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace BioFoundry.StorageBaseDrvier.Editor.Basic
{
	public class BarcodeToColorConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is string && !string.IsNullOrWhiteSpace(value as string))
			{
				return BarcodeToColorConverter.Brush;
			}
			return Brushes.LightGray;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}

		private static Brush Brush = Brushes.LightBlue;
	}
}
