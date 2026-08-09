 

using System;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  public class SomeDefaults
  {
    [DefaultTo(42)]
    internal int TheAnswer = 0;
    [DefaultTo("Foo")]
    public string TheQuestion = (string) null;
  }
}
