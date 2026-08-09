
// Type: Sagian.Controls.Testing.TestingErrorCollection




using Sagian.TestingFramework;
using System.Collections;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class TestingErrorCollection : CollectionBase
  {
    public TestingErrorCollection()
    {
    }

    public TestingErrorCollection(params TestingError[] args) => this.AddRange(args);

    public TestingError this[int index]
    {
      get => (TestingError) this.List[index];
      set => this.List[index] = (object) value;
    }

    public int Add(TestingError error) => this.List.Add((object) error);

    public void Remove(TestingError error) => this.List.Remove((object) error);

    public void AddRange(params TestingError[] args)
    {
      foreach (TestingError error in args)
        this.Add(error);
    }
  }
}
