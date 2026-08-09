 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Reflection;

namespace Sagian.Serialization
{
  [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [Owner("Jason Parkhurst")]
  public class DefaultingBaseAttribute : Attribute
  {
    private bool _SkipDuringInitializeFields = false;

    public bool SkipDuringInitializeFields
    {
      get => this._SkipDuringInitializeFields;
      set => this._SkipDuringInitializeFields = value;
    }

    public virtual void SetField(object theObject, FieldInfo field, IDictionary serializedInfo) => VersionableObjectSupport.SetFieldValue(theObject, field, this.GetDefaultValue(theObject, field, serializedInfo));

    public virtual object GetDefaultValue(
      object theObject,
      FieldInfo field,
      IDictionary serializedInfo)
    {
      return (object) null;
    }
  }
}
