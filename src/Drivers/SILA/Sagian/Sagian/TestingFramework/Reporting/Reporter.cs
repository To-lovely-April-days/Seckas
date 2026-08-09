
using Sagian.ConsoleUtils;
using Sagian.DataStructures;
using Sagian.IO;
using System;
using System.Collections;
using System.IO;
using System.Reflection;

namespace Sagian.TestingFramework.Reporting
{
  [Owner("Jason Parkhurst")]
  [Tested(false, Exempt = true)]
  internal class Reporter
  {
    private const string SHOW_ENUM = "/enum";
    private const string SHOW_TESTS = "/tests";
    private const string SHOW_NESTS = "/nested";

    private static bool IsNested(Type t) => t.IsNestedAssembly || t.IsNestedFamANDAssem || t.IsNestedFamily || t.IsNestedFamORAssem || t.IsNestedPrivate || t.IsNestedPublic;

    private static bool ForceShow(string[] args, string show)
    {
      foreach (string strB in args)
      {
        if (string.Compare(show, strB) == 0)
          return true;
      }
      return false;
    }

    private static int ConsoleMain(string[] args)
    {
      try
      {
        if (args.Length == 0)
        {
          Console.WriteLine("Usage: sc OwnerReport <paths and file masks> [/out=<output file>]\r\n\r\nPlace a ! before paths and files to skip.  For example: *.dll !sagian.dll\r\nThe output file is called owners.csv if you don't specify one\r\n\r\nExample:  sc OwnerReport . !sagian.dll /out=stuff.csv\r\n\r\nNote: Tests, enums and nested classes are always skipped.\r\n");
          return -1;
        }
        bool flag1 = Reporter.ForceShow(args, "/enum");
        bool flag2 = Reporter.ForceShow(args, "/tests");
        bool flag3 = Reporter.ForceShow(args, "/nested");
        using (StreamWriter streamWriter = new StreamWriter(ConsoleTools.FindPrefixArg("/out", args, "owners.csv"), false))
        {
          streamWriter.WriteLine("assembly,type,owner,tested?");
          foreach (string key in (IEnumerable) FileUtils.GetBinariesFromMasks(args).Keys)
          {
            try
            {
              ArrayList arrayList = new ArrayList((ICollection) Assembly.LoadFile(Path.GetFullPath(key)).GetTypes());
              arrayList.Sort((IComparer) new TypeCollectionSorter());
              foreach (Type type in arrayList)
              {
                if (!type.Name.StartsWith("<") && !type.Name.StartsWith("$$") && (type.IsClass || type.IsValueType) && !typeof (Delegate).IsAssignableFrom(type) && (flag1 || !type.IsEnum) && (flag3 || !Reporter.IsNested(type)) && (flag2 || !typeof (TestSet).IsAssignableFrom(type)))
                {
                  string owner = OwnerAttribute.GetOwner(type);
                  bool flag4 = TestedAttribute.IsTested(type);
                  streamWriter.WriteLine("{0},{1},{2},{3}", (object) Path.GetFileNameWithoutExtension(key), (object) type.FullName, (object) owner, flag4 ? (object) "true" : (object) "false");
                }
              }
            }
            catch (BadImageFormatException ex)
            {
            }
            catch (Exception ex)
            {
              Console.WriteLine("Skipping {0}: {1}", (object) key, (object) ex.Message);
            }
          }
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine("Failed: {0}", (object) ex.Message);
      }
      return 0;
    }
  }
}
