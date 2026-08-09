
// Type: Sagian.Controls.Grid.ColumnWidthChangedEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class ColumnWidthChangedEventArgs : EventArgs
  {
    private GridColumnInfo _Column;
    private int _NewValue;

    public GridColumnInfo Column => this._Column;

    public int NewValue => this._NewValue;

    public ColumnWidthChangedEventArgs(GridColumnInfo col, int value)
    {
      this._Column = col;
      this._NewValue = value;
    }
  }
}
