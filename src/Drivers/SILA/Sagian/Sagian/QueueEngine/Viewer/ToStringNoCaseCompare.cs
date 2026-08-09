 
using System.Collections;

namespace Sagian.QueueEngine.Viewer
{
  internal class ToStringNoCaseCompare : IComparer
  {
    public int Compare(object x, object y) => string.Compare(x.ToString(), y.ToString(), true);
  }
}
