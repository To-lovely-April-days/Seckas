 

using Sagian.IO;
using Sagian.Serialization;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Reflection;

namespace Sagian.ExtensionSupport
{
  [Owner("Jason Parkhurst")]
  [Tested]
  public class Initializer
  {
    private const string Initializer_Config_Filename = "init.config";
    private static readonly Type[] Init_Function_Types = new Type[2]
    {
      typeof (Type),
      typeof (Attribute)
    };
    private static Initializer.NowCallingHandler OnCalling;
    [ThreadStatic]
    private static bool Initialized;

    private static string AppDir => AppDomain.CurrentDomain.BaseDirectory;

    public static void Go() => Initializer.Go(Initializer.AppDir);

    private static InitializerConfig GetConfig(string inDirectory, string file)
    {
      string path = Path.Combine(inDirectory, file == null ? "init.config" : file);
      InitializerConfig config;
      if (File.Exists(path))
      {
        using (FileStream serializationStream = new FileStream(path, FileMode.Open, FileAccess.Read))
          config = (InitializerConfig) new XmlFormatter().Deserialize((Stream) serializationStream);
      }
      else
        config = Initializer.GetDefaultConfig();
      return config;
    }

    private static InitializerConfig GetDefaultConfig() => new InitializerConfig()
    {
      FilesToSkip = {
        (object) "Interop.*",
        (object) "AxInterop.*"
      }
    };

    private static void WriteConfig(InitializerConfig config, string inDirectory)
    {
      using (FileStream serializationStream = new FileStream(Path.Combine(inDirectory, "init.config"), FileMode.Create, FileAccess.Write))
        new XmlFormatter().Serialize((Stream) serializationStream, (object) config);
    }

    public static void WriteDefaultConfig(string inDirectory) => Initializer.WriteConfig(Initializer.GetDefaultConfig(), inDirectory);

    public static void VisitAssemblies(VisitAssemblyHandler visit) => Initializer.VisitAssemblies(Initializer.AppDir, visit);

    public static void VisitAssemblies(string inDirectory, VisitAssemblyHandler visit) => Initializer.VisitAssemblies(inDirectory, (string) null, visit);

    public static void VisitAssemblies(
      string inDirectory,
      string initConfigFile,
      VisitAssemblyHandler visit)
    {
      InitializerConfig config = Initializer.GetConfig(inDirectory, initConfigFile);
      StringDictionary stringDictionary = new StringDictionary();
      foreach (string file in Directory.GetFiles(inDirectory, "*.dll"))
        stringDictionary.Add(file, "X");
      foreach (string searchPattern in config.FilesToSkip)
      {
        foreach (string file in Directory.GetFiles(inDirectory, searchPattern))
          stringDictionary.Remove(file);
      }
      ArrayList arrayList = new ArrayList();
      foreach (DictionaryEntry dictionaryEntry in stringDictionary)
      {
        string key = (string) dictionaryEntry.Key;
        try
        {
          if (AssemblyInfo.IsAssembly(key))
            visit(Assembly.Load(Path.GetFileNameWithoutExtension(key)));
        }
        catch (BadImageFormatException ex)
        {
        }
        catch (Exception ex)
        {
        }
      }
    }

    public static void Go(string inDirectory) => Initializer.Go(inDirectory, (string) null);

    private static void Go(string inDirectory, string initConfigFile)
    {
      lock (typeof (Initializer))
      {
        if (Initializer.Initialized)
          return;
        Initializer.Initialized = true;
        Initializer.Accumulator accumulator = new Initializer.Accumulator();
        Initializer.VisitAssemblies(inDirectory, initConfigFile, new VisitAssemblyHandler(accumulator.Visit));
        ArrayList arrayList = new ArrayList();
        foreach (Assembly assembly in (ArrayList) accumulator)
        {
          try
          {
            arrayList.AddRange((ICollection) assembly.GetCustomAttributes(typeof (NeedsInitializationAttribute), true));
          }
          catch (Exception ex)
          {
          }
        }
        arrayList.Sort((IComparer) new NeedsInitializationAttribute.Sorter());
        foreach (NeedsInitializationAttribute initializationAttribute in arrayList)
        {
          Type typeToInitialize = initializationAttribute.TypeToInitialize;
          try
          {
            MethodInfo method = typeToInitialize.GetMethod(initializationAttribute.StaticMethodToCall, BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy, (Binder) null, Initializer.Init_Function_Types, (ParameterModifier[]) null);
            if (Initializer.OnCalling != null)
              Initializer.OnCalling(typeToInitialize, initializationAttribute.StaticMethodToCall);
            method?.Invoke((object) null, new object[2]
            {
              (object) typeToInitialize,
              (object) initializationAttribute
            });
          }
          catch (Exception ex)
          {
            Exception innerException = ex.InnerException;
          }
        }
      }
    }

    private delegate void NowCallingHandler(Type type, string method);

    private class Accumulator : ArrayList
    {
      public void Visit(Assembly a) => this.Add((object) a);
    }

    [TestOrder(-1.7976931348623157E+308)]
    private class Tests : TestSet
    {
      private ArrayList Saw = new ArrayList();

      public void TestScan()
      {
        Initializer.VisitAssemblies(new VisitAssemblyHandler(this.VisitAssembly));
        TestSet.Assert(this.Saw.Contains((object) Assembly.GetExecutingAssembly()));
        TestSet.Assert(this.Saw.Contains((object) Assembly.LoadFrom("FrameworkTests.dll")));
        TestSet.Assert(!this.Saw.Contains((object) Assembly.LoadFrom("sc.exe")));
        TestSet.Assert(!this.Saw.Contains((object) Assembly.LoadFrom("Interop.Variants.dll")));
      }

      public void TestSkip()
      {
        Initializer.VisitAssemblies(Initializer.AppDir, "skipConfig.config", new VisitAssemblyHandler(this.VisitAssembly));
        TestSet.Assert(!this.Saw.Contains((object) Assembly.GetExecutingAssembly()));
        TestSet.Assert(this.Saw.Contains((object) Assembly.LoadFrom("FrameworkTests.dll")));
        TestSet.Assert(!this.Saw.Contains((object) Assembly.LoadFrom("sc.exe")));
        TestSet.Assert(this.Saw.Contains((object) Assembly.LoadFrom("Interop.Variants.dll")));
      }

      public void CheckOrder()
      {
        Initializer.OnCalling = new Initializer.NowCallingHandler(this.Calling);
        TestSet.Assert(!Initializer.Initialized);
        Initializer.Go();
        TestSet.Assert(this.Saw.IndexOf((object) "Initialize") != -1);
        TestSet.Assert(this.Saw.IndexOf((object) "One") < this.Saw.IndexOf((object) "Two"));
        TestSet.Assert(this.Saw.IndexOf((object) "Two") < this.Saw.IndexOf((object) "Three"));
        TestSet.Assert(this.Saw.IndexOf((object) "Three") < this.Saw.IndexOf((object) "Four"));
        TestSet.Assert(this.Saw.IndexOf((object) "Four") < this.Saw.IndexOf((object) "Six"));
        TestSet.Assert(this.Saw.IndexOf((object) "Six") < this.Saw.IndexOf((object) "Seven"));
      }

      private void Calling(Type onType, string method)
      {
        if (!(onType.Name == "ExtensionTestClass"))
          return;
        this.Saw.Add((object) method);
      }

      private void VisitAssembly(Assembly a) => this.Saw.Add((object) a);

      private class Pair
      {
        private object X;
        private object Y;

        public Pair(object x, object y)
        {
          this.X = x;
          this.Y = y;
        }
      }
    }
  }
}
