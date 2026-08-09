
namespace Sagian.TestingFramework.Tests
{
  [TestOrder(2.0)]
  internal class FirstOrdered : TestSet
  {
    public void Go()
    {
      TestSet.Assert(OrderTests.OnTest == 1);
      ++OrderTests.OnTest;
    }
  }
}
