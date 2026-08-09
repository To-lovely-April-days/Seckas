
// Type: Sagian.Controls.Grid.DateTimePickerPanel




using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class DateTimePickerPanel : Panel
  {
    private int UpdateCount = 0;

    public DateTimePickerPanel(DateTimePicker dt)
    {
      this.Controls.Add((Control) dt);
      this.Size = dt.Size;
      dt.Location = new Point(-2, -2);
      this.Size = this.CalculatePanelSize(dt);
      dt.SizeChanged += new EventHandler(this.ChildSizeChanged);
    }

    public bool IsUpdating => this.UpdateCount > 0;

    public void BeginUpdate() => ++this.UpdateCount;

    public void EndUpdate() => --this.UpdateCount;

    public DateTimePicker ChildControl => (DateTimePicker) this.Controls[0];

    protected Size CalculatePanelSize(DateTimePicker dt) => new Size(dt.Width - 4, dt.Height - 4);

    protected override void OnSizeChanged(EventArgs e)
    {
      base.OnSizeChanged(e);
      if (this.IsUpdating)
        return;
      this.BeginUpdate();
      try
      {
        this.ChildControl.Size = new Size(this.Width + 4, this.Height + 4);
      }
      finally
      {
        this.EndUpdate();
      }
    }

    private void ChildSizeChanged(object sender, EventArgs e)
    {
      if (this.IsUpdating)
        return;
      this.BeginUpdate();
      try
      {
        this.Size = this.CalculatePanelSize(this.ChildControl);
      }
      finally
      {
        this.EndUpdate();
      }
    }

    protected override void OnFontChanged(EventArgs e)
    {
      base.OnFontChanged(e);
      this.ChildControl.Font = this.Font;
    }
  }
}
