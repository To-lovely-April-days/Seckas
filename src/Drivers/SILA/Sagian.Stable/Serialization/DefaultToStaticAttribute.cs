// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.DefaultToStaticAttribute
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
  public class DefaultToStaticAttribute : DefaultingBaseAttribute
  {
    private Type _FromType;
    private string _FieldOrPropertyName;
    private FieldInfo Field;
    private PropertyInfo Property;

    public Type FromType
    {
      get => this._FromType;
      set => this._FromType = value;
    }

    public string Name
    {
      get => this._FieldOrPropertyName;
      set => this._FieldOrPropertyName = value;
    }

    public DefaultToStaticAttribute(string name) => this._FieldOrPropertyName = name;

    public DefaultToStaticAttribute(Type fromType, string name)
    {
      this._FromType = fromType;
      this._FieldOrPropertyName = name;
    }

    public override object GetDefaultValue(
      object theObject,
      FieldInfo field,
      IDictionary<string, object> serializedInfo)
    {
      try
      {
        if (this.Field == null && this.Property == null)
        {
          Type type = this.FromType == null ? field.DeclaringType : this.FromType;
          this.Field = type.GetField(this._FieldOrPropertyName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
          if (this.Field == null)
          {
            this.Property = type.GetProperty(this._FieldOrPropertyName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (this.Property == null)
              throw new SerializationException(string.Format("Unable to find a property or field on {0} with the name {1}.", (object) type.FullName, (object) this._FieldOrPropertyName));
          }
        }
        return this.Field == null ? this.Property.GetValue((object) null, (object[]) null) : this.Field.GetValue((object) null);
      }
      catch (Exception ex)
      {
        throw new SerializationException(string.Format("Unable to obtain a default value for the {0} field of a {1} due to a problem in the DefaultToStatic attribute: {2}", (object) field.Name, (object) theObject.GetType().FullName, (object) ex.GetBaseException().Message));
      }
    }
  }
}
