 

using Sagian.TestingFramework;
using System;

namespace Sagian.Reflection
{
  [Owner("Jason Parkhurst")]
  [Tested(true)]
  [AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.Delegate | AttributeTargets.ReturnValue, AllowMultiple = true)]
  public class EnumDecorationAttribute : Attribute
  {
    public string Key;
    public object Value;

    public EnumDecorationAttribute(string key, object value)
    {
      this.Key = key;
      this.Value = value;
    }
  }
}
