// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.LazyFields.LazyField`1
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;

namespace Sagian.Stable.LazyFields
{
  [Owner("Jason Parkhurst")]
  public struct LazyField<T> where T : class, new()
  {
    private T _Value;

    public T Value
    {
      get
      {
        if ((object) this._Value == null)
          this._Value = new T();
        return this._Value;
      }
    }

    public bool IsCreated => (object) this._Value != null;
  }
}
