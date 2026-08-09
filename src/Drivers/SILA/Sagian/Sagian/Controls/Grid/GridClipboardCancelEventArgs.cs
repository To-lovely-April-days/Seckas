
// Type: Sagian.Controls.Grid.GridClipboardCancelEventArgs




namespace Sagian.Controls.Grid
{
  public class GridClipboardCancelEventArgs : GridClipboardEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public GridClipboardCancelEventArgs(GridClipboardManager.TextMatrix data, Cell startCell)
      : base(data, startCell)
    {
    }
  }
}
