 
using System;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal class HaveObjectFieldX
  {
    private object x = (object) new HaveFieldX();
  }
}
