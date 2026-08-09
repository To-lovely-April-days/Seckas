 
using System;
using System.Runtime.Serialization;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal class IndependentGuyFailDeserialize : ISerializable
  {
    [NonSerialized]
    public int DontTouch = 0;

    public IndependentGuyFailDeserialize()
    {
    }

    private IndependentGuyFailDeserialize(SerializationInfo info, StreamingContext context) => throw new Exception("Ooops - I blew something up.");

    public void GetObjectData(SerializationInfo info, StreamingContext context)
    {
    }
  }
}
