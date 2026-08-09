using Prism.Mvvm;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Controls; 

namespace BioFoundry.StorageBaseDrvier.Editor
{
	public class StorageEditorViewModel : BindableBase
	{
		public ObservableCollection<StorageTypes> AvailableAdvancedStorageViews { get; set; }

		public StorageTypes? SelectedAdvancedStorageView
		{
			get
			{
				return this.SelectedAdvancedStorageViewPrivate;
			}
			set
			{
				StorageTypes? selectedAdvancedStorageViewPrivate = this.SelectedAdvancedStorageViewPrivate;
				StorageTypes? storageTypes = value;
				if (!(selectedAdvancedStorageViewPrivate.GetValueOrDefault() == storageTypes.GetValueOrDefault() & selectedAdvancedStorageViewPrivate != null == (storageTypes != null)))
				{
					this.SelectedAdvancedStorageViewPrivate = value;
					this.RaisePropertyChanged("SelectedAdvancedStorageView");
				}
			}
		}

		public UserControl AdvancedStorageControl
		{
			get
			{
				return this.AdvancedStorageControlPrivate;
			}
			set
			{
			SetProperty(ref this.AdvancedStorageControlPrivate, value);
			}
		}

		public StorageEditorViewModel(StorageManager storageManager)
		{
			this.CreateAdvancedStorageViewOptions(storageManager);
		}

		private void CreateAdvancedStorageViewOptions(StorageManager storageManager)
		{
			this.AvailableAdvancedStorageViews = new ObservableCollection<StorageTypes>();
			if (storageManager.AllShelves != null && storageManager.AllShelves.Any<ShelfRow>())
			{
				this.AvailableAdvancedStorageViews.Add(StorageTypes.Hotels);
			}
			if (storageManager.AllStackContents != null && storageManager.AllStackContents.Any<StackContentRow>())
			{
				this.AvailableAdvancedStorageViews.Add(StorageTypes.Stacks);
			}
			this.SelectedAdvancedStorageView = new StorageTypes?(this.AvailableAdvancedStorageViews.FirstOrDefault<StorageTypes>());
		}

		private void UpdateAdvancedStorageSelection()
		{
			if (this.SelectedAdvancedStorageView == null)
			{
				this.AdvancedStorageControl = null;
				return;
			}
			if (this.SelectedAdvancedStorageView.Value == StorageTypes.Hotels)
			{
				this.AdvancedStorageControl = new AdvancedHotelView();
				return;
			}
			this.AdvancedStorageControl = new AdvancedStackView();
		}

		private StorageTypes? SelectedAdvancedStorageViewPrivate;

		private UserControl AdvancedStorageControlPrivate;
	}
}
