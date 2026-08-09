// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.TripWire
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Runtime.Serialization;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  public class TripWire : WriteInterceptor
  {
    private object ObjectToAvoid;
    private string Message;

    public TripWire(object objectToAvoid, string message)
    {
      this.ObjectToAvoid = objectToAvoid;
      if (this.ObjectToAvoid == null)
        throw new Exception("ObjectToAvoid must not be null.");
      this.Message = message;
    }

    public override object WritingKey => this.ObjectToAvoid;

    public override object InterceptValue(object value, VersioningContext context) => throw new Exception(this.Message);

    public static void Add(StreamingContext context, object objectToAvoid, string message) => WriteInterceptor.NeedContext(context).AddInterceptor((WriteInterceptor) new TripWire(objectToAvoid, message));
  }
}
