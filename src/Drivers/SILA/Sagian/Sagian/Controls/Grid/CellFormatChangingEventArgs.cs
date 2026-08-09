
// Type: Sagian.Controls.Grid.CellFormatChangingEventArgs




namespace Sagian.Controls.Grid
{
  public class CellFormatChangingEventArgs : CellFormatChangedEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public CellFormatChangingEventArgs(CellFormat format, string property, object newValue)
      : base(format, property, newValue)
    {
    }
  }
}
