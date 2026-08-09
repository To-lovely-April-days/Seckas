// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.VersioningSerializationSurrogate
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System.Runtime.Serialization;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  public class VersioningSerializationSurrogate : ISerializationSurrogate
  {
    void ISerializationSurrogate.GetObjectData(
      object obj,
      SerializationInfo info,
      StreamingContext context)
    {
      VersionableObjectSupport.GetObjectData(obj, info, context);
    }

    object ISerializationSurrogate.SetObjectData(
      object obj,
      SerializationInfo info,
      StreamingContext context,
      ISurrogateSelector selector)
    {
      VersionableObjectSupport.Construct(obj, info, context);
      return obj;
    }
  }
}
