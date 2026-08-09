
// Type: Sagian.Controls.BooleanComboBoxItem




using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Sagian.TestingFramework.Owner("Chris Frolik")]
  public class BooleanComboBoxItem
  {
    private string _Text = "";
    private CheckState _CheckState = CheckState.Unchecked;
    private Image _Image = (Image) null;
    private BooleanComboBoxItemCollection _Owner = (BooleanComboBoxItemCollection) null;
    private object _Tag = (object) null;

    public BooleanComboBoxItem()
    {
    }

    public BooleanComboBoxItem(string text) => this.Text = text;

    public BooleanComboBoxItem(string text, CheckState checkstate)
    {
      this.Text = text;
      this.CheckState = checkstate;
    }

    public string Text
    {
      get => this._Text;
      set
      {
        if (!(value != this._Text))
          return;
        this._Text = value;
        this.OnChanged();
      }
    }

    public CheckState CheckState
    {
      get => this._CheckState;
      set
      {
        if (value == this._CheckState)
          return;
        this._CheckState = value;
        this.OnChanged();
      }
    }

    public Image Image
    {
      get => this._Image;
      set
      {
        this._Image = value;
        this.OnChanged();
      }
    }

    public BooleanComboBoxItemCollection Owner => this._Owner;

    internal void SetOwner(BooleanComboBoxItemCollection owner) => this._Owner = owner;

    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    public bool Checked
    {
      get => this.CheckState == CheckState.Checked;
      set => this.CheckState = value ? CheckState.Checked : CheckState.Unchecked;
    }

    public override string ToString() => this.Text;

    protected virtual void OnChanged()
    {
      if (this.Owner == null)
        return;
      this.Owner.OnItemChanged(this);
    }
  }
}
