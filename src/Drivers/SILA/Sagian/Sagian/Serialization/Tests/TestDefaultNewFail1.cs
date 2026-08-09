 

using System;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class TestDefaultNewFail1
  {
    [DefaultNew]
    public HasConstructors hc = new HasConstructors("Foo");
  }
}
