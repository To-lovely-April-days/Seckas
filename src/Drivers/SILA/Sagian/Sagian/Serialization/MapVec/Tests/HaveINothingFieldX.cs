 
using System;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal class HaveINothingFieldX
  {
    private INothing x = (INothing) new NothingSupported();
  }
}
