 

using System;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal class AlsoSerializableMapped
  {
    public NonSerializable s = (NonSerializable) null;
  }
}
