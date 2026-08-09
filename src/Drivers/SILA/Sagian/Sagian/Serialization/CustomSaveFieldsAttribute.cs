 
using Sagian.TestingFramework;
using System;

namespace Sagian.Serialization
{
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
  [Owner("Jason Parkhurst")]
  public class CustomSaveFieldsAttribute : Attribute
  {
    internal string[] FieldNames;

    internal static string[] GetFieldnames(string[] fieldNames)
    {
      if (fieldNames.Length != 1)
        return fieldNames;
      return fieldNames[0].Split(',');
    }

    public CustomSaveFieldsAttribute(params string[] fieldNames) => this.FieldNames = CustomSaveFieldsAttribute.GetFieldnames(fieldNames);
  }
}
