
// Type: Sagian.Controls.Testing.TestingScript




using Microsoft.CSharp;
using Sagian.TestingFramework;
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class TestingScript
  {
    public static readonly string ClassName = "TestingScriptClass";
    public static readonly string NamespaceName = "TestingScriptNamespace";
    public StringBuilder Code = new StringBuilder();
    private StringCollection Assemblies = new StringCollection();
    private ICodeCompiler Compiler;
    private Assembly CompiledAssembly;
    private object _TheObject;
    private CodeMap CodeMappings = new CodeMap();
    private StringCollection InlineMethods = new StringCollection();

    public static string FullTypeName => string.Format("{0}.{1}", (object) TestingScript.NamespaceName, (object) TestingScript.ClassName);

    public object TheObject
    {
      get => this._TheObject;
      set => this._TheObject = value;
    }

    public static string[] DefaultAssemblies => new string[1]
    {
      "System.Windows.Forms.dll"
    };

    public void Initialize(
      TestPlanContext context,
      StepCollection setupSteps,
      StepCollection planSteps)
    {
      this.Assemblies.Add(Assembly.GetExecutingAssembly().Location);
      foreach (string assembly in context.Assemblies)
        this.Assemblies.Add(assembly);
      foreach (string defaultAssembly in TestingScript.DefaultAssemblies)
      {
        if (!this.ReferencesAssembly(defaultAssembly))
          this.Assemblies.Add(defaultAssembly);
      }
      string str = TestingScript.BuildCommaSeparatedList(context.Parameters);
      this.Code.Append("using System;\r\n");
      this.Code.Append("using System.Windows.Forms;\r\n");
      this.Code.Append("using Sagian.Controls.Testing;\r\n");
      this.Code.Append(context.Header);
      this.Code.Append(Environment.NewLine);
      this.Code.AppendFormat("namespace {0} {{\r\n", (object) TestingScript.NamespaceName);
      this.Code.AppendFormat("  [Serializable]\r\n");
      this.Code.AppendFormat("  public class {0}\r\n", (object) TestingScript.ClassName);
      this.Code.AppendFormat("  {{\r\n");
      this.Code.AppendFormat("{0}\r\n", (object) context.ExtraCode);
      this.Code.AppendFormat("       [NonSerialized] public IWin32Window ParentForm;\r\n");
      this.Code.AppendFormat("       [NonSerialized] public string TestPlanDirectory;\r\n");
      foreach (ParameterInfo parameter in (CollectionBase) context.Parameters)
        this.Code.AppendFormat("       [NonSerialized] public {0} {1};\r\n", (object) parameter.Type, (object) parameter.Name);
      this.Code.AppendFormat("       private bool ThrowExceptionOnFailedAssert = true;\r\n");
      this.Code.AppendFormat("    public {0}() {{ }}\r\n", (object) TestingScript.ClassName);
      this.Code.AppendFormat("    public void SetParameters({0})\r\n", (object) str);
      this.Code.AppendFormat("    {{\r\n");
      foreach (ParameterInfo parameter in (CollectionBase) context.Parameters)
        this.Code.AppendFormat("       this.{0} = {0};\r\n", (object) parameter.Name);
      this.Code.AppendFormat("    }}\r\n");
      for (int index = 0; index < this.InlineMethods.Count; ++index)
      {
        string inlineMethod = this.InlineMethods[index];
        this.Code.AppendFormat("    public object Inline_{0}()\r\n", (object) index);
        this.Code.AppendFormat("    {{\r\n");
        this.Code.AppendFormat("      {0}\r\n", (object) inlineMethod);
        this.Code.AppendFormat("    }}\r\n");
      }
      this.Code.Append(this.BuildMethods(setupSteps, "Setup"));
      this.Code.Append(this.BuildMethods(planSteps, "Step"));
      this.Code.AppendFormat("  }}\r\n");
      this.Code.AppendFormat("}}\r\n");
    }

    public string AddInlineMethod(string code)
    {
      this.InlineMethods.Add(code);
      return string.Format("Inline_{0}", (object) (this.InlineMethods.Count - 1));
    }

    public string AddInlineExpression(string expr) => this.AddInlineMethod(string.Format("return ({0});", (object) expr));

    public void AddReferencedAssembly(string assembly) => this.Assemblies.Add(assembly);

    public void AddReferencedAssemblies(StringCollection asm)
    {
      foreach (string assembly in asm)
        this.AddReferencedAssembly(assembly);
    }

    public bool ReferencesAssembly(string assembly)
    {
      foreach (string assembly1 in this.Assemblies)
      {
        if (string.Compare(assembly1, assembly, true) == 0)
          return true;
      }
      return false;
    }

    public string BuildMethods(StepCollection steps, string methodPrefix)
    {
      StringBuilder stringBuilder = new StringBuilder();
      int num = 1;
      foreach (TestPlanStep flat in (CollectionBase) steps.GetFlatList())
      {
        if (flat is CodeStep)
        {
          string methodName = string.Format("{0}_{1}", (object) methodPrefix, (object) num);
          string str = TestingScript.BuildMethod((CodeStep) flat, methodName);
          this.CodeMappings[flat] = methodName;
          stringBuilder.Append(str);
        }
        ++num;
      }
      return stringBuilder.ToString();
    }

    public static string BuildMethod(CodeStep step, string methodName)
    {
      StringBuilder stringBuilder = new StringBuilder();
      stringBuilder.AppendFormat("    public void {0}()\r\n", (object) methodName);
      stringBuilder.AppendFormat("    {{\r\n");
      if (step is AssertStep)
      {
        stringBuilder.AppendFormat("      if (!({0}) && ThrowExceptionOnFailedAssert)\r\n", (object) step.Code);
        stringBuilder.AppendFormat("        throw new Exception(\"Assert expression was false ({0})\");\r\n", (object) methodName);
      }
      else
        stringBuilder.AppendFormat("      {0}\r\n", (object) step.Code);
      stringBuilder.AppendFormat("    }}\r\n");
      return stringBuilder.ToString();
    }

    public static string BuildCommaSeparatedList(ParameterInfoCollection args)
    {
      StringBuilder stringBuilder = new StringBuilder();
      bool flag = true;
      foreach (ParameterInfo parameterInfo in (CollectionBase) args)
      {
        if (!flag)
          stringBuilder.Append(", ");
        stringBuilder.AppendFormat("{0} {1}", (object) parameterInfo.Type, (object) parameterInfo.Name);
        flag = false;
      }
      return stringBuilder.ToString();
    }

    public bool Compile(TestingErrorCollection errors)
    {
      this.Compiler = new CSharpCodeProvider().CreateCompiler();
      CompilerParameters options = new CompilerParameters();
      foreach (string assembly1 in this.Assemblies)
      {
        string str = assembly1;
        string directoryName = Path.GetDirectoryName(Application.ExecutablePath);
        if (!Path.IsPathRooted(assembly1) && File.Exists(Path.Combine(directoryName, assembly1)))
          str = Path.Combine(directoryName, assembly1);
        if (Path.GetExtension(assembly1) == string.Empty)
        {
          Assembly assembly2 = Assembly.LoadWithPartialName(assembly1);
          if (assembly2 != null)
            str = assembly2.Location;
        }
        options.ReferencedAssemblies.Add(str);
      }
      options.GenerateExecutable = false;
      options.GenerateInMemory = true;
      options.IncludeDebugInformation = true;
      CompilerResults compilerResults = this.Compiler.CompileAssemblyFromSource(options, this.Code.ToString());
      if (compilerResults.Errors.HasErrors)
      {
        foreach (CompilerError error in (CollectionBase) compilerResults.Errors)
          errors.Add(new TestingError(error.ErrorText));
        return false;
      }
      this.CompiledAssembly = compilerResults.CompiledAssembly;
      return true;
    }

    public void InstantiateObject() => this.TheObject = this.CompiledAssembly.CreateInstance(TestingScript.FullTypeName, false, BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, (Binder) null, new object[0], (CultureInfo) null, new object[0]);

    public void SetParameters(
      IWin32Window parentForm,
      string loadedFromDirectory,
      params object[] args)
    {
      this.TheObject.GetType().GetField("ParentForm").SetValue(this.TheObject, (object) parentForm);
      this.TheObject.GetType().GetField("TestPlanDirectory").SetValue(this.TheObject, (object) loadedFromDirectory);
      this.TheObject.GetType().GetMethod(nameof (SetParameters)).Invoke(this.TheObject, args);
    }

    public void Run(TestPlanStep step)
    {
      string codeMapping = this.CodeMappings[step];
      this.TheObject.GetType().GetMethod(codeMapping, BindingFlags.Instance | BindingFlags.Public).Invoke(this.TheObject, new object[0]);
    }
  }
}
