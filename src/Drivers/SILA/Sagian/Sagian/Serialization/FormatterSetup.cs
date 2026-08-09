 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Drawing;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
//using System.Runtime.Serialization.Formatters.Soap;

namespace Sagian.Serialization
{
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [Owner("Jason Parkhurst")]
  public class FormatterSetup
  {
    private static readonly Type Font_Type = typeof (Font);
    private static readonly Type HybridDictionaryComparer_Type = typeof (HybridDictionary).Assembly.GetType("System.Collections.Specialized.HybridDictionary+SymbolEqualComparer");
    private static Hashtable _SurrogatesByType = Hashtable.Synchronized(new Hashtable());

    private FormatterSetup()
    {
    }

    public static Hashtable SurrogatesByType => FormatterSetup._SurrogatesByType;

    static FormatterSetup()
    {
      FormatterSetup.SurrogatesByType[(object) FormatterSetup.Font_Type] = (object) new FontSurrogate();
      FormatterSetup.SurrogatesByType[(object) FormatterSetup.HybridDictionaryComparer_Type] = (object) new HybridDictionaryComparerSurrogate();
    }

    public static void BuildContextBinderAndSelector(
      out StreamingContext context,
      out VersioningBinder binder,
      out VersioningSelector vs)
    {
      VersioningContext additional = new VersioningContext();
      binder = additional.Binder;
      context = new StreamingContext(StreamingContextStates.All, (object) additional);
      vs = new VersioningSelector();
      lock (FormatterSetup.SurrogatesByType.SyncRoot)
      {
        foreach (DictionaryEntry dictionaryEntry in FormatterSetup.SurrogatesByType)
          vs.AddSurrogate((Type) dictionaryEntry.Key, context, (ISerializationSurrogate) dictionaryEntry.Value);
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

    //public static SoapFormatter GetSoapFormatter()
    //{
    //  StreamingContext context;
    //  VersioningBinder binder;
    //  VersioningSelector vs;
    //  FormatterSetup.BuildContextBinderAndSelector(out context, out binder, out vs);
    //  return new SoapFormatter((ISurrogateSelector) vs, context)
    //  {
    //    Binder = (SerializationBinder) binder
    //  };
    //}

    public static BinaryFormatter GetFormatter(
      bool ignoreVersionsOnStrongNamedAssemblies)
    {
      StreamingContext context;
      VersioningBinder binder;
      VersioningSelector vs;
      FormatterSetup.BuildContextBinderAndSelector(out context, out binder, out vs);
      binder.AlwaysIgnoreVersionOnDeserialize = ignoreVersionsOnStrongNamedAssemblies;
      return new BinaryFormatter((ISurrogateSelector) vs, context)
      {
        Binder = (SerializationBinder) binder
      };
    }

    //public static SoapFormatter GetSoapFormatter(
    //  bool ignoreVersionsOnStrongNamedAssemblies)
    //{
    //  StreamingContext context;
    //  VersioningBinder binder;
    //  VersioningSelector vs;
    //  FormatterSetup.BuildContextBinderAndSelector(out context, out binder, out vs);
    //  binder.AlwaysIgnoreVersionOnDeserialize = ignoreVersionsOnStrongNamedAssemblies;
    //  return new SoapFormatter((ISurrogateSelector) vs, context)
    //  {
    //    Binder = (SerializationBinder) binder
    //  };
    //}
  }
}
