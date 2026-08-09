 
using System;
using System.Runtime.Serialization;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal class IndependentGuyFailSerialize : ISerializable
  {
    [NonSerialized]
    public int DontTouch = 0;

    public IndependentGuyFailSerialize()
    {
    }

    private IndependentGuyFailSerialize(SerializationInfo info, StreamingContext context)
    {
    }

    public void GetObjectData(SerializationInfo info, StreamingContext context) => throw new Exception("Ooops - I blew something up.");
  }
}
