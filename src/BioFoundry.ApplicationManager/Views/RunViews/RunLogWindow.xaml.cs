using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BioFoundry.Controls.Ctrs;

namespace BioFoundry.ApplicationManager.Views
{
	public partial class RunLogWindow : XWindow
    {
		
		public RunLogWindow()
		{
			InitializeComponent();
			base.Owner = Application.Current.MainWindow;
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			//OptionsFlyout.IsOpen = true;
		}

		private void Button_Click_1(object sender, RoutedEventArgs e)
		{
			Close();
		}

		private void Options_Click(object sender, RoutedEventArgs e)
		{
			this.optionBorder.Visibility = Visibility.Visible;
        }

		private void Button_Click_2(object sender, RoutedEventArgs e)
		{
			this.optionBorder.Visibility = Visibility.Collapsed;
        }
    }
}
