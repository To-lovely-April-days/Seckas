
using Reflector.Disassembler;
using Sagian.ConsoleUtils;
using Sagian.DataStructures;
using Sagian.IO;
using System;
using System.Collections;
using System.IO;
using System.Reflection; 

namespace Sagian.TestingFramework.Reporting
{
  [Tested(false, Exempt = true)]
  [Owner("Jason Parkhurst")]
  internal class UsageList
  {
    private Hashtable UsedTypes = new Hashtable();
    private Assembly TargetAssembly = Assembly.GetExecutingAssembly();
    private int TypeCount = 0;
    private int MethodCount = 0;
    private DateTime LastScreenUpdate = DateTime.Now;
    private static Type Enum_Type = typeof (Enum);
    private static Type Delegate_Type = typeof (Delegate);

    private UsageList()
    {
    }

    private static string[] AddStrs(string[] strings)
    {
      string[] strArray = new string[strings.Length + 2];
      strings.CopyTo((Array) strArray, 0);
      strArray[strings.Length] = "!sagian.dll";
      strArray[strings.Length + 1] = "!sc.exe";
      return strArray;
    }

    //private static int ConsoleMain(string[] args)
    //{
    //  if (args.Length < 2)
    //  {
    //    Console.WriteLine("You must provide a project name and at least one path or file mask.\r\n\r\nUsage: SC UsageList <project name> <file paths/masks>\r\n\r\nInclude spaces between file paths, File paths can be like *.dll, paths can be like . or c:\\foo\r\nPlace a ! before ones to skip.  For example: !foo.dll\r\n\r\nSagian.dll and SC.exe are always skipped.\r\n\r\nThe output file is always names usage.csv.\r\n");
    //    return -5;
    //  }
    //  UsageList usageList = new UsageList();
    //  ArrayList arrayList = new ArrayList(FileUtils.GetBinariesFromMasks(UsageList.AddStrs(args), 1).Keys);
    //  arrayList.Sort((IComparer) new UsageList.FilenameSorter());
    //  foreach (string file in arrayList)
    //    usageList.ProcessFile(file);
    //  using (StreamWriter streamWriter = new StreamWriter(ConsoleTools.FindPrefixArg("/out", args, "usage.csv"), false))
    //  {
    //    streamWriter.WriteLine("Used Namespace,Used Type,Used Owner,User Project,User Assembly,User Namespace,User Type,User Owner,Tested?,Manual Tests?");
    //    foreach (DictionaryEntry dictionaryEntry in SortingHelp.Sort(new ArrayList((ICollection) usageList.UsedTypes), (IComparer) new UsageList.DictTypeCollectionSorter()))
    //    {
    //      Type key = (Type) dictionaryEntry.Key;
    //      foreach (object obj in SortingHelp.Sort(new ArrayList(((IDictionary) dictionaryEntry.Value).Keys), (IComparer) new UsageList.TypeAndAssemblySorter()))
    //      {
    //        streamWriter.Write("{0},{1},{2},", (object) key.Namespace, (object) key.Name, (object) OwnerAttribute.GetOwner(key));
    //        if (obj is Type)
    //        {
    //          Type type = (Type) obj;
    //          streamWriter.Write("{0},{1},{2},{3},{4},", (object) args[0], (object) type.Assembly.GetName().Name, (object) type.Namespace, (object) type.Name, (object) OwnerAttribute.GetOwner(type));
    //        }
    //        else
    //        {
    //          Assembly assembly = (Assembly) obj;
    //          streamWriter.Write("{0},,,,", (object) assembly.GetName().Name);
    //        }
    //        streamWriter.WriteLine("{0},{1}", (object) TestedAttribute.IsTested(key), (object) TestedAttribute.TypeRequiresManualTesting(key));
    //      }
    //    }
    //  }
    //  if (!ConsoleTools.LaunchedFromCommandPrompt)
    //  {
    //    ConsoleTools.FreeConsole();
    //    int num = (int) MessageBox.Show("Done.");
    //  }
    //  return 0;
    //}

    private static bool IsNested(Type t) => t.IsNestedAssembly || t.IsNestedFamANDAssem || t.IsNestedFamily || t.IsNestedFamORAssem || t.IsNestedPrivate || t.IsNestedPublic;

    private void TypeReferenced(Type type, object by)
    {
      if (type == null || by == null || type.Assembly != this.TargetAssembly || type.IsSubclassOf(typeof (Delegate)) || type.IsSubclassOf(typeof (Enum)) || UsageList.IsNested(type))
        return;
      IDictionary dictionary = (IDictionary) this.UsedTypes[(object) type];
      if (dictionary == null)
      {
        dictionary = (IDictionary) new Hashtable();
        this.UsedTypes[(object) type] = (object) dictionary;
      }
      dictionary[by] = (object) null;
    }

    private bool NeedScreenUpdate => (DateTime.Now - this.LastScreenUpdate).TotalSeconds > 1.0;

    private void DidScreenUpdate() => this.LastScreenUpdate = DateTime.Now;

    private void PokeProgress()
    {
      if (!this.NeedScreenUpdate)
        return;
      Console.Write(".");
      this.DidScreenUpdate();
    }

    private void ReportProblem(Type type, MethodBase method, Exception x) => Console.WriteLine("Error examining {0}.{1}: {2}", (object) type.FullName, (object) method.Name, (object) x.GetBaseException().Message);

    private void ReportProblem(string assembly, string problem) => Console.WriteLine(string.Format("\r\nProblem detected in {0}: {1}", (object) assembly, (object) problem));

    private void ProcessFile(string file)
    {
      try
      {
        Assembly from = Assembly.Load(Path.GetFileNameWithoutExtension(file));
        foreach (Attribute customAttribute in from.GetCustomAttributes(true))
          this.ProcessAttribute(customAttribute, (object) from);
        ArrayList arrayList = new ArrayList((ICollection) from.GetTypes());
        arrayList.Sort((IComparer) new TypeCollectionSorter());
        foreach (Type type in arrayList)
        {
          if ((type.IsClass || type.IsInterface || type.IsValueType) && type.FullName.IndexOf("<PrivateImplementationDetails>") == -1)
            this.ProcessType(type);
        }
      }
      catch (BadImageFormatException ex)
      {
      }
      catch (Exception ex)
      {
        this.ReportProblem(Path.GetFileNameWithoutExtension(file), string.Format("\r\nUnable to load assembly: {0}", (object) ex.Message));
      }
    }

    private void ProcessAttribute(Attribute att, object from)
    {
      foreach (FieldInfo field in att.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic))
      {
        object obj = field.GetValue((object) att);
        if (obj is Type)
          this.TypeReferenced((Type) obj, from);
      }
    }

    private void ProcessBaseClasses(Type type)
    {
      for (Type type1 = type; type1 != null; type1 = type1.BaseType)
        this.TypeReferenced(type1, (object) type);
    }

    private void ProcessType(Type type)
    {
      try
      {
        ++this.TypeCount;
        this.ProcessBaseClasses(type);
        foreach (Attribute customAttribute in type.GetCustomAttributes(false))
          this.ProcessAttribute(customAttribute, (object) type);
        ModuleReader moduleReader = new ModuleReader(type.Module, (IAssemblyProvider) new AssemblyProvider());
        foreach (MethodBase method in type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
        {
          try
          {
            this.PokeProgress();
            this.ProcessMethod(moduleReader.GetMethodBody(method), method, type.IsInterface ? (ModuleReader) null : moduleReader);
          }
          catch (Exception ex)
          {
            this.ReportProblem(type, method, ex);
          }
        }
        foreach (ConstructorInfo constructor in type.GetConstructors(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
        {
          try
          {
            this.PokeProgress();
            this.ProcessMethod(moduleReader.GetMethodBody((MethodBase) constructor), (MethodBase) constructor, type.IsInterface ? (ModuleReader) null : moduleReader);
          }
          catch (Exception ex)
          {
            this.ReportProblem(type, (MethodBase) constructor, ex);
          }
        }
      }
      catch (Exception ex)
      {
        this.ReportProblem(type.Assembly.GetName().Name, string.Format("Unable to process type {0}: {1}", (object) type.FullName, (object) ex.Message));
      }
    }

    private void ProcessMethod(Reflector.Disassembler.MethodBody methodBody, MethodBase methodBase, ModuleReader reader)
    {
      foreach (Attribute customAttribute in methodBase.GetCustomAttributes(false))
        this.ProcessAttribute(customAttribute, (object) methodBase.DeclaringType);
      ++this.MethodCount;
      if (methodBody == null)
        return;
      foreach (Instruction instruction in methodBody.GetInstructions())
      {
        object operand = instruction.Operand;
        switch (operand)
        {
          case Type _:
            this.TypeReferenced((Type) instruction.Operand, (object) methodBase.DeclaringType);
            break;
          case MemberInfo _:
            MemberInfo memberInfo = (MemberInfo) operand;
            switch (memberInfo)
            {
              case MethodBase _:
                this.TypeReferenced(memberInfo.DeclaringType, (object) methodBase.DeclaringType);
                continue;
              case FieldInfo _:
                this.TypeReferenced(((FieldInfo) memberInfo).FieldType, (object) methodBase.DeclaringType);
                continue;
              default:
                continue;
            }
        }
      }
      foreach (ExceptionHandler exception in methodBody.GetExceptions())
        this.TypeReferenced(exception.CatchType, (object) methodBase.DeclaringType);
    }

    private class FilenameSorter : IComparer
    {
      public int Compare(object x, object y) => string.Compare(Path.GetFileName((string) x), Path.GetFileName((string) y), true);
    }

    private class DictTypeCollectionSorter : IComparer
    {
      public int Compare(object x, object y)
      {
        DictionaryEntry dictionaryEntry = (DictionaryEntry) x;
        string fullName1 = ((Type) dictionaryEntry.Key).FullName;
        dictionaryEntry = (DictionaryEntry) y;
        string fullName2 = ((Type) dictionaryEntry.Key).FullName;
        return string.Compare(fullName1, fullName2, true);
      }
    }

    private class TypeAndAssemblySorter : IComparer
    {
      private static string ThingToString(object a) => a is Type ? ((Type) a).FullName : ((Assembly) a).GetName().Name;

      public int Compare(object x, object y) => string.Compare(UsageList.TypeAndAssemblySorter.ThingToString(x), UsageList.TypeAndAssemblySorter.ThingToString(y), true);
    }
  }
}
