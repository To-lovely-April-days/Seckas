 

using Sagian.TestingFramework;
using System;
using System.Globalization;
using System.Threading;

namespace Sagian.Serialization
{
  [Owner("Chris Frolik")]
  [Tested(true)]
  public struct InvariantCultureBlock : IDisposable
  {
    private CultureInfo PreviousCulture;

    private InvariantCultureBlock(CultureInfo previousCulture)
    {
      this.PreviousCulture = previousCulture;
      Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
    }

    public static InvariantCultureBlock Create() => new InvariantCultureBlock(Thread.CurrentThread.CurrentCulture);

    void IDisposable.Dispose() => Thread.CurrentThread.CurrentCulture = this.PreviousCulture;

    private class Tester : TestSet
    {
      public void Run()
      {
        CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
        using (InvariantCultureBlock.Create())
          TestSet.Assert(Thread.CurrentThread.CurrentCulture == CultureInfo.InvariantCulture);
        TestSet.Assert(Thread.CurrentThread.CurrentCulture == currentCulture);
      }
    }
  }
}
