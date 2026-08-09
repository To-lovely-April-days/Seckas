
using Sagian.TestingFramework;
using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  public class VersioningSerializationSurrogate : ISerializationSurrogate
  {
    void ISerializationSurrogate.GetObjectData(
      object obj,
      SerializationInfo info,
      StreamingContext context)
    {
      VersionableObjectSupport.GetObjectData(obj, info, context);
    }

    object ISerializationSurrogate.SetObjectData(
      object obj,
      SerializationInfo info,
      StreamingContext context,
      ISurrogateSelector selector)
    {
      VersionableObjectSupport.Construct(obj, info, context);
      return obj;
    }
  }
}
