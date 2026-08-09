 
using System;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal class TestDefFieldsAndMappingsOld3 : INothing
  {
    public int x = 5;
    public int f = 6;
    private int g = 7;
    public int BadMapping = 1;
    public TestDefFieldsAndMappingsOld3 OtherGuy;

    public TestDefFieldsAndMappingsOld3() => this.OtherGuy = new TestDefFieldsAndMappingsOld3(this);

    public TestDefFieldsAndMappingsOld3(TestDefFieldsAndMappingsOld3 other) => this.OtherGuy = other;

    public void NoWarnings() => ++this.g;
  }
}
