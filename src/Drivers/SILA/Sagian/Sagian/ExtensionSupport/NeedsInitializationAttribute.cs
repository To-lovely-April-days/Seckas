 

using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.ExtensionSupport
{
  [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
  [Owner("Jason Parkhurst")]
  [Tested]
  public class NeedsInitializationAttribute : Attribute
  {
    public Type TypeToInitialize;
    public string StaticMethodToCall;
    private double _Order;

    public double Order
    {
      get => this._Order;
      set => this._Order = value;
    }

    static NeedsInitializationAttribute() => Initializer.Go();

    public NeedsInitializationAttribute(Type typeToInitialize)
      : this(typeToInitialize, "Initialize")
    {
    }

    public NeedsInitializationAttribute(Type typeToInitialize, string staticMethodToCall)
    {
      this.TypeToInitialize = typeToInitialize;
      this.StaticMethodToCall = staticMethodToCall;
    }

    internal class Sorter : IComparer
    {
      public int Compare(object x, object y)
      {
        NeedsInitializationAttribute initializationAttribute1 = (NeedsInitializationAttribute) x;
        NeedsInitializationAttribute initializationAttribute2 = (NeedsInitializationAttribute) y;
        double num1 = initializationAttribute1.Order - initializationAttribute2.Order;
        if (num1 < 0.0)
          return -1;
        if (num1 > 0.0)
          return 1;
        int num2 = string.Compare(initializationAttribute1.TypeToInitialize.AssemblyQualifiedName, initializationAttribute2.TypeToInitialize.AssemblyQualifiedName);
        if (num2 == 0)
          num2 = string.Compare(initializationAttribute1.StaticMethodToCall, initializationAttribute2.StaticMethodToCall);
        return num2;
      }
    }
  }
}
