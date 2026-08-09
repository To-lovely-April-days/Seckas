
// Type: Sagian.Controls.NodeDraggingEventArgs




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class NodeDraggingEventArgs : NodeDragEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public NodeDraggingEventArgs(NodeList nodes)
      : base(nodes)
    {
    }
  }
}
