
// Type: Sagian.Controls.ControlVisibilityContext




using Sagian.TestingFramework;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ControlVisibilityContext : UIContext
  {
    public Control Control;
    public bool Visible;

    public ControlVisibilityContext(Control ctrl)
      : this(ctrl, true)
    {
    }

    public ControlVisibilityContext(Control ctrl, bool visible)
    {
      this.Control = ctrl;
      this.Visible = visible;
    }

    public override void Recreate(ValidationErrorManager manager) => this.Control.Visible = this.Visible;

    public override bool Equals(object obj) => obj is ControlVisibilityContext ? ((ControlVisibilityContext) obj).Control == this.Control : base.Equals(obj);

    public override int GetHashCode() => this.Control.GetHashCode();
  }
}
