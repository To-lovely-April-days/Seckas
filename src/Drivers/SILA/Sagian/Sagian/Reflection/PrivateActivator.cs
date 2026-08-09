 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Reflection;

namespace Sagian.Reflection
{
  [Owner("Jason Parkhurst")]
  public class PrivateActivator
  {
    private static Hashtable ConstructorsByType = Hashtable.Synchronized(new Hashtable());

    private PrivateActivator()
    {
    }

    public static object CreateInstance(Type objectType)
    {
      ConstructorInfo constructor = (ConstructorInfo) PrivateActivator.ConstructorsByType[(object) objectType];
      if (constructor == null)
      {
        constructor = objectType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, (Binder) null, new Type[0], (ParameterModifier[]) null);
        PrivateActivator.ConstructorsByType[(object) objectType] = constructor != null ? (object) constructor : throw new Exception(string.Format("Class {0} has no constructors without arguments.", (object) objectType.FullName));
      }
      return constructor.Invoke(new object[0]);
    }

    private class PrivateConstructor
    {
      private PrivateConstructor()
      {
      }
    }

    private class PublicConstructor
    {
    }

    private class NeedsArgs
    {
      public NeedsArgs(int t)
      {
      }
    }

    [TestOwner("JMP")]
    private class PrivateActivatorTests : TestSet
    {
      public void Tests()
      {
        object instance1 = PrivateActivator.CreateInstance(typeof (PrivateActivator.PrivateConstructor));
        TestSet.Assert(instance1 != null);
        TestSet.Assert(instance1 is PrivateActivator.PrivateConstructor);
        object instance2 = PrivateActivator.CreateInstance(typeof (PrivateActivator.PublicConstructor));
        TestSet.Assert(instance2 != null);
        TestSet.Assert(instance2 is PrivateActivator.PublicConstructor);
      }

      [TestException("Class Sagian.Reflection.PrivateActivator+NeedsArgs has no constructors without arguments.")]
      public void TestFail() => PrivateActivator.CreateInstance(typeof (PrivateActivator.NeedsArgs));
    }
  }
}
