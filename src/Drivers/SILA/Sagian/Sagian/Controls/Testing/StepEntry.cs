
// Type: Sagian.Controls.Testing.StepEntry




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public abstract class StepEntry
  {
    public abstract void Initialize(TestingWizard wizard, TestingScript script);
  }
}
