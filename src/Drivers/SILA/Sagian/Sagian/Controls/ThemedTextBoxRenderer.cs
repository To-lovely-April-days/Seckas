
// Type: Sagian.Controls.ThemedTextBoxRenderer




using Sagian.TestingFramework;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ThemedTextBoxRenderer : ThemedControlRenderer
  {
    public ThemedTextBoxRenderer(Control control)
      : base(control, ThemedControls.Edit)
    {
    }

    public void DrawTextBoxBackground(Graphics g, Rectangle rect, bool enabled)
    {
      ThemePartID partID = new ThemePartID(1);
      ThemeStateID stateID = !enabled ? new ThemeStateID(4) : new ThemeStateID(1);
      this.DrawThemeBackground(g, partID, stateID, rect);
    }
  }
}
