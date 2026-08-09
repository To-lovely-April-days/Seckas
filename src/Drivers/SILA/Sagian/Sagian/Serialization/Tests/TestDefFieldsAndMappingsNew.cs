 
using System;
using System.Collections;
using System.Collections.Specialized;

namespace Sagian.Serialization.Tests
{
  [MapFieldOnDeserialize("y", "b")]
  [MapFieldOnDeserialize("BadMapping", "DoesntExist")]
  [MapFieldOnDeserialize("z", "c")]
  [MapFieldOnDeserialize("g", "c")]
  [MapFieldOnDeserialize("x", "a")]
  [MapFieldOnDeserialize("f", "b")]
  [Serializable]
  internal class TestDefFieldsAndMappingsNew : INothing, ISaveUnusedFields
  {
    public int Moo = 1;
    private static int TwentyEight_1 = 28;
    public static int TwentyEight_2 = 28;
    [DefaultToStatic("TwentyEight_1")]
    internal int IAm28_1 = 7;
    [DefaultToStatic("TwentyEight_2")]
    internal int IAm28_2 = 7;
    [DefaultToStatic("TwentyEight_3")]
    internal int IAm28_3 = 7;
    [DefaultToStatic("TwentyEight_4")]
    internal int IAm28_4 = 7;
    [DefaultToStatic(typeof (IGotA28), "TwentyEight")]
    internal int IAm28_5 = 7;
    [DefaultTo(99)]
    public int Zim;
    public int GotAnAlias = 99;
    [Alias("Soup")]
    public int ReadFromSoup = 999;
    public double a = 1.0;
    public int b = 2;
    private string c = "3";
    public INothing OtherGuy = (INothing) null;
    [DefaultTo]
    public INothing MyGuy = (INothing) null;
    [DefaultTo(42)]
    public int def = 99;
    [DefaultNew]
    public Hashtable ht = new Hashtable();
    [DefaultNew(new object[] {"Foo1"})]
    public HasConstructors hc1 = (HasConstructors) null;
    [DefaultNew(new object[] {"Foo1", "Foo2", "Foo3"})]
    public HasConstructors hc2 = (HasConstructors) null;
    [DefaultNew(NewType = typeof (Hashtable))]
    public IDictionary htdict = (IDictionary) new Hashtable();
    [DefaultNew(NewType = typeof (HybridDictionary))]
    public IDictionary hydict = (IDictionary) new HybridDictionary();
    [NonSerialized]
    private IDictionary Saver;
    [DefaultNew(NewType = typeof (Hashtable))]
    [NonSerialized]
    public IDictionary SaverHash = (IDictionary) new Hashtable();

    private static int TwentyEight_3 => 28;

    public static int TwentyEight_4 => 28;

    public string GetC() => this.c;

    public IDictionary UnusedFields
    {
      get
      {
        int twentyEight1 = TestDefFieldsAndMappingsNew.TwentyEight_1;
        return this.Saver;
      }
      set => this.Saver = value;
    }

    public void foo() => this.Zim = 1;
  }
}
