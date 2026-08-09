
// Type: Sagian.Controls.Testing.AssertStep




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class AssertStep : CodeStep
  {
    public override string Type => "Assert";
  }
}
