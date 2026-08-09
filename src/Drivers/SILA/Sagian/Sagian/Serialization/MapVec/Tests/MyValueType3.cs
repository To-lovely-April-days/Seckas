 
using System;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal struct MyValueType3
  {
    public int x;
    public MyValueType4 mv4;

    public MyValueType3(int v)
      : this()
    {
      this.x = v;
      this.mv4.x = 14;
    }
  }
}
