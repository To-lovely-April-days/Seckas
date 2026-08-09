
// Type: Sagian.Controls.Testing.LogStep




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class LogStep : TestPlanStep
  {
    private StepText.EvalElement _Expression;

    public StepText.EvalElement Expression
    {
      get => this._Expression;
      set => this._Expression = value;
    }

    public override string Type => "Log";

    public override void Initialize(TestingWizard wizard, TestingScript script)
    {
      base.Initialize(wizard, script);
      this.Expression.Initialize(wizard, script);
    }

    public virtual void PreProcess(TestingWizard wizard, TestingWizardPlan plan) => this.Expression.PreProcess(wizard, plan, (TestPlanStep) this);
  }
}
