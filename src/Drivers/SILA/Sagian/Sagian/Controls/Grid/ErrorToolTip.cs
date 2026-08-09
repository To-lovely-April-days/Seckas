
// Type: Sagian.Controls.Grid.ErrorToolTip




using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class ErrorToolTip : BalloonTip
  {
    private bool _IsActive = false;

    public bool IsActive
    {
      get => this._IsActive;
      set => this._IsActive = value;
    }

    public void Show(Control control, Point location, string errorMsg)
    {
      this.IsActive = true;
      this.Text = errorMsg;
      this.StandardIcon = MessageBoxIcon.Hand;
      this.Show(control, true, location);
    }

    protected override bool IsAllowedToReShow() => this.IsActive;
  }
}
