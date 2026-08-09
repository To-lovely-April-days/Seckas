using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Base.Common;
using BioFoundry.StorageBaseDrvier.Editor.Basic; 

namespace BioFoundry.StorageBaseDrvier.Editor
{
	public partial class StorageEditorWindow : Window
	{
		public StorageEditorWindow()
		{
			base.Width = BootStrapCache.ProgramManager.GlobalConfigurationManager.GetOrDefault<double>("Storage Window Width", 1200.0);
			base.Height = BootStrapCache.ProgramManager.GlobalConfigurationManager.GetOrDefault<double>("Storage Window Height", 750.0);
			if (BootStrapCache.ProgramManager.GlobalConfigurationManager.GetOrDefault<bool>("Storage Window Maximized", false))
			{
				base.WindowState = WindowState.Maximized;
			}
			this.InitializeComponent();
			base.Loaded += this.StorageContentEditorWindow_Loaded;
			base.Closing += this.StorageContentEditorWindow_Closing;
			base.Closed += this.StorageEditorWindow_Closed;
		}

		private void StorageEditorWindow_Closed(object sender, EventArgs e)
		{
			if (this.basicEditor != null)
			{
				try
				{
					this.basicEditor.Dispose();
				}
				catch (Exception exception)
				{
					Log.LogException(exception, "Storage Window Closed");
				}
			}
		}

		private void StorageContentEditorWindow_Closing(object sender, CancelEventArgs e)
		{
			if (!this.ManuallyClosed)
			{
				BootStrapper.GetInstance<ProgramManager>().StopProgram();
			}
		}

		private void StorageContentEditorWindow_Loaded(object sender, RoutedEventArgs e)
		{
			UniversalStorageInstrument universalStorageInstrument = base.DataContext as UniversalStorageInstrument;
			if (universalStorageInstrument == null)
			{
				throw new InvalidOperationException("Storage Content Editor Window cannot identify DataContext as UniversalStorageInstrument");
			}
			base.Title = "Storage Content - " + universalStorageInstrument.InstanceName;
		}

		private void SubmitButton_Click(object sender, RoutedEventArgs e)
		{
			UniversalStorageInstrument universalStorageInstrument = base.DataContext as UniversalStorageInstrument;
			if (universalStorageInstrument == null)
			{
				throw new InvalidOperationException("Storage Content Editor Window cannot identify DataContext as UniversalStorageInstrument");
			}
			string[] array = (from c in universalStorageInstrument.StorageManager.AllShelves
			where !string.IsNullOrEmpty(c.Barcode)
			select c.Barcode).ToArray<string>();
			string[] array2 = array.Distinct<string>().ToArray<string>();
			if (array.Length != array2.Length)
			{
				List<string> list = new List<string>();
				string[] array3 = array2;
				for (int i = 0; i < array3.Length; i++)
				{
					string barcode = array3[i];
					if (array.Count((string b) => b == barcode) > 1)
					{
						string item = "Duplicate: " + barcode + " in " + string.Join(" and ", from c in universalStorageInstrument.StorageManager.AllShelves
						where c.Barcode == barcode
						select c.Hotel + " Shelf " + c.Shelf.ToString());
						list.Add(item);
					}
				}
				MessageBox.Show("Error! Duplicate barcodes detected.  Please eliminate duplicates: " + Environment.NewLine + string.Join(Environment.NewLine, list), "Duplicate Barcodes Detected");
				return;
			}
			if (universalStorageInstrument.StorageManager.AllStackContents.Count > 1)
			{
				if (universalStorageInstrument.StorageManager.AllStackContents.Any((StackContentRow c) => c.DirectionEnum == LIFODirection.Input && c.Plates_In_Stack != 0))
				{
					if (!universalStorageInstrument.StorageManager.AllStackContents.Any((StackContentRow c) => c.DirectionEnum == LIFODirection.Output) && BootStrapper.GetInstance<ConfigurationManager>().GetOrDefault<bool>("WarnIfTwoDirectionsNotConfiguredForLIFOStacks", true) && MessageBox.Show("Warning - Current LIFO configuration has no stack configurated for plates to be returned. Continue Anyway?", "Warning!", MessageBoxButton.OKCancel) == MessageBoxResult.Cancel)
					{
						return;
					}
				}
			}
			universalStorageInstrument.StorageManager.DataTableHelper.SaveData.Execute();
			this.ManuallyClosed = true;
			BootStrapCache.ProgramManager.GlobalConfigurationManager.Set<double>("Storage Window Width", base.Width);
			BootStrapCache.ProgramManager.GlobalConfigurationManager.Set<double>("Storage Window Height", base.Height);
			BootStrapCache.ProgramManager.GlobalConfigurationManager.Set<bool>("Storage Window Maximized", base.WindowState == WindowState.Maximized);
			base.Close();
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			this.ManuallyClosed = true;
			base.Close();
		}

		private bool ManuallyClosed;
	}
}
