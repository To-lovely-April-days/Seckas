// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.DefaultNewAttribute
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
  public class DefaultNewAttribute : DefaultingBaseAttribute
  {
    private Type _NewType;
    private string _NewTypeStr;
    private object[] Args;
    private ConstructorInfo Constructor;

    public Type NewType
    {
      get => this._NewType;
      set => this._NewType = value;
    }

    public string NewTypeStr
    {
      get => this._NewTypeStr;
      set => this._NewTypeStr = value;
    }

    public DefaultNewAttribute(params object[] args)
    {
      this.Args = args;
      this._NewType = (Type) null;
    }

    public DefaultNewAttribute()
    {
      this.Args = new object[0];
      this._NewType = (Type) null;
    }

    private static Type[] TypeArrayFromObjectArray(object[] Objs)
    {
      Type[] typeArray = new Type[Objs.Length];
      for (int index = 0; index < typeArray.Length; ++index)
        typeArray[index] = Objs[index].GetType();
      return typeArray;
    }

    private Type GetTypeByStr() => new VersioningBinder().BindToType(this._NewTypeStr);

    public override object GetDefaultValue(
      object theObject,
      FieldInfo field,
      IDictionary<string, object> serializedInfo)
    {
      if (this.Constructor == null)
      {
        Type type = this.NewType == null ? (this.NewTypeStr == null ? field.FieldType : this.GetTypeByStr()) : this.NewType;
        this.Constructor = type.GetConstructor(DefaultNewAttribute.TypeArrayFromObjectArray(this.Args));
        if (this.Constructor == null)
          throw new Exception(string.Format("Unable to construct an object of type {0}; no constructor found that matches the DefaultNew attribute.", (object) type.FullName));
      }
      try
      {
        return this.Constructor.Invoke(this.Args);
      }
      catch (Exception ex)
      {
        throw new Exception(string.Format("Unable to construct an object of type {0} specified by a DefaultNew attribute: {1}", (object) this.Constructor.DeclaringType.FullName, (object) ex.GetBaseException().Message));
      }
    }
  }
}
