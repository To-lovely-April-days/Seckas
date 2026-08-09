using BioFoundry.ApplicationManager.Robots;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace BioFoundry.ApplicationManager.Converts
{
    public class LocationToColorConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] is JointLocation)
            {
                JointLocation jointLocation = values[0] as JointLocation;
                if (jointLocation.Joint1 == 0.0 && jointLocation.Joint2 == 0.0 && jointLocation.Joint3 == 0.0 && jointLocation.Joint4 == 0.0 && jointLocation.Joint5 == 0.0 && jointLocation.Joint6 == 0.0)
                {
                    return Brushes.Red;
                }
            }
            if (values[0] is CartesianLocation)
            {
                CartesianLocation cartesianLocation = values[0] as CartesianLocation;
                if (cartesianLocation.X == 0.0 && cartesianLocation.Y == 0.0 && cartesianLocation.Z == 0.0 && cartesianLocation.Yaw == 0.0 && cartesianLocation.Pitch == 0.0 && cartesianLocation.Roll == 0.0)
                {
                    return Brushes.Red;
                }
            }
            return Brushes.Black;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
