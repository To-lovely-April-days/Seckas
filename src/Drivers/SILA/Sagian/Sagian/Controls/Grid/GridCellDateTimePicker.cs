
// Type: Sagian.Controls.Grid.GridCellDateTimePicker




using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class GridCellDateTimePicker : DateTimePicker
  {
    private bool _AcceptsTab = false;

    public GridCellDateTimePicker() => this.CausesValidation = false;

    [DefaultValue(false)]
    public bool AcceptsTab
    {
      get => this._AcceptsTab;
      set => this._AcceptsTab = value;
    }

    protected override void WndProc(ref Message m)
    {
      if (m.Msg == 513)
      {
        if (!this.Visible)
          return;
        base.WndProc(ref m);
      }
      else
        base.WndProc(ref m);
    }

    protected override bool ProcessKeyPreview(ref Message m)
    {
      int modifierKeys1 = (int) Control.ModifierKeys;
      int modifierKeys2 = (int) Control.ModifierKeys;
      int modifierKeys3 = (int) Control.ModifierKeys;
      Keys keys = (Keys) ((int) m.WParam & (int) ushort.MaxValue);
      bool flag = false;
      if (keys == Keys.Tab && !this.AcceptsTab)
        flag = true;
      if (!flag)
        return base.ProcessKeyPreview(ref m);
      this.ProcessKeyPreview(ref m);
      return true;
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
      if (e.KeyChar == '\t' && !this.AcceptsTab)
        e.Handled = true;
      base.OnKeyPress(e);
    }

    protected override bool ProcessDialogKey(Keys keyData) => (keyData != Keys.Tab || this.AcceptsTab) && base.ProcessDialogKey(keyData);

    public void SelectDatePart(Point p)
    {
      int lParam = (int) NativeMethods.MAKELPARAM((uint) p.X, (uint) p.Y);
      NativeMethods.PostMessage(this.Handle, 513, 1, lParam);
      NativeMethods.PostMessage(this.Handle, 514, 0, lParam);
    }

    protected override void OnGotFocus(EventArgs e)
    {
      base.OnGotFocus(e);
      this.SelectDatePart(new Point(6, 6));
    }

    public void SendKey(char key)
    {
      if (key >= '0' && key <= '8')
      {
        int wParam1 = (int) key - 48;
        int wParam2 = (int) key;
        int lParam = (int) NativeMethods.MapVirtualKey((uint) (wParam1 + 48), 0U) << 16;
        NativeMethods.PostMessage(this.Handle, 256, wParam1, lParam);
        NativeMethods.PostMessage(this.Handle, 258, wParam2, lParam);
        NativeMethods.PostMessage(this.Handle, 257, wParam1, lParam | int.MinValue);
      }
      else
      {
        if (key != '9')
          return;
        int num = (int) key - 48 + 48;
        int wParam = (int) key;
        int lParam = (int) NativeMethods.MapVirtualKey((uint) num, 0U) << 16;
        NativeMethods.PostMessage(this.Handle, 256, num, lParam);
        NativeMethods.PostMessage(this.Handle, 258, wParam, lParam);
        NativeMethods.PostMessage(this.Handle, 257, num, lParam | int.MinValue);
      }
    }
  }
}
