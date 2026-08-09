// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.ResolveFixer
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  public class ResolveFixer
  {
    private static Dictionary<Assembly, bool> RegisteredAssemblies = new Dictionary<Assembly, bool>();
    private static Dictionary<string, bool> RegisteredDirectories = new Dictionary<string, bool>();
    private static Dictionary<string, Assembly> HandledAssemblyNames = new Dictionary<string, Assembly>();
    private static List<string> RegisteredDirectoriesList = new List<string>();
    private static bool Resolving;
    private static bool HookedIntoResolve;

    public static void AddThisAssembly()
    {
      lock (typeof (ResolveFixer))
      {
        Assembly callingAssembly = Assembly.GetCallingAssembly();
        if (ResolveFixer.RegisteredAssemblies.ContainsKey(callingAssembly))
          return;
        ResolveFixer.RegisteredAssemblies[callingAssembly] = true;
        ResolveFixer.AddDirectory(Path.GetDirectoryName(callingAssembly.CodeBase.Replace("file:///", "")));
      }
    }

    public static void AddDirectory(string directory)
    {
      lock (typeof (ResolveFixer))
      {
        if (ResolveFixer.RegisteredDirectories.ContainsKey(directory))
          return;
        ResolveFixer.RegisteredDirectoriesList.Add(directory);
        ResolveFixer.RegisteredDirectories[directory] = true;
        if (!ResolveFixer.HookedIntoResolve)
        {
          ResolveFixer.HookedIntoResolve = true;
          AppDomain.CurrentDomain.AssemblyResolve += new ResolveEventHandler(ResolveFixer.OnResolve);
        }
      }
    }

    private static Assembly OnResolve(object sender, ResolveEventArgs args)
    {
      lock (typeof (ResolveFixer))
      {
        Assembly assembly;
        if (!ResolveFixer.HandledAssemblyNames.TryGetValue(args.Name, out assembly) && !ResolveFixer.Resolving)
        {
          ResolveFixer.Resolving = true;
          try
          {
            string searchPattern = args.Name.Split(',')[0].Trim() + ".dll";
            foreach (string registeredDirectories in ResolveFixer.RegisteredDirectoriesList)
            {
              string[] files = Directory.GetFiles(registeredDirectories, searchPattern);
              if (files.Length == 1)
              {
                assembly = Assembly.LoadFrom(files[0]);
                break;
              }
            }
            if (assembly != null)
              ResolveFixer.HandledAssemblyNames[args.Name] = assembly;
          }
          finally
          {
            ResolveFixer.Resolving = false;
          }
        }
        return assembly;
      }
    }
  }
}
