 
using System.Collections;
using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  public interface IReformatDictionary
  {
    void Reformat(IDictionary info, StreamingContext context);
  }
}
