using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Managers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq; 

namespace BioFoundry.StorageBaseDrvier
{
	public class ShelfRow : DataTableRowBase
    {
        public static readonly string BARCODE_HEADER = "Barcode";
        public static readonly string HOTEL_HEADER = "Hotel";

        private LabwareManager LabwareManagerPrivate;

        private string ZonePrivate; 
        private bool IsSelectedPrivate; 
        private string LabwarePrivate = string.Empty; 
        private string HotelNamePrivate; 
        private int HotelPhysicalPositionPrivate; 
        private string BarcodePrivate; 
        private string PreviousBarcodePrivate; 
        private bool HasBeenRunPrivate; 
        private bool IsLiddedPrivate; 
        private bool IsSealedPrivate; 
        private string PlacedByProcessPrivate; 
        private DateTime IncubationStartTimePrivate; 
        private TimeSpan IncubationDurationPrivate;


        private Dictionary<string, Action<string>> _setDataByHeaderMap;

        public LabwareManager LabwareManager
		{
			get
			{
				if (this.LabwareManagerPrivate == null)
				{
					this.LabwareManagerPrivate = BootStrapper.GetInstance<LabwareManager>();
				}
				return this.LabwareManagerPrivate;
			}
		}

		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"{",
				this.Shelf,
				",",
				this.Hotel,
				",",
				this.Zone,
				"}"
			});
		}

		[DataTableIgnore]
		[DataGridIgnoreColumn]
		public bool IsSelected
		{
			get
			{
				return this.IsSelectedPrivate;
			}
			set
			{
				if (this.IsSelectedPrivate != value)
				{
					this.IsSelectedPrivate = value;
					base.OnPropertyChanged("IsSelected");
				}
			}
		}

		public string Zone
		{
			get
			{
				return this.ZonePrivate;
			}
			set
			{
				if (this.ZonePrivate != value)
				{
					this.ZonePrivate = value;
					base.OnPropertyChanged("Zone");
				}
			}
		}

		public string Labware
		{
			get
			{
				return this.LabwarePrivate;
			}
			set
			{
				if (this.LabwarePrivate != value)
				{
					this.LabwarePrivate = value;
					base.OnPropertyChanged("Labware");
				}
			}
		}

		public static List<string> AllLabware
		{
			get
			{
				return new string[]
				{
					""
				}.Concat(from l in BootStrapper.GetInstance<LabwareManager>().Labware
				select l.Name).ToList<string>();
			}
		}

		public string Hotel
		{
			get
			{
				return this.HotelNamePrivate;
			}
			set
			{
				if (this.HotelNamePrivate != value)
				{
					this.HotelNamePrivate = value;
					base.OnPropertyChanged("Hotel");
				}
			}
		}

		public int Hotel_Physical_Position
		{
			get
			{
				return this.HotelPhysicalPositionPrivate;
			}
			set
			{
				if (this.HotelPhysicalPositionPrivate != value)
				{
					this.HotelPhysicalPositionPrivate = value;
					base.OnPropertyChanged("Hotel_Physical_Position");
				}
			}
		}

		public int Shelf { get; set; }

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

		public string Previous_Barcode
		{
			get
			{
				return this.PreviousBarcodePrivate;
			}
			set
			{
				if (this.PreviousBarcodePrivate != value)
				{
					this.PreviousBarcodePrivate = value;
					base.OnPropertyChanged("Previous_Barcode");
				}
			}
		}

		public bool Has_Been_Run
		{
			get
			{
				return this.HasBeenRunPrivate;
			}
			set
			{
				if (this.HasBeenRunPrivate != value)
				{
					this.HasBeenRunPrivate = value;
					base.OnPropertyChanged("Has_Been_Run");
				}
			}
		}

		public bool Is_Lidded
		{
			get
			{
				return this.IsLiddedPrivate;
			}
			set
			{
				if (this.IsLiddedPrivate != value)
				{
					this.IsLiddedPrivate = value;
					base.OnPropertyChanged("Is_Lidded");
				}
			}
		}

		public bool Is_Sealed
		{
			get
			{
				return this.IsSealedPrivate;
			}
			set
			{
				if (this.IsSealedPrivate != value)
				{
					this.IsSealedPrivate = value;
					base.OnPropertyChanged("Is_Sealed");
				}
			}
		}

		public string Placed_By_Process
		{
			get
			{
				return this.PlacedByProcessPrivate;
			}
			set
			{
				if (this.PlacedByProcessPrivate != value)
				{
					this.PlacedByProcessPrivate = value;
					base.OnPropertyChanged("Placed_By_Process");
				}
			}
		}

		[DataTableIgnore]
		[DataGridIgnoreColumn]
		public DateTime IncubationStart
		{
			get
			{
				return this.IncubationStartTimePrivate;
			}
			set
			{
				if (this.IncubationStartTimePrivate != value)
				{
					this.IncubationStartTimePrivate = value;
					base.OnPropertyChanged("IncubationStart");
					base.OnPropertyChanged("Incubation_Start");
				}
			}
		}

		[DataTableIgnore]
		[DataGridIgnoreColumn]
		public TimeSpan IncubationDuration
		{
			get
			{
				return this.IncubationDurationPrivate;
			}
			set
			{
				if (this.IncubationDurationPrivate != value)
				{
					this.IncubationDurationPrivate = value;
					base.OnPropertyChanged("IncubationDuration");
					base.OnPropertyChanged("Incubation_Duration");
				}
			}
		}

		public string Incubation_Start
		{
			get
			{
				DateTime incubationStart = this.IncubationStart;
				if (this.IncubationStart == DateTime.MinValue)
				{
					return string.Empty;
				}
				string dateTimeFormat = Clock.Get().DateTimeFormat;
				return this.IncubationStart.ToString(dateTimeFormat);
			}
			set
			{
				string dateTimeFormat = Clock.Get().DateTimeFormat;
				if (string.IsNullOrWhiteSpace(value))
				{
					this.IncubationStart = DateTime.MinValue;
					return;
				}
				DateTime incubationStart = default(DateTime);
				if (!DateTime.TryParseExact(value, dateTimeFormat, null, DateTimeStyles.None, out incubationStart))
				{
					throw new InvalidOperationException("ShelfRow could not parse a datetime from the data table value: '" + value + "'");
				}
				this.IncubationStart = incubationStart;
			}
		}

		public string Incubation_Duration
		{
			get
			{
				TimeSpan incubationDuration = this.IncubationDuration;
				return this.IncubationDuration.ToString();
			}
			set
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					this.IncubationDuration = TimeSpan.MinValue;
					return;
				}
				TimeSpan incubationDuration = default(TimeSpan);
				if (!TimeSpan.TryParse(value, out incubationDuration))
				{
					throw new InvalidOperationException("ShelfRow could not parse a TimeSpan from the data table value: '" + value + "'");
				}
				this.IncubationDuration = incubationDuration;
			}
		}

		[DataTableIgnore]
		[DataGridIgnoreColumn]
		public bool MatchedWithStorageConfiguration { get; set; }

		public void Clear()
		{
			this.Barcode = string.Empty;
			this.Previous_Barcode = string.Empty;
			this.IncubationStart = default(DateTime);
			this.IncubationDuration = default(TimeSpan);
			this.Placed_By_Process = string.Empty;
		}

		public Dictionary<string, Action<string>> GetDataByHeaderMap()
		{
			if (this._setDataByHeaderMap == null)
			{
				this._setDataByHeaderMap = new Dictionary<string, Action<string>>();
				this._setDataByHeaderMap[ShelfRow.BARCODE_HEADER] = delegate(string s)
				{
					this.Barcode = s;
				};
				this._setDataByHeaderMap["Previous_Barcode"] = delegate(string s)
				{
					this.Previous_Barcode = s;
				};
				this._setDataByHeaderMap["Has_Been_Run"] = delegate(string s)
				{
					this.Has_Been_Run = bool.Parse(s);
				};
				this._setDataByHeaderMap["Is_Lidded"] = delegate(string s)
				{
					this.Is_Lidded = bool.Parse(s);
				};
				this._setDataByHeaderMap["Is_Sealed"] = delegate(string s)
				{
					this.Is_Sealed = bool.Parse(s);
				};
				this._setDataByHeaderMap["Placed_By_Process"] = delegate(string s)
				{
					this.Placed_By_Process = s;
				};
				this._setDataByHeaderMap["Hotel_Physical_Position"] = delegate(string s)
				{
					this.Hotel_Physical_Position = int.Parse(s);
				};
				this._setDataByHeaderMap[ShelfRow.HOTEL_HEADER] = delegate(string s)
				{
					this.Hotel = s;
				};
				this._setDataByHeaderMap["Incubation_Start"] = delegate(string s)
				{
					this.Incubation_Start = s;
				};
				this._setDataByHeaderMap["Incubation_Duration"] = delegate(string s)
				{
					this.Incubation_Duration = s;
				};
				this._setDataByHeaderMap["Zone"] = delegate(string s)
				{
					this.Zone = s;
				};
				this._setDataByHeaderMap["Labware"] = delegate(string s)
				{
					this.Labware = s;
				};
			}
			return this._setDataByHeaderMap;
		}

	}
}
