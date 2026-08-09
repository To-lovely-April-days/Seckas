 
using System;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class HasConstructors
  {
    public string Val1;
    public string Val2;
    public string Val3;

    public HasConstructors(string val1) => this.Val1 = val1;

    public HasConstructors(string val1, string val2, string val3)
    {
      this.Val1 = val1;
      this.Val2 = val2;
      this.Val3 = val3;
    }

    public HasConstructors(string val1, string val2) => throw new Exception("Ouch!");
  }
}
