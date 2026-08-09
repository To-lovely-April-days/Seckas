// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.VersioningBinder
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.LazyFields;
using Sagian.Stable.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Sagian.Stable.Serialization
{
  [ComVisible(true)]
  [Owner("Jason Parkhurst")]
  public class VersioningBinder : SerializationBinder
  {
    [ThreadStatic]
    private static LazyCache<Assembly, Dictionary<string, MapClassOnDeserializeAttribute>> ClassMappingTables;
    [ThreadStatic]
    private static LazyCache<string, Type> PredefinedBindings;
    internal Dictionary<Assembly, Version> AssemblyToVersion = new Dictionary<Assembly, Version>(15);
    private static readonly Type MapClassOnDeserialize_Type = typeof (MapClassOnDeserializeAttribute);
    private Dictionary<string, Type> Bindings = new Dictionary<string, Type>(150);
    private Dictionary<string, Assembly> Assemblies = new Dictionary<string, Assembly>(40, (IEqualityComparer<string>) StringComparer.InvariantCultureIgnoreCase);
    private static readonly Type Debug_Type = typeof (Debug);
    private static readonly Type IgnoreVersionOnDeserialize_Type = typeof (IgnoreVersionOnDeserializeAttribute);
    public bool AlwaysIgnoreVersionOnDeserialize = false;

    static VersioningBinder() => ResolveFixer.AddThisAssembly();

    public static void AddPredefinedBinding(string className, Type toType) => VersioningBinder.PredefinedBindings.Add(className, toType);

    private static void AddClassMappings(Assembly a)
    {
      foreach (MapClassOnDeserializeAttribute customAttribute in (MapClassOnDeserializeAttribute[]) a.GetCustomAttributes(VersioningBinder.MapClassOnDeserialize_Type, false))
        VersioningBinder.AddClassMapping(a, customAttribute);
    }

    private static void AddClassMapping(
      Assembly mappingFromAssembly,
      MapClassOnDeserializeAttribute mapping)
    {
      Dictionary<string, MapClassOnDeserializeAttribute> dictionary = VersioningBinder.ClassMappingTables.Get(mappingFromAssembly, (Thunk<Dictionary<string, MapClassOnDeserializeAttribute>>) (() => new Dictionary<string, MapClassOnDeserializeAttribute>()));
      if (dictionary.ContainsKey(mapping.FromClass))
        return;
      dictionary.Add(mapping.FromClass, mapping);
    }

    private static MapClassOnDeserializeAttribute GetMapping(
      Assembly fromAssembly,
      string theClass)
    {
      Dictionary<string, MapClassOnDeserializeAttribute> dictionary = VersioningBinder.ClassMappingTables.Get(fromAssembly, (Thunk<Dictionary<string, MapClassOnDeserializeAttribute>>) (() => (Dictionary<string, MapClassOnDeserializeAttribute>) null));
      if (dictionary == null)
        return (MapClassOnDeserializeAttribute) null;
      MapClassOnDeserializeAttribute mapping;
      dictionary.TryGetValue(theClass, out mapping);
      return mapping;
    }

    internal Version GetPersistedVersion(Assembly a)
    {
      Version persistedVersion;
      this.AssemblyToVersion.TryGetValue(a, out persistedVersion);
      return persistedVersion;
    }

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

    public override Type BindToType(string assemblyName, string typeName) => this.BindToType(typeName + ", " + assemblyName);

    private void RebindGenericArgs(TypeName genericType, ref Assembly actualAssembly)
    {
      Type type1 = VersioningBinder.PredefinedBindings.Get(genericType.BaseTypeName, (Thunk<Type>) (() => (Type) null));
      if (type1 != null)
      {
        genericType.BaseTypeName = type1.FullName;
        actualAssembly = type1.Assembly;
      }
      MapClassOnDeserializeAttribute mapping = VersioningBinder.GetMapping(actualAssembly, genericType.BaseTypeName);
      if (mapping != null)
      {
        Type type2 = this.BindToType(mapping.ToAssembly == "" ? actualAssembly.FullName : mapping.ToAssembly, mapping.ToClass);
        genericType.BaseTypeName = type2.FullName;
        actualAssembly = type2.Assembly;
      }
      foreach (TypeName toReplace in new List<TypeName>((IEnumerable<TypeName>) genericType.GenericArgs))
        genericType.ReplaceGenericArg(toReplace, TypeName.Parse(this.BindToType(toReplace.ToString()).AssemblyQualifiedName));
    }

    public Type BindToType(string assemblyQualifiedName)
    {
      if (assemblyQualifiedName == "Sagian.Stable.Serialization.Tests.GenList1`1[[System.Collections.Generic.List`1[[System.String, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]], mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]], Sagian.Stable.Testing, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null")
        Debug.WriteLine("Foo");
      TypeName genericType = TypeName.Parse(assemblyQualifiedName);
      Type type = VersioningBinder.PredefinedBindings.Get(genericType.TypeNameWithoutAssembly, (Thunk<Type>) (() => (Type) null));
      if (type != null)
        return type;
      string key = genericType.ToString();
      this.Bindings.TryGetValue(key, out type);
      if (type != null)
        return type;
      string assemblyName = genericType.AssemblyName;
      Assembly usedAssembly;
      Exception versionError;
      this.GetAssembly(assemblyName, out usedAssembly, out versionError);
      if (genericType.GenericArgs.Count > 0)
        this.RebindGenericArgs(genericType, ref usedAssembly);
      MapClassOnDeserializeAttribute mapping = VersioningBinder.GetMapping(usedAssembly, genericType.TypeNameWithoutAssembly);
      if (mapping != null)
      {
        type = this.BindToType(mapping.ToAssembly == "" ? assemblyName : mapping.ToAssembly, mapping.ToClass);
        this.Bindings[key] = type;
        return type;
      }
      type = usedAssembly.GetType(genericType.TypeNameWithoutAssembly, true, false);
      if (versionError != null && !this.AlwaysIgnoreVersionOnDeserialize && !type.IsDefined(VersioningBinder.IgnoreVersionOnDeserialize_Type, true))
        throw versionError;
      if (!this.AssemblyToVersion.ContainsKey(usedAssembly))
      {
        string versionString = VersioningBinder.ExtractVersionString(assemblyName);
        if (versionString != "")
          this.AssemblyToVersion[usedAssembly] = new Version(versionString);
      }
      this.Bindings[key] = type;
      return type;
    }

    private void GetAssembly(
      string assemblyName,
      out Assembly usedAssembly,
      out Exception versionError)
    {
      this.Assemblies.TryGetValue(assemblyName, out usedAssembly);
      versionError = (Exception) null;
      if (usedAssembly == null)
      {
        try
        {
          usedAssembly = !(assemblyName == "System") ? Assembly.Load(assemblyName.Trim()) : VersioningBinder.Debug_Type.Assembly;
        }
        catch (Exception ex)
        {
          int length = assemblyName.IndexOf(',');
          if (length < 0)
          {
            throw;
          }
          else
          {
            usedAssembly = Assembly.Load(assemblyName.Substring(0, length));
            versionError = ex;
          }
        }
        if (usedAssembly == null)
          throw new SerializationException("Unable to load an assembly: " + assemblyName);
        this.Assemblies[assemblyName] = usedAssembly;
      }
      if (VersioningBinder.ClassMappingTables.ContainsKey(usedAssembly))
        return;
      VersioningBinder.AddClassMappings(usedAssembly);
    }
  }
}
