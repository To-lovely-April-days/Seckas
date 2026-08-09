 using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Text
{
  [Owner("Chris Frolik")]
  public class LogicalStringComparer : IComparer
  {
    public virtual int Compare(object x, object y) => LogicalStringComparer.DoCompare(x.ToString(), y.ToString());

    public static int DoCompare(string s1, string s2)
    {
      int num = LogicalStringComparer.DoCompare(s1, s2, true);
      return num != 0 ? num : LogicalStringComparer.DoCompare(s1, s2, false);
    }

    public static int DoCompare(string s1, string s2, bool ignoreCase)
    {
      int i1 = 0;
      int i2 = 0;
      int num;
      do
      {
        string c1 = LogicalStringComparer.ReadNextChunk(s1, ref i1);
        string c2 = LogicalStringComparer.ReadNextChunk(s2, ref i2);
        if (c1 == null)
          return c2 != null ? -1 : string.Compare(s1, s2, ignoreCase);
        if (c2 == null)
          return 1;
        num = LogicalStringComparer.CompareChunk(c1, c2, ignoreCase);
      }
      while (num == 0);
      return num;
    }

    private static bool IsDigit(char c) => '0' <= c && c <= '9';

    private static string ReadNextChunk(string s, ref int i)
    {
      if (s == null || i >= s.Length)
        return (string) null;
      int startIndex = i;
      bool flag = LogicalStringComparer.IsDigit(s[i++]);
      while (i < s.Length && LogicalStringComparer.IsDigit(s[i]) == flag)
        ++i;
      return s.Substring(startIndex, i - startIndex);
    }

    private static int CompareChunk(string c1, string c2, bool ignoreCase)
    {
      if (LogicalStringComparer.IsDigit(c1[0]))
      {
        if (!LogicalStringComparer.IsDigit(c2[0]))
          return -1;
        string strA = LogicalStringComparer.StripLeadingZeros(c1);
        string strB = LogicalStringComparer.StripLeadingZeros(c2);
        int num = strA.Length - strB.Length;
        return num != 0 ? num : string.CompareOrdinal(strA, strB);
      }
      return LogicalStringComparer.IsDigit(c2[0]) ? 1 : string.Compare(c1, c2, ignoreCase);
    }

    private static string StripLeadingZeros(string s)
    {
      if (s[0] != '0')
        return s;
      for (int index = 1; index < s.Length; ++index)
      {
        if (s[index] != '0')
          return s.Substring(index);
      }
      return "";
    }

    [TestOwner("CRF")]
    private class LogicalStringCompareTest : TestSet
    {
      public void Run()
      {
        ArrayList arrayList1 = new ArrayList();
        arrayList1.Add((object) "foo-10-bar");
        arrayList1.Add((object) "foo-3-bar");
        arrayList1.Add((object) "foo");
        arrayList1.Add((object) "foo");
        arrayList1.Add((object) "bar4");
        arrayList1.Add((object) "10");
        arrayList1.Add((object) "10.txt");
        arrayList1.Add((object) "10 .txt");
        arrayList1.Add((object) "10a.txt");
        arrayList1.Add((object) "10 a.txt");
        arrayList1.Add((object) "010a.txt");
        arrayList1.Add((object) "010 .txt");
        arrayList1.Add((object) "010.txt");
        arrayList1.Add((object) "foo10");
        arrayList1.Add((object) "foo3");
        arrayList1.Add((object) "3");
        arrayList1.Add((object) "foo10001");
        arrayList1.Add((object) "foo1000");
        arrayList1.Add((object) "FOO-10-BAR");
        arrayList1.Add((object) "Foo-10-Bar");
        arrayList1.Add((object) "Foo-10-bar");
        arrayList1.Add((object) "foo-10-Bar");
        arrayList1.Add((object) "FOO-3-BAR");
        arrayList1.Add((object) "Foo-3-bar");
        arrayList1.Add((object) "Foo-3-Bar");
        arrayList1.Add((object) "foo-3-Bar");
        arrayList1.Add((object) "3141592653589793238462643383279502884197169399375105820974944592307816406286208998628034825342117067982148086513282306648");
        arrayList1.Add((object) "3141592653589793238462643383279502884197169399375105820974944592307816406286208998628034825342117067982148086513282306647");
        arrayList1.Add((object) "003141592653589793238462643383279502884197169399375105820974944592307816406286208998628034825342117067982148086513282306647");
        ArrayList arrayList2 = new ArrayList();
        arrayList2.Add((object) "3");
        arrayList2.Add((object) "10");
        arrayList2.Add((object) "010 .txt");
        arrayList2.Add((object) "10 .txt");
        arrayList2.Add((object) "10 a.txt");
        arrayList2.Add((object) "010.txt");
        arrayList2.Add((object) "10.txt");
        arrayList2.Add((object) "010a.txt");
        arrayList2.Add((object) "10a.txt");
        arrayList2.Add((object) "003141592653589793238462643383279502884197169399375105820974944592307816406286208998628034825342117067982148086513282306647");
        arrayList2.Add((object) "3141592653589793238462643383279502884197169399375105820974944592307816406286208998628034825342117067982148086513282306647");
        arrayList2.Add((object) "3141592653589793238462643383279502884197169399375105820974944592307816406286208998628034825342117067982148086513282306648");
        arrayList2.Add((object) "bar4");
        arrayList2.Add((object) "foo");
        arrayList2.Add((object) "foo");
        arrayList2.Add((object) "foo3");
        arrayList2.Add((object) "foo10");
        arrayList2.Add((object) "foo1000");
        arrayList2.Add((object) "foo10001");
        arrayList2.Add((object) "foo-3-bar");
        arrayList2.Add((object) "foo-3-Bar");
        arrayList2.Add((object) "Foo-3-bar");
        arrayList2.Add((object) "Foo-3-Bar");
        arrayList2.Add((object) "FOO-3-BAR");
        arrayList2.Add((object) "foo-10-bar");
        arrayList2.Add((object) "foo-10-Bar");
        arrayList2.Add((object) "Foo-10-bar");
        arrayList2.Add((object) "Foo-10-Bar");
        arrayList2.Add((object) "FOO-10-BAR");
        arrayList1.Sort((IComparer) new LogicalStringComparer());
        if (arrayList1.Count != arrayList2.Count)
          throw new Exception("LogicalStringCompareTest: List sizes are not identical after sorting");
        for (int index = 0; index < arrayList1.Count; ++index)
        {
          if (string.Compare((string) arrayList1[index], (string) arrayList2[index], false) != 0)
            throw new Exception(string.Format("LogicalStringCompareTest: Items at index {0} differ", (object) index));
        }
      }
    }
  }
}
