 
using System;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class TestDefFieldsAndMappingsOld3 : INothing
  {
    public int Moo = 15;
    public int x = 5;
    public int f = 6;
    private int g = 7;
    public int BadMapping = 1;
    public int Soup = 123;
    [Alias("GotAnAlias")]
    public int Goop = 12;
    public TestDefFieldsAndMappingsOld3 OtherGuy;

    public TestDefFieldsAndMappingsOld3() => this.OtherGuy = new TestDefFieldsAndMappingsOld3(this);

    public TestDefFieldsAndMappingsOld3(TestDefFieldsAndMappingsOld3 other) => this.OtherGuy = other;

    public void NoWarnings() => ++this.g;
  }
}
