
// Type: Sagian.Controls.ThemedProgressRenderer




using Sagian.TestingFramework;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ThemedProgressRenderer : ThemedControlRenderer
  {
    public ThemedProgressRenderer(Control control)
      : base(control, ThemedControls.Progress)
    {
    }

    protected ThemeStateID GetState(ThemedProgressRenderer.Style style)
    {
      ThemeStateID state = (ThemeStateID) null;
      switch (style)
      {
        case ThemedProgressRenderer.Style.Normal:
          state = new ThemeStateID(1);
          break;
        case ThemedProgressRenderer.Style.Hot:
          state = new ThemeStateID(2);
          break;
        case ThemedProgressRenderer.Style.Pressed:
          state = new ThemeStateID(3);
          break;
        case ThemedProgressRenderer.Style.Disabled:
          state = new ThemeStateID(4);
          break;
      }
      return state;
    }

    public void DrawProgressBar(Graphics g, Rectangle rect) => this.DrawProgressBar(g, rect, ThemedProgressRenderer.Style.Normal);

    public void DrawProgressBar(Graphics g, Rectangle rect, ThemedProgressRenderer.Style style) => this.DrawThemeBackground(g, new ThemePartID(1), this.GetState(style), rect);

    public void DrawProgressChunk(Graphics g, Rectangle rect, ThemedProgressRenderer.Style style) => this.DrawThemeBackground(g, new ThemePartID(3), this.GetState(style), rect);

    public enum Style
    {
      Normal = 1,
      Hot = 2,
      Pressed = 3,
      Disabled = 4,
    }
  }
}
