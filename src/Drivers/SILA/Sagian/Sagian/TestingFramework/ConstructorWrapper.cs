
using System;
using System.Reflection;

namespace Sagian.TestingFramework
{
  [Tested(true)]
  public class ConstructorWrapper
  {
    public const string No_NoArg_And_No_Default = "There is no constructor without args available in the given class, and no TestDefaultConstructor attribute applied to the class.";
    public const string Bad_Default_Constructor = "There is no constructor available which matches the arguments given by the TestDefaultConstructor attribute on this class.";
    public const string Cannot_Resolve_Constructor = "The supplied constructor args do not resolve to any of the constructors for the class.";
    private object[] m_Args;
    private ConstructorInfo m_Info;

    public static ConstructorWrapper BuildDefaultWrapper(Type t)
    {
      object[] customAttributes = t.GetCustomAttributes(typeof (TestDefaultConstructorAttribute), false);
      object[] Args = customAttributes.Length != 1 ? new object[0] : ((TestDefaultConstructorAttribute) customAttributes[0]).m_Args;
      try
      {
        return ConstructorWrapper.BuildWrapperFromArgs(t, Args);
      }
      catch
      {
        if (customAttributes.Length == 0)
          throw new Exception("There is no constructor without args available in the given class, and no TestDefaultConstructor attribute applied to the class.");
        throw new Exception("There is no constructor available which matches the arguments given by the TestDefaultConstructor attribute on this class.");
      }
    }

    public static ConstructorWrapper BuildWrapperFromArgs(Type t, object[] Args)
    {
      Type[] typeArray = Type.GetTypeArray(Args);
      ConstructorWrapper constructorWrapper = new ConstructorWrapper();
      constructorWrapper.m_Args = Args;
      constructorWrapper.m_Info = t.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, (Binder) null, typeArray, (ParameterModifier[]) null) ?? throw new Exception("The supplied constructor args do not resolve to any of the constructors for the class.");
      return constructorWrapper;
    }

    public object Call()
    {
      try
      {
        return this.m_Info.Invoke(this.m_Args);
      }
      catch (TargetInvocationException ex)
      {
        throw ex.InnerException;
      }
    }
  }
}
