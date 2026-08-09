 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.Serialization;

namespace Sagian.Serialization
{
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [Owner("Jason Parkhurst")]
  public class ClipAndRestore : WriteInterceptor
  {
    private object ObjectToReplace;
    private RestorableReference Replacement;

    public ClipAndRestore(object objectToReplace, string replacementKey)
    {
      this.ObjectToReplace = objectToReplace;
      if (this.ObjectToReplace == null)
        throw new Exception("ObjectToReplace must not be null.");
      this.Replacement = new RestorableReference(replacementKey);
    }

    public override object WritingKey => this.ObjectToReplace;

    public override object InterceptValue(object value, VersioningContext context) => (object) this.Replacement;

    public static void AddClip(StreamingContext context, object toCut, string restoreKey) => WriteInterceptor.NeedContext(context).AddInterceptor((WriteInterceptor) new ClipAndRestore(toCut, restoreKey));

    public static void AddRestore(StreamingContext context, string restoreKey, object restoreTo)
    {
      if (!(context.Context is VersioningContext context1))
        throw new Exception("The context passed in must be a VersioningContext.");
      if (!(context1.CustomContext[(object) typeof (ClipAndRestore)] is IDictionary dictionary))
      {
        dictionary = (IDictionary) new HybridDictionary(true);
        context1.CustomContext[(object) typeof (ClipAndRestore)] = (object) dictionary;
      }
      dictionary[(object) restoreKey] = restoreTo;
    }
  }
}
