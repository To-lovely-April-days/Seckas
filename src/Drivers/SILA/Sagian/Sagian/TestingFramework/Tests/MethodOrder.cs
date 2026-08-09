
namespace Sagian.TestingFramework.Tests
{
  internal class MethodOrder : TestSet
  {
    internal static int OnTest = 0;

    [TestOrder(18.0)]
    public void Go3()
    {
      TestSet.Assert(MethodOrder.OnTest == 3, MethodOrder.OnTest.ToString());
      ++MethodOrder.OnTest;
    }

    [TestOrder(18.0)]
    public void Go4()
    {
      TestSet.Assert(MethodOrder.OnTest == 4, MethodOrder.OnTest.ToString());
      ++MethodOrder.OnTest;
    }

    [TestOrder(19.0)]
    public void Go5()
    {
      TestSet.Assert(MethodOrder.OnTest == 5, MethodOrder.OnTest.ToString());
      ++MethodOrder.OnTest;
    }

    [TestOrder(2.0)]
    public void Go1()
    {
      TestSet.Assert(MethodOrder.OnTest == 1, MethodOrder.OnTest.ToString());
      ++MethodOrder.OnTest;
    }

    public void Go0()
    {
      TestSet.Assert(MethodOrder.OnTest == 0, MethodOrder.OnTest.ToString());
      ++MethodOrder.OnTest;
    }

    [TestOrder(12.0)]
    public void Go2()
    {
      TestSet.Assert(MethodOrder.OnTest == 2, MethodOrder.OnTest.ToString());
      ++MethodOrder.OnTest;
    }
  }
}
