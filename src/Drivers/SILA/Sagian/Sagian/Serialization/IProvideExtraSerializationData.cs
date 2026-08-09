 
using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  public interface IProvideExtraSerializationData
  {
    void GetAdditionalData(SerializationInfo addTo, StreamingContext context);
  }
}
