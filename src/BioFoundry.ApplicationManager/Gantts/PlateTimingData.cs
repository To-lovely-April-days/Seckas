using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Gantts
{
    public class PlateTimingData : BindableBase
    {
        private string BarcodePrivate;

        private DateTime? StartPrivate;

        private DateTime? EndPrivate;

        private TimeSpan TimePrivate;

        private TimeSpan DeviationPrivate;

        private bool CompletePrivate;

        private double PercentagePrivate;

        private int CompletedProcessesPrivate;

        public string Barcode
        {
            get
            {
                return BarcodePrivate;
            }
            set
            {
              SetProperty(ref BarcodePrivate, value);
            }
        }

        public DateTime? Start
        {
            get
            {
                return StartPrivate;
            }
            set
            {
               SetProperty(ref StartPrivate, value);
            }
        }

        public DateTime? End
        {
            get
            {
                return EndPrivate;
            }
            set
            {
               SetProperty(ref EndPrivate, value);
            }
        }

        public TimeSpan Time
        {
            get
            {
                return TimePrivate;
            }
            set
            {
               SetProperty(ref TimePrivate, value);
            }
        }

        public TimeSpan Deviation
        {
            get
            {
                return DeviationPrivate;
            }
            set
            {
               SetProperty(ref DeviationPrivate, value);
            }
        }

        public bool Complete
        {
            get
            {
                return CompletePrivate;
            }
            set
            {
               SetProperty(ref CompletePrivate, value);
            }
        }

        public double Percentage
        {
            get
            {
                return PercentagePrivate;
            }
            set
            {
               SetProperty(ref PercentagePrivate, value);
            }
        }

        public int CompletedProcesses
        {
            get
            {
                return CompletedProcessesPrivate;
            }
            set
            {
              SetProperty(ref CompletedProcessesPrivate, value);
            }
        }

        public List<KeyValuePair<string, TimeSpan>> Incubations { get; set; } = new List<KeyValuePair<string, TimeSpan>>();

    }
}
