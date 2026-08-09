using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows;

namespace BioFoundry.ApplicationManager.UI
{
    public static class UIHelper
    {
        public static void RunOnGuiThread(Action action)
        {
            if (Application.Current == null || Application.Current.Dispatcher.CheckAccess())
            {
                action();
                return;
            }

            Application.Current.Dispatcher.Invoke(delegate
            {
                action();
            });
        }

        public static void QueueOnGuiThread(Action action)
        {
            if (Application.Current.Dispatcher.CheckAccess())
            {
                action();
                return;
            }

            Application.Current.Dispatcher.BeginInvoke((Action)delegate
            {
                action();
            });
        }

        public static void SetWait()
        {
            RunOnGuiThread(delegate
            {
                Mouse.OverrideCursor = Cursors.Wait;
            });
            ForceUIToUpdate();
        }

        public static void RemoveWait()
        {
            ForceUIToUpdate();
            Mouse.OverrideCursor = null;
        }

        public static void ForceUIToUpdate()
        {
            DispatcherFrame frame = new DispatcherFrame();
            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Render, (DispatcherOperationCallback)delegate
            {
                frame.Continue = false;
                return null;
            }, null);
            Dispatcher.PushFrame(frame);
        }

        public static object GetDataFromListBox(ListBox source, Point point)
        {
            UIElement uIElement = source.InputHitTest(point) as UIElement;
            if (uIElement != null)
            {
                object obj = DependencyProperty.UnsetValue;
                while (obj == DependencyProperty.UnsetValue)
                {
                    obj = source.ItemContainerGenerator.ItemFromContainer(uIElement);
                    if (obj == DependencyProperty.UnsetValue)
                    {
                        uIElement = VisualTreeHelper.GetParent(uIElement) as UIElement;
                    }

                    if (uIElement == source)
                    {
                        return null;
                    }
                }

                if (obj != DependencyProperty.UnsetValue)
                {
                    return obj;
                }
            }

            return null;
        }

        public static object GetDataFromItemsControl(ItemsControl source, Point point)
        {
            UIElement uIElement = source.InputHitTest(point) as UIElement;
            if (uIElement != null)
            {
                object obj = DependencyProperty.UnsetValue;
                while (obj == DependencyProperty.UnsetValue)
                {
                    obj = source.ItemContainerGenerator.ItemFromContainer(uIElement);
                    if (obj == DependencyProperty.UnsetValue)
                    {
                        uIElement = VisualTreeHelper.GetParent(uIElement) as UIElement;
                    }

                    if (uIElement == source)
                    {
                        return null;
                    }
                }

                if (obj != DependencyProperty.UnsetValue)
                {
                    return obj;
                }
            }

            return null;
        }

        public static T FindChild<T>(DependencyObject parent, string childName) where T : DependencyObject
        {
            if (parent == null)
            {
                return null;
            }

            T val = null;
            int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childrenCount; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                if (child as T == null)
                {
                    val = FindChild<T>(child, childName);
                    if (val != null)
                    {
                        break;
                    }

                    continue;
                }

                if (!string.IsNullOrEmpty(childName))
                {
                    FrameworkElement frameworkElement = child as FrameworkElement;
                    if (frameworkElement != null && frameworkElement.Name == childName)
                    {
                        val = (T)child;
                        break;
                    }

                    continue;
                }

                val = (T)child;
                break;
            }

            return val;
        }

        public static T FindChildinTabControl<T>(DependencyObject parent, string childName, int childTabindex, bool returnToPreviousTabItem = false) where T : DependencyObject
        {
            if (parent == null)
            {
                return null;
            }

            T val = null;
            int selectedIndex = 0;
            TabControl tabControl = new TabControl();
            if (parent.GetType() == typeof(TabControl) && tabControl.SelectedIndex != childTabindex)
            {
                tabControl = parent as TabControl;
                selectedIndex = tabControl.SelectedIndex;
                tabControl.SelectedIndex = childTabindex;
                tabControl.UpdateLayout();
                parent = tabControl;
            }

            int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childrenCount; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                if (child as T == null)
                {
                    val = FindChildinTabControl<T>(child, childName, childTabindex);
                    if (val != null)
                    {
                        break;
                    }

                    continue;
                }

                if (!string.IsNullOrEmpty(childName))
                {
                    FrameworkElement frameworkElement = child as FrameworkElement;
                    if (frameworkElement != null && frameworkElement.Name == childName)
                    {
                        val = (T)child;
                        break;
                    }

                    continue;
                }

                val = (T)child;
                break;
            }

            if (parent.GetType() == typeof(TabControl) && returnToPreviousTabItem)
            {
                tabControl.SelectedIndex = selectedIndex;
            }

            return val;
        }

        public static T FindChildinContentControl<T>(DependencyObject parent, string childName, int childTabindex,string parentName) where T : DependencyObject
        {
            if (parent == null)
            {
                return null;
            }

            T val = null;
            var pType = parent.GetType();
            if (pType == typeof(ContentControl) && pType.Name== parentName)
            {
                var p = parent as ContentControl;
                
                parent = p;
            }

            int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childrenCount; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                if (child as T == null)
                {
                    val = FindChildinContentControl<T>(child, childName, childTabindex,parentName);
                    if (val != null)
                    {
                        break;
                    }

                    continue;
                }

                if (!string.IsNullOrEmpty(childName))
                {
                    FrameworkElement frameworkElement = child as FrameworkElement;
                    if (frameworkElement != null && frameworkElement.Name == childName)
                    {
                        val = (T)child;
                        break;
                    }

                    continue;
                }

                val = (T)child;
                break;
            }


            return val;
        }


        public static T FindVisualParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null)
            {
                return null;
            }

            T val = parent as T;
            if (val != null)
            {
                return val;
            }

            return FindVisualParent<T>(parent);
        }

        public static T GetChildOfType<T>(this DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null)
            {
                return null;
            }

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                T val = (child as T) ?? child.GetChildOfType<T>();
                if (val != null)
                {
                    return val;
                }
            }

            return null;
        }

        public static T TryFindParent<T>(this DependencyObject child) where T : DependencyObject
        {
            DependencyObject parentObject = child.GetParentObject();
            if (parentObject == null)
            {
                return null;
            }

            T val = parentObject as T;
            if (val != null)
            {
                return val;
            }

            return parentObject.TryFindParent<T>();
        }

        public static DependencyObject GetParentObject(this DependencyObject child)
        {
            if (child == null)
            {
                return null;
            }

            ContentElement contentElement = child as ContentElement;
            if (contentElement != null)
            {
                DependencyObject parent = ContentOperations.GetParent(contentElement);
                if (parent != null)
                {
                    return parent;
                }

                return (contentElement as FrameworkContentElement)?.Parent;
            }

            FrameworkElement frameworkElement = child as FrameworkElement;
            if (frameworkElement != null)
            {
                DependencyObject parent2 = frameworkElement.Parent;
                if (parent2 != null)
                {
                    return parent2;
                }
            }

            return VisualTreeHelper.GetParent(child);
        }

        public static IEnumerable<T> FindChildren<T>(this DependencyObject source) where T : DependencyObject
        {
            if (source == null)
            {
                yield break;
            }

            IEnumerable<DependencyObject> childObjects = source.GetChildObjects();
            foreach (DependencyObject child in childObjects)
            {
                if (child != null && child is T)
                {
                    yield return (T)child;
                }

                foreach (T item in child.FindChildren<T>())
                {
                    yield return item;
                }
            }
        }

        public static IEnumerable<DependencyObject> GetChildObjects(this DependencyObject parent)
        {
            if (parent == null)
            {
                yield break;
            }

            if (parent is ContentElement || parent is FrameworkElement)
            {
                foreach (object child in LogicalTreeHelper.GetChildren(parent))
                {
                    if (child is DependencyObject)
                    {
                        yield return (DependencyObject)child;
                    }
                }
            }
            else
            {
                int count = VisualTreeHelper.GetChildrenCount(parent);
                for (int i = 0; i < count; i++)
                {
                    yield return VisualTreeHelper.GetChild(parent, i);
                }
            }
        }

        public static T TryFindFromPoint<T>(UIElement reference, Point point) where T : DependencyObject
        {
            DependencyObject dependencyObject = reference.InputHitTest(point) as DependencyObject;
            if (dependencyObject == null)
            {
                return null;
            }

            if (dependencyObject is T)
            {
                return (T)dependencyObject;
            }

            return dependencyObject.TryFindParent<T>();
        }

        public static IEnumerable<DependencyObject> EnumerateVisualChildren(this DependencyObject dependencyObject)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject); i++)
            {
                yield return VisualTreeHelper.GetChild(dependencyObject, i);
            }
        }

        public static IEnumerable<DependencyObject> EnumerateVisualDescendents(this DependencyObject dependencyObject)
        {
            yield return dependencyObject;
            foreach (DependencyObject item in dependencyObject.EnumerateVisualChildren())
            {
                foreach (DependencyObject item2 in item.EnumerateVisualDescendents())
                {
                    yield return item2;
                }
            }
        }

        public static void UpdateBindingSources(this DependencyObject dependencyObject)
        {
            foreach (DependencyObject item in dependencyObject.EnumerateVisualDescendents())
            {
                LocalValueEnumerator localValueEnumerator = item.GetLocalValueEnumerator();
                while (localValueEnumerator.MoveNext())
                {
                    BindingOperations.GetBindingExpressionBase(item, localValueEnumerator.Current.Property)?.UpdateSource();
                }
            }
        }

        public static void UpdateBindingTargets(this DependencyObject dependencyObject)
        {
            foreach (DependencyObject item in dependencyObject.EnumerateVisualDescendents())
            {
                LocalValueEnumerator localValueEnumerator = item.GetLocalValueEnumerator();
                while (localValueEnumerator.MoveNext())
                {
                    BindingOperations.GetBindingExpressionBase(item, localValueEnumerator.Current.Property)?.UpdateTarget();
                }
            }
        }

        public static void UpdateBindingSources(this Application application)
        {
            foreach (Window window in application.Windows)
            {
                window.UpdateBindingSources();
            }
        }
    }
}
