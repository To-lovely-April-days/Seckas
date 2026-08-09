
// Type: Sagian.Controls.ThemedButtonRenderer




using Sagian.TestingFramework;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ThemedButtonRenderer : ThemedControlRenderer
  {
    public ThemedButtonRenderer(Control control)
      : base(control, ThemedControls.Button)
    {
    }

    public void DrawButton(Graphics g, Rectangle rect, ThemedButtonRenderer.Style style)
    {
      ThemePartID partID = new ThemePartID(1);
      ThemeStateID stateID = new ThemeStateID((int) style);
      this.DrawThemeBackground(g, partID, stateID, rect);
    }

    public enum Style
    {
      Normal = 1,
      Hot = 2,
      Pressed = 3,
      Disabled = 4,
      Defaulted = 5,
    }
  }
}
