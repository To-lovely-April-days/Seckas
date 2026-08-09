
// Type: Sagian.Controls.Grid.GridViewCancelEventArgs




namespace Sagian.Controls.Grid
{
  public class GridViewCancelEventArgs : GridViewEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public GridViewCancelEventArgs(GridView view)
      : base(view)
    {
    }
  }
}
