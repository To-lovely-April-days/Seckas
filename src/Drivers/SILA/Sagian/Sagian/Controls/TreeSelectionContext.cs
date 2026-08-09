
// Type: Sagian.Controls.TreeSelectionContext




using Sagian.TestingFramework;
using System.Collections;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class TreeSelectionContext : UIContext
  {
    public TreeBase Tree;
    public ArrayList Nodes;

    public TreeSelectionContext(TreeBase tree)
      : this(tree, tree.SelectedNodes)
    {
    }

    public TreeSelectionContext(TreeBase tree, ICollection selectedNodes)
    {
      this.Tree = tree;
      this.Nodes = new ArrayList(selectedNodes);
    }

    public TreeSelectionContext(TreeBase tree, Node selectedNode)
    {
      this.Tree = tree;
      this.Nodes = new ArrayList(1);
      this.Nodes.Add((object) selectedNode);
    }

    public override void Recreate(ValidationErrorManager manager)
    {
      this.Tree.ClearSelected();
      foreach (Node node in this.Nodes)
      {
        node.Selected = true;
        this.Tree.ExpandToNode(node);
      }
    }

    public override bool Equals(object obj) => obj is TreeSelectionContext ? ((TreeSelectionContext) obj).Tree == this.Tree : base.Equals(obj);

    public override int GetHashCode() => this.Tree.GetHashCode();
  }
}
