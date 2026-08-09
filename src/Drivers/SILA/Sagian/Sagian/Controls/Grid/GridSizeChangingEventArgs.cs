
// Type: Sagian.Controls.Grid.GridSizeChangingEventArgs




namespace Sagian.Controls.Grid
{
  public class GridSizeChangingEventArgs : GridSizeChangedEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public GridSizeChangingEventArgs(int rows, int columns)
      : base(rows, columns)
    {
    }
  }
}
