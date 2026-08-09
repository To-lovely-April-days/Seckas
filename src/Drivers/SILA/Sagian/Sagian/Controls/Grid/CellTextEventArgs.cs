
// Type: Sagian.Controls.Grid.CellTextEventArgs




namespace Sagian.Controls.Grid
{
  public class CellTextEventArgs
  {
    private string _NewText;
    private string _OldText;
    private Cell _Cell;

    public string NewText => this._NewText;

    public string OldText => this._OldText;

    public Cell Cell => this._Cell;

    public CellTextEventArgs(Cell cell, string newText)
    {
      this._Cell = cell;
      this._NewText = newText;
      this._OldText = cell.Text;
    }

    public CellTextEventArgs(Cell cell, string newText, string oldText)
    {
      this._Cell = cell;
      this._NewText = newText;
      this._OldText = oldText;
    }
  }
}
