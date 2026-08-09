
using Reflector.Disassembler;
using Sagian.IO;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Diagnostics.SymbolStore;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

namespace Sagian.Diagnostics
{
  //[Owner("Jason Parkhurst")]
  //[Tested(false)]
  //internal class HarmonyChecker
  //{
  //  private static string[] Args;
  //  private static bool SummaryOnly = false;
  //  private static bool ReturnValueOnly = false;
  //  private static int TypeCount = 0;
  //  private static int MethodCount = 0;
  //  private static HarmonyChecker.SymbolProvider Symbols = new HarmonyChecker.SymbolProvider();
  //  private static HybridDictionary BadAssemblies = new HybridDictionary(true);
  //  private static DateTime LastScreenUpdate = DateTime.Now;
  //  private static StringDictionary _Files;
  //  private static Type Enum_Type = typeof (Enum);
  //  private static Type Delegate_Type = typeof (Delegate);

  //  private static int ConsoleMain(string[] args)
  //  {
  //    HarmonyChecker.Args = args;
  //    try
  //    {
  //      HarmonyChecker.SummaryOnly = HarmonyChecker.FindArg("/summary", args);
  //      HarmonyChecker.ReturnValueOnly = HarmonyChecker.FindArg("/returnvalueonly", args);
  //      HarmonyChecker.Go();
  //      if (HarmonyChecker.SummaryOnly)
  //      {
  //        HarmonyChecker.PokeProgress();
  //        Console.WriteLine();
  //        foreach (string key in (IEnumerable) HarmonyChecker.BadAssemblies.Keys)
  //          Console.WriteLine(key);
  //      }
  //      if (!HarmonyChecker.ReturnValueOnly)
  //        Console.WriteLine(string.Format("\r\nDone ({0} classes, {1} functions examined)", (object) HarmonyChecker.TypeCount, (object) HarmonyChecker.MethodCount));
  //    }
  //    catch (Exception ex)
  //    {
  //      Console.WriteLine(ex.Message);
  //      HarmonyChecker.Pause();
  //      return 1;
  //    }
  //    HarmonyChecker.Pause();
  //    return HarmonyChecker.BadAssemblies.Count;
  //  }

  //  private static void Pause()
  //  {
  //    if (HarmonyChecker.ReturnValueOnly || HarmonyChecker.FindArg("/nopause", HarmonyChecker.Args))
  //      return;
  //    Console.ReadLine();
  //  }

  //  private static bool FindArg(string sArgToFind, string[] Args)
  //  {
  //    foreach (string strB in Args)
  //    {
  //      if (string.Compare(sArgToFind, strB, true) == 0)
  //        return true;
  //    }
  //    return false;
  //  }

  //  private static void ReportProblem(string assembly, string problem)
  //  {
  //    HarmonyChecker.BadAssemblies[(object) assembly] = (object) string.Empty;
  //    if (HarmonyChecker.SummaryOnly || HarmonyChecker.ReturnValueOnly)
  //      return;
  //    Console.WriteLine(string.Format("\r\nProblem detected in {0}: {1}", (object) assembly, (object) problem));
  //  }

  //  private static void ReportProblem(
  //    Type type,
  //    MethodBase method,
  //    ModuleReader reader,
  //    Exception x)
  //  {
  //    string result = type.IsInterface || !HarmonyChecker.Symbols.GetCodeLocation(method, reader, out result) ? "" : " " + result;
  //    HarmonyChecker.ReportProblem(type.Assembly.GetName().Name, string.Format("{0}.{1}{2}: {3}", (object) method.DeclaringType.FullName, (object) method.Name, (object) result, (object) x.Message));
  //  }

  //  private static string[] GetFilesFromMask(string mask)
  //  {
  //    string path = Path.GetDirectoryName(mask);
  //    if (path == "")
  //      path = ".";
  //    return Directory.GetFiles(path, Path.GetFileName(mask));
  //  }

  //  private static bool NeedScreenUpdate => (DateTime.Now - HarmonyChecker.LastScreenUpdate).TotalSeconds > 1.0;

  //  private static void DidScreenUpdate() => HarmonyChecker.LastScreenUpdate = DateTime.Now;

  //  private static void PokeProgress()
  //  {
  //    if (HarmonyChecker.SummaryOnly || !HarmonyChecker.NeedScreenUpdate)
  //      return;
  //    Console.Write(".");
  //    HarmonyChecker.DidScreenUpdate();
  //  }

  //  private static StringDictionary Files
  //  {
  //    get
  //    {
  //      if (HarmonyChecker._Files == null)
  //        HarmonyChecker._Files = FileUtils.GetBinariesFromMasks(HarmonyChecker.Args);
  //      return HarmonyChecker._Files;
  //    }
  //  }

  //  private static void ProcessType(Type type)
  //  {
  //    if (HarmonyChecker.Enum_Type.IsAssignableFrom(type) || HarmonyChecker.Delegate_Type.IsAssignableFrom(type))
  //      return;
  //    ++HarmonyChecker.TypeCount;
  //    try
  //    {
  //      ModuleReader reader = new ModuleReader(type.Module, (IAssemblyProvider) new HarmonyChecker.AssemblyProvider());
  //      foreach (MethodBase method in type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
  //      {
  //        try
  //        {
  //          HarmonyChecker.PokeProgress();
  //          HarmonyChecker.ProcessMethod(reader.GetMethodBody(method), method, type.IsInterface ? (ModuleReader) null : reader);
  //        }
  //        catch (Exception ex)
  //        {
  //          HarmonyChecker.ReportProblem(type, method, reader, ex);
  //        }
  //      }
  //      foreach (ConstructorInfo constructor in type.GetConstructors(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
  //      {
  //        try
  //        {
  //          HarmonyChecker.PokeProgress();
  //          HarmonyChecker.ProcessMethod(reader.GetMethodBody((MethodBase) constructor), (MethodBase) constructor, type.IsInterface ? (ModuleReader) null : reader);
  //        }
  //        catch (Exception ex)
  //        {
  //          HarmonyChecker.ReportProblem(type, (MethodBase) constructor, reader, ex);
  //        }
  //      }
  //    }
  //    catch (Exception ex)
  //    {
  //      HarmonyChecker.ReportProblem(type.Assembly.GetName().Name, string.Format("Unable to process type {0}: {1}", (object) type.FullName, (object) ex.Message));
  //    }
  //  }

  //  private static bool IsNestedIn(Type type, Type inType)
  //  {
  //    if (inType.GetNestedType(type.Name, BindingFlags.Public | BindingFlags.NonPublic) != null)
  //      return true;
  //    foreach (Type nestedType in inType.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
  //    {
  //      if (HarmonyChecker.IsNestedIn(type, nestedType))
  //        return true;
  //    }
  //    return false;
  //  }

  //  private static void WriteAccessError(
  //    string assembly,
  //    MethodBase methodBase,
  //    MemberInfo method,
  //    string why,
  //    ModuleReader reader)
  //  {
  //    HarmonyChecker.ReportProblem(assembly, string.Format("method {0}.{1} accesses {2}.{3}{4}.", (object) methodBase.DeclaringType.FullName, (object) methodBase.Name, (object) method.DeclaringType.FullName, (object) method.Name, (object) why));
  //  }

  //  private static bool TypeIsNested(Type t) => t.IsNestedAssembly | t.IsNestedFamANDAssem || t.IsNestedFamily || t.IsNestedFamORAssem || t.IsNestedPrivate || t.IsNestedPublic;

  //  private static void ProcessMethod(
  //    Reflector.Disassembler.MethodBody methodBody,
  //    MethodBase methodBase,
  //    ModuleReader reader)
  //  {
  //    ++HarmonyChecker.MethodCount;
  //    string name = methodBase.DeclaringType.Assembly.GetName().Name;
  //    bool flag = HarmonyChecker.TypeIsNested(methodBase.DeclaringType);
  //    if (methodBody != null)
  //    {
  //      foreach (Instruction instruction in methodBody.GetInstructions())
  //      {
  //        try
  //        {
  //          object operand1 = instruction.Operand;
  //          switch (operand1)
  //          {
  //            case Type _:
  //              Type operand2 = (Type) instruction.Operand;
  //              continue;
  //            case MemberInfo _:
  //              MemberInfo method = (MemberInfo) operand1;
  //              if (method.DeclaringType != methodBase.DeclaringType)
  //              {
  //                if (!flag)
  //                {
  //                  bool isPrivate;
  //                  bool isFamily;
  //                  bool isAssembly;
  //                  bool familyAndAssembly;
  //                  bool familyOrAssembly;
  //                  switch (method)
  //                  {
  //                    case MethodBase _:
  //                      MethodBase methodBase1 = (MethodBase) method;
  //                      isPrivate = methodBase1.IsPrivate;
  //                      isFamily = methodBase1.IsFamily;
  //                      isAssembly = methodBase1.IsAssembly;
  //                      familyAndAssembly = methodBase1.IsFamilyAndAssembly;
  //                      familyOrAssembly = methodBase1.IsFamilyOrAssembly;
  //                      if (methodBase1.DeclaringType != null)
  //                        break;
  //                      continue;
  //                    case FieldInfo _:
  //                      FieldInfo fieldInfo = (FieldInfo) method;
  //                      isPrivate = fieldInfo.IsPrivate;
  //                      isFamily = fieldInfo.IsFamily;
  //                      isAssembly = fieldInfo.IsAssembly;
  //                      familyAndAssembly = fieldInfo.IsFamilyAndAssembly;
  //                      familyOrAssembly = fieldInfo.IsFamilyOrAssembly;
  //                      if (fieldInfo.DeclaringType != null)
  //                        break;
  //                      continue;
  //                    default:
  //                      continue;
  //                  }
  //                  if (isPrivate)
  //                  {
  //                    if (method.DeclaringType != methodBase.DeclaringType)
  //                    {
  //                      HarmonyChecker.WriteAccessError(name, methodBase, method, ", which is a private member", reader);
  //                      continue;
  //                    }
  //                    continue;
  //                  }
  //                  if (isFamily)
  //                  {
  //                    if (!method.DeclaringType.IsAssignableFrom(methodBase.DeclaringType))
  //                    {
  //                      HarmonyChecker.WriteAccessError(name, methodBase, method, ", which is a protected member", reader);
  //                      continue;
  //                    }
  //                    continue;
  //                  }
  //                  if (isAssembly)
  //                  {
  //                    if (method.DeclaringType.Assembly != methodBase.DeclaringType.Assembly)
  //                    {
  //                      HarmonyChecker.WriteAccessError(name, methodBase, method, ", which is an internal member", reader);
  //                      continue;
  //                    }
  //                    continue;
  //                  }
  //                  if (familyAndAssembly)
  //                  {
  //                    if (method.DeclaringType.IsAssignableFrom(methodBase.DeclaringType))
  //                    {
  //                      if (method.DeclaringType.Assembly == methodBase.DeclaringType.Assembly)
  //                        continue;
  //                    }
  //                    HarmonyChecker.WriteAccessError(name, methodBase, method, ", which is a protected internal member", reader);
  //                    continue;
  //                  }
  //                  if (familyOrAssembly)
  //                  {
  //                    if (method.DeclaringType.Assembly != methodBase.DeclaringType.Assembly)
  //                    {
  //                      if (!method.DeclaringType.IsAssignableFrom(methodBase.DeclaringType))
  //                      {
  //                        HarmonyChecker.WriteAccessError(name, methodBase, method, ", which is a protected internal member", reader);
  //                        continue;
  //                      }
  //                      continue;
  //                    }
  //                    continue;
  //                  }
  //                  continue;
  //                }
  //                continue;
  //              }
  //              continue;
  //            default:
  //              continue;
  //          }
  //        }
  //        catch (Exception ex)
  //        {
  //          string result;
  //          if (HarmonyChecker.Symbols.GetCodeLineAndColumn(methodBase, reader, instruction.Offset, out result))
  //            throw new Exception(result + " - " + ex.Message);
  //          throw;
  //        }
  //      }
  //      foreach (Reflector.Disassembler.ExceptionHandler exception in methodBody.GetExceptions())
  //        GC.KeepAlive(exception.CatchType == null ? (object) (string) null : (object) exception.CatchType.FullName);
  //    }
  //    if (!methodBase.IsVirtual || (methodBase.Attributes & MethodAttributes.VtableLayoutMask) != MethodAttributes.PrivateScope)
  //      return;
  //    Type baseType = methodBase.DeclaringType.BaseType;
  //    ParameterInfo[] parameters = methodBase.GetParameters();
  //    Type[] types = new Type[parameters.Length];
  //    for (int index = 0; index < parameters.Length; ++index)
  //      types[index] = parameters[index].ParameterType;
  //    MethodInfo method1 = baseType.GetMethod(methodBase.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, (Binder) null, types, (ParameterModifier[]) null);
  //    if (method1 != null)
  //    {
  //      if (method1.IsVirtual)
  //        return;
  //      HarmonyChecker.ReportProblem(name, string.Format("method {0}.{1} is marked as override, but the function in {2} to be overriden is not virtual.", (object) methodBase.DeclaringType.FullName, (object) methodBase.Name, (object) method1.DeclaringType.FullName));
  //    }
  //    else
  //    {
  //      foreach (Type type in methodBase.DeclaringType.GetInterfaces())
  //      {
  //        method1 = type.GetMethod(methodBase.Name, BindingFlags.Instance | BindingFlags.Public, (Binder) null, types, (ParameterModifier[]) null);
  //        if (method1 != null)
  //          break;
  //      }
  //      if (method1 != null)
  //        return;
  //      HarmonyChecker.ReportProblem(name, string.Format("method {0}.{1} is marked as override, but no function to override was found in its base classes.", (object) methodBase.DeclaringType.FullName, (object) methodBase.Name));
  //    }
  //  }

  //  private static void ProcessFile(string file)
  //  {
  //    try
  //    {
  //      foreach (Type type in Assembly.Load(Path.GetFileNameWithoutExtension(file)).GetTypes())
  //      {
  //        if ((type.IsClass || type.IsInterface || type.IsValueType) && type.FullName.IndexOf("<PrivateImplementationDetails>") == -1)
  //          HarmonyChecker.ProcessType(type);
  //      }
  //    }
  //    catch (BadImageFormatException ex)
  //    {
  //    }
  //    catch (Exception ex)
  //    {
  //      HarmonyChecker.ReportProblem(Path.GetFileNameWithoutExtension(file), string.Format("\r\nUnable to load assembly: {0}", (object) ex.Message));
  //    }
  //  }

  //  private static void Go()
  //  {
  //    foreach (string key in (IEnumerable) HarmonyChecker.Files.Keys)
  //      HarmonyChecker.ProcessFile(key);
  //  }

  //  private static string InstructionToString(Instruction inst)
  //  {
  //    OpCode code = inst.Code;
  //    object operand = inst.Operand;
  //    StringBuilder stringBuilder = new StringBuilder(code.Name);
  //    stringBuilder.Append(" ");
  //    if (operand != null)
  //    {
  //      switch (code.OperandType)
  //      {
  //        case OperandType.InlineBrTarget:
  //        case OperandType.ShortInlineBrTarget:
  //          int num = (int) operand;
  //          stringBuilder.Append("L_" + num.ToString("x4"));
  //          break;
  //        case OperandType.InlineField:
  //        case OperandType.InlineMethod:
  //        case OperandType.InlineSig:
  //        case OperandType.InlineTok:
  //        case OperandType.InlineType:
  //          switch (operand)
  //          {
  //            case Type _:
  //              stringBuilder.Append((object) (Type) operand);
  //              break;
  //            case MemberInfo _:
  //              MemberInfo memberInfo = (MemberInfo) operand;
  //              if (memberInfo.DeclaringType != null)
  //              {
  //                stringBuilder.Append((object) memberInfo.DeclaringType);
  //                stringBuilder.Append("::");
  //              }
  //              stringBuilder.Append((object) memberInfo);
  //              break;
  //            default:
  //              stringBuilder.Append("<UNKNOWN>");
  //              break;
  //          }
  //          break;
  //        case OperandType.InlineI:
  //        case OperandType.InlineI8:
  //        case OperandType.InlineR:
  //        case OperandType.ShortInlineI:
  //        case OperandType.ShortInlineR:
  //          stringBuilder.Append(operand.ToString());
  //          break;
  //        case OperandType.InlineString:
  //          stringBuilder.Append("\"" + operand.ToString() + "\"");
  //          break;
  //        case OperandType.InlineSwitch:
  //          stringBuilder.Append("(");
  //          int[] numArray = (int[]) operand;
  //          for (int index = 0; index < numArray.Length; ++index)
  //          {
  //            if (index != 0)
  //              stringBuilder.Append(", ");
  //            stringBuilder.Append("L_" + numArray[index].ToString("x4"));
  //          }
  //          stringBuilder.Append(")");
  //          break;
  //        case OperandType.InlineVar:
  //        case OperandType.ShortInlineVar:
  //          switch (operand)
  //          {
  //            case int _:
  //              stringBuilder.Append("V_" + operand.ToString());
  //              break;
  //            case ParameterInfo _:
  //              ParameterInfo parameterInfo = (ParameterInfo) operand;
  //              stringBuilder.Append(parameterInfo.Name != null ? parameterInfo.Name : "A_" + (object) parameterInfo.Position);
  //              break;
  //          }
  //          break;
  //      }
  //    }
  //    return stringBuilder.ToString();
  //  }

  //  private class SymbolProvider
  //  {
  //    private static Guid IID_IMetadataImport = new Guid("7DAC8207-D3AE-4c75-9B67-92801A497D44");
  //    private IMetaDataDispenser MDD;
  //    private Hashtable AssemblyToReader = new Hashtable();
  //    private FieldInfo MetaDataField;
  //    private MethodInfo GetMethodTokenFunc;

  //    public SymbolProvider() => this.MDD = (IMetaDataDispenser) Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("e5cb7a31-7512-11d2-89ce-0080c792e5d8")));

  //    private ISymbolReader GetReader(Assembly a)
  //    {
  //      ISymbolReader reader;
  //      if (!this.AssemblyToReader.Contains((object) a))
  //      {
  //        string str = a.CodeBase.Replace("file:///", "");
  //        IntPtr ppIUnk;
  //        this.MDD.OpenScope(str, 0U, ref HarmonyChecker.SymbolProvider.IID_IMetadataImport, out ppIUnk);
  //        ISymbolBinder symbolBinder = (ISymbolBinder) new System.Diagnostics.SymbolStore.SymBinder();
  //        try
  //        {
  //          reader = symbolBinder.GetReader(ppIUnk.ToInt32(), str, Path.GetDirectoryName(str));
  //        }
  //        catch
  //        {
  //          reader = (ISymbolReader) null;
  //        }
  //        this.AssemblyToReader[(object) a] = (object) reader;
  //      }
  //      else
  //        reader = (ISymbolReader) this.AssemblyToReader[(object) a];
  //      return reader;
  //    }

  //    private SymbolToken GetMethodToken(MethodBase method, ModuleReader mr)
  //    {
  //      if (this.MetaDataField == null)
  //        this.MetaDataField = typeof (ModuleReader).GetField("metaData", BindingFlags.Instance | BindingFlags.NonPublic);
  //      object obj = this.MetaDataField.GetValue((object) mr);
  //      if (this.GetMethodTokenFunc == null)
  //        this.GetMethodTokenFunc = obj.GetType().GetMethod(nameof (GetMethodToken), BindingFlags.Instance | BindingFlags.NonPublic);
  //      return new SymbolToken((int) this.GetMethodTokenFunc.Invoke(obj, new object[1]
  //      {
  //        (object) method
  //      }));
  //    }

  //    public ISymbolMethod GetSymbolMethod(MethodBase method, ModuleReader mr)
  //    {
  //      ISymbolReader reader = this.GetReader(method.ReflectedType.Assembly);
  //      if (reader == null)
  //        return (ISymbolMethod) null;
  //      SymbolToken methodToken = this.GetMethodToken(method, mr);
  //      return reader.GetMethod(methodToken);
  //    }

  //    public bool GetCodeLocation(MethodBase method, ModuleReader mr, out string result)
  //    {
  //      ISymbolMethod symbolMethod = this.GetSymbolMethod(method, mr);
  //      if (symbolMethod == null)
  //      {
  //        result = "";
  //        return false;
  //      }
  //      int sequencePointCount = symbolMethod.SequencePointCount;
  //      int[] offsets = new int[sequencePointCount];
  //      int[] lines = new int[sequencePointCount];
  //      int[] columns = new int[sequencePointCount];
  //      int[] endLines = new int[sequencePointCount];
  //      int[] endColumns = new int[sequencePointCount];
  //      ISymbolDocument[] documents = new ISymbolDocument[sequencePointCount];
  //      symbolMethod.GetSequencePoints(offsets, documents, lines, columns, endLines, endColumns);
  //      result = documents[0].URL;
  //      return true;
  //    }

  //    public bool GetCodeLineAndColumn(
  //      MethodBase method,
  //      ModuleReader mr,
  //      int offset,
  //      out string result)
  //    {
  //      ISymbolMethod symbolMethod = this.GetSymbolMethod(method, mr);
  //      if (symbolMethod == null)
  //      {
  //        result = "";
  //        return false;
  //      }
  //      int sequencePointCount = symbolMethod.SequencePointCount;
  //      if (sequencePointCount == 0)
  //      {
  //        result = "";
  //        return false;
  //      }
  //      int[] offsets = new int[sequencePointCount];
  //      int[] lines = new int[sequencePointCount];
  //      int[] columns = new int[sequencePointCount];
  //      int[] endLines = new int[sequencePointCount];
  //      int[] endColumns = new int[sequencePointCount];
  //      ISymbolDocument[] documents = new ISymbolDocument[sequencePointCount];
  //      symbolMethod.GetSequencePoints(offsets, documents, lines, columns, endLines, endColumns);
  //      int index1 = 0;
  //      for (int index2 = 0; index2 < sequencePointCount && offsets[index2] <= offset; ++index2)
  //        index1 = index2;
  //      result = string.Format("line {0}, column {1}", (object) lines[index1], (object) columns[index1]);
  //      return true;
  //    }
  //  }

  //  private class AssemblyProvider : IAssemblyProvider
  //  {
  //    public Assembly Load(string assemblyName) => Assembly.Load(assemblyName);

  //    public Assembly[] GetAssemblies() => throw new NotImplementedException();
  //  }
  //}
}
