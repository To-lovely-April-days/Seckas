
// Type: Sagian.Controls.NodeColumnEventArgs




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeColumnEventArgs : NodeEventArgs
  {
    private int _Column;

    public NodeColumnEventArgs(Node node, int column)
      : base(node)
    {
      this._Column = column;
    }

    public int Column => this._Column;
  }
}
