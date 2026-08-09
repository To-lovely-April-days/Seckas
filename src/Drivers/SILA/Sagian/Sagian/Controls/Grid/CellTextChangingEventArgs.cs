
// Type: Sagian.Controls.Grid.CellTextChangingEventArgs




namespace Sagian.Controls.Grid
{
  public class CellTextChangingEventArgs : CellTextEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public CellTextChangingEventArgs(Cell cell, string newText)
      : base(cell, newText)
    {
    }
  }
}
