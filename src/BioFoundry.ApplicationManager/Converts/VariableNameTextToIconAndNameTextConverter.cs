using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using System.Windows;
using BioFoundry.ApplicationManager.Programes;

namespace BioFoundry.ApplicationManager.Converts
{
    public class VariableNameTextToIconAndNameTextConverter : IValueConverter
    {
        private static Program Program
        {
            get
            {
                return BootStrapper.GetInstance<ProgramManager>().CurrentProgram;
            }
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            VariableBase variableBase;
            if (value is string)
            {
                string name = value as string;
                if (VariableNameTextToIconAndNameTextConverter.Program == null)
                {
                    return value;
                }
                variableBase = VariableNameTextToIconAndNameTextConverter.Program.Variables.FirstOrDefault((VariableBase v) => v.Name == name || "{" + v.Name + "}" == name);
                if (variableBase == null)
                {
                    return name;
                }
            }
            else
            {
                if (!(value is VariableBase))
                {
                    return value;
                }
                variableBase = (value as VariableBase);
            }
            string uriString = string.Empty;
            if (variableBase is StringVariable)
            {
                uriString = VariableNameTextToIconAndNameTextConverter.StringVariableImageSource;
            }
            if (variableBase is NumberVariable)
            {
                uriString = VariableNameTextToIconAndNameTextConverter.NumberVariableImageSource;
            }
            if (variableBase is BooleanVariable)
            {
                uriString = VariableNameTextToIconAndNameTextConverter.BooleanVariableImageSource;
            }
            BitmapImage source = new BitmapImage(new Uri(uriString, UriKind.RelativeOrAbsolute));
            Image element = new Image
            {
                Source = source,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0.0, 0.0, 3.0, 0.0)
            };
            TextBlock element2 = new TextBlock
            {
                Text = variableBase.Name,
                VerticalAlignment = VerticalAlignment.Center
            };
            return new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Children =
                {
                    element,
                    element2
                },
                Tag = value
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is StackPanel)
            {
                return (value as StackPanel).Tag;
            }
            return value;
        }

        private static string StringVariableImageSource = "pack://application:,,,/BioFoundry.ApplicationManager;component/Images/SmallT.png";

        private static string NumberVariableImageSource = "pack://application:,,,/BioFoundry.ApplicationManager;component/Images/Smalln.png";

        private static string BooleanVariableImageSource = "pack://application:,,,/BioFoundry.ApplicationManager;component/Images/SmallCheck16.png";
    }
}
