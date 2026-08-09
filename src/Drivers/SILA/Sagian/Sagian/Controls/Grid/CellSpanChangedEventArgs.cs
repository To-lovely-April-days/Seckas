
// Type: Sagian.Controls.Grid.CellSpanChangedEventArgs




namespace Sagian.Controls.Grid
{
  public class CellSpanChangedEventArgs : CellEventArgs
  {
    private int _PreviousRowSpan;
    private int _PreviousColumnSpan;

    public int PreviousRowSpan => this._PreviousRowSpan;

    public int PreviousColulmnSpan => this._PreviousColumnSpan;

    public CellSpanChangedEventArgs(Cell cell, int previousRowSpan, int previousColumnSpan)
      : base(cell)
    {
      this._PreviousRowSpan = previousRowSpan;
      this._PreviousColumnSpan = previousColumnSpan;
    }
  }
}
