// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.DefaultingBaseAttribute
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
  public class DefaultingBaseAttribute : Attribute
  {
    private bool _SkipDuringInitializeFields = false;

    public bool SkipDuringInitializeFields
    {
      get => this._SkipDuringInitializeFields;
      set => this._SkipDuringInitializeFields = value;
    }

    public void SetField(
      object theObject,
      FieldInfo field,
      IDictionary<string, object> serializedInfo)
    {
      object defaultValue = this.GetDefaultValue(theObject, field, serializedInfo);
      if (defaultValue == null && field.FieldType.IsValueType)
        return;
      VersionableObjectSupport.SetFieldValue(theObject, field, defaultValue);
    }

    public virtual object GetDefaultValue(
      object theObject,
      FieldInfo field,
      IDictionary<string, object> serializedInfo)
    {
      return (object) null;
    }
  }
}
