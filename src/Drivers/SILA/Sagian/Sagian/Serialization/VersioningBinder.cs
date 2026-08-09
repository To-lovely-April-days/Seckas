
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [ComVisible(true)]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  public class VersioningBinder : SerializationBinder
  {
    [ThreadStatic]
    private static Hashtable _ClassMappingTables;
    [ThreadStatic]
    private static Hashtable _PredefinedBindings = new Hashtable();
    internal Hashtable AssemblyToVersion = new Hashtable(15);
    private static readonly Type MapClassOnDeserialize_Type = typeof (MapClassOnDeserializeAttribute);
    private Hashtable Bindings = new Hashtable(150);
    private Hashtable Assemblies = new Hashtable(40);
    private static readonly Type Debug_Type = typeof (Debug);
    private static readonly Type IgnoreVersionOnDeserialize_Type = typeof (IgnoreVersionOnDeserializeAttribute);
    public bool AlwaysIgnoreVersionOnDeserialize = false;

    static VersioningBinder() => ResolveFixer.AddThisAssembly();

    private static Hashtable ClassMappingTables
    {
      get
      {
        if (VersioningBinder._ClassMappingTables == null)
          VersioningBinder._ClassMappingTables = new Hashtable();
        return VersioningBinder._ClassMappingTables;
      }
    }

    private static Hashtable PredefinedBindings
    {
      get
      {
        if (VersioningBinder._PredefinedBindings == null)
          VersioningBinder._PredefinedBindings = new Hashtable();
        return VersioningBinder._PredefinedBindings;
      }
    }

    public static void AddPredefinedBinding(string className, Type toType) => VersioningBinder.PredefinedBindings[(object) className] = (object) toType;

    private static void AddClassMappings(Assembly a)
    {
      foreach (MapClassOnDeserializeAttribute customAttribute in (MapClassOnDeserializeAttribute[]) a.GetCustomAttributes(VersioningBinder.MapClassOnDeserialize_Type, false))
        VersioningBinder.AddClassMapping(a, customAttribute);
    }

    private static void AddClassMapping(
      Assembly mappingFromAssembly,
      MapClassOnDeserializeAttribute mapping)
    {
      Hashtable hashtable = (Hashtable) VersioningBinder.ClassMappingTables[(object) mappingFromAssembly];
      if (hashtable == null)
      {
        hashtable = new Hashtable();
        VersioningBinder.ClassMappingTables[(object) mappingFromAssembly] = (object) hashtable;
      }
      if (hashtable.Contains((object) mapping.FromClass))
        return;
      hashtable.Add((object) mapping.FromClass, (object) mapping);
    }

    private static MapClassOnDeserializeAttribute GetMapping(
      Assembly fromAssembly,
      string theClass)
    {
      Hashtable classMappingTable = (Hashtable) VersioningBinder.ClassMappingTables[(object) fromAssembly];
      return classMappingTable != null ? (MapClassOnDeserializeAttribute) classMappingTable[(object) theClass] : (MapClassOnDeserializeAttribute) null;
    }

    internal Version GetPersistedVersion(Assembly a) => (Version) this.AssemblyToVersion[(object) a];

    internal static string ExtractVersionString(string assemblyName)
    {
      int startIndex = assemblyName.IndexOf("Version=") + 8;
      if (startIndex <= 8)
        return "";
      int num = assemblyName.IndexOfAny(new char[2]
      {
        ',',
        ' '
      }, startIndex);
      if (num == -1)
        num = assemblyName.Length;
      return assemblyName.Substring(startIndex, num - startIndex);
    }

    public void CheckType(string assemblyName, string typeName) => Assembly.LoadWithPartialName(assemblyName.Trim()).GetType(typeName, true, false);

    public override Type BindToType(string assemblyName, string typeName)
    {
      Type predefinedBinding = (Type) VersioningBinder.PredefinedBindings[(object) typeName];
      if (predefinedBinding != null)
        return predefinedBinding;
      StringBuilder stringBuilder = new StringBuilder(typeName);
      stringBuilder.Append(",");
      stringBuilder.Append(assemblyName);
      Type binding = (Type) this.Bindings[(object) stringBuilder.ToString()];
      if (binding != null)
        return binding;
      Assembly assembly = (Assembly) this.Assemblies[(object) assemblyName];
      Exception exception = (Exception) null;
      if (assembly == null)
      {
        try
        {
          assembly = !(assemblyName == "System") ? Assembly.LoadWithPartialName(assemblyName.Trim()) : VersioningBinder.Debug_Type.Assembly;
        }
        catch (Exception ex)
        {
          assembly = Assembly.LoadWithPartialName(assemblyName.Substring(0, assemblyName.IndexOf(',')));
          exception = ex;
        }
        this.Assemblies[(object) assemblyName] = assembly != null ? (object) assembly : throw new SerializationException("Unable to load an assembly: " + assemblyName);
      }
      if (!VersioningBinder.ClassMappingTables.Contains((object) assembly))
        VersioningBinder.AddClassMappings(assembly);
      MapClassOnDeserializeAttribute mapping = VersioningBinder.GetMapping(assembly, typeName);
      if (mapping != null)
      {
        Type type = this.BindToType(mapping.ToAssembly == "" ? assemblyName : mapping.ToAssembly, mapping.ToClass);
        this.Bindings[(object) stringBuilder.ToString()] = (object) type;
        return type;
      }
      Type type1 = assembly.GetType(typeName, true, false);
      if (exception != null && !this.AlwaysIgnoreVersionOnDeserialize && !type1.IsDefined(VersioningBinder.IgnoreVersionOnDeserialize_Type, true))
        throw exception;
      if (!this.AssemblyToVersion.Contains((object) assembly))
      {
        string versionString = VersioningBinder.ExtractVersionString(assemblyName);
        if (versionString != "")
          this.AssemblyToVersion[(object) assembly] = (object) new Version(versionString);
      }
      this.Bindings[(object) stringBuilder.ToString()] = (object) type1;
      return type1;
    }
  }
}
