 
using Sagian.TestingFramework;
using System;
using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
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
