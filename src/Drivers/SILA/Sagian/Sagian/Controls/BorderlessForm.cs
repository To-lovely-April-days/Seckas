
// Type: Sagian.Controls.BorderlessForm




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class BorderlessForm : Form
  {
    private Container components = (Container) null;
    private static readonly bool SupportsNoActivate = Environment.OSVersion.Version.Major >= 5;

    public BorderlessForm()
    {
      if (this.DesignMode)
        return;
      this.ControlBox = false;
      this.Text = string.Empty;
      this.TopLevel = true;
      this.TopMost = true;
      this.FormBorderStyle = FormBorderStyle.None;
      this.ShowInTaskbar = false;
      this.Enabled = false;
      this.Visible = false;
      this.SetStyle(ControlStyles.Selectable, false);
    }

    protected override CreateParams CreateParams
    {
      get
      {
        CreateParams createParams = base.CreateParams;
        if (!this.DesignMode)
        {
          createParams.Style = 524288;
          createParams.ExStyle |= 8;
          if (BorderlessForm.SupportsNoActivate)
            createParams.ExStyle |= 134217728;
          createParams.ClassStyle = 2560;
        }
        return createParams;
      }
    }

    public void ShowNoActivate() => NativeMethods.ShowWindow(this.Handle, 4);

    public void ShowNoActivate(int x, int y, int width, int height)
    {
      NativeMethods.SetWindowPos(this.Handle, (IntPtr) -1, x, y, width, height, 16U);
      NativeMethods.ShowWindow(this.Handle, 4);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }
  }
}
