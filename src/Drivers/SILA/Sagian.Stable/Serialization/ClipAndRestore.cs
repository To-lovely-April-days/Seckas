// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.ClipAndRestore
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Sagian.Stable.Serialization
{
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
      object obj;
      context1.CustomContext.TryGetValue(typeof (ClipAndRestore), out obj);
      if (!(obj is IDictionary<string, object> dictionary))
      {
        dictionary = (IDictionary<string, object>) new Dictionary<string, object>((IEqualityComparer<string>) StringComparer.InvariantCultureIgnoreCase);
        context1.CustomContext[typeof (ClipAndRestore)] = (object) dictionary;
      }
      dictionary[restoreKey] = restoreTo;
    }
  }
}
