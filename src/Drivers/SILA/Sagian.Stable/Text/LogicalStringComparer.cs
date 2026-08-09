// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Text.LogicalStringComparer
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System.Collections;

namespace Sagian.Stable.Text
{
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
      string c2;
      int num;
      do
      {
        string c1 = LogicalStringComparer.ReadNextChunk(s1, ref i1);
        c2 = LogicalStringComparer.ReadNextChunk(s2, ref i2);
        if (c1 != null)
        {
          if (c2 != null)
            num = LogicalStringComparer.CompareChunk(c1, c2, ignoreCase);
          else
            goto label_3;
        }
        else
          goto label_1;
      }
      while (num == 0);
      goto label_5;
label_1:
      return c2 == null ? string.Compare(s1, s2, ignoreCase) : -1;
label_3:
      return 1;
label_5:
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
  }
}
