 
using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Collections
{
  [Owner("Chris Frolik")]
  [Tested(true)]
  [Serializable]
  public class CaseInsensitiveStringSet : Set
  {
    public CaseInsensitiveStringSet()
    {
    }

    public CaseInsensitiveStringSet(params string[] items) => this.AddRange((ICollection) items);

    public override void Add(object obj) => this.Add(obj.ToString());

    public override void Remove(object obj) => this.Remove(obj.ToString());

    public override bool Contains(object obj) => this.Contains(obj.ToString());

    public void Add(string s) => base.Add((object) s.ToLower());

    public void Remove(string s) => base.Remove((object) s.ToLower());

    public bool Contains(string s) => base.Contains((object) s.ToLower());

    private new class Tester : TestSet
    {
      public void RunTest1()
      {
        CaseInsensitiveStringSet insensitiveStringSet = new CaseInsensitiveStringSet(new string[4]
        {
          "foo",
          "FOO",
          "bar",
          "bAr"
        });
        TestSet.Assert(insensitiveStringSet.Count == 2);
        TestSet.Assert(insensitiveStringSet.Contains("foo"));
        TestSet.Assert(insensitiveStringSet.Contains("Foo"));
        TestSet.Assert(insensitiveStringSet.Contains("fOO"));
        TestSet.Assert(insensitiveStringSet.Contains("FOO"));
        TestSet.Assert(!insensitiveStringSet.Contains("f00"));
        insensitiveStringSet.Remove("fOo");
        TestSet.Assert(insensitiveStringSet.Count == 1);
      }
    }
  }
}
