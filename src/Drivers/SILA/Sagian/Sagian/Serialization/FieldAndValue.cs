 
using Sagian.TestingFramework;
using System.Reflection;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [Tested(false)]
  public class FieldAndValue
  {
    public FieldInfo Field;
    public object Instance;

    public FieldAndValue(FieldInfo field, object instance)
    {
      this.Field = field;
      this.Instance = instance;
    }
  }
}
