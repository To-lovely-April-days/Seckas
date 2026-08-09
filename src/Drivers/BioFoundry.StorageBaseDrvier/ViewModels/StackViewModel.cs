using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Forms;
using BioFoundry.ApplicationManager;
using BioFoundry.Base.Common;
using Prism.Commands;
using Prism.Mvvm;

namespace BioFoundry.StorageBaseDrvier.Editor.Basic
{
	public class StackViewModel : BindableBase
	{
		public ObservableCollection<StackLocation> Locations { get; set; }

		public string Name
		{
			get
			{
				return this.NamePrivate;
			}
			set
			{
				SetProperty(ref NamePrivate, value);
			}
		}

		public ObservableCollection<LIFODirection> Directions
		{
			get
			{
				return this.DirectionsPrivate;
			}
			set
			{
                SetProperty(ref DirectionsPrivate, value);
            }
		}

		public LIFODirection Direction
		{
			get
			{
				return this.Stack.DirectionEnum;
			}
			set
			{
				this.Stack.DirectionEnum = value;
				this.RaisePropertyChanged("Direction");
			}
		}

		public string Labware
		{
			get
			{
				if (!string.IsNullOrWhiteSpace(this.Stack.Labware))
				{
					return this.Stack.Labware;
				}
				return "Undefined";
			}
			set
			{
				this.UpdateLabware(value);
				this.RaisePropertyChanged("Labware");
			}
		}

		public XRelayCommand ClearStack { get; set; }

		public string Zone
		{
			get
			{
				return this.Stack.Zone;
			}
			set
			{
				this.Stack.Zone = value;
				this.RaisePropertyChanged("Zone");
			}
		}

		public StackGrid StackGrid
		{
			get
			{
				return this.StackGridPrivate;
			}
			set
			{
				SetProperty(ref StackGridPrivate, value); 
            }
		}

		public bool Sealed
		{
			get
			{
				return this.Stack.Plates_Sealed;
			}
			set
			{
				if (this.Stack.Plates_Sealed != value)
				{
					this.Stack.Plates_Sealed = value;
					this.RaisePropertyChanged("Sealed");
				}
			}
		}

		public bool Lidded
		{
			get
			{
				return this.Stack.Plates_Lidded;
			}
			set
			{
				if (this.Stack.Plates_Lidded != value)
				{
					this.Stack.Plates_Lidded = value;
					this.RaisePropertyChanged("Lidded");
				}
			}
		}

		public StackViewModel(StackContentRow stack)
		{
			this.Stack = stack;
			this.Stack.PropertyChanged += this.Stack_PropertyChanged;
			this.Name = stack.Stack;
			this.Locations = new ObservableCollection<StackLocation>();
			this.BuildLocations();
			this.UpdatePlateCount(this.Stack.Plates_In_Stack);
			this.ClearStack = new XRelayCommand(delegate( )
			{
				this.Stack.Plates_In_Stack = 0;
				this.UpdatePlateCount(this.Stack.Plates_In_Stack);
			});
		}

		private void Stack_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.RaisePropertyChanged("");
			if (e.PropertyName == "Plates_In_Stack")
			{
				this.UpdatePlateCount(this.Stack.Plates_In_Stack);
			}
		}

		public void UpdateLabware(string labware)
		{
			if (this.Stack.Labware != labware)
			{
				this.Stack.Labware = labware;
				this.BuildLocations();
			}
		}

		public void UpdatePlateCount(int plates)
		{
			this.Stack.Plates_In_Stack = plates;
			foreach (StackLocation stackLocation in this.Locations)
			{
				stackLocation.HasPlate = (stackLocation.Index <= plates);
			}
		}

		private void BuildLocations()
		{
			this.Locations.Clear();
			for (int i = this.Stack.GetStackCapacity(this.Stack.Labware); i > 0; i--)
			{
				StackLocation item = new StackLocation
				{
					Index = i,
					HasPlate = (i <= this.Stack.Plates_In_Stack),
					Stack = this
				};
				this.Locations.Add(item);
			}
		}

		private string NamePrivate;

		private ObservableCollection<LIFODirection> DirectionsPrivate = new ObservableCollection<LIFODirection>
		{
			LIFODirection.Input,
			LIFODirection.Output
		};

		private StackContentRow Stack;

		private StackGrid StackGridPrivate = new StackGrid();
	}
}
