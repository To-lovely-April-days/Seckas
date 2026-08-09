using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.Controls.Ctrs;
using BioFoundry.Controls.Languages;
using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media; 

namespace BioFoundry.StorageBaseDrvier.Views
{
	public partial class DefaultStorageConfigurationView : XWindow 
	{
		public DefaultStorageConfigurationView()
		{
			this.InitializeComponent();
			base.Loaded += this.DefaultStorageConfigurationView_Loaded;
		}

		private void DefaultStorageConfigurationView_Loaded(object sender, RoutedEventArgs e)
		{
			Instrument instrument = base.DataContext as Instrument;
			UniversalStorageInstrument universalStorageInstrument = instrument as UniversalStorageInstrument;
			if (universalStorageInstrument != null)
			{
				if (universalStorageInstrument != null && universalStorageInstrument.PatternFilePath != null)
				{
					this.PatternFileTextBox.Text = universalStorageInstrument.PatternFilePath;
				}
				else
				{
					this.PatternFileTextBox.Text = string.Empty;
				}
			}
			base.Title = LanguageManager.Instance.GetLangValue("Storage Configuration")+" - " + instrument.Name;
			if (instrument.SelectedStorageConfiguration == null)
			{
				this.SelectionBox.SelectedIndex = 0;
				return;
			}
			int num = instrument.StorageConfigurations.IndexOf(instrument.SelectedStorageConfiguration);
			if (num >= 0)
			{
				this.SelectionBox.SelectedIndex = num;
			}
		}

		private void SelectionBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			this.SourceSelectionBox.SelectedIndex = 0;
		}

		private void TextBox_LostFocus(object sender, RoutedEventArgs e)
		{
			TextBox textbox = sender as TextBox;
			this.TextBoxDisplayMode(textbox);
		}

		private void TextBox_MouseDown(object sender, MouseButtonEventArgs e)
		{
			TextBox textBox = sender as TextBox;
			if (e.LeftButton == MouseButtonState.Pressed && e.ClickCount == 2)
			{
				this.TextBoxEditMode(textBox);
			}
			this.SelectionBox.SelectedItem = textBox.DataContext;
		}

		private void SourceTextBox_MouseDown(object sender, MouseButtonEventArgs e)
		{
			TextBox textBox = sender as TextBox;
			if (e.LeftButton == MouseButtonState.Pressed && e.ClickCount == 2)
			{
				this.TextBoxEditMode(textBox);
			}
			this.SourceSelectionBox.SelectedItem = textBox.DataContext;
		}

		private void TextBoxEditMode(TextBox textbox)
		{
			textbox.IsReadOnly = false;
			textbox.BorderThickness = new Thickness(1.0);
			textbox.Background = new SolidColorBrush(Colors.White);
			textbox.Focus();
			textbox.SelectAll();
			textbox.Cursor = Cursors.IBeam;
		}

		private void TextBoxDisplayMode(TextBox textbox)
		{
			textbox.IsReadOnly = true;
			textbox.BorderThickness = new Thickness(0.0);
			textbox.Background = new SolidColorBrush(Colors.Transparent);
			textbox.Cursor = Cursors.Arrow;
		}

		private void MenuItem_Click(object sender, RoutedEventArgs e)
		{
			MenuItem menuItem = sender as MenuItem;
			if (menuItem != null)
			{
				TextBox textbox = UIHelper.FindChild<TextBox>(((ContextMenu)menuItem.Parent).PlacementTarget as Grid, "DisplayBox");
				this.TextBoxEditMode(textbox);
			}
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			UniversalStorageInstrument universalStorageInstrument = base.DataContext as UniversalStorageInstrument;
			universalStorageInstrument.StorageManager.DataTableHelper.CreateShelfAndStackRows();
			universalStorageInstrument.NumberOfHotels = (from s in universalStorageInstrument.StorageManager.AllShelves
			select s.Hotel).Distinct<string>().Count<string>();
			universalStorageInstrument.NumberOfStacks = universalStorageInstrument.StorageManager.AllStackContents.Count<StackContentRow>();
			BootStrapper.GetInstance<CompositionManager>().BuildTeachPoints(universalStorageInstrument);
		}

		private void PatternFileTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			if (base.DataContext == null)
			{
				return;
			}
			UniversalStorageInstrument universalStorageInstrument = base.DataContext as UniversalStorageInstrument;
			if (universalStorageInstrument != null)
			{
				universalStorageInstrument.PatternFilePath = this.PatternFileTextBox.Text;
			}
		}

		private void MetroWindow_Closing(object sender, CancelEventArgs e)
		{
			try
			{
				string text = this.PatternFileTextBox.Text;
				if (!string.IsNullOrEmpty(text))
				{
					if (!File.Exists(text))
					{
						throw new Exception("Unable to find pattern file: " + text);
					}
					string[] array = File.ReadAllLines(text);
					if (array == null || !array.Any<string>())
					{
						throw new Exception("Pattern file is empty.  File:  " + text);
					}
					bool flag = array.First<string>().ToLower().Contains("shelf");
					if (flag)
					{
						array = array.Skip(1).ToArray<string>();
					}
					for (int i = 0; i < array.Length; i++)
					{
						string[] array2 = array[i].Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
						if (array2.Count<string>() != 2)
						{
							throw new InvalidOperationException("Improper formatting for pattern file.  Format should be 'Hotel Name, Shelf Number'.");
						}
						int num;
						if (!int.TryParse(array2[1].Trim(), out num))
						{
							throw new InvalidOperationException(string.Format("Unable to parse shelf number: {0} on line {1}. Please check format of file.  Format should be 'Hotel Name, Shelf Number'. (ex: Hotel 1,1)", array2[1], i + (flag ? 1 : 0)));
						}
					}
					UniversalStorageInstrument universalStorageInstrument = (base.DataContext as Instrument) as UniversalStorageInstrument;
					if (universalStorageInstrument != null)
					{
						ObservableCollection<ShelfRow> allShelves = universalStorageInstrument.StorageManager.DataTableHelper.AllShelves;
						int count = allShelves.Count;
						int count2 = universalStorageInstrument.StorageManager.PatternFileShelves.Count;
						if (universalStorageInstrument.StorageManager.PatternFileShelves.Any((ShelfRow pfs) => allShelves.FirstOrDefault((ShelfRow al) => al.Hotel == pfs.Hotel && al.Shelf == pfs.Shelf) == null))
						{
							throw new Exception("Found mismatch Hotel & Shelf.  Please verify that all shelves specified in the pattern file exist on the instrument.");
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (System.Windows.MessageBox.Show("Error with Pattern File.  " + ex.Message, "Error Loading Pattern File", MessageBoxButton.OKCancel) == MessageBoxResult.Cancel)
				{
					e.Cancel = true;
				}
			}
		}

	 
	}
}
