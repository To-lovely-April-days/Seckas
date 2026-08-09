
// Type: Sagian.Controls.TreeColumnEditContext




using Sagian.TestingFramework;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class TreeColumnEditContext : UIContext
  {
    public ColumnEditTree Tree;
    public Node Node;
    public int ColumnIndex;

    public TreeColumnEditContext(ColumnEditTree tree, Node node, int columnIndex)
    {
      this.Tree = tree;
      this.Node = node;
      this.ColumnIndex = columnIndex;
    }

    public override void Recreate(ValidationErrorManager manager)
    {
      this.Tree.ExpandToNode(this.Node);
      this.Tree.ShowChildControl(this.Node, this.ColumnIndex);
      Control visibleChildControl = this.Tree.GetVisibleChildControl(this.Node, this.ColumnIndex);
      visibleChildControl.Focus();
      visibleChildControl.Select();
    }
  }
}
