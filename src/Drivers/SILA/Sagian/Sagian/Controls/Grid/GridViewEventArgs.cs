
// Type: Sagian.Controls.Grid.GridViewEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class GridViewEventArgs : EventArgs
  {
    private GridView _View;

    public GridView View => this._View;

    public GridViewEventArgs(GridView view) => this._View = view;
  }
}
