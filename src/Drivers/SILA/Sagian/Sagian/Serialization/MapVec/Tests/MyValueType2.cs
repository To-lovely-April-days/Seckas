 
using System;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal struct MyValueType2
  {
    public int x;
    public MyValueType3 mv3_1;
    public MyValueType3 mv3_2;
    public MyValueType3 mv3_3;

    public MyValueType2(int v)
    {
      this.x = v;
      this.mv3_1 = new MyValueType3(31);
      this.mv3_2 = new MyValueType3(32);
      this.mv3_3 = new MyValueType3(33);
    }
  }
}
