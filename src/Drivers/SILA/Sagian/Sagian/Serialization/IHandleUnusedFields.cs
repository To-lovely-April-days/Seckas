 
using System.Collections;

namespace Sagian.Serialization
{
  public interface IHandleUnusedFields
  {
    void HandleField(string key, object value);

    void AllFieldsHandled();

    IDictionary UnusedFields { get; }
  }
}
