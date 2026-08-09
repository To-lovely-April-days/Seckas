 
using System;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class AlsoSerializable
  {
    private Serializable s = new Serializable();
  }
}
