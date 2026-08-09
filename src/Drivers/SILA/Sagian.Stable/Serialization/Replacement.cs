// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.Replacement
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Sagian.Stable.Serialization
{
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
