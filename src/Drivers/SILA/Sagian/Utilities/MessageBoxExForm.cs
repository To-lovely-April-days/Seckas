 
using Sagian.TestingFramework;
using System;
using System.Windows.Forms;

namespace Utilities
{
  [Owner("Rachel York")]
  public class MessageBoxExForm : Form
  {
    public event FormDismissedHandler DialogDismissed;

    protected virtual void OnDialogDismissed(int val)
    {
      if (this.DialogDismissed == null)
        return;
      this.DialogDismissed((Form) this, val);
    }

    protected override void OnControlAdded(ControlEventArgs e)
    {
      base.OnControlAdded(e);
      if (!(e.Control is Panel))
        return;
      foreach (Control control in e.Control.Controls)
      {
        if (control is MessageBoxEx.DialogButton)
          control.Click += new EventHandler(this.OnButtonClicked);
      }
    }

    private void OnButtonClicked(object Sender, EventArgs e) => this.OnDialogDismissed((Sender as MessageBoxEx.DialogButton).ButtonIndex);

    protected override bool ProcessDialogKey(Keys keyData) => (keyData & Keys.Alt) != Keys.None && (keyData & Keys.F4) != Keys.None || base.ProcessDialogKey(keyData);
  }
}
