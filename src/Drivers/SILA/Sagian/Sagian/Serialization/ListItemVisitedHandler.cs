 
using System.Collections;
using System.Reflection;

namespace Sagian.Serialization
{
  public delegate bool ListItemVisitedHandler(
    FieldInfo listFoundIn,
    IList list,
    int index,
    object item,
    string path);
}
