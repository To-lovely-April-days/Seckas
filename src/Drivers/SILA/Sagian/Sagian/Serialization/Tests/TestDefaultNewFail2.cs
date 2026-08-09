 

using System;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class TestDefaultNewFail2
  {
    [DefaultNew(new object[] {"a", "B"})]
    public HasConstructors hc = new HasConstructors("Foo");
  }
}
