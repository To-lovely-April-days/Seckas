 

using System;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  public class NoDefaults
  {
    internal int TheAnswer = 0;
    public string TheQuestion = (string) null;
  }
}
