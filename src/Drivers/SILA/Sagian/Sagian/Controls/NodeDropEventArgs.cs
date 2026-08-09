
// Type: Sagian.Controls.NodeDropEventArgs




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class NodeDropEventArgs : NodeDragEventArgs
  {
    private Node _DropOnNode;
    private NodeDropType _DropType;

    public Node DropOnNode => this._DropOnNode;

    public NodeDropType DropType => this._DropType;

    public NodeDropEventArgs(NodeList nodes, Node dropOn, NodeDropType dropType)
      : base(nodes)
    {
      this._DropOnNode = dropOn;
      this._DropType = dropType;
    }
  }
}
