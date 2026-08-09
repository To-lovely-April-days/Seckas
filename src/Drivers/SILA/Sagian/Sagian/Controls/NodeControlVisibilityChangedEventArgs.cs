
// Type: Sagian.Controls.NodeControlVisibilityChangedEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class NodeControlVisibilityChangedEventArgs : EventArgs
  {
    private Node _Node;
    private NodeControlVisibilityChangeReason _Reason;
    private int _ColumnIndex;

    public Node Node => this._Node;

    public NodeControlVisibilityChangeReason Reason => this._Reason;

    public int ColumnIndex => this._ColumnIndex;

    public NodeControlVisibilityChangedEventArgs(
      Node node,
      int columnIndex,
      NodeControlVisibilityChangeReason reason)
    {
      this._Node = node;
      this._ColumnIndex = columnIndex;
      this._Reason = reason;
    }
  }
}
