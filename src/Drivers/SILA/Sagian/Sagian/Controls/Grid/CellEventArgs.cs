
// Type: Sagian.Controls.Grid.CellEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class CellEventArgs : EventArgs
  {
    private Cell _Cell;

    public Cell Cell => this._Cell;

    public CellEventArgs(Cell cell) => this._Cell = cell;
  }
}
