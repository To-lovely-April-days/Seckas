// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Reflection.EnumDecorationAttribute
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;

namespace Sagian.Stable.Reflection
{
  [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
  [Owner("Jason Parkhurst")]
  public class EnumDecorationAttribute : Attribute
  {
    private string _Key;
    private object _Value;

    public string Key
    {
      get => this._Key;
      set => this._Key = value;
    }

    public object Value
    {
      get => this._Value;
      set => this._Value = value;
    }

    public EnumDecorationAttribute(string key, object value)
    {
      this.Key = key;
      this.Value = value;
    }
  }
}
