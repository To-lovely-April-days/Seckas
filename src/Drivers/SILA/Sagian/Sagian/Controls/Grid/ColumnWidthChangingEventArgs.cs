
// Type: Sagian.Controls.Grid.ColumnWidthChangingEventArgs




namespace Sagian.Controls.Grid
{
  public class ColumnWidthChangingEventArgs : ColumnWidthChangedEventArgs
  {
    private int _OldValue;
    private bool _Cancel = false;

    public int OldValue => this._OldValue;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public ColumnWidthChangingEventArgs(GridColumnInfo col, int oldValue, int newValue)
      : base(col, newValue)
    {
      this._OldValue = oldValue;
    }
  }
}
