
// Type: Sagian.Controls.NodeTextChangingEventArgs




using Sagian.TestingFramework;
using System;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class NodeTextChangingEventArgs : EventArgs
  {
    private Node _Node;
    private int _ColumnIndex;
    private string _NewText;
    private string _OldText;
    private Control _Control;
    private bool _Cancel = false;

    public Node Node => this._Node;

    public string NewText => this._NewText;

    public string OldText => this._OldText;

    public Control Control => this._Control;

    public int ColumnIndex => this._ColumnIndex;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public NodeTextChangingEventArgs(
      Node node,
      int colIndex,
      string newtext,
      string oldtext,
      Control ctrl)
    {
      this._Node = node;
      this._ColumnIndex = colIndex;
      this._NewText = newtext;
      this._OldText = oldtext;
      this._Control = ctrl;
    }
  }
}
