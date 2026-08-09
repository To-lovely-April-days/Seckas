 
using Sagian.IO;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;

namespace Sagian.ConsoleUtils
{
  [Owner("Jason Parkhurst")]
  [Tested]
  public class ConsoleLauncher
  {
    private const string Plugin_Not_Found_Error_Text = "No type was found for that keyword";
    private const string Cant_Find_Function_Error_1 = "The type found for that keyword ({0}) does not have a proper launch function.  It must take a string array and return an integer.";
    public static readonly int Unexpected_Error = -42;
    public static readonly int Insufficient_Args = -43;
    public static readonly int PlugIn_Not_Found = -44;
    public static readonly int PlugIn_Not_Valid = -45;

    private ConsoleLauncher()
    {
    }

    private static string[] Skip(string[] s, int toSkip)
    {
      if (toSkip > s.Length)
        throw new ArgumentException("toSkip must be <= s.Length");
      string[] destinationArray = new string[s.Length - toSkip];
      if (destinationArray.Length > 0)
        Array.Copy((Array) s, toSkip, (Array) destinationArray, 0, destinationArray.Length);
      return destinationArray;
    }

    private static IList GetAssemblies()
    {
      ArrayList assemblies = new ArrayList();
      foreach (string file in Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "*.dll"))
      {
        if (AssemblyInfo.IsAssembly(file))
        {
          try
          {
            assemblies.Add((object) Assembly.LoadFrom(file));
          }
          catch (BadImageFormatException ex)
          {
          }
        }
      }
      return (IList) assemblies;
    }

    public static int Launch(string[] args)
    {
      if (args.Length > 0 && args[0].IndexOfAny(Path.InvalidPathChars) == -1)
      {
        if (args[0] == ".")
          return ConsoleLauncher.Launch(ConsoleLauncher.Skip(args, 1), (IEnumerable) ConsoleLauncher.GetAssemblies());
        string extension = Path.GetExtension(args[0]);
        string str = Path.Combine(".\\", args[0]);
        if ((string.Compare(extension, ".dll", true) == 0 || string.Compare(extension, ".exe", true) == 0) && AssemblyInfo.IsAssembly(str))
          return ConsoleLauncher.Launch(ConsoleLauncher.Skip(args, 1), (IEnumerable) new object[1]
          {
            (object) Assembly.LoadFrom(str)
          });
      }
      return ConsoleLauncher.Launch(args, (IEnumerable) new object[1]
      {
        (object) Assembly.GetExecutingAssembly()
      });
    }

    public static int Launch(string[] args, IEnumerable assemblies)
    {
      if (args.Length >= 1)
        return ConsoleLauncher.Launch(args[0], ConsoleLauncher.Skip(args, 1), assemblies);
      Console.WriteLine("You must specify the plug-in to execute. \r\n\r\n{0}", (object) ConsoleLauncher.GetPlugInList(assemblies));
      return ConsoleLauncher.Insufficient_Args;
    }

    private static ArrayList FindPlugIns(IEnumerable assemblies)
    {
      ArrayList plugIns = new ArrayList();
      foreach (Assembly assembly in assemblies)
        plugIns.AddRange((ICollection) assembly.GetCustomAttributes(typeof (CommandLineLaunchableAttribute), true));
      plugIns.Sort();
      return plugIns;
    }

    private static CommandLineLaunchableAttribute FindPlugIn(
      ArrayList plugIns,
      string keyword)
    {
      foreach (CommandLineLaunchableAttribute plugIn in plugIns)
      {
        if (string.Compare(keyword, plugIn.Keyword, true) == 0)
          return plugIn;
      }
      return (CommandLineLaunchableAttribute) null;
    }

    public static int Launch(string keyword, string[] remainingArgs) => ConsoleLauncher.Launch(keyword, remainingArgs, (IEnumerable) new object[1]
    {
      (object) Assembly.GetExecutingAssembly()
    });

    public static int Launch(string keyword, string[] remainingArgs, IEnumerable assemblies)
    {
      try
      {
        CommandLineLaunchableAttribute plugIn = ConsoleLauncher.FindPlugIn(ConsoleLauncher.FindPlugIns(assemblies), keyword);
        if (plugIn == null)
        {
          Console.WriteLine("No type was found for that keyword");
          return ConsoleLauncher.PlugIn_Not_Found;
        }
        MethodInfo method = plugIn.Type.GetMethod(plugIn.Function, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, (Binder) null, new Type[1]
        {
          typeof (string[])
        }, (ParameterModifier[]) null);
        if (method == null || method.ReturnType != typeof (int))
        {
          Console.WriteLine("The type found for that keyword ({0}) does not have a proper launch function.  It must take a string array and return an integer.", (object) plugIn.Type.FullName);
          return ConsoleLauncher.PlugIn_Not_Valid;
        }
        if (plugIn.GUI)
          ConsoleTools.FreeConsole();
        return (int) method.Invoke((object) null, new object[1]
        {
          (object) remainingArgs
        });
      }
      catch (Exception ex)
      {
        Console.WriteLine("Unexpected error: {0}\r\n{1}", (object) ex.GetBaseException().Message, (object) ex.GetBaseException().StackTrace);
        return -2;
      }
    }

    public static string PlugInList => ConsoleLauncher.GetPlugInList((IEnumerable) new object[1]
    {
      (object) Assembly.GetExecutingAssembly()
    });

    private static string CutAtSpace(string s, ref int curIndex, int maxCut, out bool needNewline)
    {
      int length1 = s.Length - curIndex;
      string str;
      if (length1 <= maxCut)
      {
        str = s.Substring(curIndex, length1);
        curIndex += length1;
        needNewline = length1 < maxCut;
      }
      else
      {
        int num = s.LastIndexOf(' ', curIndex + maxCut, maxCut);
        if (num == -1)
        {
          str = s.Substring(curIndex, maxCut);
          curIndex += maxCut;
          needNewline = false;
        }
        else
        {
          int length2 = num - curIndex;
          str = s.Substring(curIndex, length2);
          curIndex += length2 + 1;
          needNewline = length2 < maxCut;
        }
      }
      return str;
    }

    private static string TabbedInFormatForConsole(string prefix, string rest, int spaces)
    {
      if (rest.Length == 0)
        return prefix;
      int consoleWidth = ConsoleTools.GetConsoleWidth();
      StringBuilder stringBuilder = new StringBuilder(prefix, prefix.Length + rest.Length + (int) Math.Ceiling((double) (rest.Length / consoleWidth)) * (spaces + 2));
      int curIndex = 0;
      stringBuilder.Append(' ', Math.Max(0, spaces - prefix.Length));
      bool needNewline;
      stringBuilder.Append(ConsoleLauncher.CutAtSpace(rest, ref curIndex, consoleWidth - Math.Max(prefix.Length, spaces), out needNewline));
      int length = rest.Length;
      while (curIndex < length)
      {
        if (needNewline)
          stringBuilder.Append(Environment.NewLine);
        stringBuilder.Append(' ', spaces);
        stringBuilder.Append(ConsoleLauncher.CutAtSpace(rest, ref curIndex, consoleWidth - spaces, out needNewline));
      }
      return stringBuilder.ToString();
    }

    public static string GetPlugInList(IEnumerable assemblies)
    {
      StringBuilder stringBuilder = new StringBuilder();
      foreach (CommandLineLaunchableAttribute plugIn in ConsoleLauncher.FindPlugIns(assemblies))
      {
        if (plugIn.Description != "")
        {
          if (stringBuilder.Length != 0)
            stringBuilder.Append(Environment.NewLine);
          stringBuilder.Append(ConsoleLauncher.TabbedInFormatForConsole(string.Format("{0,-15}  -  ", (object) plugIn.Keyword), plugIn.Description, 20));
        }
      }
      return stringBuilder.ToString().Trim();
    }

    private class Tests : TestSet
    {
      public void Test()
      {
        StringWriter newOut1 = new StringWriter();
        TextWriter newOut2 = Console.Out;
        Console.SetOut((TextWriter) newOut1);
        try
        {
          Console.WriteLine();
          TestSet.Assert(ConsoleLauncher.Launch(new string[3]
          {
            "frameworktests.dll",
            "Boo",
            "442"
          }) == 442);
          TestSet.Assert(ConsoleLauncher.Launch(new string[3]
          {
            "frameworktests.dll",
            "Boo2",
            "442"
          }) == 452);
          TestSet.Assert(ConsoleLauncher.Launch(new string[3]
          {
            "frameworktests.dll",
            "BooNotThere",
            "442"
          }) == ConsoleLauncher.PlugIn_Not_Found);
          TestSet.Assert(ConsoleLauncher.Launch(new string[3]
          {
            "frameworktests.dll",
            "BooNot",
            "442"
          }) == ConsoleLauncher.PlugIn_Not_Valid);
          TestSet.Assert(ConsoleLauncher.Launch(new string[3]
          {
            "frameworktests.dll",
            "IAmHiding",
            "442"
          }) == 442);
        }
        finally
        {
          Console.SetOut(newOut2);
        }
        TestSet.Assert(newOut1.ToString() == "\r\nBoo launched\r\nBoo2 launched\r\nNo type was found for that keyword\r\n" + string.Format("The type found for that keyword ({0}) does not have a proper launch function.  It must take a string array and return an integer.", (object) "Sagian.ConsoleUtils.Tests.Test1") + "\r\nBoo launched\r\n", newOut1.ToString());
        string plugInList = ConsoleLauncher.GetPlugInList((IEnumerable) new object[1]
        {
          (object) Assembly.LoadFrom("frameworktests.dll")
        });
        string str = "012345678901234567890123456789  -  Verifies that a set of binaries work together\r\nBoo              -  Verifies that a set of binaries work together - Boo\r\nbOo2             -  This is the description of bOo2\r\nBooh             -  Verifies that a set of binaries work together - requires1234\r\nBoon             -  Verifies that a set of binaries work together -\r\n                    requires12345\r\nbOoNot           -  This is the description of bOoNot";
        TestSet.Assert(plugInList == str, plugInList);
      }
    }
  }
}
