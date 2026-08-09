using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup; 

namespace BioFoundry.StorageBaseDrvier.Views
{
	public partial class UserInputMetroWindow : Window
	{
		public UserInputMetroWindow()
		{
			this.InitializeComponent();
			this.ComboBox.GotFocus += this.ComboBox_GotFocus;
			this.ComboBox.Loaded += this.ComboBox_Loaded;
		}

		private void ComboBox_Loaded(object sender, RoutedEventArgs e)
		{
			TextBox textBox = (TextBox)this.ComboBox.Template.FindName("PART_EditableTextBox", this.ComboBox);
			if (textBox != null)
			{
				textBox.Focus();
				textBox.Select(0, textBox.Text.Length);
			}
		}

		private void ComboBox_GotFocus(object sender, RoutedEventArgs e)
		{
		}

		private void OKButton_Click(object sender, RoutedEventArgs e)
		{
			base.DialogResult = new bool?(true);
		}

		private void CancelButton_Click(object sender, RoutedEventArgs e)
		{
			base.DialogResult = new bool?(false);
		}
	}
}
