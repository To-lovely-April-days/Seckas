
// Type: Sagian.Controls.Testing.TestingWizardPlan




using Sagian.Serialization;
using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class TestingWizardPlan
  {
    private TestPlanInfo _PlanInfo = new TestPlanInfo();
    private StepCollection _Steps = new StepCollection();
    private StepCollection _Setup = new StepCollection();
    private TestPlanContext _Context = new TestPlanContext();
    [DefaultTo]
    private StepText _TestInstructions = (StepText) null;

    public TestPlanInfo PlanInfo => this._PlanInfo;

    public StepCollection Steps => this._Steps;

    public StepCollection Setup => this._Setup;

    public TestPlanContext Context => this._Context;

    public StepText TestInstructions
    {
      get => this._TestInstructions;
      set => this._TestInstructions = value;
    }

    public void InitializeSteps(TestingWizard wizard, TestingScript script)
    {
      foreach (StepEntry step in (CollectionBase) this.Steps)
        step.Initialize(wizard, script);
      foreach (StepEntry stepEntry in (CollectionBase) this.Setup)
        stepEntry.Initialize(wizard, script);
    }
  }
}
