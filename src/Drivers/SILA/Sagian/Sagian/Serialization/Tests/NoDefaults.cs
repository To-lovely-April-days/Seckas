 
using System;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class NoDefaults
  {
    internal int TheAnswer = 0;
    public string TheQuestion = (string) null;
  }
}
