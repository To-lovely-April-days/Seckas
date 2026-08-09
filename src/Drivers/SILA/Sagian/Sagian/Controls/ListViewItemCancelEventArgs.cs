
// Type: Sagian.Controls.ListViewItemCancelEventArgs




using Sagian.TestingFramework;
using System.ComponentModel;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class ListViewItemCancelEventArgs : CancelEventArgs
  {
    private ListViewItem _Item;

    public ListViewItem Item => this._Item;

    public ListViewItemCancelEventArgs(ListViewItem item) => this._Item = item;
  }
}
