 
using System;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal class TestDefFieldsAndMappingsOld1 : INothing
  {
    public int x = 5;
    public int y = 6;
    private int z = 7;
    public INothing OtherGuy;

    public TestDefFieldsAndMappingsOld1() => this.OtherGuy = (INothing) new TestDefFieldsAndMappingsOld1((INothing) this);

    public TestDefFieldsAndMappingsOld1(INothing other) => this.OtherGuy = other;

    public void NoWarnings() => ++this.z;
  }
}
