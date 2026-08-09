 
using System;
using System.CodeDom;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal struct MyValueType
  {
    public int x;
    public float y;
    public double z;
    public string s;
    public char c;
    public object[] objs;
    public int[] Ints;
    public MyValueType2 mv2;
    public MyValueType3 mv3;
    public MyValueType4 mv4;

    public int oop
    {
      get => throw new Exception("Blat!");
      set => throw new Exception("Phooey");
    }

    public MyValueType(int val)
      : this()
    {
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
  }
}
