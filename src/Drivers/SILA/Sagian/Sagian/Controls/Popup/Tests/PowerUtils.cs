
// Type: Sagian.Controls.Popup.Tests.PowerUtils




using Sagian.TestingFramework;
using System;
using System.Drawing;

namespace Sagian.Controls.Popup.Tests
{
  [TestOwner("Nate Terpstra")]
  internal class PowerUtils
  {
    public static string RectangleToString(Rectangle r) => string.Format("({0},{1})-({2}x{3})", (object) r.X, (object) r.Y, (object) r.Width, (object) r.Height);

    public static string ItemToString(ComboBoxItem item) => item == null ? "<null>" : PowerUtils.FormattedString(item.Text);

    public static string FormattedString(string s) => s == null ? "<null>" : string.Format("\"{0}\"", (object) s);

    private static void ThrowException(string error, object value1, object value2) => throw new Exception(string.Format("{0} [got {1}, expected {2}]", (object) error, value1, value2));

    public static void AssertEqual(Rectangle value1, Rectangle value2, string error)
    {
      if (value1 == value2)
        return;
      PowerUtils.ThrowException(error, (object) PowerUtils.RectangleToString(value1), (object) PowerUtils.RectangleToString(value2));
    }

    public static void AssertEqual(int value1, int value2, string error)
    {
      if (value1 == value2)
        return;
      PowerUtils.ThrowException(error, (object) value1, (object) value2);
    }

    public static void AssertEqual(ComboBoxItem value1, ComboBoxItem value2, string error)
    {
      if (value1 == value2)
        return;
      PowerUtils.ThrowException(error, (object) PowerUtils.ItemToString(value1), (object) PowerUtils.ItemToString(value2));
    }

    public static void AssertEqual(string value1, string value2, string error)
    {
      if (value1 == value2)
        return;
      PowerUtils.ThrowException(error, (object) PowerUtils.FormattedString(value1), (object) PowerUtils.FormattedString(value2));
    }
  }
}
