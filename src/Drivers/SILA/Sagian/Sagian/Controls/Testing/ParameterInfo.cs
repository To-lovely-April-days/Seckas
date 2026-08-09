
// Type: Sagian.Controls.Testing.ParameterInfo




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class ParameterInfo
  {
    public string Name = string.Empty;
    public string Type = string.Empty;

    public ParameterInfo()
    {
    }

    public ParameterInfo(string name, string type)
    {
      this.Name = name;
      this.Type = type;
    }
  }
}
