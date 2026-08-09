 
using System;
using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  public interface IReformatOtherVersions
  {
    bool Reformat(Version fromVersion, SerializationInfo fromInfo, SerializationInfo toInfo);
  }
}
