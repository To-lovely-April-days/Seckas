
// Type: Sagian.Controls.NodeDataEventArgs




using Sagian.TestingFramework;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class NodeDataEventArgs : NodeDragEventArgs
  {
    private object _Data;
    private DragDropEffects _Effects;

    public object Data
    {
      get => this._Data;
      set => this._Data = value;
    }

    public DragDropEffects Effects
    {
      get => this._Effects;
      set => this._Effects = value;
    }

    public NodeDataEventArgs(NodeList nodes, DragDropEffects effects)
      : base(nodes)
    {
      this._Data = (object) nodes;
      this._Effects = effects;
    }
  }
}
