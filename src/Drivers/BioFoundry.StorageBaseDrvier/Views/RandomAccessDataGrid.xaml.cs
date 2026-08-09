using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BioFoundry.StorageBaseDrvier.Views
{
	public partial class RandomAccessDataGrid : UserControl
	{
		public ObservableCollection<object> SelectedDataGridItems
		{
			get
			{
				return this.SelectedDataGridItemsPrivate;
			}
			set
			{
				if (this.SelectedDataGridItemsPrivate != value)
				{
					this.SelectedDataGridItemsPrivate = value;
				}
			}
		}

		public RandomAccessDataGrid()
		{
			base.Loaded += this.RandomAccessDataGrid_Loaded;
			this.InitializeComponent();
			this.SelectedDataGridItems = new ObservableCollection<object>();
			this.MyDataGrid.SelectionChanged += this.MyDataGrid_SelectionChanged;
		}

		private void RandomAccessDataGrid_Loaded(object sender, RoutedEventArgs e)
		{
		}

		private void MyDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
		}

		private ObservableCollection<object> SelectedDataGridItemsPrivate;
	}
}
