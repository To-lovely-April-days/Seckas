
// Type: Sagian.Controls.Grid.CancelCellEventArgs




namespace Sagian.Controls.Grid
{
  public class CancelCellEventArgs : CellEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public CancelCellEventArgs(Cell cell)
      : base(cell)
    {
    }
  }
}
