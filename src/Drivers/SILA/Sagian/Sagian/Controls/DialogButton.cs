
// Type: Sagian.Controls.DialogButton




using Sagian.TestingFramework;
using System.ComponentModel;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  [TypeConverter(typeof (DialogButtonConverter))]
  public class DialogButton
  {
    private Button _Button;
    internal DialogButtonCollection owner;

    public DialogButton() => this._Button = (Button) null;

    public DialogButton(Button button) => this._Button = button;

    public Button Button
    {
      get => this._Button;
      set
      {
        if (value == this._Button)
          return;
        this._Button = value;
      }
    }

    protected virtual void OnButtonChanged(Button oldButton, Button newButton)
    {
      if (this.owner == null)
        return;
      this.owner.ButtonChanged(oldButton, newButton);
    }
  }
}
