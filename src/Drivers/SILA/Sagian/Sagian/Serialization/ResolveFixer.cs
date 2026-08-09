 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.IO;
using System.Reflection;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  public class ResolveFixer
  {
    private static Hashtable RegisteredAssemblies = new Hashtable();
    private static Hashtable RegisteredDirectories = new Hashtable();
    private static Hashtable HandledAssemblyNames = new Hashtable();
    private static ArrayList RegisteredDirectoriesList = new ArrayList();
    private static bool Resolving;
    private static bool HookedIntoResolve;

    public static void AddThisAssembly()
    {
      lock (typeof (ResolveFixer))
      {
        Assembly callingAssembly = Assembly.GetCallingAssembly();
        if (ResolveFixer.RegisteredAssemblies.Contains((object) callingAssembly))
          return;
        ResolveFixer.RegisteredAssemblies[(object) callingAssembly] = (object) "X";
        ResolveFixer.AddDirectory(Path.GetDirectoryName(callingAssembly.CodeBase.Replace("file:///", "")));
      }
    }

    public static void AddDirectory(string directory)
    {
      lock (typeof (ResolveFixer))
      {
        if (ResolveFixer.RegisteredDirectories.Contains((object) directory))
          return;
        ResolveFixer.RegisteredDirectoriesList.Add((object) directory);
        ResolveFixer.RegisteredDirectories[(object) directory] = (object) "X";
        if (ResolveFixer.HookedIntoResolve)
          return;
        ResolveFixer.HookedIntoResolve = true;
        AppDomain.CurrentDomain.AssemblyResolve += new ResolveEventHandler(ResolveFixer.OnResolve);
      }
    }

    private static Assembly OnResolve(object sender, ResolveEventArgs args)
    {
      lock (typeof (ResolveFixer))
      {
        Assembly assembly = (Assembly) ResolveFixer.HandledAssemblyNames[(object) args.Name];
        if (assembly == null && !ResolveFixer.Resolving)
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
              ResolveFixer.HandledAssemblyNames[(object) args.Name] = (object) assembly;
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
