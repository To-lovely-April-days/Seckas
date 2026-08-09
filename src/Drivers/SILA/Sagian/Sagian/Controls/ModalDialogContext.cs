
// Type: Sagian.Controls.ModalDialogContext




using Sagian.TestingFramework;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ModalDialogContext : UIContext
  {
    public Form Form;
    public IWin32Window Parent;

    public ModalDialogContext(Form form, IWin32Window parent)
    {
      this.Form = form;
      this.Parent = parent;
    }

    public override void Recreate(ValidationErrorManager manager)
    {
      if (this.Parent == null)
      {
        int num1 = (int) this.Form.ShowDialog();
      }
      else
      {
        int num2 = (int) this.Form.ShowDialog(this.Parent);
      }
    }

    public override bool Equals(object obj) => obj is ModalDialogContext ? ((ModalDialogContext) obj).Form == this.Form : base.Equals(obj);

    public override int GetHashCode() => this.Form.GetHashCode();
  }
}
