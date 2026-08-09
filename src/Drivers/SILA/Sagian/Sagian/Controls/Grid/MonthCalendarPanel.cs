
// Type: Sagian.Controls.Grid.MonthCalendarPanel




using System;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class MonthCalendarPanel : Panel
  {
    private int UpdateCount = 0;

    public MonthCalendarPanel(MonthCalendar mc)
    {
      this.Controls.Add((Control) mc);
      this.BorderStyle = BorderStyle.FixedSingle;
      this.ClientSize = ((Control) mc).Size;
      mc.SizeChanged += new EventHandler(this.ChildSizeChanged);
    }

    public bool IsUpdating => this.UpdateCount > 0;

    public void BeginUpdate() => ++this.UpdateCount;

    public void EndUpdate() => --this.UpdateCount;

    public MonthCalendar ChildControl => (MonthCalendar) this.Controls[0];

    private void ChildSizeChanged(object sender, EventArgs e)
    {
      if (this.IsUpdating)
        return;
      this.BeginUpdate();
      try
      {
        this.ClientSize = ((Control) this.ChildControl).Size;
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
