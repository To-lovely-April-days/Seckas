 
using System;
using System.Reflection;

namespace Sagian.Serialization
{
  public delegate bool ArrayItemVisitedHandler(
    FieldInfo arrayFoundIn,
    Array inArray,
    int[] indices,
    object item,
    string path);
}
