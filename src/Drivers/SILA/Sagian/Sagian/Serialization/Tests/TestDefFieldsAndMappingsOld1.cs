 
using System;

namespace Sagian.Serialization.Tests
{
  [BareInheritedFieldNames]
  [Serializable]
  internal class TestDefFieldsAndMappingsOld1 : BaseClass, INothing
  {
    [LazyDefault(12)]
    public int Zim = 12;
    public int x = 5;
    public int y = 6;
    private int z = 7;
    [Alias("GotAnAlias")]
    public int Goop = 12;
    public int Soup = 123;
    public INothing OtherGuy;

    public TestDefFieldsAndMappingsOld1() => this.OtherGuy = (INothing) new TestDefFieldsAndMappingsOld1((INothing) this);

    public TestDefFieldsAndMappingsOld1(INothing other) => this.OtherGuy = other;

    public void NoWarnings() => ++this.z;
  }
}
