 

using Sagian.TestingFramework;
using System;

namespace Sagian.Serialization
{
  [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [Owner("Jason Parkhurst")]
  public class CustomLoadFieldsAttribute : Attribute
  {
    internal string[] FieldNames;

    public CustomLoadFieldsAttribute(params string[] fieldNames) => this.FieldNames = CustomSaveFieldsAttribute.GetFieldnames(fieldNames);
  }
}
