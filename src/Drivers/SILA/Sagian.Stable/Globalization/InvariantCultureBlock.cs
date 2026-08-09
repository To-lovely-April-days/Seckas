// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Globalization.InvariantCultureBlock
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;
using System.Globalization;
using System.Threading;

namespace Sagian.Stable.Globalization
{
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
  }
}
