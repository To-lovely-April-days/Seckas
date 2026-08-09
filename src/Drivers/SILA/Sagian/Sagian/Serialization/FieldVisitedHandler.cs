 
using System.Reflection;

namespace Sagian.Serialization
{
  public delegate bool FieldVisitedHandler(FieldInfo field, object item, string path);
}
