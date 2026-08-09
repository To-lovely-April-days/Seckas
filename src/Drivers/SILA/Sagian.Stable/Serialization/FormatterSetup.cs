// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.FormatterSetup
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  public class FormatterSetup
  {
    private static readonly Type Font_Type = typeof (Font);
    private static Dictionary<Type, ISerializationSurrogate> SurrogatesByType = new Dictionary<Type, ISerializationSurrogate>();

    private FormatterSetup()
    {
    }

    public static ISerializationSurrogate GetSurrogate(Type t)
    {
      ISerializationSurrogate surrogate;
      FormatterSetup.SurrogatesByType.TryGetValue(t, out surrogate);
      return surrogate;
    }

    static FormatterSetup() => FormatterSetup.SurrogatesByType[FormatterSetup.Font_Type] = (ISerializationSurrogate) new FontSurrogate();

    public static void BuildContextBinderAndSelector(
      out StreamingContext context,
      out VersioningBinder binder,
      out VersioningSelector vs)
    {
      VersioningContext additional = new VersioningContext();
      binder = additional.Binder;
      context = new StreamingContext(StreamingContextStates.All, (object) additional);
      vs = new VersioningSelector();
      lock (FormatterSetup.SurrogatesByType)
      {
        foreach (KeyValuePair<Type, ISerializationSurrogate> keyValuePair in FormatterSetup.SurrogatesByType)
          vs.AddSurrogate(keyValuePair.Key, context, keyValuePair.Value);
      }
    }

    public static BinaryFormatter GetFormatter()
    {
      StreamingContext context;
      VersioningBinder binder;
      VersioningSelector vs;
      FormatterSetup.BuildContextBinderAndSelector(out context, out binder, out vs);
      return new BinaryFormatter((ISurrogateSelector) vs, context)
      {
        Binder = (SerializationBinder) binder
      };
    }
  }
}
