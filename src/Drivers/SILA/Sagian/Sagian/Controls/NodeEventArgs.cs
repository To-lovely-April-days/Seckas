
// Type: Sagian.Controls.NodeEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeEventArgs : EventArgs
  {
    private Node _Node;

    public Node Node => this._Node;

    public NodeEventArgs(Node n) => this._Node = n;
  }
}
