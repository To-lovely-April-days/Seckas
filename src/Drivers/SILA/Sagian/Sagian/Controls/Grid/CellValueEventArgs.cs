
// Type: Sagian.Controls.Grid.CellValueEventArgs




namespace Sagian.Controls.Grid
{
  public class CellValueEventArgs
  {
    private object _NewValue;
    private object _OldValue;
    private Cell _Cell;

    public object NewValue => this._NewValue;

    public object OldValue => this._OldValue;

    public Cell Cell => this._Cell;

    public CellValueEventArgs(Cell cell, object newValue)
    {
      this._Cell = cell;
      this._NewValue = newValue;
      this._OldValue = cell.Value;
    }

    public CellValueEventArgs(Cell cell, object newValue, object oldValue)
    {
      this._Cell = cell;
      this._NewValue = newValue;
      this._OldValue = oldValue;
    }
  }
}
