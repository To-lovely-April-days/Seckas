
// Type: Sagian.Controls.NodeTextEventArgs




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeTextEventArgs : NodeEventArgs
  {
    private string _NewText;

    public NodeTextEventArgs(Node n, string newText)
      : base(n)
    {
      this._NewText = newText;
    }

    public string NewText
    {
      get => this._NewText;
      set => this._NewText = value;
    }
  }
}
