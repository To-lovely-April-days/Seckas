using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace BioFoundry.StorageBaseDrvier.Editor.Basic
{
    public class PlatesInStackToQuestionIfCountingConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int num = (int)value;
            if (num < 0)
            {
                return "?";
            }
            return num.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string text = value.ToString();
            if (text.Trim() == "?")
            {
                return -1;
            }
            if (!int.TryParse(text, out var result))
            {
                return new ValidationResult(isValid: false, "Value must be a number >= 0 or ?");
            }
            if (result < 0)
            {
                return new ValidationResult(isValid: false, "Value must be a number >= 0 or ?");
            }
            return result;
        }
    }
}
