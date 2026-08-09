// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.SingleValueReadOnlyEventArgs`1
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;

namespace Sagian.Stable
{
  public class SingleValueReadOnlyEventArgs<T> : EventArgs
  {
    private T _Value;

    public T Value => this._Value;

    public SingleValueReadOnlyEventArgs(T value) => this._Value = value;
  }
}
