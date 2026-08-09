using BioFoundry.ApplicationManager.Processes;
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
    public class InstrumentProcessSkipEvaluationBadgeToVisibilityConverter : IValueConverter
    {
        public object Convert(object values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null )
            {
                throw new InvalidOperationException("Value can not be null");
            }
            if (values is InstrumentProcess)
            {
                return CheckSkipEvaluation(values as InstrumentProcess);
            }
            if (values is PoolProcess)
            {
                return CheckSkipEvaluation(values as PoolProcess);
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        private object CheckSkipEvaluation<T>(T value) where T : Process
        {
            return (!value.OnlyRunOnce && string.IsNullOrEmpty(value.SkipEvaluationScript) && string.IsNullOrEmpty(value.SkipEvaluationValue) && string.IsNullOrEmpty(value.SkipEvaluationVariable)) ? Visibility.Collapsed : Visibility.Visible;
        }
    }
}
