
// Type: Sagian.Controls.Testing.TestPlanStep




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public abstract class TestPlanStep : StepEntry
  {
    public TestSection Section = (TestSection) null;
    public bool Passed = true;
    public bool HasRun = false;
    public bool AbortOnFailure = false;
    public string Comment = string.Empty;
    public string StepDescription = string.Empty;

    public abstract string Type { get; }

    public override void Initialize(TestingWizard wizard, TestingScript script)
    {
    }
  }
}
