
// Type: Sagian.Controls.NodeClickEventArgs




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeClickEventArgs : NodeColumnEventArgs
  {
    private NodeHitTest _Hit;

    public NodeClickEventArgs(Node node, int column, NodeHitTest hit)
      : base(node, column)
    {
      this._Hit = hit;
    }

    public NodeHitTest Hit => this._Hit;
  }
}
