
// Type: Sagian.Controls.ModelessDialogContext




using Sagian.TestingFramework;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ModelessDialogContext : UIContext
  {
    public Form Form;

    public ModelessDialogContext(Form form) => this.Form = form;

    public override void Recreate(ValidationErrorManager manager) => this.Form.Show();

    public override bool Equals(object obj) => obj is ModelessDialogContext ? ((ModelessDialogContext) obj).Form == this.Form : base.Equals(obj);

    public override int GetHashCode() => this.Form.GetHashCode();
  }
}
