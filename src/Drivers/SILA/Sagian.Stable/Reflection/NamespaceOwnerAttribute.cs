// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Reflection.NamespaceOwnerAttribute
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;
using System.Collections;

namespace Sagian.Stable.Reflection
{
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

    public static string GetOwner(Type type, string inNamespace)
    {
      if (inNamespace == null)
        return "";
      NamespaceOwnerAttribute[] customAttributes = (NamespaceOwnerAttribute[]) type.Assembly.GetCustomAttributes(typeof (NamespaceOwnerAttribute), false);
      if (customAttributes.Length == 0)
        return "";
      ArrayList arrayList = new ArrayList((ICollection) customAttributes);
      arrayList.Sort();
      inNamespace = inNamespace.ToLowerInvariant();
      foreach (NamespaceOwnerAttribute namespaceOwnerAttribute in arrayList)
      {
        if (inNamespace.StartsWith(namespaceOwnerAttribute.Namespace.ToLowerInvariant()))
          return namespaceOwnerAttribute.Name;
      }
      return "";
    }

    public int CompareTo(object obj) => ((NamespaceOwnerAttribute) obj).Namespace.Length - this.Namespace.Length;
  }
}
