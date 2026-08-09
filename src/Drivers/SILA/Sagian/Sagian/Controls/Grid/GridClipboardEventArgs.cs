
// Type: Sagian.Controls.Grid.GridClipboardEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class GridClipboardEventArgs : EventArgs
  {
    private GridClipboardManager.TextMatrix _Data;
    private Cell _StartCell;

    public GridClipboardManager.TextMatrix Data => this._Data;

    public Cell StartCell => this._StartCell;

    public GridClipboardEventArgs(GridClipboardManager.TextMatrix data, Cell startCell)
    {
      this._Data = data;
      this._StartCell = startCell;
    }
  }
}
