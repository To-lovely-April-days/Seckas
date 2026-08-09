 
using Sagian.TestingFramework;
using System;
using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [Serializable]
  public class DeletedClass : ISerializable
  {
    private DeletedClass(SerializationInfo info, StreamingContext context)
    {
    }

    void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) => throw new InvalidOperationException("An attempt was made to reserialize a class marked as deleted by a DeletedClass attribute.");
  }
}
