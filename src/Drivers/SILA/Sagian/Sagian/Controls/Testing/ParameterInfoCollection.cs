
// Type: Sagian.Controls.Testing.ParameterInfoCollection




using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class ParameterInfoCollection : CollectionBase
  {
    public ParameterInfo this[int index]
    {
      get => (ParameterInfo) this.List[index];
      set => this.List[index] = (object) value;
    }

    public int Add(ParameterInfo p) => this.List.Add((object) p);
  }
}
