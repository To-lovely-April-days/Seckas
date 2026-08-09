
// Type: Sagian.Controls.ListBoxForPopup




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ListBoxForPopup : ListBox
  {
    private bool _HoverSelect = false;

    public ListBoxForPopup()
    {
      this.DrawMode = DrawMode.Normal;
      this.SetStyle(ControlStyles.Selectable, false);
      this.CausesValidation = false;
    }

    [DefaultValue(false)]
    public bool HoverSelect
    {
      get => this._HoverSelect;
      set
      {
        this._HoverSelect = value;
        this.SetStyle(ControlStyles.UserMouse, value);
      }
    }

    protected override void WndProc(ref Message m)
    {
      base.WndProc(ref m);
      if (m.Msg != 33)
        return;
      m.Result = (IntPtr) 3;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
      base.OnMouseMove(e);
      if (!this.HoverSelect || this.SelectionMode == System.Windows.Forms.SelectionMode.None || !this.Bounds.Contains(new Point(e.X, e.Y)))
        return;
      int index = this.IndexFromPoint(e.X, e.Y);
      if (index == this.SelectedIndex || index < 0)
        return;
      this.SetSelected(index, true);
    }
  }
}
