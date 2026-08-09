
using Sagian.TestingFramework;
using System;
using System.Reflection;
using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  public class VersioningSelector : SurrogateSelector
  {
    private static VersioningSerializationSurrogate _Surrogate;
    private static readonly Type Str_Type = typeof (string);
    private static readonly Type Entry_Type = Assembly.GetAssembly(typeof (Delegate)).GetType("System.DelegateSerializationHolder+DelegateEntry", false, true);
    private static readonly Type Delegate_Type = typeof (Delegate);
    private static readonly Type ObjRef_Type = typeof (IObjectReference);
    public bool ForAllTypes = false;

    private static VersioningSerializationSurrogate Surrogate
    {
      get
      {
        if (VersioningSelector._Surrogate == null)
          VersioningSelector._Surrogate = new VersioningSerializationSurrogate();
        return VersioningSelector._Surrogate;
      }
    }

    public override ISerializationSurrogate GetSurrogate(
      Type type,
      StreamingContext context,
      out ISurrogateSelector selector)
    {
      ISerializationSurrogate surrogate = base.GetSurrogate(type, context, out selector);
      if (surrogate == null && !type.IsArray && VersioningSelector.Str_Type != type && (this.ForAllTypes || !VersioningSelector.Delegate_Type.IsAssignableFrom(type) && !VersioningSelector.ObjRef_Type.IsAssignableFrom(type) && type != VersioningSelector.Entry_Type))
      {
        selector = (ISurrogateSelector) this;
        surrogate = (ISerializationSurrogate) VersioningSelector.Surrogate;
      }
      return surrogate;
    }
  }
}
