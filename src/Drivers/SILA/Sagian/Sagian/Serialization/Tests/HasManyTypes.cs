 
using System;
using System.CodeDom;
using System.Collections;
using System.Drawing;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class HasManyTypes : BaseThingy
  {
    public Font MyFont = new Font("Arial", 2.9f, FontStyle.Italic, GraphicsUnit.Point);
    public MyEnum1 en1 = MyEnum1.b;
    public MyEnum2 en2 = MyEnum2.b;
    public int x = 1;
    public float y = 2.2f;
    public double z = 3.3;
    public string s = "foo";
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
    public EventHandler Evt;

    public HasManyTypes()
    {
      this.Evt = new EventHandler(new HasManyTypes.EventThing().OnEvent);
      this.l.Add((object) this);
      this.l.Add((object) this.l);
      this.l.Add((object) this.h);
      this.h[(object) this.l] = (object) this;
      this.h[(object) this.h] = (object) this.l;
      this.h[(object) this] = (object) this.h;
      this.h[(object) nameof (x)] = (object) DateTime.Now;
    }

    [Serializable]
    public class EventThing
    {
      public void OnEvent(object sender, EventArgs e)
      {
      }
    }
  }
}
