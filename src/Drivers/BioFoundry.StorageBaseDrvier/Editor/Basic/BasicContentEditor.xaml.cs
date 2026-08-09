using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using BioFoundry.StorageBaseDrvier.Editor.Basic.Messages;
using BioFoundry.StorageBaseDrvier.ViewModels;
using BioFoundry.StorageBaseDrvier.Views;
using Prism.Commands;

namespace BioFoundry.StorageBaseDrvier.Editor.Basic
{
    public partial class BasicContentEditor : UserControl, INotifyPropertyChanged
    {
        public const string UndefinedLabwareName = "Undefined"; 
        public const string NewZoneDesignator = "[New Zone]..."; 
        private StorageManager StorageManager; 
        private StackViewModel SelectedStackPrivate; 
        private string SelectedZonePrivate; 
        private string SelectedLabwarePrivate; 
        private string BarcodeSequencePrivate = "Plate "; 
        private bool NotAllStacksPrivate; 
        private ObservableCollection<string> _ZoneOptions; 
        private ObservableCollection<string> _PlateBarcodeOptions; 
        public static List<Action> DisposeActions = new List<Action>();


        public ObservableCollection<HotelViewModel> Hotels { get; set; }

		public ObservableCollection<StackViewModel> Stacks { get; set; }

		public StackViewModel SelectedStack
		{
			get
			{
				return this.SelectedStackPrivate;
			}
			set
			{
				if (this.SelectedStackPrivate != value)
				{
					this.SelectedStackPrivate = value;
					this.OnPropertyChanged("SelectedStack");
				}
			}
		}

		public ObservableCollection<string> Zones { get; set; }

		public ObservableCollection<string> Labware { get; set; }

		public string SelectedZone
		{
			get
			{
				return this.SelectedZonePrivate;
			}
			set
			{
				if (this.SelectedZonePrivate != value)
				{
					this.SelectedZonePrivate = value;
					this.OnPropertyChanged("SelectedZone");
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public string SelectedLabware
		{
			get
			{
				return this.SelectedLabwarePrivate;
			}
			set
			{
				if (this.SelectedLabwarePrivate != value)
				{
					this.SelectedLabwarePrivate = value;
					this.OnPropertyChanged("SelectedLabware");
				}
			}
		}

		public string BarcodeSequence
		{
			get
			{
				return this.BarcodeSequencePrivate;
			}
			set
			{
				if (this.BarcodeSequencePrivate != value)
				{
					this.BarcodeSequencePrivate = value;
					this.OnPropertyChanged("BarcodeSequence");
				}
			}
		}

		public bool NotAllStacks
		{
			get
			{
				return this.NotAllStacksPrivate;
			}
			set
			{
				if (this.NotAllStacksPrivate != value)
				{
					this.NotAllStacksPrivate = value;
					this.OnPropertyChanged("NotAllStacks");
				}
			}
		}

		public ObservableCollection<string> ZoneOptions
		{
			get
			{
				if (this._ZoneOptions == null)
				{
					this._ZoneOptions = new ObservableCollection<string>(from z in BootStrapCache.ProgramManager.CurrentProgram.LocalConfigurationManager.GetOrDefault<string>("Storage Zone Options", StorageManager.DefaultZoneOptions).Split(new char[]
					{
						','
					})
					select z.Trim());
				}
				return this._ZoneOptions;
			}
			set
			{
				this._ZoneOptions = value;
				this.OnPropertyChanged("ZoneOptions");
			}
		}

		public ObservableCollection<string> PlateBarcodeOptions
		{
			get
			{
				if (this._PlateBarcodeOptions == null)
				{
					this._PlateBarcodeOptions = new ObservableCollection<string>(BootStrapCache.ProgramManager.CurrentProgram.LocalConfigurationManager.GetOrDefault<string>("Storage Plate Barcode Options", StorageManager.DefaultPlateBarcodeOptions).Split(new char[]
					{
						','
					}));
				}
				return this._PlateBarcodeOptions;
			}
			set
			{
				this._PlateBarcodeOptions = value;
				this.OnPropertyChanged("PlateBarcodeOptions");
			}
		}

		public XRelayCommand SetZone { get; set; } 
		public XRelayCommand NewZone { get; set; } 
		public XRelayCommand SetLabware { get; set; } 
		public XRelayCommand GenerateBarcodeSequence { get; set; } 
		public XRelayCommand LiddedYes { get; set; } 
		public XRelayCommand LiddedNo { get; set; } 
		public XRelayCommand SealedYes { get; set; } 
		public XRelayCommand SealedNo { get; set; } 
		public XRelayCommand SelectZone { get; set; } 
		public XRelayCommand ClearSelected { get; set; }

		public BasicContentEditor()
		{
			this.Hotels = new ObservableCollection<HotelViewModel>();
			this.Stacks = new ObservableCollection<StackViewModel>();
			this.Zones = new ObservableCollection<string>();
			this.Labware = new ObservableCollection<string>();
			this.InitializeComponent();
			base.DataContext = this;
			this.SetZone = new XRelayCommand(delegate()
			{
				this.NotifySelectionComplete();
				if (this.SelectedZone == "[New Zone]...")
				{
					UserInputViewModel userInputViewModel = new UserInputViewModel(this.ZoneOptions.ToList<string>(), null, new List<string>(this.Zones.ToList<string>())
					{
						""
					});
					userInputViewModel.Prompt = "Enter name of new Zone";
					userInputViewModel.Title = "Zone Name";
					UserInputMetroWindow userInputMetroWindow = new UserInputMetroWindow();
					userInputMetroWindow.DataContext = userInputViewModel;
					userInputMetroWindow.Owner = Application.Current.MainWindow;
					userInputMetroWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
					userInputMetroWindow.ComboBox.Focus();
					bool? flag = userInputMetroWindow.ShowDialog();
					if (flag == null || !flag.Value)
					{
						return;
					}
					if (!this.Zones.Contains(userInputViewModel.Result))
					{
						this.Zones.Add(userInputViewModel.Result);
					}
					this.Zones.Remove("[New Zone]...");
					this.Zones.Add("[New Zone]...");
					this.SelectedZone = userInputViewModel.Result;
				}
				foreach (HotelViewModel hotelViewModel in this.Hotels)
				{
					foreach (ShelfRow shelfRow in hotelViewModel.SelectedShelves)
					{
						shelfRow.Zone = this.SelectedZone;
					}
				}
				if (this.SelectedStack != null)
				{
					this.SelectedStack.Zone = this.SelectedZone;
				}
			});
			this.NewZone = new XRelayCommand(delegate()
			{
				UserInputWindow userInputWindow = new UserInputWindow();
				userInputWindow.Owner = Application.Current.MainWindow;
				userInputWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
				userInputWindow.Text = "Enter name of new Zone";
				userInputWindow.Title = "Zone Name";
				userInputWindow.Validation = ((string t) => !this.Zones.Contains(t));
				bool? flag = userInputWindow.ShowDialog();
				if (flag != null && flag.Value)
				{
					this.Zones.Add(userInputWindow.Value);
				}
			});
			this.SetLabware = new XRelayCommand(delegate()
			{
				this.NotifySelectionComplete();
				if (this.SelectedLabware == null)
				{
					System.Windows.MessageBox.Show("Please select labware");
					return;
				}
				foreach (HotelViewModel hotelViewModel in this.Hotels)
				{
					foreach (ShelfRow shelfRow in hotelViewModel.SelectedShelves)
					{
						shelfRow.Labware = ((this.SelectedLabware == "Undefined") ? "" : this.SelectedLabware);
					}
				}
				if (this.SelectedStack != null)
				{
					if (this.SelectedLabware == "Undefined" && !BootStrapCache.LabwareManager.Labware.Any((LabwareDefinition l) => l.Name == this.SelectedLabware))
					{
						System.Windows.MessageBox.Show("Can not set a stack labware to Undefined.");
						return;
					}
					this.SelectedStack.Labware = this.SelectedLabware;
				}
			});
			this.GenerateBarcodeSequence = new XRelayCommand(delegate()
			{
				this.NotifySelectionComplete();
				string text = this.BarcodeSequence;
				if (string.IsNullOrEmpty(text))
				{
					text = "Plate ";
				}
				List<char> list = new List<char>();
				List<char> list2 = new List<char>();
				foreach (char c in text.Reverse<char>())
				{
					if (list2.Count == 0 && char.IsDigit(c))
					{
						list.Insert(0, c);
					}
					else
					{
						list2.Insert(0, c);
					}
				}
				string str = new string(list2.ToArray());
				int num = 1;
				if (list.Count > 0)
				{
					num = int.Parse(new string(list.ToArray()));
				}
				foreach (HotelViewModel hotelViewModel in this.Hotels)
				{
					foreach (ShelfRow shelfRow in from s in hotelViewModel.SelectedShelves
					orderby s.Shelf
					select s)
					{
						string barcode = str + num.ToString().PadLeft(list.Count, '0');
						shelfRow.Barcode = barcode;
						num++;
					}
				}
			});
			this.LiddedYes = new XRelayCommand(delegate()
			{
				this.NotifySelectionComplete();
				foreach (HotelViewModel hotelViewModel in this.Hotels)
				{
					foreach (ShelfRow shelfRow in hotelViewModel.SelectedShelves)
					{
						shelfRow.Is_Lidded = true;
					}
				}
				if (this.SelectedStack != null)
				{
					this.SelectedStack.Lidded = true;
				}
			});
			this.LiddedNo = new XRelayCommand(delegate()
			{
				this.NotifySelectionComplete();
				foreach (HotelViewModel hotelViewModel in this.Hotels)
				{
					foreach (ShelfRow shelfRow in hotelViewModel.SelectedShelves)
					{
						shelfRow.Is_Lidded = false;
					}
				}
				if (this.SelectedStack != null)
				{
					this.SelectedStack.Lidded = false;
				}
			});
			this.SealedYes = new XRelayCommand(delegate()
			{
				this.NotifySelectionComplete();
				foreach (HotelViewModel hotelViewModel in this.Hotels)
				{
					foreach (ShelfRow shelfRow in hotelViewModel.SelectedShelves)
					{
						shelfRow.Is_Sealed = true;
					}
				}
				if (this.SelectedStack != null)
				{
					this.SelectedStack.Sealed = true;
				}
			});
			this.SealedNo = new XRelayCommand(delegate()
			{
				this.NotifySelectionComplete();
				foreach (HotelViewModel hotelViewModel in this.Hotels)
				{
					foreach (ShelfRow shelfRow in hotelViewModel.SelectedShelves)
					{
						shelfRow.Is_Sealed = false;
					}
				}
				if (this.SelectedStack != null)
				{
					this.SelectedStack.Sealed = false;
				}
			});
			this.SelectZone = new XRelayCommand(delegate()
			{
				string selectedZone = this.SelectedZone;
				if (selectedZone != null)
				{
					foreach (HotelViewModel hotelViewModel in this.Hotels)
					{
						foreach (ShelfRow shelfRow in hotelViewModel.Shelves)
						{
							if (shelfRow.Zone == selectedZone)
							{
								shelfRow.IsSelected = true;
							}
							else
							{
								shelfRow.IsSelected = false;
							}
						}
					}
					foreach (HotelViewModel item in this.Hotels)
					{
						ListBox listBox = BasicContentEditor.FindVisualChild<ListBox>(this.hotelsItems.ItemContainerGenerator.ContainerFromItem(item) as ContentPresenter);
						foreach (object obj in ((IEnumerable)listBox.Items))
						{
							DependencyObject dependencyObject = listBox.ItemContainerGenerator.ContainerFromItem(obj);
							if (obj is ShelfRow && (obj as ShelfRow).Zone == selectedZone)
							{
								(dependencyObject as ListBoxItem).IsSelected = true;
							}
						}
					}
				}
			});
			this.ClearSelected = new XRelayCommand(delegate()
			{
				this.NotifySelectionComplete();
				foreach (HotelViewModel hotelViewModel in this.Hotels)
				{
					foreach (ShelfRow shelfRow in hotelViewModel.SelectedShelves)
					{
						shelfRow.Barcode = string.Empty;
					}
				}
			});
		}

		public static T FindVisualChild<T>(DependencyObject depObj) where T : DependencyObject
		{
			if (depObj != null)
			{
				for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
				{
					DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
					if (child != null && child is T)
					{
						return (T)((object)child);
					}
					T t = BasicContentEditor.FindVisualChild<T>(child);
					if (t != null)
					{
						return t;
					}
				}
			}
			return default(T);
		}

		public void SetStorageManager(StorageManager storageManager)
		{
			this.StorageManager = storageManager;
			this.RefreshFromStorageManager();
		}

		private void RefreshFromStorageManager()
		{
			this.Hotels.Clear();
			this.Zones.Clear();
			this.Labware.Clear();
			this.Stacks.Clear();
			foreach (IGrouping<string, ShelfRow> grouping in from r in this.StorageManager.DataTableHelper.WorkingShelfCollection
			group r by r.Hotel)
			{
				HotelViewModel hotel = new HotelViewModel
				{
					Name = grouping.Key
				};
				hotel.Shelves = new ObservableCollection<ShelfRow>(grouping.OrderByDescending((ShelfRow s) => s.Shelf));
				this.Hotels.Add(hotel);
				hotel.SelectedShelves.CollectionChanged += this.SelectedShelves_CollectionChanged;
				BasicContentEditor.DisposeActions.Add(delegate
				{
					hotel.SelectedShelves.CollectionChanged -= this.SelectedShelves_CollectionChanged;
				});
			}
			IEnumerable<string> source = (from r in this.StorageManager.AllShelves select r.Zone).Distinct<string>();
			IEnumerable<string> source2 = (from r in this.StorageManager.AllStackContents select r.Zone).Distinct<string>();
			
			source.ForEach(delegate(string z)
			{
				if (!this.Zones.Contains(z))
				{
					this.Zones.Add(z);
				}
			});

			source2.ForEach(delegate(string z)
			{
				if (!this.Zones.Contains(z))
				{
					this.Zones.Add(z);
				}
			});
			this.Zones.Add("[New Zone]...");
			this.SelectedZone = source.FirstOrDefault<string>();
			new string[]
			{
				"Undefined"
			}.Concat(from l in BootStrapCache.LabwareManager.Labware select l.Name).ForEach(delegate(string l)
			{
				this.Labware.Add(l);
			});
			this.SelectedLabware = this.Labware.FirstOrDefault<string>();
			foreach (StackContentRow stack in this.StorageManager.DataTableHelper.WorkingStackCollection)
			{
				StackViewModel item = new StackViewModel(stack);
				this.Stacks.Add(item);
			}
			this.NotAllStacks = this.Hotels.Any<HotelViewModel>();
		}

		private void SelectedShelves_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			if (e.Action == NotifyCollectionChangedAction.Add && e.NewItems.Count > 0)
			{
				this.SelectedStack = null;
			}
		}

		private void stackItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (e.AddedItems != null && e.AddedItems.Count > 0)
			{
				this.ClearHotelSelection();
			}
		}

		private void ClearHotelSelection()
		{
			if (this.Hotels == null)
			{
				return;
			}
			foreach (HotelViewModel item in this.Hotels)
			{
				FrameworkElement frameworkElement = this.hotelsItems.ItemContainerGenerator.ContainerFromItem(item) as FrameworkElement;
				if (frameworkElement != null)
				{
					ContentPresenter contentPresenter = BasicContentEditor.FindVisualChild<ContentPresenter>(frameworkElement);
					if (contentPresenter != null && contentPresenter.Content is Grid && (contentPresenter.Content as Grid).Parent != null)
					{
						HotelView hotelView = (contentPresenter.Content as Grid).Parent as HotelView;
						if (hotelView != null)
						{
							hotelView.ShelvesListBox.UnselectAll();
						}
					}
				}
			}
		}

		protected virtual void OnPropertyChanged(string propertyName)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		public void NotifySelectionComplete()
		{
			BootStrapCache.MessagingService.SafePublish<SelectionCompleteMessage>(new SelectionCompleteMessage(this), false);
		}

		public void Dispose()
		{
			foreach (Action action in BasicContentEditor.DisposeActions)
			{
				action();
			}
			BasicContentEditor.DisposeActions.Clear();
		}

		private void StackPanel_RequestBringIntoView(object sender, RequestBringIntoViewEventArgs e)
		{
			e.Handled = true;
		}

		public void RequestViewUpdate()
		{
			this.RefreshFromStorageManager();
		}

	
	}
}
