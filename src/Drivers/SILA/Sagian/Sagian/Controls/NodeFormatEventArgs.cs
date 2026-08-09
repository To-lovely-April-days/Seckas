
// Type: Sagian.Controls.NodeFormatEventArgs




using Sagian.TestingFramework;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeFormatEventArgs : NodeColumnEventArgs
  {
    private StringFormat _Format;

    public NodeFormatEventArgs(Node node, int column, StringFormat format)
      : base(node, column)
    {
      this._Format = format;
    }

    public StringFormat Format => this._Format;
  }
}
