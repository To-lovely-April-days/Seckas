 
using System;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class AlsoSerializableMapped
  {
    public NonSerializable s = (NonSerializable) null;
  }
}
