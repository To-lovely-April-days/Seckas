
// Type: Sagian.Controls.NodeComparer




using Sagian.TestingFramework;
using System.Collections;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NodeComparer : IComparer
  {
    public int Compare(object l, object r) => string.Compare((l as Node).Text, (r as Node).Text, true);
  }
}
