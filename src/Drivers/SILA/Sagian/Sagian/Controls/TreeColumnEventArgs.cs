
// Type: Sagian.Controls.TreeColumnEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class TreeColumnEventArgs : EventArgs
  {
    private TreeColumn _Column;

    public TreeColumn Column => this._Column;

    public TreeColumnEventArgs(TreeColumn col) => this._Column = col;
  }
}
