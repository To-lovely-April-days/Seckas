// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.ReadOnlyAttribute
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
  public class ReadOnlyAttribute : DefaultToAttribute
  {
    public ReadOnlyAttribute(object theValue)
      : base(theValue)
    {
    }

    public ReadOnlyAttribute()
      : base((object) null)
    {
    }
  }
}
