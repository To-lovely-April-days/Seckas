// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.AliasAttribute
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
  public class AliasAttribute : Attribute
  {
    private string _Alias;

    public string Alias => this._Alias;

    public AliasAttribute(string alias) => this._Alias = alias;
  }
}
