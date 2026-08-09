 
using System;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class BadDefaults
  {
    [DefaultTo("Food")]
    internal int BadValue = 0;
  }
}
