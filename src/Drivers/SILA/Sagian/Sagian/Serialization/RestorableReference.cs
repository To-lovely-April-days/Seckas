 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Sagian.Serialization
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
      if (!(((VersioningContext) context.Context).CustomContext[(object) typeof (ClipAndRestore)] is IDictionary dictionary))
        throw new Exception(string.Format("Unable to restore {0}: the restoring table wasn't found in the context.  Call ClipAndRestore.AddRestore to add it.", (object) this.Key));
      return dictionary.Contains((object) this.Key) ? dictionary[(object) this.Key] : throw new Exception(string.Format("Unable to restore {0}: the key wasn't found in the restoring context.  Call ClipAndRestore.AddRestore to add it.", (object) this.Key));
    }
  }
}
