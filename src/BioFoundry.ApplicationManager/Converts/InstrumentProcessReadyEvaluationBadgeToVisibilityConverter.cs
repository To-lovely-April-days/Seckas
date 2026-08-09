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
    public class InstrumentProcessReadyEvaluationBadgeToVisibilityConverter : IValueConverter
    {
        public object Convert(object  values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null  )
            {
                throw new InvalidOperationException("Value can not be null");
            }
            if (values  is InstrumentProcess)
            {
                InstrumentProcess instrumentProcess = values  as InstrumentProcess;
                return (!instrumentProcess.WaitToTakePlateUntilNextProcessIsReadyForPlate && !instrumentProcess.WaitToGiveUntilEstimatedTimeHasExpired && string.IsNullOrEmpty(instrumentProcess.ReadyEvaluationScript) && string.IsNullOrEmpty(instrumentProcess.ReadyEvaluationValue) && string.IsNullOrEmpty(instrumentProcess.ReadyEvaluationVariable)) ? Visibility.Collapsed : Visibility.Visible;
            }
            if (values  is PoolProcess)
            {
                PoolProcess poolProcess = values  as PoolProcess;
                return (string.IsNullOrEmpty(poolProcess.ReadyEvaluationScript) && string.IsNullOrEmpty(poolProcess.ReadyEvaluationValue) && string.IsNullOrEmpty(poolProcess.ReadyEvaluationVariable)) ? Visibility.Collapsed : Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
