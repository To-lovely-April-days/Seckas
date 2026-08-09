
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Sagian.Text
{
  [Owner("Jason Parkhurst")]
  public class StringUtils
  {
    private const NumberStyles NUMBER_STYLE = NumberStyles.Float | NumberStyles.AllowThousands;

    private StringUtils()
    {
    }

    public static bool IsValidNumber(string s, NumberStyles style)
    {
      double result;
      return double.TryParse(s, style, (IFormatProvider) null, out result) && !double.IsInfinity(result) && !double.IsNaN(result);
    }

    public static bool IsValidNumber(string s) => StringUtils.IsValidNumber(s, NumberStyles.Float | NumberStyles.AllowThousands);

    public static double ParseNumber(string s)
    {
      double result;
      return !double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, (IFormatProvider) NumberFormatInfo.CurrentInfo, out result) || double.IsInfinity(result) || double.IsNaN(result) ? 0.0 : result;
    }

    public static string ListOfStringsToEnglishList(IList items) => StringUtils.ListOfStringsToDelimitedList(items, 0, items.Count, ", ", " and ");

    public static string ListOfStringsToEnglishList(
      IList items,
      string delimiter,
      string lastDelimiter)
    {
      return StringUtils.ListOfStringsToDelimitedList(items, 0, items.Count, delimiter, lastDelimiter);
    }

    public static void AssertListsMatch(IList listOne, IList listTwo)
    {
      StringCollection items1 = new StringCollection();
      foreach (string str in (IEnumerable) listOne)
        items1.Add(str);
      StringCollection items2 = new StringCollection();
      foreach (string str in (IEnumerable) listTwo)
      {
        if (!items1.Contains(str))
          items2.Add(str);
        items1.Remove(str);
      }
      if (items2.Count > 0)
        throw new Exception("listTwo contains some items that listOne does not: " + StringUtils.ListOfStringsToEnglishList((IList) items2));
      if (items1.Count > 0)
        throw new Exception("listOne contains some items that listTwo does not: " + StringUtils.ListOfStringsToEnglishList((IList) items1));
    }

    public static int CompareLogicalStrings(string s1, string s2) => LogicalStringComparer.DoCompare(s1, s2);

    public static string ArrayListToDelimitedList(ArrayList items, string delimiter) => StringUtils.ListOfStringsToDelimitedList((IList) items, delimiter);

    public static string ListOfStringsToDelimitedList(IList items, string delimiter) => StringUtils.ListOfStringsToDelimitedList(items, 0, items.Count, delimiter, delimiter);

    public static string ListOfStringsToDelimitedList(IList items, int start, string delimiter) => StringUtils.ListOfStringsToDelimitedList(items, start, items.Count - start, delimiter, delimiter);

    public static string ListOfStringsToDelimitedList(
      IList items,
      int start,
      int count,
      string delimiter)
    {
      return StringUtils.ListOfStringsToDelimitedList(items, start, count, delimiter, delimiter);
    }

    public static string ListOfStringsToDelimitedList(
      IList items,
      int start,
      int count,
      string delimiter,
      string lastDelimiter)
    {
      if (start < 0)
        throw new ArgumentException("Start must be positive", nameof (start));
      if (count <= 0)
        return "";
      if (items.Count <= start)
        throw new ArgumentException("Start is higher than list size", nameof (start));
      if (items.Count < start + count)
        throw new ArgumentException("Start plus count is higher than list size", nameof (count));
      if (count == 1)
        return items[start].ToString();
      StringBuilder stringBuilder = new StringBuilder(items[start].ToString());
      int index;
      for (index = start + 1; index < start + count - 1; ++index)
        stringBuilder.Append(delimiter).Append(items[index].ToString());
      stringBuilder.Append(lastDelimiter).Append(items[index].ToString());
      return stringBuilder.ToString();
    }

    public static string VBQuote(string s)
    {
      StringBuilder stringBuilder = (StringBuilder) null;
      StringUtils.QuoteState quoteState = StringUtils.QuoteState.Start;
      for (int index = 0; index < s.Length; ++index)
      {
        char ch = s[index];
        if (ch == '"')
        {
          switch (quoteState)
          {
            case StringUtils.QuoteState.Start:
              stringBuilder = new StringBuilder("\"\"\"");
              break;
            case StringUtils.QuoteState.Inside:
              stringBuilder.Append("\"\"");
              break;
            default:
              stringBuilder.Append("&\"\"\"");
              break;
          }
          quoteState = StringUtils.QuoteState.Inside;
        }
        else if (ch >= ' ' && ch <= '\u007F')
        {
          switch (quoteState)
          {
            case StringUtils.QuoteState.Start:
              stringBuilder = new StringBuilder("\"" + (object) ch);
              break;
            case StringUtils.QuoteState.Inside:
              stringBuilder.Append(ch);
              break;
            default:
              stringBuilder.Append("&\"" + (object) ch);
              break;
          }
          quoteState = StringUtils.QuoteState.Inside;
        }
        else
        {
          if (quoteState == StringUtils.QuoteState.Start)
          {
            stringBuilder = new StringBuilder("ChrW(" + (object) (int) ch + ")");
          }
          else
          {
            bool flag = false;
            if (ch == '\r' && index < s.Length - 1 && s[index + 1] == '\n')
            {
              if (quoteState == StringUtils.QuoteState.Inside)
                stringBuilder.Append("\"");
              stringBuilder.Append("&vbCrLf");
              ++index;
              if (index < s.Length - 1)
                stringBuilder.Append(" _\r\n");
              flag = true;
            }
            if (!flag)
            {
              if (quoteState == StringUtils.QuoteState.Inside)
                stringBuilder.Append("\"");
              stringBuilder.Append("&ChrW(" + (object) (int) ch + ")");
            }
          }
          quoteState = StringUtils.QuoteState.Outside;
        }
      }
      switch (quoteState)
      {
        case StringUtils.QuoteState.Start:
          stringBuilder = new StringBuilder("\"\"");
          break;
        case StringUtils.QuoteState.Inside:
          stringBuilder.Append("\"");
          break;
      }
      return stringBuilder.ToString();
    }

    public static string ReplaceCaseInsensitive(string str, string find, string replaceWith)
    {
      find = Regex.Escape(find);
      return Regex.Replace(str, find, replaceWith, RegexOptions.IgnoreCase);
    }

    private enum QuoteState
    {
      Start,
      Inside,
      Outside,
    }

    [TestOwner("JMP")]
    private class StringUtilsTests : TestSet
    {
      public void TestIsValidNumer()
      {
        TestSet.Assert(!StringUtils.IsValidNumber("Nan", NumberStyles.Number));
        TestSet.Assert(!StringUtils.IsValidNumber("Infinity", NumberStyles.Number));
        TestSet.Assert(!StringUtils.IsValidNumber("-Infinity", NumberStyles.Number));
        TestSet.Assert(!StringUtils.IsValidNumber("", NumberStyles.Number));
        TestSet.Assert(StringUtils.IsValidNumber("1", NumberStyles.Number));
        TestSet.Assert(StringUtils.IsValidNumber("1.2", NumberStyles.Number));
        TestSet.Assert(StringUtils.IsValidNumber("1.2E5", NumberStyles.Float));
        TestSet.Assert(StringUtils.IsValidNumber("1", NumberStyles.Integer));
        TestSet.Assert(!StringUtils.IsValidNumber("-", NumberStyles.Integer));
        TestSet.Assert(!StringUtils.IsValidNumber("+", NumberStyles.Integer));
        TestSet.Assert(!StringUtils.IsValidNumber("fog", NumberStyles.Integer));
      }

      public void TestListOfStringsToEnglishList()
      {
        TestSet.Assert(StringUtils.ListOfStringsToEnglishList((IList) new object[0]) == "");
        TestSet.Assert(StringUtils.ListOfStringsToEnglishList((IList) new object[1]
        {
          (object) "Apple"
        }) == "Apple");
        TestSet.Assert(StringUtils.ListOfStringsToEnglishList((IList) new object[2]
        {
          (object) "Apple",
          (object) "Orange"
        }) == "Apple and Orange");
        TestSet.Assert(StringUtils.ListOfStringsToEnglishList((IList) new object[3]
        {
          (object) "Apple",
          (object) "Orange",
          (object) "Grape"
        }) == "Apple, Orange and Grape");
        TestSet.Assert(StringUtils.ListOfStringsToEnglishList((IList) new object[4]
        {
          (object) "Apple",
          (object) "Orange",
          (object) "Grape",
          (object) "Spider"
        }) == "Apple, Orange, Grape and Spider");
        TestSet.Assert(StringUtils.ListOfStringsToEnglishList((IList) new object[0], ", ", " or ") == "");
        TestSet.Assert(StringUtils.ListOfStringsToEnglishList((IList) new object[1]
        {
          (object) "Apple"
        }, ", ", " or ") == "Apple");
        TestSet.Assert(StringUtils.ListOfStringsToEnglishList((IList) new object[2]
        {
          (object) "Apple",
          (object) "Orange"
        }, ", ", " or ") == "Apple or Orange");
        TestSet.Assert(StringUtils.ListOfStringsToEnglishList((IList) new object[3]
        {
          (object) "Apple",
          (object) "Orange",
          (object) "Grape"
        }, ", ", " or ") == "Apple, Orange or Grape");
        TestSet.Assert(StringUtils.ListOfStringsToEnglishList((IList) new object[4]
        {
          (object) "Apple",
          (object) "Orange",
          (object) "Grape",
          (object) "Spider"
        }, ", ", " or ") == "Apple, Orange, Grape or Spider");
      }

      public void TestAssertListsMatchSuccess()
      {
        StringUtils.AssertListsMatch((IList) new object[0], (IList) new object[0]);
        StringUtils.AssertListsMatch((IList) new string[1]
        {
          "a"
        }, (IList) new string[1]{ "a" });
        StringUtils.AssertListsMatch((IList) new string[2]
        {
          "a",
          "b"
        }, (IList) new string[2]{ "a", "b" });
        StringUtils.AssertListsMatch((IList) new string[3]
        {
          "z",
          "a",
          "b"
        }, (IList) new string[3]{ "a", "b", "z" });
        StringUtils.AssertListsMatch((IList) new string[5]
        {
          "z",
          "a",
          "b",
          "z",
          "a"
        }, (IList) new string[5]
        {
          "a",
          "a",
          "b",
          "z",
          "z"
        });
      }

      [TestException("listTwo contains some items that listOne does not: a")]
      public void TestAssertListsMatchFailFirstEmpty() => StringUtils.AssertListsMatch((IList) new object[0], (IList) new string[1]
      {
        "a"
      });

      [TestException("listOne contains some items that listTwo does not: a")]
      public void TestAssertListsMatchFailSecondEmpty() => StringUtils.AssertListsMatch((IList) new string[1]
      {
        "a"
      }, (IList) new object[0]);

      [TestException("listTwo contains some items that listOne does not: Z")]
      public void TestAssertListsMatchFailSeveral() => StringUtils.AssertListsMatch((IList) new string[3]
      {
        "z",
        "z",
        "z"
      }, (IList) new string[1]{ "Z" });

      [TestException("listTwo contains some items that listOne does not: z, z and z", IgnoreCase = false, MatchType = MessageMatchType.Exact)]
      public void TestAssertListsMatchFailSeveral2() => StringUtils.AssertListsMatch((IList) new string[1]
      {
        "Z"
      }, (IList) new string[3]{ "z", "z", "z" });

      [TestException("listOne contains some items that listTwo does not: v", IgnoreCase = false, MatchType = MessageMatchType.Exact)]
      public void TestAssertListsMatchFailSeveral3() => StringUtils.AssertListsMatch((IList) new string[4]
      {
        "z",
        "z",
        "z",
        "v"
      }, (IList) new string[3]{ "z", "z", "z" });

      public void TestListOfStringsToDelimitedList()
      {
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[0], ",") == "");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[1]
        {
          "a"
        }, ",") == "a");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[1]
        {
          ""
        }, ",") == "");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[2]
        {
          "alpha",
          "beta"
        }, " ") == "alpha beta");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, " - ") == "alpha - beta - zetZ");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 0, " - ") == "alpha - beta - zetZ");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 1, " - ") == "beta - zetZ");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 2, " - ") == "zetZ");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 30, " - ") == "");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 0, 3, " - ") == "alpha - beta - zetZ");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 0, 2, " - ") == "alpha - beta");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 0, 1, " - ") == "alpha");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 0, 0, " - ") == "");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 1, 2, " - ") == "beta - zetZ");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 1, 1, " - ") == "beta");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 2, 1, " - ") == "zetZ");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 2, 0, " - ") == "");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 0, 3, " - ", " * ") == "alpha - beta * zetZ");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 0, 2, " - ", " * ") == "alpha * beta");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 0, 1, " - ", " * ") == "alpha");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 0, 0, " - ", " * ") == "");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 1, 2, " - ", " * ") == "beta * zetZ");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 1, 1, " - ", " * ") == "beta");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 2, 1, " - ", " * ") == "zetZ");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new string[3]
        {
          "alpha",
          "beta",
          "zetZ"
        }, 2, 0, " - ", " * ") == "");
        TestSet.Assert(StringUtils.ListOfStringsToDelimitedList((IList) new int[3]
        {
          1,
          2,
          3
        }, 0, 3, ", ", " and ") == "1, 2 and 3");
      }

      [TestException("Start must be positive")]
      public void TestListOfStringsToDelimitedListBadStart() => StringUtils.ListOfStringsToDelimitedList((IList) new object[0], -1, "");

      [TestException("Start is higher than list size")]
      public void TestListOfStringsToDelimitedListBadStart2() => StringUtils.ListOfStringsToDelimitedList((IList) new object[0], 0, 1, "");

      [TestException("Start plus count is higher than list size")]
      public void TestListOfStringsToDelimitedListBadStart3() => StringUtils.ListOfStringsToDelimitedList((IList) new string[1]
      {
        "goo"
      }, 0, 2, "");

      public void TestVBQuote()
      {
        TestSet.Assert(StringUtils.VBQuote("") == "\"\"");
        TestSet.Assert(StringUtils.VBQuote('\u0001'.ToString() + "") == "ChrW(1)");
        TestSet.Assert(StringUtils.VBQuote("\"") == "\"\"\"\"");
        TestSet.Assert(StringUtils.VBQuote("\"\"") == "\"\"\"\"\"\"");
        TestSet.Assert(StringUtils.VBQuote("abc") == "\"abc\"");
        TestSet.Assert(StringUtils.VBQuote("qwertyuiop[]\\asdfghjkl;'zxcvbnm,./`1234567890-=~!@#$%^&*()_+QWERTYUIOP{}|ASDFGHJKL:\"ZXCVBNM<>?") == "\"qwertyuiop[]\\asdfghjkl;'zxcvbnm,./`1234567890-=~!@#$%^&*()_+QWERTYUIOP{}|ASDFGHJKL:\"\"ZXCVBNM<>?\"");
      }

      public void TestReplaceCaseInsensitive()
      {
        TestSet.Assert(StringUtils.ReplaceCaseInsensitive("this IS a string", "is", "foo") == "thfoo foo a string");
        TestSet.Assert(StringUtils.ReplaceCaseInsensitive(".+*.*#\\@foo", ".*", "bar") == ".+*bar#\\@foo");
        TestSet.Assert(StringUtils.ReplaceCaseInsensitive(".+*.*#\\@foo", "\\", "bar") == ".+*.*#bar@foo");
        TestSet.Assert(StringUtils.ReplaceCaseInsensitive(".+*.*#\\@foo", "foo", "bar") == ".+*.*#\\@bar");
        TestSet.Assert(StringUtils.ReplaceCaseInsensitive(".+*.*#\\@foo", ".*", ".+") == ".+*.+#\\@foo");
      }
    }
  }
}
