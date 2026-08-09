 

using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  public interface ISerializeSomeFields
  {
    void SerializeField(string fieldName, SerializationInfo saveTo);
  }
}
