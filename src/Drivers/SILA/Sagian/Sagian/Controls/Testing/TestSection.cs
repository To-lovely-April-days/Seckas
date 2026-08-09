
// Type: Sagian.Controls.Testing.TestSection




using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class TestSection : StepEntry
  {
    private bool _Expanded = false;
    private string _SectionName = string.Empty;
    private StepCollection _Steps = new StepCollection();

    public bool Expanded
    {
      get => this._Expanded;
      set => this._Expanded = value;
    }

    public string SectionName
    {
      get => this._SectionName;
      set => this._SectionName = value;
    }

    public StepCollection Steps => this._Steps;

    public void AssignOwner()
    {
      foreach (StepEntry step in (CollectionBase) this.Steps)
      {
        if (step is TestPlanStep)
          ((TestPlanStep) step).Section = this;
      }
    }

    public override void Initialize(TestingWizard wizard, TestingScript script)
    {
      foreach (StepEntry step in (CollectionBase) this.Steps)
        step.Initialize(wizard, script);
    }
  }
}
