
// Type: Sagian.Controls.Grid.StaticCellRenderer




using System.Drawing;

namespace Sagian.Controls.Grid
{
  public class StaticCellRenderer : CellRenderer
  {
    private bool _AcceptsFocus = true;

    public bool AcceptsFocus => this._AcceptsFocus;

    public StaticCellRenderer() => this._AcceptsFocus = true;

    public StaticCellRenderer(bool acceptFocus) => this._AcceptsFocus = acceptFocus;

    public override bool CellAcceptsFocus(Cell cell, FocusChangeReason reason) => this._AcceptsFocus;

    public override bool AllowInPlaceEdit(Cell cell) => false;

    public override void RenderCell(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      this.DoDefaultRendering(view, cell, graphics, destination, hasFocus);
    }

    public static StaticCellRenderer Default => new StaticCellRenderer();
  }
}
