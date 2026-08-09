
// Type: Sagian.Controls.Grid.RowHeightChangingEventArgs




namespace Sagian.Controls.Grid
{
  public class RowHeightChangingEventArgs : RowHeightChangedEventArgs
  {
    private int _OldValue;
    private bool _Cancel = false;

    public int OldValue => this._OldValue;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public RowHeightChangingEventArgs(GridRowInfo row, int oldValue, int newValue)
      : base(row, newValue)
    {
      this._OldValue = oldValue;
    }
  }
}
