
// Type: Sagian.Controls.NodeDroppingEventArgs




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class NodeDroppingEventArgs : NodeDropEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public NodeDroppingEventArgs(NodeList nodes, Node dropOn, NodeDropType type)
      : base(nodes, dropOn, type)
    {
    }
  }
}
