
// Type: Sagian.Controls.Testing.TestPlanState




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class TestPlanState
  {
    private TestingWizardPlan _Plan;
    private TestPlanStep _ActiveStep;

    private TestPlanState(TestingWizardPlan plan) => this._Plan = plan;

    public TestingWizardPlan Plan => this._Plan;

    public TestPlanStep ActiveStep
    {
      get => this._ActiveStep;
      set => this._ActiveStep = value;
    }

    public static TestPlanState Initial(TestingWizardPlan owner) => new TestPlanState(owner);

    public bool IsOnFinalStep => this.ActiveStep == this.Plan.Steps[this.Plan.Steps.Count - 1];
  }
}
