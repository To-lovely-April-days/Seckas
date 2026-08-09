 
using System;
using System.Collections;

namespace Sagian.Serialization.MapVec.Tests
{
  [MapFieldOnDeserialize("y", "b")]
  [MapFieldOnDeserialize("x", "a")]
  [MapFieldOnDeserialize("z", "c")]
  [MapFieldOnDeserialize("f", "b")]
  [MapFieldOnDeserialize("g", "c")]
  [MapFieldOnDeserialize("BadMapping", "DoesntExist")]
  [Serializable]
  internal class TestDefFieldsAndMappingsNew : INothing, ISaveUnusedFields
  {
    public double a = 1.0;
    public int b = 2;
    private string c = "3";
    public INothing OtherGuy = (INothing) null;
    [DefaultTo]
    public INothing MyGuy = (INothing) null;
    [DefaultTo(42)]
    public int def = 99;
    [NonSerialized]
    private IDictionary Saver;

    public string GetC() => this.c;

    public IDictionary UnusedFields
    {
      get => this.Saver;
      set => this.Saver = value;
    }
  }
}
