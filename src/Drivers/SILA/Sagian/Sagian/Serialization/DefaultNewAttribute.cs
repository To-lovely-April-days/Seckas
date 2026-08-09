 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Reflection;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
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

    private Type GetTypeByStr()
    {
      string[] strArray = this._NewTypeStr.Split(',');
      return strArray.Length == 2 ? new VersioningBinder().BindToType(strArray[1].Trim(), strArray[0].Trim()) : throw new Exception("Unable to load the type {0} specified in a DefaultNew;  the type name syntax is wrong.");
    }

    public override object GetDefaultValue(
      object theObject,
      FieldInfo field,
      IDictionary serializedInfo)
    {
      if (this.Constructor == null)
      {
        Type type = this._NewType == null ? (this._NewTypeStr == null ? field.FieldType : this.GetTypeByStr()) : this._NewType;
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
