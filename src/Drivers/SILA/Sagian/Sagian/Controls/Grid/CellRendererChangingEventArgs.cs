
// Type: Sagian.Controls.Grid.CellRendererChangingEventArgs




namespace Sagian.Controls.Grid
{
  public class CellRendererChangingEventArgs : CellRendererChangedEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public CellRendererChangingEventArgs(Cell cell, CellRenderer newRenderer)
      : base(cell, newRenderer)
    {
    }
  }
}
