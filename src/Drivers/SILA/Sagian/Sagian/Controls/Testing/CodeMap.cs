
// Type: Sagian.Controls.Testing.CodeMap




using Sagian.TestingFramework;
using System.Collections;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class CodeMap
  {
    private Hashtable Table = new Hashtable();

    public string this[TestPlanStep step]
    {
      get => (string) this.Table[(object) step];
      set => this.Table[(object) step] = (object) value;
    }

    public void Add(TestPlanStep step, string methodName) => this.Table[(object) step] = (object) methodName;

    public bool Contains(TestPlanStep step) => this.Table.ContainsKey((object) step);
  }
}
