 
using System.Collections;

namespace Sagian.Serialization
{
  public interface ISaveUnusedFields
  {
    IDictionary UnusedFields { get; set; }
  }
}
