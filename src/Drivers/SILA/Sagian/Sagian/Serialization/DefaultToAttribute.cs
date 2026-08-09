
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Reflection;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
  public class DefaultToAttribute : DefaultingBaseAttribute
  {
    internal object Value;
    public bool WriteOnlyIfNotDefault;

    public DefaultToAttribute(object theValue) => this.Value = theValue;

    public DefaultToAttribute() => this.Value = (object) null;

    public override void SetField(object theObject, FieldInfo field, IDictionary serializedInfo)
    {
      if (this.Value == null)
        return;
      base.SetField(theObject, field, serializedInfo);
    }

    public override object GetDefaultValue(
      object theObject,
      FieldInfo field,
      IDictionary serializedInfo)
    {
      return this.Value;
    }
  }
}
