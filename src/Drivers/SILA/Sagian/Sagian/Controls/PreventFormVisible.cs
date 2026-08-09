
// Type: Sagian.Controls.PreventFormVisible




using Sagian.TestingFramework;
using System;
using System.Reflection;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  internal class PreventFormVisible : NativeWindow
  {
    private static MethodInfo _SetStateInfo = typeof (Control).GetMethod("SetState", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.InvokeMethod);
    private Form _Form;

    public PreventFormVisible(Form mainForm)
    {
      this._Form = mainForm != null ? mainForm : throw new ArgumentNullException(nameof (mainForm), "The main form must be assigned.");
      if (PreventFormVisible._SetStateInfo != null)
        PreventFormVisible._SetStateInfo.Invoke((object) mainForm, new object[2]
        {
          (object) 2,
          (object) true
        });
      mainForm.ShowInTaskbar = false;
      this._Form.HandleCreated += new EventHandler(this.OnHandleCreated);
      this._Form.HandleDestroyed += new EventHandler(this.OnHandleDestroyed);
      if (!this._Form.IsHandleCreated)
        return;
      this.OnHandleCreated((object) null, EventArgs.Empty);
    }

    public void ReleaseForm()
    {
      if (this._Form == null)
        return;
      this.ReleaseHandle();
      this._Form.HandleCreated -= new EventHandler(this.OnHandleCreated);
      this._Form.HandleDestroyed -= new EventHandler(this.OnHandleDestroyed);
      this._Form = (Form) null;
    }

    private void OnHandleDestroyed(object sender, EventArgs e) => this.ReleaseHandle();

    private void OnHandleCreated(object sender, EventArgs e)
    {
      this.AssignHandle(this._Form.Handle);
      NativeMethods.PostMessage(this._Form.Handle, 16, 0, 0);
    }

    protected override void WndProc(ref Message m)
    {
      switch (m.Msg)
      {
        case 3:
        case 5:
        case 6:
        case 7:
        case 13:
        case 14:
        case 20:
        case 24:
        case 28:
        case 70:
        case 71:
        case 78:
        case 124:
        case 125:
        case 128:
        case 131:
        case 133:
        case 134:
        case 528:
          m.Result = IntPtr.Zero;
          break;
        default:
          base.WndProc(ref m);
          break;
      }
    }
  }
}
