
// Type: Sagian.Controls.Testing.RequestExecutionTimeEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class RequestExecutionTimeEventArgs : EventArgs
  {
    public TimeSpan Time = TimeSpan.Zero;
    public readonly TestingWizardPlan Plan;

    public RequestExecutionTimeEventArgs(TestingWizardPlan plan) => this.Plan = plan;
  }
}
