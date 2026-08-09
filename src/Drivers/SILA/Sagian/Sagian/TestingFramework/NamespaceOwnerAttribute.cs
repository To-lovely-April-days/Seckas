
using System;
using System.Collections;

namespace Sagian.TestingFramework
{
  [Tested(true, Exempt = true)]
  [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
  public class NamespaceOwnerAttribute : Attribute, IComparable
  {
    private string _Namespace;
    private string _Name;

    public string Namespace
    {
      get => this._Namespace;
      set => this._Namespace = value;
    }

    public string Name
    {
      get => this._Name;
      set => this._Name = value;
    }

    public NamespaceOwnerAttribute(string nameSpace, string name)
    {
      this.Namespace = nameSpace;
      this.Name = name;
    }

    public static string GetOwner(Type type, string nameSpace)
    {
      if (nameSpace == null)
        return "";
      NamespaceOwnerAttribute[] customAttributes = (NamespaceOwnerAttribute[]) type.Assembly.GetCustomAttributes(typeof (NamespaceOwnerAttribute), false);
      if (customAttributes.Length == 0)
        return "";
      ArrayList arrayList = new ArrayList((ICollection) customAttributes);
      arrayList.Sort();
      foreach (NamespaceOwnerAttribute namespaceOwnerAttribute in arrayList)
      {
        if (nameSpace.ToLower().StartsWith(namespaceOwnerAttribute.Namespace.ToLower()))
          return namespaceOwnerAttribute.Name;
      }
      return "";
    }

    public int CompareTo(object obj) => ((NamespaceOwnerAttribute) obj).Namespace.Length - this.Namespace.Length;
  }
}
