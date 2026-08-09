
// Type: Sagian.Controls.Popup.Tests.CallMeBackDialog




using Sagian.TestingFramework;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Popup.Tests
{
  [TestOwner("Nate Terpstra")]
  internal class CallMeBackDialog : Form
  {
    private Exception _Exception;
    private MethodInvoker _Shown;

    private CallMeBackDialog()
    {
      this.StartPosition = FormStartPosition.Manual;
      ((Control) this).Location = new Point(-99999, -99999);
    }

    public static void ShowDialog(MethodInvoker onShown)
    {
      using (CallMeBackDialog callMeBackDialog = new CallMeBackDialog())
      {
        callMeBackDialog._Shown = onShown;
        int num = (int) callMeBackDialog.ShowDialog();
        if (callMeBackDialog._Exception != null)
          throw callMeBackDialog._Exception;
      }
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
      if (this.Visible)
        this.BeginInvoke((Delegate) new MethodInvoker(this.InvokeShown));
      base.OnVisibleChanged(e);
    }

    private void InvokeShown()
    {
      try
      {
        this._Shown();
      }
      catch (Exception ex)
      {
        this._Exception = ex;
      }
      this.DialogResult = DialogResult.Abort;
    }
  }
}
