
using System;
using System.Reflection;

namespace Sagian.TestingFramework
{
  [Tested(true)]
  [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
  public class TestOrderAttribute : Attribute
  {
    private double _Order;

    public double Order
    {
      get => this._Order;
      set => this._Order = value;
    }

    public TestOrderAttribute(double order) => this._Order = order;

    public static bool GetOrder(Type type, out double order)
    {
      TestOrderAttribute[] customAttributes = (TestOrderAttribute[]) type.GetCustomAttributes(typeof (TestOrderAttribute), false);
      if (customAttributes.Length == 0)
      {
        order = 0.0;
        return false;
      }
      order = customAttributes[0].Order;
      return true;
    }

    public static bool GetOrder(MethodInfo method, out double order)
    {
      TestOrderAttribute[] customAttributes = (TestOrderAttribute[]) method.GetCustomAttributes(typeof (TestOrderAttribute), false);
      if (customAttributes.Length == 0)
      {
        order = 0.0;
        return false;
      }
      order = customAttributes[0].Order;
      return true;
    }
  }
}
