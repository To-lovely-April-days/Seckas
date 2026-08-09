
namespace Sagian.TestingFramework.Tests
{
  [TestOrder(18.0)]
  internal class ThirdOrdered : TestSet
  {
    public void Go()
    {
      TestSet.Assert(OrderTests.OnTest == 3);
      ++OrderTests.OnTest;
    }
  }
}
