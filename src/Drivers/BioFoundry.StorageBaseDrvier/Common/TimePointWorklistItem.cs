using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Datas;
using System;
using System.Globalization; 

namespace BioFoundry.StorageBaseDrvier
{
	public class TimePointWorklistItem : DataTableRowBase
    {
        private string BarcodePrivate; 
        private string TimePrivate; 
        private string DataPrivate; 
        private string EstimatedDurationPrivate; 
        private string BatchPrivate;

        public string Barcode
		{
			get
			{
				return this.BarcodePrivate;
			}
			set
			{
				if (this.BarcodePrivate != value)
				{
					this.BarcodePrivate = value;
					base.OnPropertyChanged("Barcode");
				}
			}
		}

		public string Time
		{
			get
			{
				return this.TimePrivate;
			}
			set
			{
				if (this.TimePrivate != value)
				{
					this.TimePrivate = value;
					base.OnPropertyChanged("Time");
				}
			}
		}

		public string Data
		{
			get
			{
				return this.DataPrivate;
			}
			set
			{
				if (this.DataPrivate != value)
				{
					this.DataPrivate = value;
					base.OnPropertyChanged("Data");
				}
			}
		}

		public string EstimatedDuration
		{
			get
			{
				return this.EstimatedDurationPrivate;
			}
			set
			{
				if (this.EstimatedDurationPrivate != value)
				{
					this.EstimatedDurationPrivate = value;
					base.OnPropertyChanged("EstimatedDuration");
				}
			}
		}

		public string Batch
		{
			get
			{
				return this.BatchPrivate;
			}
			set
			{
				if (this.BatchPrivate != value)
				{
					this.BatchPrivate = value;
					base.OnPropertyChanged("Batch");
				}
			}
		}

		public DateTime ParseTime()
		{
			DateTime result;
			if (DateTime.TryParseExact(this.Time, Clock.Get().DateTimeFormat, null, DateTimeStyles.None, out result))
			{
				return result;
			}
			return DateTime.MinValue;
		}

		public TimeSpan ParseEstimatedDuration()
		{
			TimeSpan result;
			if (TimeSpan.TryParse(this.EstimatedDuration, out result))
			{
				return result;
			}
			return TimeSpan.MinValue;
		}

	}
}
