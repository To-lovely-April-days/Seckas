using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.Base.Common;
using Prism.Commands;
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading; 

namespace BioFoundry.StorageBaseDrvier.Editor.Basic
{
	public partial class RuntimeOrderStarterWindow : Window, INotifyPropertyChanged
    {
        private StorageManager StorageManager; 
        private ObservableCollection<string> ZonesPrivate = new ObservableCollection<string>(); 
        private string SelectedZonePrivate;

        public ObservableCollection<HotelViewModel> Hotels { get; set; } = new ObservableCollection<HotelViewModel>();

		public event PropertyChangedEventHandler PropertyChanged;

		public ObservableCollection<string> Zones
		{
			get
			{
				return this.ZonesPrivate;
			}
			set
			{
				if (this.ZonesPrivate != value)
				{
					this.ZonesPrivate = value;
					this.OnPropertyChanged("Zones");
				}
			}
		}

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
				this.OnSelectedZoneChanged();
			}
		}

		public XRelayCommand Start { get; set; }

		public RuntimeOrderStarterWindow()
		{
			this.Hotels = new ObservableCollection<HotelViewModel>();
			this.Zones = new ObservableCollection<string>();
			this.InitializeComponent();
			base.DataContext = this;
			this.Start = new XRelayCommand(delegate( )
			{
				BootStrapCache.MessagingService.Publish<NotificationMessage>(new NotificationMessage(this, "<StartOrderCommand Zone=\"" + this.SelectedZone + "\"/>"));
				string[] array = (from c in BootStrapCache.RuntimeDataManager.GetAllRows("Schedule", new string[]
				{
					"RunAfter",
					"Status",
					"RunId"
				})
				where !string.IsNullOrWhiteSpace(c[0]) && c[1].ToLower() == "scheduled"
				select c).FirstOrDefault<string[]>();
				if (array != null)
				{
					BootStrapCache.RuntimeDataManager.UpdateRow("Schedule", "RunId", array[2], "RunAfter", "");
				}
                //todo:BootStrapCache内没有这个方法
                //	BootStrapCache.ProgramManager.CheckAssayStatusesForTimeToRun();
            }, ( ) => !string.IsNullOrEmpty(this.SelectedZone));

			DispatcherTimer timer = new DispatcherTimer();
			timer.Interval = TimeSpan.FromSeconds(3.0);
			timer.Tick += this.Timer_Tick;
			timer.Start();
			base.Closing += delegate(object s, CancelEventArgs e)
			{
				timer.Stop();
				timer.Tick -= this.Timer_Tick;
			};
		}

		private void Timer_Tick(object sender, EventArgs e)
		{
			UIHelper.RunOnGuiThread(delegate
			{
				try
				{
					this.UpdateHotels();
				}
				catch (Exception exception)
				{
					Log.LogException(exception, "Order Window Timer Tick to Update Hotels");
				}
			});
		}

		private void OnSelectedZoneChanged()
		{
			UIHelper.QueueOnGuiThread(delegate
			{
				this.Start.RaiseCanExecuteChanged();
				foreach (ShelfRow shelfRow in this.Hotels.SelectMany((HotelViewModel s) => s.Shelves))
				{
					if (shelfRow.Zone == this.SelectedZone)
					{
						shelfRow.IsSelected = true;
					}
					else
					{
						shelfRow.IsSelected = false;
					}
				}
				foreach (HotelViewModel item in this.Hotels)
				{
					ListBox listBox = BasicContentEditor.FindVisualChild<ListBox>(this.hotelsItems.ItemContainerGenerator.ContainerFromItem(item) as ContentPresenter);
					if (listBox != null)
					{
						foreach (object obj in ((IEnumerable)listBox.Items))
						{
							DependencyObject dependencyObject = listBox.ItemContainerGenerator.ContainerFromItem(obj);
							if (obj is ShelfRow && (obj as ShelfRow).Zone == this.SelectedZone)
							{
								(dependencyObject as ListBoxItem).IsSelected = true;
							}
							else
							{
								(dependencyObject as ListBoxItem).IsSelected = false;
							}
						}
					}
				}
			});
		}

		public void SetStorageManager(StorageManager storageManager)
		{
			this.StorageManager = storageManager;
			this.SubscribeToHotelTableChanged(storageManager);
			this.BuildHotels();
		}

		private void SubscribeToHotelTableChanged(StorageManager storageManager)
		{
			string hotelTableName = storageManager.DataTableHelper.HotelTableName;
			BootStrapCache.MessagingService.Subscribe<DataTableModifiedMessage>(delegate(DataTableModifiedMessage m)
			{
				UIHelper.RunOnGuiThread(delegate
				{
					try
					{
						if (m.TableName == hotelTableName)
						{
							this.UpdateHotels();
						}
						if (m.TableName == "Schedule")
						{
							this.UpdateZones();
						}
					}
					catch (Exception exception)
					{
						Log.LogException(exception, "Order Window data table change message to Update Hotels");
					}
				});
			});
		}

		private void UpdateZones()
		{
			string selectedZone = this.SelectedZone;
			ObservableCollection<string> newZones = new ObservableCollection<string>();
			string[] source = (from s in this.Hotels.SelectMany((HotelViewModel h) => h.Shelves)
			where !string.IsNullOrEmpty(s.Barcode)
			select s into r
			select r.Zone).Distinct<string>().ToArray<string>();
			string[] zonesInScheduleTable = (from c in BootStrapCache.RuntimeDataManager.GetAllRows("Schedule", new string[]
			{
				"RunAfter",
				"Status"
			})
			where !string.IsNullOrWhiteSpace(c[0]) && c[1].ToLower() == "scheduled"
			select c[0]).ToArray<string>();
			source.ForEach(delegate(string z)
			{
				if (zonesInScheduleTable.Any((string c) => c == z))
				{
					newZones.Add(z);
				}
			});
			this.Zones = newZones;
			if (this.Zones.Contains(selectedZone))
			{
				this.SelectedZone = selectedZone;
				return;
			}
			this.SelectedZone = zonesInScheduleTable.FirstOrDefault<string>();
		}

		private void UpdateHotels()
		{
			IEnumerable<string[]> allRows = this.StorageManager.RuntimeDataManager.GetAllRows(this.StorageManager.DataTableHelper.HotelTableName, new string[]
			{
				"Hotel",
				"Shelf",
				"Barcode",
				"Zone"
			});
			using (IEnumerator<ShelfRow> enumerator = this.Hotels.SelectMany((HotelViewModel h) => h.Shelves).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ShelfRow shelf = enumerator.Current;
					string[] array = allRows.FirstOrDefault((string[] r) => r[0] == shelf.Hotel && r[1] == shelf.Shelf.ToString());
					if (array != null)
					{
						if (shelf.Barcode != array[2])
						{
							shelf.Barcode = array[2];
						}
						if (shelf.Zone != array[3])
						{
							shelf.Zone = array[3];
						}
					}
				}
			}
			this.OnPropertyChanged("Hotels");
			this.UpdateZones();
		}

		private void BuildHotels()
		{
			this.Hotels.Clear();
			foreach (IGrouping<string, ShelfRow> grouping in from r in this.StorageManager.DataTableHelper.WorkingShelfCollection
			group r by r.Hotel)
			{
				HotelViewModel hotelViewModel = new HotelViewModel
				{
					Name = grouping.Key
				};
				hotelViewModel.Shelves = new ObservableCollection<ShelfRow>(grouping.OrderByDescending((ShelfRow s) => s.Shelf));
				this.Hotels.Add(hotelViewModel);
			}
			this.UpdateZones();
		}

		protected virtual void OnPropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged == null)
			{
				return;
			}
			propertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}

	}
}
