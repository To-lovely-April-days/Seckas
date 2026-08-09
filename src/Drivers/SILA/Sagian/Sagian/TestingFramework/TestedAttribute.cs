

using System;

namespace Sagian.TestingFramework
{
  [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
  [Tested(true, Exempt = true)]
  public class TestedAttribute : Attribute
  {
    private bool _ClassIsTested = true;
    private Type _RolledInto;
    private bool _Exempt;
    private bool _RequiresManualTesting = false;

    public static bool IsTested(Type t)
    {
      TestedAttribute[] customAttributes = (TestedAttribute[]) t.GetCustomAttributes(typeof (TestedAttribute), false);
      if (customAttributes.Length <= 0)
        return false;
      if (customAttributes[0].ClassIsTested)
        return true;
      return customAttributes[0].RolledInto != null && TestedAttribute.IsTested(customAttributes[0].RolledInto);
    }

    public static bool TypeRequiresManualTesting(Type t)
    {
      TestedAttribute[] customAttributes = (TestedAttribute[]) t.GetCustomAttributes(typeof (TestedAttribute), false);
      if (customAttributes.Length > 0 && customAttributes[0].RolledInto == t)
        throw new Exception(string.Format("Class {0} has a Tested attribute with a RolledInto property pointing at the class itself.", (object) t.FullName));
      if (customAttributes.Length <= 0)
        return false;
      if (customAttributes[0].RequiresManualTesting)
        return true;
      return customAttributes[0].RolledInto != null && TestedAttribute.TypeRequiresManualTesting(customAttributes[0].RolledInto);
    }

    public bool ClassIsTested
    {
      get => this._ClassIsTested;
      set => this._ClassIsTested = value;
    }

    public TestedAttribute(bool tested) => this.ClassIsTested = tested;

    public TestedAttribute()
      : this(true)
    {
    }

    public Type RolledInto
    {
      get => this._RolledInto;
      set => this._RolledInto = value;
    }

    public bool Exempt
    {
      get => this._Exempt;
      set => this._Exempt = value;
    }

    public bool RequiresManualTesting
    {
      get => this._RequiresManualTesting;
      set => this._RequiresManualTesting = value;
    }
  }
}
