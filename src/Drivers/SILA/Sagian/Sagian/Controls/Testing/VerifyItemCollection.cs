
// Type: Sagian.Controls.Testing.VerifyItemCollection




using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class VerifyItemCollection : CollectionBase
  {
    public VerifyItem this[int index]
    {
      get => (VerifyItem) this.List[index];
      set => this.List[index] = (object) value;
    }

    public int Add(VerifyItem item) => this.List.Add((object) item);

    public void Remove(VerifyItem item) => this.List.Remove((object) item);
  }
}
