
using System;

namespace Sagian.TestingFramework
{
  [Tested(true)]
  [Serializable]
  public class TestSet
  {
    internal static bool _Updating;

    protected internal virtual void Setup()
    {
    }

    protected internal virtual void Teardown()
    {
    }

    protected internal virtual void SetupOnce()
    {
    }

    protected internal virtual void TeardownOnce()
    {
    }

    public static void Fail() => throw new Exception("");

    public static void Fail(string sMessage) => throw new Exception(sMessage);

    public static void Assert(bool bCondition)
    {
      if (bCondition)
        return;
      TestSet.Fail();
    }

    public static void Assert(bool bCondition, string sMessage)
    {
      if (bCondition)
        return;
      TestSet.Fail(sMessage);
    }

    public static void AssertEquals(
      double dExpected,
      double dActual,
      double dDelta,
      string sMessage)
    {
      if (double.IsInfinity(dExpected))
      {
        if (dExpected == dActual)
          return;
        TestSet.Fail(sMessage);
      }
      else
      {
        if (Math.Abs(dExpected - dActual) <= dDelta)
          return;
        TestSet.Fail(sMessage);
      }
    }

    public static void AssertEquals(double dExpected, double dActual, double dDelta) => TestSet.AssertEquals(dExpected, dActual, dDelta, "");

    public static bool Updating => TestSet._Updating;

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class ConstructOnceAttribute : Attribute
    {
    }
  }
}
