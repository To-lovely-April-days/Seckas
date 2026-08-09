using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BioFoundry.StorageBaseDrvier.Editor.Basic
{
	public partial class StackGrid : UserControl
	{
		public StackGrid()
		{
			this.InitializeComponent();
		}

		public void ClearGrid()
		{
			this.grid.Children.Clear();
			this.grid.Children.Clear();
			this.grid.RowDefinitions.Clear();
			this.grid.ColumnDefinitions.Clear();
			this.grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(200.0)
			});
		}

		public void AddRowDefinitions(int count)
		{
			for (int i = 0; i < count; i++)
			{
				this.grid.RowDefinitions.Add(new RowDefinition
				{
					Height = new GridLength(1.0, GridUnitType.Star)
				});
			}
		}

		public void AddRow(UIElement element, int index)
		{
			Grid.SetRow(element, index);
			this.grid.Children.Add(element);
		}
	}
}
