
// Type: Sagian.Controls.Grid.RowHeightChangedEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class RowHeightChangedEventArgs : EventArgs
  {
    private GridRowInfo _Row;
    private int _NewValue;

    public GridRowInfo Row => this._Row;

    public int NewValue => this._NewValue;

    public RowHeightChangedEventArgs(GridRowInfo row, int value)
    {
      this._Row = row;
      this._NewValue = value;
    }
  }
}
