
// Type: Sagian.Controls.ThemedComboBoxRenderer




using Sagian.TestingFramework;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ThemedComboBoxRenderer : ThemedControlRenderer
  {
    public ThemedComboBoxRenderer(Control control)
      : base(control, ThemedControls.ComboBox)
    {
    }

    public void DrawDropDownButton(
      Graphics g,
      ThemedComboBoxRenderer.DropDownState dropDownState,
      Rectangle rect)
    {
      ThemePartID partID = new ThemePartID(1);
      ThemeStateID stateID = new ThemeStateID((int) dropDownState);
      this.DrawThemeBackground(g, partID, stateID, rect);
    }

    public enum DropDownState
    {
      Normal = 1,
      Hot = 2,
      Pressed = 3,
      Disabled = 4,
    }
  }
}
