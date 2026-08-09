
// Type: Sagian.Controls.ThemedSpinButtonRenderer




using Sagian.TestingFramework;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ThemedSpinButtonRenderer : ThemedControlRenderer
  {
    public ThemedSpinButtonRenderer(Control control)
      : base(control, ThemedControls.Spin)
    {
    }

    public void DrawSpinButton(
      Graphics g,
      Rectangle rect,
      bool up,
      bool horizontal,
      ThemedSpinButtonRenderer.Style style)
    {
      ThemeStateID stateID = (ThemeStateID) null;
      ThemePartID partID;
      if (up)
      {
        if (horizontal)
        {
          partID = new ThemePartID(3);
          switch (style)
          {
            case ThemedSpinButtonRenderer.Style.Normal:
              stateID = new ThemeStateID(1);
              break;
            case ThemedSpinButtonRenderer.Style.Hot:
              stateID = new ThemeStateID(3);
              break;
            case ThemedSpinButtonRenderer.Style.Pressed:
              stateID = new ThemeStateID(1);
              break;
            case ThemedSpinButtonRenderer.Style.Disabled:
              stateID = new ThemeStateID(4);
              break;
          }
        }
        else
        {
          partID = new ThemePartID(1);
          switch (style)
          {
            case ThemedSpinButtonRenderer.Style.Normal:
              stateID = new ThemeStateID(1);
              break;
            case ThemedSpinButtonRenderer.Style.Hot:
              stateID = new ThemeStateID(3);
              break;
            case ThemedSpinButtonRenderer.Style.Pressed:
              stateID = new ThemeStateID(1);
              break;
            case ThemedSpinButtonRenderer.Style.Disabled:
              stateID = new ThemeStateID(4);
              break;
          }
        }
      }
      else if (horizontal)
      {
        partID = new ThemePartID(4);
        switch (style)
        {
          case ThemedSpinButtonRenderer.Style.Normal:
            stateID = new ThemeStateID(1);
            break;
          case ThemedSpinButtonRenderer.Style.Hot:
            stateID = new ThemeStateID(3);
            break;
          case ThemedSpinButtonRenderer.Style.Pressed:
            stateID = new ThemeStateID(1);
            break;
          case ThemedSpinButtonRenderer.Style.Disabled:
            stateID = new ThemeStateID(4);
            break;
        }
      }
      else
      {
        partID = new ThemePartID(2);
        switch (style)
        {
          case ThemedSpinButtonRenderer.Style.Normal:
            stateID = new ThemeStateID(1);
            break;
          case ThemedSpinButtonRenderer.Style.Hot:
            stateID = new ThemeStateID(3);
            break;
          case ThemedSpinButtonRenderer.Style.Pressed:
            stateID = new ThemeStateID(1);
            break;
          case ThemedSpinButtonRenderer.Style.Disabled:
            stateID = new ThemeStateID(4);
            break;
        }
      }
      this.DrawThemeBackground(g, partID, stateID, rect);
    }

    public enum Style
    {
      Normal = 1,
      Hot = 2,
      Pressed = 3,
      Disabled = 4,
    }
  }
}
