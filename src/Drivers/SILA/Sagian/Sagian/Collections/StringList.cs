 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;

namespace Sagian.Collections
{
  [Tested(true)]
  [Owner("Chris Frolik")]
  [Serializable]
  public class StringList : StringCollection
  {
    public StringList()
    {
    }

    public StringList(StringCollection list)
    {
      foreach (string s in list)
        this.Add(s);
    }

    public StringList(params string[] list)
    {
      foreach (string s in list)
        this.Add(s);
    }

    public void Add(string s) => base.Add(s);

    public void AddRange(StringList add)
    {
      foreach (string s in (StringCollection) add)
        this.Add(s);
    }

    public void Sort() => ArrayList.Adapter((IList) this).Sort();

    public void Sort(IComparer comparer) => ArrayList.Adapter((IList) this).Sort(comparer);

    public void Sort(int index, int count, IComparer comparer) => ArrayList.Adapter((IList) this).Sort(index, count, comparer);

    public bool ContainsCIS(string s) => this.IndexOfCIS(s) >= 0;

    public int IndexOfCIS(string s)
    {
      for (int index = 0; index < this.Count; ++index)
      {
        if (string.Compare(this[index], s, true) == 0)
          return index;
      }
      return -1;
    }

    public void RemoveCIS(string s)
    {
      int index = this.IndexOfCIS(s);
      if (index < 0)
        return;
      this.RemoveAt(index);
    }

    public string[] ToStringArray()
    {
      string[] stringArray = new string[this.Count];
      for (int index = 0; index < this.Count; ++index)
        stringArray[index] = this[index];
      return stringArray;
    }

    public static StringList FromCollection(ICollection c)
    {
      StringList stringList = new StringList();
      foreach (object obj in (IEnumerable) c)
      {
        if (obj == null)
          throw new ArgumentNullException();
        stringList.Add(obj.ToString());
      }
      return stringList;
    }

    public static StringList FromCollection(ICollection c, string defaultValue)
    {
      StringList stringList = new StringList();
      foreach (object obj in (IEnumerable) c)
      {
        if (obj == null)
          stringList.Add(defaultValue);
        else
          stringList.Add(obj.ToString());
      }
      return stringList;
    }

    private class Tester : TestSet
    {
      public void RunTest1()
      {
        StringList stringList = new StringList(new string[4]
        {
          "foo",
          "FOO",
          "bar",
          "BAR"
        });
        TestSet.Assert(stringList.ContainsCIS("FoO"));
        TestSet.Assert(stringList.ContainsCIS("foo"));
        TestSet.Assert(stringList.IndexOfCIS("foo") == 0);
        TestSet.Assert(stringList.IndexOfCIS("FoO") == 0);
        TestSet.Assert(stringList.IndexOfCIS("FoOo") == -1);
      }
    }
  }
}
