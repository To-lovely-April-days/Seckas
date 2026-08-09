 
using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Collections
{
  [Owner("Chris Frolik")]
  [Tested(true)]
  [Serializable]
  public class Set : ICollection, IEnumerable
  {
    private Hashtable Items = new Hashtable();

    public Set()
    {
    }

    public Set(params object[] items) => this.AddRange((ICollection) items);

    public void AddRange(ICollection items)
    {
      foreach (object obj in (IEnumerable) items)
        this.Add(obj);
    }

    public virtual void Add(object obj) => this.Items[obj] = (object) null;

    public virtual bool Contains(object obj) => this.Items.ContainsKey(obj);

    public virtual void Remove(object obj) => this.Items.Remove(obj);

    public void Clear() => this.Items.Clear();

    public static Set Union(Set s1, Set s2) => Set.Union(s1, s2, new Set());

    public static Set Union(Set s1, Set s2, Set output)
    {
      foreach (object obj in s1)
        output.Add(obj);
      foreach (object obj in s2)
        output.Add(obj);
      return output;
    }

    public static Set Intersection(Set s1, Set s2) => Set.Intersection(s1, s2, new Set());

    public static Set Intersection(Set s1, Set s2, Set output)
    {
      Set set1;
      Set set2;
      if (s1.Count > s2.Count)
      {
        set1 = s1;
        set2 = s2;
      }
      else
      {
        set1 = s2;
        set2 = s1;
      }
      foreach (object obj in set2)
      {
        if (set1.Contains(obj))
          output.Add(obj);
      }
      return output;
    }

    public Set Subtract(Set s1) => this.Subtract(s1, new Set());

    public Set Subtract(Set s1, Set output)
    {
      foreach (object obj in this)
      {
        if (!s1.Contains(obj))
          output.Add(obj);
      }
      return output;
    }

    public bool IsSynchronized => this.Items.Keys.IsSynchronized;

    public int Count => this.Items.Count;

    public void CopyTo(Array array, int index)
    {
      foreach (object key in (IEnumerable) this.Items.Keys)
        array.SetValue(key, index++);
    }

    public object SyncRoot => this.Items.Keys.SyncRoot;

    public IEnumerator GetEnumerator() => this.Items.Keys.GetEnumerator();

    private class Tester : TestSet
    {
      public void BasicTests()
      {
        Set c = new Set();
        c.Add((object) 1);
        c.Add((object) 2);
        c.Add((object) 3);
        TestSet.Assert(c.Count == 3);
        TestSet.Assert(c.Contains((object) 1));
        TestSet.Assert(c.Contains((object) 2));
        TestSet.Assert(c.Contains((object) 3));
        TestSet.Assert(!c.Contains((object) 4));
        ArrayList arrayList = new ArrayList((ICollection) c);
        TestSet.Assert(arrayList.Count == 3);
        TestSet.Assert(arrayList.Contains((object) 1));
        TestSet.Assert(arrayList.Contains((object) 2));
        TestSet.Assert(arrayList.Contains((object) 3));
        c.Remove((object) 3);
        c.Add((object) 1);
        TestSet.Assert(c.Count == 2);
        TestSet.Assert(c.Contains((object) 1));
        TestSet.Assert(c.Contains((object) 2));
        TestSet.Assert(!c.Contains((object) 3));
        c.Clear();
        TestSet.Assert(c.Count == 0);
      }

      public void UnionTest()
      {
        Set set = Set.Union(new Set(new object[3]
        {
          (object) 1,
          (object) 2,
          (object) 3
        }), new Set(new object[3]
        {
          (object) 2,
          (object) 3,
          (object) 4
        }));
        TestSet.Assert(set.Count == 4);
        TestSet.Assert(set.Contains((object) 1));
        TestSet.Assert(set.Contains((object) 2));
        TestSet.Assert(set.Contains((object) 3));
        TestSet.Assert(set.Contains((object) 4));
      }

      public void IntersectionTest()
      {
        Set set = Set.Intersection(new Set(new object[3]
        {
          (object) 1,
          (object) 2,
          (object) 3
        }), new Set(new object[3]
        {
          (object) 2,
          (object) 3,
          (object) 4
        }));
        TestSet.Assert(set.Count == 2);
        TestSet.Assert(!set.Contains((object) 1));
        TestSet.Assert(set.Contains((object) 2));
        TestSet.Assert(set.Contains((object) 3));
        TestSet.Assert(!set.Contains((object) 4));
      }
    }
  }
}
