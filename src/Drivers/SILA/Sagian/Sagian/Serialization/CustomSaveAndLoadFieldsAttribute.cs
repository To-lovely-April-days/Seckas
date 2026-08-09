 
using Sagian.TestingFramework;
using System;

namespace Sagian.Serialization
{
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
  [Owner("Jason Parkhurst")]
  public class CustomSaveAndLoadFieldsAttribute : Attribute
  {
    internal string[] FieldNames;

    public CustomSaveAndLoadFieldsAttribute(params string[] fieldNames) => this.FieldNames = CustomSaveFieldsAttribute.GetFieldnames(fieldNames);
  }
}
