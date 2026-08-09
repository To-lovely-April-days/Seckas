using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using System.Windows;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.Controls.Languages;

namespace BioFoundry.ApplicationManager.Converts
{
    public class ImageUriToSourceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return DependencyProperty.UnsetValue;
            }
            string text = value.ToString();
            if (string.IsNullOrWhiteSpace(text))
            {
                return DependencyProperty.UnsetValue;
            }
            try
            {
                return new BitmapImage(new Uri(text, UriKind.RelativeOrAbsolute));
            }
            catch (Exception exception)
            {
                BitmapImage result = new BitmapImage();
                Log.LogException(exception, LanguageManager.Instance.GetLangValue("Image Conversion:") + text);
                return result;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class BoolToProcessStatusBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool result = false;
            if (value != null && bool.TryParse(value.ToString(), out result))
            {
                if (result)
                    return "#afdfe4";
            }
            return "#d3d7d4";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
