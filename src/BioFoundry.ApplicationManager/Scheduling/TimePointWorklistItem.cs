using BioFoundry.ApplicationManager.Datas;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class TimePointWorklistItem : DataTableRowBase
    {
        private string _barcode;

        private string _time;

        private string _data;

        private string _estimatedDuration = "";

        private string _batch;

        private TimeSpan _estimatedDurationValue;

        private DateTime _timeValue;

        public string Barcode
        {
            get
            {
                return _barcode;
            }
            set
            {
                if (_barcode != value)
                {
                    _barcode = value;
                    OnPropertyChanged("Barcode");
                }
            }
        }

        public string Time
        {
            get
            {
                return _time;
            }
            set
            {
                if (_time != value)
                {
                    _time = value;
                    OnPropertyChanged("Time");
                    _timeValue = ParseTime();
                }
            }
        }

        public string Data
        {
            get
            {
                return _data;
            }
            set
            {
                if (_data != value)
                {
                    _data = value;
                    OnPropertyChanged("Data");
                }
            }
        }

        public string EstimatedDuration
        {
            get
            {
                return _estimatedDuration;
            }
            set
            {
                if (_estimatedDuration != value)
                {
                    _estimatedDuration = value;
                    OnPropertyChanged("EstimatedDuration");
                    _estimatedDurationValue = ParseEstimatedDuration();
                }
            }
        }

        public string Batch
        {
            get
            {
                return _batch;
            }
            set
            {
                if (_batch != value)
                {
                    _batch = value;
                    OnPropertyChanged("Batch");
                }
            }
        }

        [DataTableIgnore]
        [DataGridIgnoreColumn]
        [JsonIgnore]
        public TimeSpan EstimatedDurationValue
        {
            get
            {
                return _estimatedDurationValue;
            }
            set
            {
                if (_estimatedDurationValue != value)
                {
                    _estimatedDurationValue = value;
                    _estimatedDuration = _estimatedDurationValue.ToString();
                    OnPropertyChanged("EstimatedDuration");
                }
            }
        }

        [DataTableIgnore]
        [DataGridIgnoreColumn]
        [JsonIgnore]
        public DateTime TimeValue
        {
            get
            {
                return _timeValue;
            }
            set
            {
                if (_timeValue != value)
                {
                    _timeValue = value;
                    _time = _timeValue.ToString();
                    OnPropertyChanged("Time");
                }
            }
        }

        private DateTime ParseTime()
        {
            if (DateTime.TryParseExact(Time, Clock.Get().DateTimeFormat, null, DateTimeStyles.None, out var result))
            {
                return result;
            }
            return DateTime.MinValue;
        }

        private TimeSpan ParseEstimatedDuration()
        {
            if (TimeSpan.TryParse(EstimatedDuration, out var result))
            {
                return result;
            }
            return TimeSpan.FromMinutes(30.0);
        }
    }
}
