// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.SingleValueCancelEventArgs`1
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

namespace Sagian.Stable
{
  public class SingleValueCancelEventArgs<T> : SingleValueEventArgs<T>
  {
    private bool _Cancel = false;

    public bool Cancel
    {
      get => this._Cancel;
      set => this._Cancel = value;
    }

    public SingleValueCancelEventArgs()
    {
    }

    public SingleValueCancelEventArgs(T value)
      : base(value)
    {
    }
  }
}
