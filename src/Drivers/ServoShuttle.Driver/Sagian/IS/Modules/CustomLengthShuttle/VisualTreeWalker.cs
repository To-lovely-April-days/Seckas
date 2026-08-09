
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace Sagian.IS.Modules.CustomLengthShuttle
{
  public static class VisualTreeWalker
  {
    public static FrameworkElement FindNameRecursive(
      this DependencyObject reference,
      string name)
    {
      return reference.FindNameRecursive<FrameworkElement>(name);
    }

    public static T FindNameRecursive<T>(this DependencyObject reference, string name) where T : FrameworkElement
    {
      if (string.IsNullOrEmpty(name))
        throw new ArgumentNullException(nameof (name));
      return reference != null ? VisualTreeWalker.FindNameRecursiveHelper<T>(reference, name) : throw new ArgumentNullException(nameof (reference));
    }

    private static T FindNameRecursiveHelper<T>(DependencyObject reference, string name) where T : FrameworkElement
    {
      if (reference is FrameworkElement frameworkElement && frameworkElement.FindName(name) is T name1)
        return name1;
      foreach (DependencyObject child in VisualTreeWalker.GetChildren(reference))
      {
        if (child is T nameRecursiveHelper1 && nameRecursiveHelper1.Name == name)
          return nameRecursiveHelper1;
        T nameRecursiveHelper2 = VisualTreeWalker.FindNameRecursiveHelper<T>(child, name);
        if ((object) nameRecursiveHelper2 != null)
          return nameRecursiveHelper2;
      }
      return default (T);
    }

    private static IEnumerable<DependencyObject> GetChildren(
      DependencyObject reference)
    {
      int childCount = VisualTreeHelper.GetChildrenCount(reference);
      for (int i = 0; i < childCount; ++i)
        yield return VisualTreeHelper.GetChild(reference, i);
    }
  }
}
