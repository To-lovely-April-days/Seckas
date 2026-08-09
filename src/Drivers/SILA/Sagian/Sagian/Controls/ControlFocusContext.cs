
// Type: Sagian.Controls.ControlFocusContext




using Sagian.TestingFramework;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ControlFocusContext : UIContext
  {
    private Control Control;

    public ControlFocusContext(Control ctrl) => this.Control = ctrl;

    public override void Recreate(ValidationErrorManager manager)
    {
      this.Control.Focus();
      this.Control.Select();
    }

    public override bool Equals(object obj) => obj is ControlFocusContext ? ((ControlFocusContext) obj).Control == this.Control : base.Equals(obj);

    public override int GetHashCode() => this.Control.GetHashCode();
  }
}
