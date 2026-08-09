
// Type: Sagian.Controls.Popup.Tests.ReverseSorter




using Sagian.TestingFramework;
using System.Collections;

namespace Sagian.Controls.Popup.Tests
{
  [TestOwner("Nate Terpstra")]
  internal class ReverseSorter : IComparer
  {
    public int Compare(object x, object y)
    {
      ComboBoxItem comboBoxItem1 = x as ComboBoxItem;
      string strB = x as string;
      ComboBoxItem comboBoxItem2 = y as ComboBoxItem;
      string strA = y as string;
      if (comboBoxItem1 != null)
        strB = comboBoxItem1.Text;
      if (comboBoxItem2 != null)
        strA = comboBoxItem2.Text;
      return string.Compare(strA, strB);
    }
  }
}
