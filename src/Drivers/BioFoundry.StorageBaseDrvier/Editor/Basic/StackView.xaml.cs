using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace BioFoundry.StorageBaseDrvier.Editor.Basic
{ 

    public partial class StackView : UserControl
    {
        private Grid grid;
        private int children;

        public StackView()
		{
			this.InitializeComponent();
		}

		private void Grid_LayoutUpdated(object sender, EventArgs e)
		{
			if (this.grid != null && this.children != this.grid.Children.Count)
			{
				this.UpdateGrid();
			}
		}

		private void UpdateGrid()
		{
			int count = this.grid.Children.Count;
			this.children = count;
			this.grid.RowDefinitions.Clear();
			for (int i = 0; i < count; i++)
			{
				this.grid.RowDefinitions.Add(new RowDefinition());
			}
			for (int j = 0; j < count; j++)
			{
				Grid.SetRow(this.grid.Children[j] as FrameworkElement, j);
			}
		}

		private void Grid_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			this.grid = (sender as Grid);
			if (this.grid == null)
			{
				return;
			}
			this.UpdateGrid();
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			Button currentControl = sender as Button;
			DependencyObject dependencyObject = this.findParentTreeItem(currentControl, typeof(ListBoxItem));
			if (dependencyObject != null)
			{
				(dependencyObject as ListBoxItem).IsSelected = true;
			}
		}

		private DependencyObject findParentTreeItem(DependencyObject CurrentControl, Type ParentType)
		{
			bool flag = true;
			while (flag)
			{
				DependencyObject parent = VisualTreeHelper.GetParent(CurrentControl);
				string name = ParentType.Name;
				if (parent == null)
				{
					Debugger.Break();
					flag = false;
				}
				else
				{
					if (parent.GetType().Name == name)
					{
						return parent;
					}
					CurrentControl = parent;
				}
			}
			return null;
		}

	}
}
