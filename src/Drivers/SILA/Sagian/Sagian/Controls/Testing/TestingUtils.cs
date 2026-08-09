
// Type: Sagian.Controls.Testing.TestingUtils




using Microsoft.CSharp;
using Microsoft.Win32;
using Sagian.TestingFramework;
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class TestingUtils
  {
    public static bool ShowInputDialog(
      ref string value,
      IWin32Window parent,
      string title,
      string infoText)
    {
      return ScalarInputForm.Show(ref value, parent, title, infoText);
    }

    public static bool ShowInputDialog(
      ref string value,
      IWin32Window parent,
      string title,
      string infoText,
      ScalarInputType inputType)
    {
      return ScalarInputForm.Show(ref value, parent, title, infoText, inputType);
    }

    public static bool ShowInputDialog(
      ref string value,
      IWin32Window parent,
      string title,
      string infoText,
      ScalarInputType inputType,
      bool showCancelButton)
    {
      return ScalarInputForm.Show(ref value, parent, title, infoText, inputType, showCancelButton);
    }

    public static bool ShowInputDialog(
      ref string value,
      IWin32Window parent,
      string title,
      string infoText,
      ScalarInputType inputType,
      bool showCancelButton,
      bool allowEmptyString)
    {
      return ScalarInputForm.Show(ref value, parent, title, infoText, inputType, showCancelButton, allowEmptyString);
    }

    public static string FormatCommandLine(params string[] args)
    {
      StringBuilder stringBuilder = new StringBuilder();
      bool flag = true;
      foreach (string str in args)
      {
        if (!flag)
          stringBuilder.Append(" ");
        flag = false;
        if (str.Trim().IndexOf(' ') >= 0)
          stringBuilder.AppendFormat("\"{0}\"", (object) str.Trim());
        else
          stringBuilder.Append(str);
      }
      return stringBuilder.ToString();
    }

    public static bool RunExternalProgram(
      string exeName,
      bool createNewWindow,
      out int exitCode,
      params string[] args)
    {
      ProcessStartInfo processStartInfo = new ProcessStartInfo(exeName, TestingUtils.FormatCommandLine(args));
      processStartInfo.CreateNoWindow = !createNewWindow;
      processStartInfo.WorkingDirectory = Path.GetDirectoryName(exeName);
      processStartInfo.UseShellExecute = false;
      Process process = new Process();
      process.StartInfo = processStartInfo;
      if (!process.Start())
      {
        exitCode = -1;
        return false;
      }
      process.WaitForExit();
      exitCode = process.ExitCode;
      return true;
    }

    public static bool RunExternalProgram(
      string exeName,
      bool createNewWindow,
      params string[] args)
    {
      return TestingUtils.RunExternalProgram(exeName, createNewWindow, out int _, args);
    }

    public static bool RunExternalProgram(string exeName, params string[] args) => TestingUtils.RunExternalProgram(exeName, true, out int _, args);

    public static void RunProgramAsynchronously(string exeName, params string[] args) => Process.Start(exeName, TestingUtils.FormatCommandLine(args));

    public static object GetRegistryKey(RegistryKey basePath, string path)
    {
      path = path.Replace('/', '\\');
      int length = path.LastIndexOf('\\');
      if (length < 0)
        return basePath.GetValue(path);
      string name1 = path.Substring(0, length);
      string name2 = path.Substring(length + 1);
      RegistryKey registryKey = basePath.OpenSubKey(name1);
      if (registryKey == null)
        return (object) null;
      try
      {
        return registryKey.GetValue(name2);
      }
      finally
      {
        registryKey.Close();
      }
    }

    public static string GetRegistryKeyAsString(RegistryKey basePath, string path)
    {
      object registryKey = TestingUtils.GetRegistryKey(basePath, path);
      return registryKey == null ? string.Empty : registryKey.ToString();
    }

    public static void ShowProgress(string title, string text, params string[] args) => GenericProgressForm.ShowProgress(title, text, args);

    public static void HideProgress() => GenericProgressForm.HideProgress();

    public static void SetProgress(double percent) => GenericProgressForm.Global.SetProgress(percent);

    public static void SetProgress(int current, int max) => GenericProgressForm.Global.SetProgress(current, max);

    public static object EvaluateExpression(string expr, string[] assemblies, params object[] args)
    {
      string source = string.Format("\r\n          namespace ExprNamespace\r\n          {{\r\n            public class ExprClass\r\n            {{\r\n              public static object EvalExpr(object[] args)\r\n              {{\r\n                return ({0});\r\n              }}\r\n            }}\r\n          }}\r\n        ", (object) expr);
      ICodeCompiler compiler = new CSharpCodeProvider().CreateCompiler();
      CompilerParameters options = new CompilerParameters();
      foreach (string assembly in assemblies)
      {
        string str = assembly;
        string directoryName = Path.GetDirectoryName(Application.ExecutablePath);
        if (!Path.IsPathRooted(assembly) && File.Exists(Path.Combine(directoryName, assembly)))
          str = Path.Combine(directoryName, assembly);
        options.ReferencedAssemblies.Add(str);
      }
      options.GenerateExecutable = false;
      options.GenerateInMemory = true;
      options.IncludeDebugInformation = true;
      CompilerResults compilerResults = compiler.CompileAssemblyFromSource(options, source);
      if (compilerResults.Errors.HasErrors)
      {
        StringBuilder stringBuilder = new StringBuilder();
        foreach (CompilerError error in (CollectionBase) compilerResults.Errors)
          stringBuilder.AppendFormat("{0}\r\n", (object) error.ErrorText);
        throw new Exception(string.Format("Evaluated expression has errors: {0}", (object) stringBuilder));
      }
      return compilerResults.CompiledAssembly.GetType("ExprNamespace.ExprClass").GetMethod("EvalExpr", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke((object) null, new object[1]
      {
        (object) args
      });
    }

    public static Assembly CompileAssembly(string code, string[] assemblies)
    {
      ICodeCompiler compiler = new CSharpCodeProvider().CreateCompiler();
      CompilerParameters options = new CompilerParameters();
      foreach (string assembly in assemblies)
      {
        string str = assembly;
        string directoryName = Path.GetDirectoryName(Application.ExecutablePath);
        if (!Path.IsPathRooted(assembly) && File.Exists(Path.Combine(directoryName, assembly)))
          str = Path.Combine(directoryName, assembly);
        options.ReferencedAssemblies.Add(str);
      }
      options.GenerateExecutable = false;
      options.GenerateInMemory = true;
      options.IncludeDebugInformation = true;
      CompilerResults compilerResults = compiler.CompileAssemblyFromSource(options, code);
      if (compilerResults.Errors.HasErrors)
      {
        StringBuilder stringBuilder = new StringBuilder();
        foreach (CompilerError error in (CollectionBase) compilerResults.Errors)
          stringBuilder.AppendFormat("{0}\r\n", (object) error.ErrorText);
        throw new Exception(string.Format("Code has errors: {0}", (object) stringBuilder));
      }
      return compilerResults.CompiledAssembly;
    }
  }
}
