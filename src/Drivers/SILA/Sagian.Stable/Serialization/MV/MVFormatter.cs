// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.MV.MVFormatter
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.Serialization;

namespace Sagian.Stable.Serialization.MV
{
  public class MVFormatter : MVFormatter<ZlibCompressor>
  {
    [ThreadStatic]
    private static MVFormatter _Formatter;

    public static MVFormatter Formatter
    {
      get
      {
        if (MVFormatter._Formatter == null)
          MVFormatter._Formatter = new MVFormatter();
        return MVFormatter._Formatter;
      }
    }

    public static object MakeDeepCopy(object from) => from == null ? (object) null : MVFormatter<ZlibCompressor>.ReadHandler.DeserializeFromGraph((MVFormatter<ZlibCompressor>) MVFormatter.Formatter, MVFormatter<ZlibCompressor>.WriteHandler.ConvertToMapsAndLists((MVFormatter<ZlibCompressor>) MVFormatter.Formatter, from, (IDictionary) new ListDictionary()));

    public static object MakeDeepCopy(object from, params object[] skips)
    {
      if (from == null)
        return (object) null;
      Hashtable objectsToSkip = new Hashtable();
      foreach (object skip in skips)
        objectsToSkip[skip] = (object) objectsToSkip;
      return MVFormatter<ZlibCompressor>.ReadHandler.DeserializeFromGraph((MVFormatter<ZlibCompressor>) MVFormatter.Formatter, MVFormatter<ZlibCompressor>.WriteHandler.ConvertToMapsAndLists((MVFormatter<ZlibCompressor>) MVFormatter.Formatter, from, (IDictionary) objectsToSkip));
    }

    private static void AddClips(StreamingContext context, object[] clippings)
    {
      int num = 0;
      foreach (object clipping in clippings)
      {
        string restoreKey = num++.ToString();
        ClipAndRestore.AddClip(context, clipping, restoreKey);
      }
    }

    private static void AddRestores(StreamingContext context, object[] clippings)
    {
      int num = 0;
      foreach (object clipping in clippings)
      {
        string restoreKey = num++.ToString();
        ClipAndRestore.AddRestore(context, restoreKey, clipping);
      }
    }

    public static object MakeDeepCopyWithRestores(object from, params object[] clippings)
    {
      if (from == null)
        return (object) null;
      MVFormatter.AddClips(MVFormatter.Formatter.Context, clippings);
      object mapsAndLists = MVFormatter<ZlibCompressor>.WriteHandler.ConvertToMapsAndLists((MVFormatter<ZlibCompressor>) MVFormatter.Formatter, from, (IDictionary) null);
      MVFormatter.AddRestores(MVFormatter.Formatter.Context, clippings);
      return MVFormatter<ZlibCompressor>.ReadHandler.DeserializeFromGraph((MVFormatter<ZlibCompressor>) MVFormatter.Formatter, mapsAndLists);
    }
  }
}
