
// Type: Sagian.Controls.TreeColumnResizingEventArgs




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class TreeColumnResizingEventArgs : TreeColumnEventArgs
  {
    private int _NewWidth;

    public int NewWidth
    {
      get => this._NewWidth;
      set => this._NewWidth = value;
    }

    public TreeColumnResizingEventArgs(TreeColumn col, int newWidth)
      : base(col)
    {
      this._NewWidth = newWidth;
    }
  }
}
