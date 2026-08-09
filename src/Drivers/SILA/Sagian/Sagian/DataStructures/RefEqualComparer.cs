 
using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.DataStructures
{
  [Tested(true)]
  [Owner("Jason Parkhurst")]
  [Serializable]
  public class RefEqualComparer : IComparer
  {
    public int Compare(object x, object y) => !object.ReferenceEquals(x, y) ? 1 : 0;

    private class Tests : TestSet
    {
      public void Test()
      {
        TestSet.Assert(new RefEqualComparer().Compare((object) "ab", (object) ("a" + "b")) != 0);
        TestSet.Assert(new RefEqualComparer().Compare((object) this, (object) this) == 0);
      }
    }
  }
}
