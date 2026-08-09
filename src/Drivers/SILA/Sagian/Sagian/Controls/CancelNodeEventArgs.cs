
// Type: Sagian.Controls.CancelNodeEventArgs




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class CancelNodeEventArgs : NodeEventArgs
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public CancelNodeEventArgs(Node n)
      : base(n)
    {
    }
  }
}
