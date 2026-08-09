
using System;

namespace Sagian.TestingFramework
{
  [AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
  [Tested(true, Exempt = true)]
  public class OwnerAttribute : Attribute
  {
    private string _Name;

    public string Name
    {
      get => this._Name;
      set => this._Name = value;
    }

    public OwnerAttribute(string name) => this.Name = name;

    public static string GetOwner(Type type)
    {
      OwnerAttribute[] customAttributes = (OwnerAttribute[]) type.GetCustomAttributes(typeof (OwnerAttribute), false);
      if (customAttributes.Length == 0)
      {
        string owner = NamespaceOwnerAttribute.GetOwner(type, type.Namespace);
        if (owner != "")
          return owner;
        customAttributes = (OwnerAttribute[]) type.Assembly.GetCustomAttributes(typeof (OwnerAttribute), false);
        if (customAttributes.Length == 0)
          return "";
      }
      return customAttributes[0].Name;
    }
  }
}
