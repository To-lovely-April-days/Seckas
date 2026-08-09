
// Type: Sagian.Controls.Testing.InteractiveStep




using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class InteractiveStep : TestPlanStep
  {
    private string _Text = string.Empty;
    private StepText _FormattedContent = (StepText) null;
    private VerifyItemCollection _VerifyList = new VerifyItemCollection();

    public string Text
    {
      get => this._Text;
      set => this._Text = value;
    }

    public StepText FormattedContent
    {
      get => this._FormattedContent;
      set => this._FormattedContent = value;
    }

    public VerifyItemCollection VerifyList => this._VerifyList;

    public override string Type => "Interactive";

    public override void Initialize(TestingWizard wizard, TestingScript script)
    {
      base.Initialize(wizard, script);
      this.FormattedContent.Initialize(wizard, script);
      foreach (VerifyItem verify in (CollectionBase) this.VerifyList)
        verify.Initialize(wizard, script);
    }

    public virtual void PreProcess(TestingWizard wizard, TestingWizardPlan plan)
    {
      this.FormattedContent.PreProcess(wizard, plan, (TestPlanStep) this);
      foreach (VerifyItem verify in (CollectionBase) this.VerifyList)
        verify.PreProcess(wizard, plan, (TestPlanStep) this);
    }
  }
}
