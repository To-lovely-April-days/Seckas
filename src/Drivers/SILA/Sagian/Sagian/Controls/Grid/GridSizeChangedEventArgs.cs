
// Type: Sagian.Controls.Grid.GridSizeChangedEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class GridSizeChangedEventArgs : EventArgs
  {
    private int _Rows;
    private int _Columns;

    public int Rows => this._Rows;

    public int Columns => this._Columns;

    public GridSizeChangedEventArgs(int rows, int columns)
    {
      this._Rows = rows;
      this._Columns = columns;
    }
  }
}
