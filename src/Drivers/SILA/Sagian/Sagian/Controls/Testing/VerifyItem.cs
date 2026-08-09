
// Type: Sagian.Controls.Testing.VerifyItem




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class VerifyItem
  {
    public StepText FormattedText;
    public bool Finished = false;

    public override string ToString() => this.FormattedText.GetPlainText();

    public virtual void Initialize(TestingWizard wizard, TestingScript script) => this.FormattedText.Initialize(wizard, script);

    public virtual void PreProcess(TestingWizard wizard, TestingWizardPlan plan, TestPlanStep step) => this.FormattedText.PreProcess(wizard, plan, step);
  }
}
