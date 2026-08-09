
// Type: Sagian.Controls.NodeItemEventArgs




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeItemEventArgs : NodeEventArgs
  {
    private int _ItemIndex;

    public int ItemIndex => this._ItemIndex;

    public NodeItemEventArgs(Node node, int itemIndex)
      : base(node)
    {
      this._ItemIndex = itemIndex;
    }
  }
}
