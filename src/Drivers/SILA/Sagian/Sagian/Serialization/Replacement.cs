 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [Owner("Jason Parkhurst")]
  public class Replacement : WriteInterceptor
  {
    private object ObjectToReplace;
    private object ReplacementValue;

    public Replacement(object objectToReplace, object replacement)
    {
      this.ObjectToReplace = objectToReplace;
      if (this.ObjectToReplace == null)
        throw new Exception("ObjectToReplace must not be null.");
      this.ReplacementValue = replacement;
    }

    public override object WritingKey => this.ObjectToReplace;

    public override object InterceptValue(object value, VersioningContext context) => this.ReplacementValue;

    public static void Add(StreamingContext context, object objectToReplace, object replacement) => WriteInterceptor.NeedContext(context).AddInterceptor((WriteInterceptor) new Replacement(objectToReplace, replacement));

    public static void SkipsToReplacements(IDictionary objectsToSkip, StreamingContext context)
    {
      if (objectsToSkip == null)
        return;
      foreach (DictionaryEntry dictionaryEntry in objectsToSkip)
        Replacement.Add(context, dictionaryEntry.Key, (object) null);
    }
  }
}
