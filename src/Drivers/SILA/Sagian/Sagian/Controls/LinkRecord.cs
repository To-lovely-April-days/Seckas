
// Type: Sagian.Controls.LinkRecord




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Jason Parkhurst")]
  public class LinkRecord
  {
    public int Hash;
    public int StartingPosition;
    public Delegate SimpleFunction;
    public object[] args;
    public object xtraInfo;

    public LinkRecord(int h, int sp, Delegate sf, object[] a, object xI)
    {
      this.Hash = h;
      this.StartingPosition = sp;
      this.SimpleFunction = sf;
      this.args = a;
      this.xtraInfo = xI;
    }
  }
}
