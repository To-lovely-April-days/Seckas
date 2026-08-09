
// Type: Sagian.Controls.NodeTextChangedEventArgs




using Sagian.TestingFramework;
using System;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class NodeTextChangedEventArgs : EventArgs
  {
    private Node _Node;
    private int _ColumnIndex;
    private string _Text;
    private Control _Control;

    public Node Node => this._Node;

    public string Text => this._Text;

    public Control Control => this._Control;

    public int ColumnIndex => this._ColumnIndex;

    public NodeTextChangedEventArgs(Node node, int colIndex, string text, Control ctrl)
    {
      this._Node = node;
      this._ColumnIndex = colIndex;
      this._Text = text;
      this._Control = ctrl;
    }
  }
}
