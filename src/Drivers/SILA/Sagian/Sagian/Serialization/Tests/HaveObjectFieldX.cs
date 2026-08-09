 

using System;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class HaveObjectFieldX
  {
    private object x = (object) new HaveFieldX();
  }
}
