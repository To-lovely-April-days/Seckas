
// Type: Sagian.Controls.ListViewSelectionContext




using Sagian.TestingFramework;
using System.Collections;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ListViewSelectionContext : UIContext
  {
    public ListView List;
    public ArrayList Items;

    public ListViewSelectionContext(ListView lv)
      : this(lv, (ICollection) lv.SelectedItems)
    {
    }

    public ListViewSelectionContext(ListView lv, ICollection selectedItems)
    {
      this.List = lv;
      this.Items = new ArrayList(selectedItems);
    }

    public override void Recreate(ValidationErrorManager manager)
    {
      foreach (ListViewItem listViewItem in this.List.Items)
        listViewItem.Selected = this.Items.Contains((object) listViewItem);
    }

    public override bool Equals(object obj) => obj is ListViewSelectionContext ? ((ListViewSelectionContext) obj).List == this.List : base.Equals(obj);

    public override int GetHashCode() => this.List.GetHashCode();
  }
}
