 
using System;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class HaveINothingFieldX
  {
    private INothing x = (INothing) new NothingSupported();
  }
}
