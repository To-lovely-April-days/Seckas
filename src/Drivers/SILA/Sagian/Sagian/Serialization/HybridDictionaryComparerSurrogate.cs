 
using Sagian.TestingFramework;
using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  internal class HybridDictionaryComparerSurrogate : ISerializationSurrogate
  {
    public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
    {
    }

    public object SetObjectData(
      object obj,
      SerializationInfo info,
      StreamingContext context,
      ISurrogateSelector selector)
    {
      return obj;
    }
  }
}
