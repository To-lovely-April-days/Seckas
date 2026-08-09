using System;
using System.Collections.ObjectModel; 
using Prism.Mvvm;

namespace BioFoundry.StorageBaseDrvier.Editor.Basic
{
	public class HotelViewModel : BindableBase
	{
		public HotelViewModel()
		{
			this.SelectedShelves = new ObservableCollection<ShelfRow>();
		}

		public string Name { get; set; }

		public ObservableCollection<ShelfRow> Shelves { get; set; }

		public ObservableCollection<ShelfRow> SelectedShelves { get; set; }
	}
}
