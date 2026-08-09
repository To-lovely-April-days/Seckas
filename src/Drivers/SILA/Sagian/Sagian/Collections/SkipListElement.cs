  
using Sagian.TestingFramework;

namespace Sagian.Collections
{
  [Owner("Chris Frolik")]
  public class SkipListElement
  {
    protected internal int Level;
    protected internal object Value;
    protected internal object Key;
    protected internal SkipListElement[] Forward;
    protected internal bool IsHeaderElement = false;
    protected internal bool IsNullElement = false;

    public SkipListElement(int level, object key, object value)
    {
      this.Level = level;
      this.Key = key;
      this.Value = value;
      this.Forward = new SkipListElement[level + 1];
    }

    public static SkipListElement GetHeaderElement(int maxLevel) => new SkipListElement(maxLevel, (object) null, (object) null)
    {
      IsHeaderElement = true
    };

    public static SkipListElement GetNullElement(int maxLevel) => new SkipListElement(maxLevel, (object) null, (object) null)
    {
      IsNullElement = true
    };

    public SkipListElement Next() => this.Forward[0];
  }
}
