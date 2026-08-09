 

using System;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class SomeDefaults
  {
    [DefaultTo(42)]
    internal int TheAnswer = 0;
    [DefaultTo("Foo")]
    public string TheQuestion = (string) null;
    [DefaultTo("Foo")]
    [NonSerialized]
    public string TheQuestion2 = (string) null;
  }
}
