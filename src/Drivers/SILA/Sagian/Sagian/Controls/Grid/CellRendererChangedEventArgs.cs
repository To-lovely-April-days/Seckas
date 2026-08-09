
// Type: Sagian.Controls.Grid.CellRendererChangedEventArgs




namespace Sagian.Controls.Grid
{
  public class CellRendererChangedEventArgs
  {
    private CellRenderer _NewRenderer;
    private Cell _Cell;

    public CellRenderer NewRenderer => this._NewRenderer;

    public Cell Cell => this._Cell;

    public CellRendererChangedEventArgs(Cell cell, CellRenderer newRenderer)
    {
      this._NewRenderer = newRenderer;
      this._Cell = cell;
    }
  }
}
