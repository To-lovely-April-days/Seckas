// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.LazyFields.CustomCreateLazyField`1
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;

namespace Sagian.Stable.LazyFields
{
  [Owner("Jason Parkhurst")]
  public struct CustomCreateLazyField<T> where T : class
  {
    private T _Value;

    public T GetValue(Thunk<T> create)
    {
      if ((object) this._Value == null)
        this._Value = create();
      return this._Value;
    }

    public T GetValue<TPassThough>(TPassThough arg, Converter<TPassThough, T> create)
    {
      if ((object) this._Value == null)
        this._Value = create(arg);
      return this._Value;
    }
  }
}
