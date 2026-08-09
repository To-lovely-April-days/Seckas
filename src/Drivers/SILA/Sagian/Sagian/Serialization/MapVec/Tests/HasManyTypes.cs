 
using System;
using System.CodeDom;
using System.Collections;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal class HasManyTypes : BaseFoo
  {
    public Decimal dim = 2.34M;
    public bool f = true;
    public byte bif = 12;
    public int x = 1;
    public uint x1 = 1;
    public short x2 = -1;
    public ushort x3 = 1;
    public sbyte x4 = -1;
    public long x5 = -1;
    public ulong x6 = 1;
    public float y = 2.2f;
    public double z = 3.3;
    public string s = "foo";
    public DateTime dt = new DateTime(3141592653589793238L);
    public TimeSpan ts = new TimeSpan(314159265358979323L);
    public MapVecFormatter.MapDictionary MapVec = new MapVecFormatter.MapDictionary();
    public IDictionary NEEOR = (IDictionary) new Sagian.DataStructures.NEEOR();
    public char c = 'a';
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
    public byte[] Stuff;
    public Guid MyGuid = new Guid(16000, (short) 14000, (short) 12000, (byte) 222, (byte) 223, (byte) 224, (byte) 225, (byte) 226, (byte) 227, (byte) 228, (byte) 229);
    public EventHandler Ev;
    public EventHandler Ev2;
    public EventHandler Ev3;
    public EventHandler[] Evs;
    public ArrayList MoreEvs;
    public HasManyTypes.Evt Evto;
    public MyValueType[] mvs = new MyValueType[2]
    {
      new MyValueType(12),
      new MyValueType(13)
    };
    public ArrayList EmptyArrayList = new ArrayList();

    public HasManyTypes()
    {
      this.MapVec[(object) ".Type"] = (object) "Foo";
      this.MapVec[(object) "."] = (object) "Bar";
      this.MapVec[(object) ".."] = (object) "Bing";
      this.MapVec[(object) ""] = (object) "Bingo";
      this.NEEOR[(object) ".Type"] = (object) "Foot";
      this.NEEOR[(object) "."] = (object) "Bar";
      this.NEEOR[(object) ".."] = (object) "Bing";
      this.NEEOR[(object) ""] = (object) "Bingo";
      this.Ev = new EventHandler(this.OnEvent);
      this.Evto = new HasManyTypes.Evt((object) this);
      this.Ev2 = new EventHandler(this.Evto.OnEvent);
      this.Ev3 = new EventHandler(new HasManyTypes.Evt((object) this).OnEvent);
      this.Ev = new EventHandler(this.OnEvent);
      this.Evs = new EventHandler[5];
      for (int index = 0; index < 5; ++index)
        this.Evs[index] = new EventHandler(this.OnEvent);
      this.MoreEvs = new ArrayList();
      for (int index = 0; index < 5; ++index)
        this.MoreEvs.Add((object) new EventHandler(this.OnEvent));
      this.l.Add((object) this);
      this.l.Add((object) this.l);
      this.l.Add((object) this.h);
      this.h[(object) this.l] = (object) this;
      this.h[(object) this.h] = (object) this.l;
      this.h[(object) this] = (object) this.h;
      this.Stuff = new byte[16];
      for (int index = 0; index < 16; ++index)
        this.Stuff[index] = (byte) index;
    }

    public void OnEvent(object sender, EventArgs e)
    {
    }

    [Serializable]
    public class Evt
    {
      private object Who;

      public Evt(object who) => this.Who = who;

      public void OnEvent(object sender, EventArgs e)
      {
      }
    }
  }
}
