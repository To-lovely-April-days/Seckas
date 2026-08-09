
// Type: Sagian.Controls.WizardPageContext




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class WizardPageContext : UIContext
  {
    public WizardBase Wizard;
    public WizardPage Page;

    public WizardPageContext(WizardBase wizard)
      : this(wizard, wizard.ActivePage)
    {
    }

    public WizardPageContext(WizardBase wizard, WizardPage page)
    {
      this.Wizard = wizard;
      this.Page = page;
    }

    public override void Recreate(ValidationErrorManager manager) => this.Wizard.ActivePage = this.Page;

    public override bool Equals(object obj)
    {
      if (!(obj is WizardPageContext))
        return base.Equals(obj);
      return ((WizardPageContext) obj).Page == this.Page && ((WizardPageContext) obj).Wizard == this.Wizard;
    }

    public override int GetHashCode() => this.Page.GetHashCode();
  }
}
