
// Type: Sagian.Controls.Testing.StepEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class StepEventArgs : EventArgs
  {
    private TestPlanStep _Step;

    public TestPlanStep Step => this._Step;

    public StepEventArgs(TestPlanStep step) => this._Step = step;
  }
}
