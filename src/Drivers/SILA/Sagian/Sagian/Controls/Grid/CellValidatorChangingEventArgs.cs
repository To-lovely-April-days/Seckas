
// Type: Sagian.Controls.Grid.CellValidatorChangingEventArgs




namespace Sagian.Controls.Grid
{
  public class CellValidatorChangingEventArgs : CellValidatorChangedEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public CellValidatorChangingEventArgs(Cell cell, CellValidator newValidator)
      : base(cell, newValidator)
    {
    }
  }
}
