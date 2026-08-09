using BioFoundry.ApplicationManager.Managers;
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
    public class PrescheduleVMToVisibilityConverter : IValueConverter
    {
        private ProgramManager _programManager;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (_programManager == null)
            {
                _programManager = BootStrapper.GetInstance<ProgramManager>();
            }
            if (value == null || _programManager == null || _programManager.CurrentProgram == null)
            {
                return Visibility.Collapsed;
            }
            return (!_programManager.CurrentProgram.UseJobDataTable) ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
