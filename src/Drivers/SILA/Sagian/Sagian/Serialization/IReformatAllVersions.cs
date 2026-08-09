 
using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  public interface IReformatAllVersions
  {
    bool Reformat(SerializationInfo fromInfo, SerializationInfo toInfo);
  }
}
