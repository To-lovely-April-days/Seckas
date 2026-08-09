using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace BioFoundry.ApplicationManager.Gantts
{
    public class UtilizationRecord : BindableBase
    {
        private double TimeInMinutesPrivate;

        public string Instrument { get; set; }

        public double TimeInMinutes
        {
            get
            {
                return TimeInMinutesPrivate;
            }
            set
            {
               SetProperty(ref TimeInMinutesPrivate, value);
            }
        }

        public Brush Color { get; set; }
    }
}
