
// Type: Sagian.Controls.NodeFontEventArgs




using Sagian.TestingFramework;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeFontEventArgs : NodeColumnEventArgs
  {
    private Font _Font;

    public NodeFontEventArgs(Node node, int column, Font font)
      : base(node, column)
    {
      this._Font = font;
    }

    public Font Font
    {
      get => this._Font;
      set => this._Font = value;
    }
  }
}
