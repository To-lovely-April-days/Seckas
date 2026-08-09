// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.RestorableReference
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
  [Serializable]
  internal class RestorableReference : IObjectReference
  {
    private string Key;

    public RestorableReference(string key) => this.Key = key;

    public object GetRealObject(StreamingContext context)
    {
      if (!(context.Context is VersioningContext))
        throw new Exception("An attemtp was made to restore a field, but the StreamingContext does not contain a VersioningContext.");
      object obj;
      ((VersioningContext) context.Context).CustomContext.TryGetValue(typeof (ClipAndRestore), out obj);
      if (!(obj is IDictionary<string, object> dictionary))
        throw new Exception(string.Format("Unable to restore {0}: the restoring table wasn't found in the context.  Call ClipAndRestore.AddRestore to add it.", (object) this.Key));
      return dictionary.ContainsKey(this.Key) ? dictionary[this.Key] : throw new Exception(string.Format("Unable to restore {0}: the key wasn't found in the restoring context.  Call ClipAndRestore.AddRestore to add it.", (object) this.Key));
    }
  }
}
