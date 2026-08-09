
// Type: Sagian.Controls.NodeDragEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class NodeDragEventArgs : EventArgs
  {
    private NodeList _Nodes;

    public NodeList Nodes => this._Nodes;

    public NodeDragEventArgs(NodeList nodes) => this._Nodes = nodes;
  }
}
