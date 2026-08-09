 
using System.Collections;

namespace Sagian.Serialization
{
  public delegate bool LoadValueLoopFunc(
    object theObject,
    IDictionary serializedInfo,
    VersionableObjectSupport.SerializationAttributeData classInfo);
}
