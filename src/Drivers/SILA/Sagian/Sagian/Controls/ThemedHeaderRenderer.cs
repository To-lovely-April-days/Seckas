
// Type: Sagian.Controls.ThemedHeaderRenderer




using Sagian.TestingFramework;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class ThemedHeaderRenderer : ThemedControlRenderer
  {
    private int _MinimumHeight = 0;

    public ThemedHeaderRenderer(Control control)
      : base(control, ThemedControls.Header)
    {
    }

    public void DrawHeader(Graphics g, Rectangle rect, ThemedHeaderRenderer.Style style)
    {
      ThemePartID partID = new ThemePartID(1);
      ThemeStateID stateID = (ThemeStateID) null;
      switch (style)
      {
        case ThemedHeaderRenderer.Style.Normal:
          stateID = new ThemeStateID(1);
          break;
        case ThemedHeaderRenderer.Style.Hot:
          stateID = new ThemeStateID(2);
          break;
        case ThemedHeaderRenderer.Style.Pressed:
          stateID = new ThemeStateID(3);
          break;
      }
      this.DrawThemeBackground(g, partID, stateID, rect);
    }

    private void CalcMinHeight()
    {
      if (!this.ThemeIsOpen && !this.OpenThemeData())
        return;
      using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
        this._MinimumHeight = this.GetThemePartSize(g, new ThemePartID(1), new ThemeStateID(1), ThemeSize.True).Height;
    }

    public int MinimumHeight
    {
      get
      {
        if (this._MinimumHeight <= 0)
          this.CalcMinHeight();
        return this._MinimumHeight;
      }
    }

    public enum Style
    {
      Normal,
      Hot,
      Pressed,
    }
  }
}
