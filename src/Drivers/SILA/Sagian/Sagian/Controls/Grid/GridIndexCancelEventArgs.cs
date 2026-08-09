
// Type: Sagian.Controls.Grid.GridIndexCancelEventArgs




namespace Sagian.Controls.Grid
{
  public class GridIndexCancelEventArgs : GridIndexEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public GridIndexCancelEventArgs(int index)
      : base(index)
    {
    }
  }
}
