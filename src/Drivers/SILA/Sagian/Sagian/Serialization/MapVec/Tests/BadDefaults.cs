
 
using System;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  public class BadDefaults
  {
    [DefaultTo("Food")]
    internal int BadValue = 0;
  }
}
