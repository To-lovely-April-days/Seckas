
// Type: Sagian.Controls.Testing.CodeStep




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class CodeStep : TestPlanStep
  {
    public string Code;
    public bool ShowProgress = false;
    public bool DoNotBlock = false;

    public override string Type => "Code";
  }
}
