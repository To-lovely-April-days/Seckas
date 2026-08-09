
// Type: Sagian.Controls.NodeControlVisibilityChangingEventArgs




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeControlVisibilityChangingEventArgs : NodeControlVisibilityChangedEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public NodeControlVisibilityChangingEventArgs(
      Node node,
      int columnIndex,
      NodeControlVisibilityChangeReason reason)
      : base(node, columnIndex, reason)
    {
    }
  }
}
