 
using System;
using System.CodeDom;
using System.Collections;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class XmlHasManyTypes : BaseFoo
  {
    public Decimal dim = 2.34M;
    public bool f = true;
    public byte bif = 12;
    public int x = 1;
    public uint _x1 = 1;
    public short x2__ = -1;
    public ushort x3 = 1;
    public sbyte x4 = -1;
    public long x5 = -1;
    public ulong x6 = 1;
    public float y = 2.2f;
    public double z = 3.3;
    public string s = "foo";
    public object dim2 = (object) 2.34M;
    public object f2 = (object) true;
    public object bif2 = (object) (byte) 12;
    public object x2 = (object) 1;
    public object _x12 = (object) 1U;
    public object x2__2 = (object) (short) -1;
    public object x32 = (object) (ushort) 1;
    public object x42 = (object) (sbyte) -1;
    public object x52 = (object) -1L;
    public object x62 = (object) 1UL;
    public object y2 = (object) 2.2f;
    public object z2 = (object) 3.3;
    public object s2 = (object) "foo";
    public DateTime dt = new DateTime(1, 2, 3, 4, 5, 6, 7);
    public TimeSpan ts = new TimeSpan(1, 2, 3, 4, 5);
    public char c = 'a';
    public object c2 = (object) 'a';
    public Hashtable h = new Hashtable();
    public ArrayList l = new ArrayList();
    public string[] strings = new string[3]
    {
      "a",
      "b",
      nameof (c)
    };
    public object[] objs = new object[3]
    {
      (object) 1,
      (object) "a",
      (object) new CodeCastExpression()
    };
    public CodeObject[] cobjs = new CodeObject[2]
    {
      (CodeObject) new CodeComment("foo", false),
      (CodeObject) new CodeArgumentReferenceExpression("foo")
    };
    public Regex r = new Regex("dsfgdfg");
    public BitArray ba = new BitArray(new bool[4]
    {
      true,
      true,
      false,
      true
    });
    public Exception xe = new Exception("Foopy!", (Exception) new SerializationException("Ouch", (Exception) new ArgumentException("Boom", "thing")));
    public MyValueType mv = new MyValueType(12);
    public int[] Ints = new int[4]{ 1, 2, 3, 4 };
    public MyValueType[] mvs = new MyValueType[2]
    {
      new MyValueType(12),
      new MyValueType(13)
    };
    public object[] mvs2 = new object[2]
    {
      (object) new MyValueType(12),
      (object) new MyValueType(13)
    };

    public XmlHasManyTypes()
    {
      this.l.Add((object) this);
      this.l.Add((object) this.l);
      this.l.Add((object) this.h);
      this.h[(object) this.l] = (object) this;
      this.h[(object) this.h] = (object) this.l;
      this.h[(object) this] = (object) this.h;
    }
  }
}
