
// Type: Sagian.Controls.Grid.CellCoordinateEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class CellCoordinateEventArgs : EventArgs
  {
    private int _Row;
    private int _Column;

    public int Row => this._Row;

    public int Column => this._Column;

    public CellCoordinateEventArgs(int r, int c)
    {
      this._Row = r;
      this._Column = c;
    }
  }
}
