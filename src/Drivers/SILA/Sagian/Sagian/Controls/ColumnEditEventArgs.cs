
// Type: Sagian.Controls.ColumnEditEventArgs




using Sagian.TestingFramework;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ColumnEditEventArgs : EventArgs
  {
    private Node _Node;
    private int _ColumnIndex = 0;
    private ColumnEditType _ColumnEditType = ColumnEditType.None;
    private Control _CustomControl = (Control) null;
    private object[] _ComboBoxItems = new object[0];
    private NumberStyles _TextBoxInputType = NumberStyles.Any;
    private Decimal _TextBoxMinValue = Decimal.MinValue;
    private Decimal _TextBoxMaxValue = Decimal.MaxValue;
    private TextValidateEventHandler _ValidateText = (TextValidateEventHandler) null;

    public ColumnEditEventArgs(Node node, int columnIndex)
    {
      this._Node = node;
      this._ColumnIndex = columnIndex;
    }

    public Node Node => this._Node;

    public int ColumnIndex => this._ColumnIndex;

    public ColumnEditType ColumnEditType
    {
      get => this._ColumnEditType;
      set => this._ColumnEditType = value;
    }

    public Control CustomControl
    {
      get => this._CustomControl;
      set => this._CustomControl = value;
    }

    public object[] ComboBoxItems
    {
      get => this._ComboBoxItems;
      set => this._ComboBoxItems = value;
    }

    public NumberStyles TextBoxInputType
    {
      get => this._TextBoxInputType;
      set => this._TextBoxInputType = value;
    }

    public Decimal TextBoxMinValue
    {
      get => this._TextBoxMinValue;
      set => this._TextBoxMinValue = value;
    }

    public Decimal TextBoxMaxValue
    {
      get => this._TextBoxMaxValue;
      set => this._TextBoxMaxValue = value;
    }

    public TextValidateEventHandler ValidateText
    {
      get => this._ValidateText;
      set => this._ValidateText = value;
    }

    public Control Control => this.CustomControl;
  }
}
