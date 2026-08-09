using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace BioFoundry.ApplicationManager.UI
{
    public class DragSelectionHelper : DependencyObject
    {
        public static bool GetIsDragSelectionEnabled(DependencyObject obj)
        {
            return (bool)obj.GetValue(DragSelectionHelper.IsDragSelectionEnabledProperty);
        }

        public static void SetIsDragSelectionEnabled(DependencyObject obj, bool value)
        {
            obj.SetValue(DragSelectionHelper.IsDragSelectionEnabledProperty, value);
        }

        private static void IsDragSelectingEnabledPropertyChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
        {
            ListBox listBox = o as ListBox;
            if (listBox == null)
            {
                return;
            }
            if (DragSelectionHelper.GetIsDragSelectionEnabled(listBox))
            {
                listBox.SelectionMode = SelectionMode.Multiple;
                listBox.PreviewMouseRightButtonDown += DragSelectionHelper.listBox_PreviewMouseRightButtonDown;
                listBox.PreviewMouseLeftButtonDown += DragSelectionHelper.listBox_PreviewMouseLeftButtonDown;
                listBox.PreviewTouchDown += DragSelectionHelper.ListBox_PreviewTouchDown;
                listBox.PreviewMouseLeftButtonUp += DragSelectionHelper.listBox_PreviewMouseLeftButtonUp;
                listBox.PreviewTouchUp += DragSelectionHelper.ListBox_PreviewTouchUp;
                listBox.PreviewKeyDown += DragSelectionHelper.listBox_PreviewKeyDown;
                listBox.PreviewKeyUp += DragSelectionHelper.listBox_PreviewKeyUp;
                return;
            }
            listBox.SelectionMode = SelectionMode.Extended;
            listBox.PreviewMouseRightButtonDown -= DragSelectionHelper.listBox_PreviewMouseRightButtonDown;
            listBox.PreviewMouseLeftButtonDown -= DragSelectionHelper.listBox_PreviewMouseLeftButtonDown;
            listBox.PreviewTouchDown -= DragSelectionHelper.ListBox_PreviewTouchDown;
            listBox.PreviewMouseLeftButtonUp -= DragSelectionHelper.listBox_PreviewMouseLeftButtonUp;
            listBox.PreviewTouchUp -= DragSelectionHelper.ListBox_PreviewTouchUp;
            listBox.PreviewKeyDown -= DragSelectionHelper.listBox_PreviewKeyDown;
            listBox.PreviewKeyUp -= DragSelectionHelper.listBox_PreviewKeyUp;
        }

        private static void listBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            ListBox listBox = sender as ListBox;
            if (listBox == null)
            {
                return;
            }
            if (e.Key == Key.LeftShift || e.Key == Key.RightShift)
            {
                DragSelectionHelper.SetIsDragSelectionEnabled(listBox, false);
            }
        }

        private static void listBox_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            ListBox listBox = sender as ListBox;
            if (listBox == null)
            {
                return;
            }
            if (e.Key == Key.LeftShift || e.Key == Key.RightShift)
            {
                DragSelectionHelper.SetIsDragSelectionEnabled(listBox, true);
            }
        }

        private static void listBox_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
        }

        private static void listBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragSelectionHelper.SetIsDragClickStarted(sender as DependencyObject, true);
        }

        private static void listBox_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            DragSelectionHelper.SetIsDragClickStarted(sender as DependencyObject, false);
        }

        private static void ListBox_PreviewTouchUp(object sender, TouchEventArgs e)
        {
            DragSelectionHelper.SetIsDragClickStarted(sender as DependencyObject, false);
        }

        private static void ListBox_PreviewTouchDown(object sender, TouchEventArgs e)
        {
            DragSelectionHelper.SetIsDragClickStarted(sender as DependencyObject, true);
        }

        public static DependencyObject GetParent(DependencyObject obj)
        {
            if (obj == null)
            {
                return null;
            }
            ContentElement contentElement = obj as ContentElement;
            if (contentElement == null)
            {
                return VisualTreeHelper.GetParent(obj);
            }
            DependencyObject parent = ContentOperations.GetParent(contentElement);
            if (parent != null)
            {
                return parent;
            }
            FrameworkContentElement frameworkContentElement = contentElement as FrameworkContentElement;
            if (frameworkContentElement == null)
            {
                return null;
            }
            return frameworkContentElement.Parent;
        }

        public static bool GetIsDragSelecting(DependencyObject obj)
        {
            return (bool)obj.GetValue(DragSelectionHelper.IsDragSelectingProperty);
        }

        public static void SetIsDragSelecting(DependencyObject obj, bool value)
        {
            obj.SetValue(DragSelectionHelper.IsDragSelectingProperty, value);
        }

        private static void IsDragSelectingPropertyChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
        {
            ListBoxItem listBoxItem = o as ListBoxItem;
            if (listBoxItem == null)
            {
                return;
            }
            if (!DragSelectionHelper.GetIsDragClickStarted(listBoxItem))
            {
                return;
            }
            if (DragSelectionHelper.GetIsDragSelecting(listBoxItem))
            {
                listBoxItem.IsSelected = true;
            }
        }

        public static bool GetIsDragClickStarted(DependencyObject obj)
        {
            return (bool)obj.GetValue(DragSelectionHelper.IsDragClickStartedProperty);
        }

        public static void SetIsDragClickStarted(DependencyObject obj, bool value)
        {
            DragSelectionHelper.CurrentListBox = (obj as ListBox);
            obj.SetValue(DragSelectionHelper.IsDragClickStartedProperty, value);
        }

        private static void IsDragClickStartedPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        {
            ListBox listBox = obj as ListBox;
            DragSelectionHelper.CurrentListBox = listBox;
            if (listBox == null)
            {
                return;
            }
            if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
            {
                return;
            }
            HitTestResult hitTestResult = VisualTreeHelper.HitTest(listBox, Mouse.GetPosition(listBox));
            if (hitTestResult == null)
            {
                return;
            }
            for (DependencyObject dependencyObject = hitTestResult.VisualHit; dependencyObject != null; dependencyObject = VisualTreeHelper.GetParent(dependencyObject))
            {
                if (dependencyObject is ScrollBar)
                {
                    return;
                }
            }
            if (DragSelectionHelper.GetIsDragClickStarted(listBox))
            {
                listBox.SelectedItems.Clear();
            }
        }

        public static readonly DependencyProperty IsDragSelectionEnabledProperty = DependencyProperty.RegisterAttached("IsDragSelectingEnabled", typeof(bool), typeof(DragSelectionHelper), new UIPropertyMetadata(false, new PropertyChangedCallback(DragSelectionHelper.IsDragSelectingEnabledPropertyChanged)));

        private static ListBox CurrentListBox;

        public static readonly DependencyProperty IsDragSelectingProperty = DependencyProperty.RegisterAttached("IsDragSelecting", typeof(bool), typeof(DragSelectionHelper), new UIPropertyMetadata(false, new PropertyChangedCallback(DragSelectionHelper.IsDragSelectingPropertyChanged)));

        public static readonly DependencyProperty IsDragClickStartedProperty = DependencyProperty.RegisterAttached("IsDragClickStarted", typeof(bool), typeof(DragSelectionHelper), new FrameworkPropertyMetadata(false, new PropertyChangedCallback(DragSelectionHelper.IsDragClickStartedPropertyChanged))
        {
            Inherits = true
        });
    }
}
