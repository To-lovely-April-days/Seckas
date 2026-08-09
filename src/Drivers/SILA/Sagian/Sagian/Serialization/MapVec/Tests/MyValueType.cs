 
using System;
using System.CodeDom;
using System.Collections;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal struct MyValueType
  {
    public int x;
    public float y;
    public double z;
    public string s;
    public char c;
    public byte[] Stuff;
    public object[] objs;
    public int[] Ints;
    public MyValueType2 mv2;
    public MyValueType3 mv3;
    public MyValueType4 mv4;
    public EventHandler[] Evs;
    public ArrayList MoreEvs;

    public MyValueType(int val)
      : this()
    {
      this.Stuff = new byte[16];
      for (int index = 0; index < 16; ++index)
        this.Stuff[index] = (byte) index;
      this.Evs = new EventHandler[5];
      for (int index = 0; index < 5; ++index)
        this.Evs[index] = new EventHandler(MyValueType.OnVTEvent);
      this.MoreEvs = new ArrayList();
      for (int index = 0; index < 5; ++index)
        this.MoreEvs.Add((object) new EventHandler(MyValueType.OnVTEvent));
      this.x = val;
      this.y = 2.2f;
      this.z = 3.3;
      this.s = "foo";
      this.c = 'c';
      this.objs = new object[3]
      {
        (object) 1,
        (object) "a",
        (object) new CodeCastExpression()
      };
      this.Ints = new int[4]{ 1, 2, 3, 4 };
      this.mv2 = new MyValueType2(12);
      this.mv3 = new MyValueType3(13);
      this.mv4.x = 14;
    }

    public static void OnVTEvent(object sender, EventArgs e)
    {
    }
  }
}
