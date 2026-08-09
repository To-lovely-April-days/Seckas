 
using Sagian.TestingFramework;
using System;

namespace Sagian.Reflection
{
  [Tested(true)]
  [Owner("Jason Parkhurst")]
  [AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.Delegate | AttributeTargets.ReturnValue)]
  public class EnumLabel : EnumDecorationAttribute
  {
    public EnumLabel(string label)
      : base("Label", (object) label)
    {
    }

    public static string Get(Enum val) => (string) EnumDecorator.GetDecoration(val, "Label") ?? val.ToString();

    public static object LabelToEnum(Type enumType, string label)
    {
      object obj = EnumDecorator.DecorationToValue(enumType, "Label", (object) label);
      if (obj == null)
      {
        try
        {
          obj = Enum.Parse(enumType, label, true);
        }
        catch (ArgumentException ex)
        {
          return (object) null;
        }
      }
      return obj;
    }
  }
}
