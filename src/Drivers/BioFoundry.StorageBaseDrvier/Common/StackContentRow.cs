using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq; 

namespace BioFoundry.StorageBaseDrvier
{
	public class StackContentRow : DataTableRowBase
    {
        private LabwareManager LabwareManagerPrivate;

        private string ZonePrivate;

        private bool IsSelectedPrivate;

        private string LabwarePrivate = string.Empty;

        private string StackNamePrivate;

        private int StackPhysicalPositionPrivate;

        private double StackHeightPrivate;

        private int PlatesInStackPrivate;

        private LIFODirection DirectionEnumPrivate;

        private bool IsLiddedPrivate;

        private bool IsSealedPrivate;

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

		public string Stack
		{
			get
			{
				return this.StackNamePrivate;
			}
			set
			{
				if (this.StackNamePrivate != value)
				{
					this.StackNamePrivate = value;
					base.OnPropertyChanged("Stack");
				}
			}
		}

		public int Stack_Physical_Position
		{
			get
			{
				return this.StackPhysicalPositionPrivate;
			}
			set
			{
				if (this.StackPhysicalPositionPrivate != value)
				{
					this.StackPhysicalPositionPrivate = value;
					base.OnPropertyChanged("Stack_Physical_Position");
				}
			}
		}

		public double Stack_Height
		{
			get
			{
				return this.StackHeightPrivate;
			}
			set
			{
				if (this.StackHeightPrivate != value)
				{
					this.StackHeightPrivate = value;
					base.OnPropertyChanged("Stack_Height");
				}
			}
		}

		public int Plates_In_Stack
		{
			get
			{
				return this.PlatesInStackPrivate;
			}
			set
			{
				if (this.PlatesInStackPrivate != value)
				{
					this.PlatesInStackPrivate = value;
					base.OnPropertyChanged("Plates_In_Stack");
				}
			}
		}

		[DataTableIgnore]
		[DataGridIgnoreColumn]
		public LIFODirection DirectionEnum
		{
			get
			{
				return this.DirectionEnumPrivate;
			}
			set
			{
				if (this.DirectionEnumPrivate != value)
				{
					this.DirectionEnumPrivate = value;
					base.OnPropertyChanged("DirectionEnum");
					base.OnPropertyChanged("Direction");
				}
			}
		}

		public string Direction
		{
			get
			{
				return this.DirectionEnum.ToString();
			}
			set
			{
				this.DirectionEnum = (LIFODirection)Enum.Parse(typeof(LIFODirection), value);
			}
		}

		public List<string> Directions
		{
			get
			{
				return (from LIFODirection l in Enum.GetValues(typeof(LIFODirection))
				select l.ToString()).ToList<string>();
			}
		}

		public bool Plates_Lidded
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
					base.OnPropertyChanged("Plates_Lidded");
				}
			}
		}

		public bool Plates_Sealed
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
					base.OnPropertyChanged("Plates_Sealed");
				}
			}
		}

		[DataTableIgnore]
		[DataGridIgnoreColumn]
		public bool MatchedWithStorageConfiguration { get; set; }

		public void Clear()
		{
			this.Plates_In_Stack = 0;
		}

		public int GetStackCapacity(string labwareName)
		{
			if (string.IsNullOrWhiteSpace(labwareName))
			{
				LabwareDefinition labwareDefinition = this.LabwareManager.Labware.FirstOrDefault<LabwareDefinition>();
				if (labwareDefinition == null)
				{
					return 1;
				}
				labwareName = labwareDefinition.Name;
			}
			double stack_Height = this.Stack_Height;
			double stackHeightInMm = this.LabwareManager.GetStackHeightInMm(labwareName);
			return (int)(stack_Height / stackHeightInMm);
		}

	}
}
