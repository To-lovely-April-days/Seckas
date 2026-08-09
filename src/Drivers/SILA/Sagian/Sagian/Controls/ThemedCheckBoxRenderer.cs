
// Type: Sagian.Controls.ThemedCheckBoxRenderer




using Sagian.TestingFramework;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ThemedCheckBoxRenderer : ThemedControlRenderer
  {
    public ThemedCheckBoxRenderer(Control control)
      : base(control, ThemedControls.Button)
    {
    }

    private void Draw(
      Graphics g,
      Rectangle rect,
      ThemedCheckBoxRenderer.Style style,
      CheckState checkState,
      int id)
    {
      ThemePartID partID = new ThemePartID(id);
      ThemeStateID stateID = (ThemeStateID) null;
      switch (style)
      {
        case ThemedCheckBoxRenderer.Style.Normal:
          if (checkState == CheckState.Checked)
            stateID = new ThemeStateID(5);
          if (checkState == CheckState.Unchecked)
            stateID = new ThemeStateID(1);
          if (checkState == CheckState.Indeterminate)
          {
            stateID = new ThemeStateID(9);
            break;
          }
          break;
        case ThemedCheckBoxRenderer.Style.Hot:
          if (checkState == CheckState.Checked)
            stateID = new ThemeStateID(6);
          if (checkState == CheckState.Unchecked)
            stateID = new ThemeStateID(2);
          if (checkState == CheckState.Indeterminate)
          {
            stateID = new ThemeStateID(10);
            break;
          }
          break;
        case ThemedCheckBoxRenderer.Style.Pressed:
          if (checkState == CheckState.Checked)
            stateID = new ThemeStateID(7);
          if (checkState == CheckState.Unchecked)
            stateID = new ThemeStateID(3);
          if (checkState == CheckState.Indeterminate)
          {
            stateID = new ThemeStateID(11);
            break;
          }
          break;
        case ThemedCheckBoxRenderer.Style.Disabled:
          if (checkState == CheckState.Checked)
            stateID = new ThemeStateID(8);
          if (checkState == CheckState.Unchecked)
            stateID = new ThemeStateID(4);
          if (checkState == CheckState.Indeterminate)
          {
            stateID = new ThemeStateID(12);
            break;
          }
          break;
      }
      this.DrawThemeBackground(g, partID, stateID, rect);
    }

    public void DrawCheckBox(
      Graphics g,
      Rectangle rect,
      ThemedCheckBoxRenderer.Style style,
      CheckState checkState)
    {
      this.Draw(g, rect, style, checkState, 3);
    }

    public void DrawRadioButton(
      Graphics g,
      Rectangle rect,
      ThemedCheckBoxRenderer.Style style,
      CheckState checkState)
    {
      this.Draw(g, rect, style, checkState, 2);
    }

    public enum Style
    {
      Normal,
      Hot,
      Pressed,
      Disabled,
    }
  }
}
