// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.WriteInterceptor
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Runtime.Serialization;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  public abstract class WriteInterceptor
  {
    public abstract object WritingKey { get; }

    public abstract object InterceptValue(object value, VersioningContext context);

    protected static VersioningContext NeedContext(StreamingContext context)
    {
      if (!(context.Context is VersioningContext context1))
        throw new Exception("The context passed in must be a VersioningContext.");
      return context1;
    }
  }
}
