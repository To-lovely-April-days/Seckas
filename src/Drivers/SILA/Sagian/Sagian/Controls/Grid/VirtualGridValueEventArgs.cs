
// Type: Sagian.Controls.Grid.VirtualGridValueEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class VirtualGridValueEventArgs : EventArgs
  {
    private Cell _Cell;
    private object _Value;

    public Cell Cell => this._Cell;

    public object Value
    {
      get => this._Value;
      set => this._Value = value;
    }

    public VirtualGridValueEventArgs(Cell cell) => this._Cell = cell;

    public VirtualGridValueEventArgs(Cell cell, object value)
    {
      this._Cell = cell;
      this._Value = value;
    }
  }
}
