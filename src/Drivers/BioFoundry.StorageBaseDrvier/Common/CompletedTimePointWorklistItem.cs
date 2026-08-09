using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Datas;
using System;
using System.Globalization; 

namespace BioFoundry.StorageBaseDrvier
{
	public class CompletedTimePointWorklistItem : DataTableRowBase
    { 
        private string BarcodePrivate; 
        private string TimePrivate; 
        private string DataPrivate; 
        private string TimeCompletedPrivate; 
        private string EstimatedDurationPrivate;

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

		public string TimeCompleted
		{
			get
			{
				return this.TimeCompletedPrivate;
			}
			set
			{
				if (this.TimeCompletedPrivate != value)
				{
					this.TimeCompletedPrivate = value;
					base.OnPropertyChanged("TimeCompleted");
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

		public DateTime ParseTime()
		{
			DateTime result;
			if (DateTime.TryParseExact(this.Time, Clock.Get().DateTimeFormat, null, DateTimeStyles.None, out result))
			{
				return result;
			}
			return DateTime.MinValue;
		}

		public DateTime ParseTimeCompleted()
		{
			DateTime result;
			if (DateTime.TryParseExact(this.TimeCompleted, Clock.Get().DateTimeFormat, null, DateTimeStyles.None, out result))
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

		public static CompletedTimePointWorklistItem GetFromWorklistItem(TimePointWorklistItem item, DateTime completedTime)
		{
			return new CompletedTimePointWorklistItem
			{
				Barcode = item.Barcode,
				Time = item.Time,
				Data = item.Data,
				EstimatedDuration = item.EstimatedDuration,
				TimeCompleted = completedTime.ToString(Clock.Get().DateTimeFormat)
			};
		}
	}
}
