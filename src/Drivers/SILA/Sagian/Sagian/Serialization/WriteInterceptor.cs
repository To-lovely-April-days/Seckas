
using Sagian.TestingFramework;
using System;
using System.Runtime.Serialization;

namespace Sagian.Serialization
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
