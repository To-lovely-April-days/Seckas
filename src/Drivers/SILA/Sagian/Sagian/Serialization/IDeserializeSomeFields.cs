 
using System.Collections;

namespace Sagian.Serialization
{
  public interface IDeserializeSomeFields
  {
    void DeserializeField(string fieldName, IDictionary loadFrom);
  }
}
