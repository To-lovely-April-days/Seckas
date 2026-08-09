using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Markup;

namespace BioFoundry.ApplicationManager.Converts
{
    public class ListboxFormatConverter : IValueConverter
    {
        [Flags]
        public enum ListboxConverterStyles
        {
            Bold = 0x1,
            Indent = 0x2,
            Red = 0x4
        }

        public class ListboxFormat
        {
            public string Content { get; set; }

            public ListboxConverterStyles Styles { get; set; }

            public object Tag { get; set; }
        }

        private const string INDENT = "   ";

        public object  Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string text =value.ToString();
            string text2 = "<TextBlock xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xml:space=\"preserve\" ";
            ListboxFormat listboxFormat = value as ListboxFormat;
            if (listboxFormat != null)
            {
                if ((listboxFormat.Styles & ListboxConverterStyles.Bold) == ListboxConverterStyles.Bold)
                {
                    text2 += "FontWeight=\"Bold\" ";
                }
                if ((listboxFormat.Styles & ListboxConverterStyles.Red) == ListboxConverterStyles.Red)
                {
                    text2 += "Foreground=\"Red\" ";
                }
                text = listboxFormat.Content;
                if ((listboxFormat.Styles & ListboxConverterStyles.Indent) == ListboxConverterStyles.Indent)
                {
                    text = "   " + text;
                }
                text2 += ">";
            }
            text2 += text;
            text2 += "</TextBlock>";
            return XamlReader.Parse(text2);
        }

      public  object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
