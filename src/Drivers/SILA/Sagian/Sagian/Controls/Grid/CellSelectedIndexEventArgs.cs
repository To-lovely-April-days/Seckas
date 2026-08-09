
// Type: Sagian.Controls.Grid.CellSelectedIndexEventArgs




namespace Sagian.Controls.Grid
{
  public class CellSelectedIndexEventArgs : CellEventArgs
  {
    private int _CurrentSelectedIndex = -1;

    public int CurrentSelectedIndex => this._CurrentSelectedIndex;

    public CellSelectedIndexEventArgs(Cell cell, int currentSelectedIndex)
      : base(cell)
    {
      this._CurrentSelectedIndex = currentSelectedIndex;
    }
  }
}
