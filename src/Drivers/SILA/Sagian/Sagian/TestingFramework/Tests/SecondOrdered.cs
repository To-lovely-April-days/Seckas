
namespace Sagian.TestingFramework.Tests
{
  [TestOrder(12.0)]
  internal class SecondOrdered : TestSet
  {
    public void Go()
    {
      TestSet.Assert(OrderTests.OnTest == 2);
      ++OrderTests.OnTest;
    }
  }
}
