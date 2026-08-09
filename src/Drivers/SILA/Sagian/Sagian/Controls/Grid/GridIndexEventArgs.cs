
// Type: Sagian.Controls.Grid.GridIndexEventArgs




using System;

namespace Sagian.Controls.Grid
{
  public class GridIndexEventArgs : EventArgs
  {
    private int _Index;

    public int Index => this._Index;

    public GridIndexEventArgs(int index) => this._Index = index;
  }
}
