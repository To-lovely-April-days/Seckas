 
using Sagian.TestingFramework;
using System.Collections;

namespace Sagian.DataStructures
{
  [Owner("Jason Parkhurst")]
  [Tested(true)]
  public sealed class SortingHelp
  {
    private SortingHelp()
    {
    }

    public static ArrayList Sort(ArrayList a, IComparer c)
    {
      if (c == null)
        a.Sort();
      else
        a.Sort(c);
      return a;
    }

    private class Tests : TestSet
    {
      public void Test()
      {
        ArrayList arrayList = SortingHelp.Sort(new ArrayList((ICollection) new string[3]
        {
          "G",
          "b",
          "A"
        }), (IComparer) CaseInsensitiveComparer.DefaultInvariant);
        TestSet.Assert((string) arrayList[0] == "A");
        TestSet.Assert((string) arrayList[1] == "b");
        TestSet.Assert((string) arrayList[2] == "G");
      }
    }
  }
}
