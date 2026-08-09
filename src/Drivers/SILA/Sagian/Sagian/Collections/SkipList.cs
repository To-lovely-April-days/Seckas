 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Globalization;

namespace Sagian.Collections
{
  [Owner("Chris Frolik")]
  public class SkipList
  {
    public const double OptimumProbability = 0.25;
    private Random Random = new Random();
    private int Level = 0;
    private double Propability = 0.25;
    private int MaxLevel;
    private SkipListElement Header;
    private IComparer _ElementKeyComparer = (IComparer) new Comparer(CultureInfo.CurrentCulture);

    public IComparer ElementKeyComparer
    {
      get => this._ElementKeyComparer;
      set => this._ElementKeyComparer = value;
    }

    public SkipList(int maxNodes)
      : this(0.25, (int) Math.Ceiling(Math.Log((double) maxNodes) / Math.Log(4.0)) - 1)
    {
    }

    public SkipList(double probability, int maxLevel)
    {
      this.Level = 0;
      this.Propability = probability;
      this.MaxLevel = maxLevel;
      this.Header = SkipListElement.GetHeaderElement(this.MaxLevel);
      SkipListElement nullElement = SkipListElement.GetNullElement(this.MaxLevel);
      for (int index = 0; index <= this.MaxLevel; ++index)
        this.Header.Forward[index] = nullElement;
    }

    public object this[object key] => this.Find(key)?.Value;

    public bool Contains(object key) => this.Find(key) != null;

    protected int GenerateRandomLevel()
    {
      int randomLevel = 0;
      while (randomLevel < this.MaxLevel && this.Random.NextDouble() < this.Propability)
        ++randomLevel;
      return randomLevel;
    }

    protected int Compare(SkipListElement elem, object key)
    {
      if (elem.IsHeaderElement)
        return -1;
      return elem.IsNullElement ? 1 : this.ElementKeyComparer.Compare(elem.Key, key);
    }

    public void Insert(object key, object value)
    {
      SkipListElement[] skipListElementArray = new SkipListElement[this.MaxLevel + 1];
      SkipListElement header = this.Header;
      for (int level = this.Level; level >= 0; --level)
      {
        while (this.Compare(header.Forward[level], key) < 0)
          header = header.Forward[level];
        skipListElementArray[level] = header;
      }
      SkipListElement elem = header.Forward[0];
      if (this.Compare(elem, key) == 0)
      {
        elem.Value = value;
      }
      else
      {
        int randomLevel = this.GenerateRandomLevel();
        if (randomLevel > this.Level)
        {
          for (int index = this.Level + 1; index <= randomLevel; ++index)
            skipListElementArray[index] = this.Header;
          this.Level = randomLevel;
        }
        SkipListElement skipListElement = new SkipListElement(randomLevel, key, value);
        for (int index = 0; index <= randomLevel; ++index)
        {
          skipListElement.Forward[index] = skipListElementArray[index].Forward[index];
          skipListElementArray[index].Forward[index] = skipListElement;
        }
      }
    }

    public SkipListElement FindFirst(object key)
    {
      SkipListElement skipListElement = this.Header;
      for (int level = this.Level; level >= 0; --level)
      {
        for (SkipListElement elem = skipListElement.Forward[level]; this.Compare(elem, key) < 0; elem = skipListElement.Forward[level])
          skipListElement = elem;
      }
      return skipListElement.Forward[0];
    }

    public SkipListElement Find(object key)
    {
      SkipListElement first = this.FindFirst(key);
      return this.Compare(first, key) == 0 ? first : (SkipListElement) null;
    }

    public bool Remove(object key)
    {
      SkipListElement[] skipListElementArray = new SkipListElement[this.MaxLevel + 1];
      SkipListElement skipListElement = this.Header;
      for (int level = this.Level; level >= 0; --level)
      {
        for (SkipListElement elem = skipListElement.Forward[level]; this.Compare(elem, key) < 0; elem = skipListElement.Forward[level])
          skipListElement = elem;
        skipListElementArray[level] = skipListElement;
      }
      SkipListElement elem1 = skipListElement.Forward[0];
      if (this.Compare(elem1, key) != 0)
        return false;
      for (int index = 0; index <= this.Level; ++index)
      {
        if (skipListElementArray[index].Forward[index] == elem1)
          skipListElementArray[index].Forward[index] = elem1.Forward[index];
      }
      while (this.Level > 0 && this.Header.Forward[this.Level].IsNullElement)
        --this.Level;
      return true;
    }

    [Owner("Chris Frolik")]
    private class SkipListTester : TestSet
    {
      private static SkipList ConstructList()
      {
        SkipList skipList = new SkipList(100);
        skipList.Insert((object) 2, (object) "Two");
        skipList.Insert((object) 3, (object) "Three");
        skipList.Insert((object) 0, (object) "Zero");
        skipList.Insert((object) 7, (object) "Seven");
        skipList.Insert((object) 5, (object) "Five");
        skipList.Insert((object) 1, (object) "One");
        skipList.Insert((object) 6, (object) "Six");
        skipList.Insert((object) 9, (object) "Nine");
        skipList.Insert((object) 8, (object) "Eight");
        skipList.Insert((object) 4, (object) "Four");
        return skipList;
      }

      public void Test1()
      {
        SkipList skipList = SkipList.SkipListTester.ConstructList();
        TestSet.Assert(skipList[(object) 0].Equals((object) "Zero"));
        TestSet.Assert(skipList[(object) 1].Equals((object) "One"));
        TestSet.Assert(skipList[(object) 2].Equals((object) "Two"));
        TestSet.Assert(skipList[(object) 3].Equals((object) "Three"));
        TestSet.Assert(skipList[(object) 4].Equals((object) "Four"));
        TestSet.Assert(skipList[(object) 5].Equals((object) "Five"));
        TestSet.Assert(skipList[(object) 6].Equals((object) "Six"));
        TestSet.Assert(skipList[(object) 7].Equals((object) "Seven"));
        TestSet.Assert(skipList[(object) 8].Equals((object) "Eight"));
        TestSet.Assert(skipList[(object) 9].Equals((object) "Nine"));
        TestSet.Assert(skipList[(object) 10] == null);
        skipList.Remove((object) 6);
        skipList.Insert((object) 10, (object) "Ten");
        TestSet.Assert(skipList[(object) 0].Equals((object) "Zero"));
        TestSet.Assert(skipList[(object) 1].Equals((object) "One"));
        TestSet.Assert(skipList[(object) 2].Equals((object) "Two"));
        TestSet.Assert(skipList[(object) 3].Equals((object) "Three"));
        TestSet.Assert(skipList[(object) 4].Equals((object) "Four"));
        TestSet.Assert(skipList[(object) 5].Equals((object) "Five"));
        TestSet.Assert(skipList[(object) 6] == null);
        TestSet.Assert(skipList[(object) 7].Equals((object) "Seven"));
        TestSet.Assert(skipList[(object) 8].Equals((object) "Eight"));
        TestSet.Assert(skipList[(object) 9].Equals((object) "Nine"));
        TestSet.Assert(skipList[(object) 10].Equals((object) "Ten"));
      }
    }
  }
}
