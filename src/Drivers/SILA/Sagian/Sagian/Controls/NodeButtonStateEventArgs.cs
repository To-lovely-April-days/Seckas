
// Type: Sagian.Controls.NodeButtonStateEventArgs




using Sagian.TestingFramework;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeButtonStateEventArgs : NodeColumnEventArgs
  {
    private ButtonState _ButtonState;

    public NodeButtonStateEventArgs(Node node, int column, ButtonState bs)
      : base(node, column)
    {
      this._ButtonState = bs;
    }

    public ButtonState ButtonState
    {
      get => this._ButtonState;
      set => this._ButtonState = value;
    }
  }
}
