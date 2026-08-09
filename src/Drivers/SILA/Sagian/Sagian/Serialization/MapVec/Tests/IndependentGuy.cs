 
using System;
using System.Runtime.Serialization;

namespace Sagian.Serialization.MapVec.Tests
{
  [Serializable]
  internal class IndependentGuy : ISerializable
  {
    [NonSerialized]
    public int DontTouch = 0;

    public IndependentGuy()
    {
    }

    private IndependentGuy(SerializationInfo info, StreamingContext context) => this.DontTouch = info.GetInt32("Goo");

    public void GetObjectData(SerializationInfo info, StreamingContext context) => info.AddValue("Goo", 15);
  }
}
