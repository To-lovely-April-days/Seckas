
// Type: Sagian.Controls.NodeBrushEventArgs




using Sagian.TestingFramework;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeBrushEventArgs : NodeColumnEventArgs
  {
    private Brush _Brush;

    public NodeBrushEventArgs(Node node, int column, Brush brush)
      : base(node, column)
    {
      this._Brush = brush;
    }

    public Brush Brush
    {
      get => this._Brush;
      set => this._Brush = value;
    }
  }
}
