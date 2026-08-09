using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.Base.Common;
using BioFoundry.StorageBaseDrvier.Editor.Basic.Messages;  

namespace BioFoundry.StorageBaseDrvier.Editor.Basic
{
    public partial class HotelView : UserControl 
    {
        private bool SelectionComplete; 
        private object Removed; 
        private Grid grid; 
        private int children;
 
        public HotelView()
        {
            InitializeComponent();
            IDisposable selectionDispose = BootStrapCache.MessagingService.Subscribe<SelectionCompleteMessage>(delegate
            {
                OnSelectionComplete();
            });
            IDisposable clearDispose = BootStrapCache.MessagingService.Subscribe<ClearAllSelectionsMessage>(
                delegate (ClearAllSelectionsMessage m)
            {
                OnClearSelection(m.Exceptions);
            });
            BasicContentEditor.DisposeActions.Add(delegate
            {
                selectionDispose.Dispose();
            });
            BasicContentEditor.DisposeActions.Add(delegate
            {
                clearDispose.Dispose();
            });
        }

        private void OnClearSelection(List<ShelfRow> exceptions)
        {
            SelectionComplete = false;
            HotelViewModel viewModel = base.DataContext as HotelViewModel;
            base.Dispatcher.BeginInvoke((Action)delegate
            {
                ShelfRow[] array = (from ShelfRow r in ShelvesListBox.SelectedItems
                                    where !exceptions.Contains(r)
                                    select r).ToArray();
                foreach (ShelfRow shelfRow in array)
                {
                    if (ShelvesListBox.SelectedItems.Contains(shelfRow))
                    {
                        ShelvesListBox.SelectedItems.Remove(shelfRow);
                    }
                    if (viewModel.SelectedShelves.Contains(shelfRow))
                    {
                        viewModel.SelectedShelves.Remove(shelfRow);
                    }
                }
            });
        }

        private void OnSelectionComplete()
        {
            SelectionComplete = true;
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            TextBox currentTextBox = sender as TextBox;
            if (e.Key == Key.Return)
            {
                SelectNextTextBox(currentTextBox);
            }
        }

        private void SelectNextTextBox(TextBox currentTextBox)
        {
            ListBox listBox = UIHelper.FindVisualParent<ListBox>((DependencyObject)currentTextBox);
            List<TextBox> list = new List<TextBox>();
            foreach (object item in (IEnumerable)listBox.Items)
            {
                ListBoxItem obj = listBox.ItemContainerGenerator.ContainerFromItem(item) as ListBoxItem;
                ContentPresenter contentPresenter = FindVisualChild<ContentPresenter>(obj);
                DataTemplate contentTemplate = contentPresenter.ContentTemplate;
                TextBox textBox = (TextBox)contentTemplate.FindName("barcodeTextBox", contentPresenter);
                TextBlock textBlock = (TextBlock)contentTemplate.FindName("barcodeTextBlock", contentPresenter);
                if (textBox != null)
                {
                    list.Add(textBox);
                    textBox.Visibility = Visibility.Visible;
                }
                if (textBlock != null)
                {
                    textBlock.Visibility = Visibility.Collapsed;
                }
            }
            int num = list.IndexOf(currentTextBox);
            TextBox textBox2 = null;
            if (num > 0)
            {
                textBox2 = list[num - 1];
            }
            if (textBox2 != null)
            {
                textBox2.Focus();
                textBox2.SelectAll();
            }
            else
            {
                currentTextBox.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
            }
        }

        private childItem FindVisualChild<childItem>(DependencyObject obj) where childItem : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is childItem)
                {
                    return (childItem)child;
                }
                childItem val = FindVisualChild<childItem>(child);
                if (val != null)
                {
                    return val;
                }
            }
            return null;
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool flag = false;
            if (e.RemovedItems != null && e.RemovedItems.Count == 1)
            {
                Removed = e.RemovedItems[0];
                flag = true;
            }
            if (e.AddedItems != null && e.AddedItems.Count == 1 && e.AddedItems[0] == Removed)
            {
                e.Handled = true;
                Removed = null;
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    ListBox listBox2 = sender as ListBox;
                    if (listBox2 != null)
                    {
                        listBox2.SelectedItem = null;
                    }
                });
            }
            else
            {
                ListBox listBox = sender as ListBox;
                if (listBox == null)
                {
                    return;
                }
                HotelViewModel viewModel = base.DataContext as HotelViewModel;
                if (viewModel != null && viewModel.SelectedShelves != null)
                {
                    viewModel.SelectedShelves.Clear();
                }
                if (SelectionComplete && listBox.SelectedItems != null)
                {
                    List<ShelfRow> list = listBox.SelectedItems.Cast<ShelfRow>().ToList();
                    list.ForEach(delegate (ShelfRow r)
                    {
                        viewModel.SelectedShelves.Add(r);
                    });
                    BootStrapCache.MessagingService.SafePublish<ClearAllSelectionsMessage>(new ClearAllSelectionsMessage(this, list), false);
                }
                else if (listBox.SelectedItems != null)
                {
                    IEnumerableExtensions.ForEach<ShelfRow>(listBox.SelectedItems.Cast<ShelfRow>(), (Action<ShelfRow>)delegate (ShelfRow r)
                    {
                        viewModel.SelectedShelves.Add(r);
                    });
                }
            }
            if (!flag)
            {
                Removed = null;
            }
        }

        private void Border_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
        }

        private void SelectAllButton_Click(object sender, RoutedEventArgs e)
        {
            ShelvesListBox.SelectAll();
        }

        private void DeselectAllButton_Click(object sender, RoutedEventArgs e)
        {
            ShelvesListBox.UnselectAll();
        }

        private void Grid_LayoutUpdated(object sender, EventArgs e)
        {
            if (grid != null && children != grid.Children.Count)
            {
                UpdateGrid();
            }
        }

        private void UpdateGrid()
        {
            int num = (children = grid.Children.Count);
            int num2 = num - grid.RowDefinitions.Count;
            for (int i = 0; i < num2; i++)
            {
                grid.RowDefinitions.Add(new RowDefinition());
            }
            for (int j = 0; j < num; j++)
            {
                Grid.SetRow(grid.Children[j] as FrameworkElement, j);
            }
        }

        private void Grid_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            grid = sender as Grid;
            if (grid != null)
            {
                UpdateGrid();
            }
        }

        private void Border_MouseEnter(object sender, MouseEventArgs e)
        {
            Grid grid = (sender as Border)?.Child as Grid;
            if (grid == null)
            {
                return;
            }
            Viewbox viewbox = grid.Children.Cast<UIElement>().FirstOrDefault((UIElement c) => c is Viewbox) as Viewbox;
            if (viewbox == null)
            {
                return;
            }
            Grid grid2 = viewbox.Child as Grid;
            if (grid2 != null)
            {
                UIElement uIElement = grid2.Children.Cast<UIElement>().FirstOrDefault((UIElement c) => c is TextBlock);
                UIElement uIElement2 = grid2.Children.Cast<UIElement>().FirstOrDefault((UIElement c) => c is TextBox);
                if (uIElement != null)
                {
                    uIElement.Visibility = Visibility.Collapsed;
                }
                if (uIElement2 != null)
                {
                    uIElement2.Visibility = Visibility.Visible;
                }
            }
        }

      
    }
}
