// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Reflection.OwnerAttribute
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;

namespace Sagian.Stable.Reflection
{
  [AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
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
