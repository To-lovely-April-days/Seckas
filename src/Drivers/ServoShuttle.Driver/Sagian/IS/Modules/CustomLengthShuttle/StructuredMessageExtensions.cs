

using Sagian.SILAS2005;

namespace Sagian.IS.Modules.CustomLengthShuttle
{
  public static class StructuredMessageExtensions
  {
    public static T To<T>(this StructuredMessage message) where T : StructuredMessage, new() => (T) StructuredMessage.LoadFrom(message, typeof (T));
  }
}
