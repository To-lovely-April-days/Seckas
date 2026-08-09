// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.VersioningSelector
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.LazyFields;
using Sagian.Stable.Reflection;
using System;
using System.Reflection;
using System.Runtime.Serialization;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  public class VersioningSelector : SurrogateSelector
  {
    private static VersioningSerializationSurrogate _Surrogate;
    private static readonly Type Str_Type = typeof (string);
    private static readonly Type Entry_Type = Assembly.GetAssembly(typeof (Delegate)).GetType("System.DelegateSerializationHolder+DelegateEntry", false, true);
    private static readonly Type Delegate_Type = typeof (Delegate);
    private static readonly Type ObjRef_Type = typeof (IObjectReference);
    public bool ForAllTypes = false;
    private LazyCache<Type, bool> TypeUsesThisSurrogate;

    public static VersioningSerializationSurrogate Surrogate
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
      if (surrogate == null && this.TypeUsesThisSurrogate.Get<VersioningSelector, Type>(type, this, type, (LazyCache<Type, bool>.CreateProc<bool, VersioningSelector, Type>) ((vs, t) => !t.IsArray && VersioningSelector.Str_Type != t && !t.Assembly.GlobalAssemblyCache && !t.IsDefined(typeof (NoVersioningAttribute), true) && (vs.ForAllTypes || !VersioningSelector.Delegate_Type.IsAssignableFrom(t) && !VersioningSelector.ObjRef_Type.IsAssignableFrom(t) && t != VersioningSelector.Entry_Type))))
      {
        selector = (ISurrogateSelector) this;
        surrogate = (ISerializationSurrogate) VersioningSelector.Surrogate;
      }
      return surrogate;
    }
  }
}
