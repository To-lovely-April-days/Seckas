// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.DefaultToAttribute
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Sagian.Stable.Serialization
{
  [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
  [Owner("Jason Parkhurst")]
  public class DefaultToAttribute : DefaultingBaseAttribute
  {
    internal object Value;
    public bool WriteOnlyIfNotDefault;

    public DefaultToAttribute(object theValue) => this.Value = theValue;

    public DefaultToAttribute() => this.Value = (object) null;

    public override object GetDefaultValue(
      object theObject,
      FieldInfo field,
      IDictionary<string, object> serializedInfo)
    {
      return this.Value;
    }
  }
}
