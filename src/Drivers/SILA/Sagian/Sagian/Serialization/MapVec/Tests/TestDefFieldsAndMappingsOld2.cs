 
using System;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal class TestDefFieldsAndMappingsOld2 : INothing
  {
    public int x = 5;
    public int f = 6;
    private int g = 7;
    public TestDefFieldsAndMappingsOld2 OtherGuy;

    public TestDefFieldsAndMappingsOld2() => this.OtherGuy = new TestDefFieldsAndMappingsOld2(this);

    public TestDefFieldsAndMappingsOld2(TestDefFieldsAndMappingsOld2 other) => this.OtherGuy = other;

    public void NoWarnings() => ++this.g;
  }
}
