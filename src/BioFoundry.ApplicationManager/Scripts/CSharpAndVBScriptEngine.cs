using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scripts
{
    public class CSharpAndVBScriptEngine : IScriptEngine
    {
        private const string DefaultScriptNamespace = "BioFoundry.Scripting";

        private Dictionary<string, CompilerResults> CompilationLookup = new Dictionary<string, CompilerResults>();

        private List<string> startingReferences = new List<string>();

        public CSharpAndVBScriptEngine()
        {
            string item = (from a in AppDomain.CurrentDomain.GetAssemblies()
                           where a.ManifestModule.Name == "PresentationCore.dll"
                           select a.Location).Last();
            string item2 = (from a in AppDomain.CurrentDomain.GetAssemblies()
                            where a.ManifestModule.Name == "PresentationFramework.dll"
                            select a.Location).Last();
            string item3 = (from a in AppDomain.CurrentDomain.GetAssemblies()
                            where a.ManifestModule.Name == "WindowsBase.dll"
                            select a.Location).Last();
            startingReferences.Add("System.dll");
            startingReferences.Add("System.Windows.Forms.dll");
            startingReferences.Add("System.Data.dll");
            startingReferences.Add("System.Xml.dll");
            startingReferences.Add("System.Xaml.dll");
            startingReferences.Add("System.Core.dll");
            startingReferences.Add("mscorlib.dll");
            startingReferences.Add("Microsoft.CSharp.dll");
            startingReferences.Add(item3);
            startingReferences.Add(item2);
            startingReferences.Add(item);
            startingReferences.Add("System.ComponentModel.Composition.dll");
            string location = Assembly.GetExecutingAssembly().Location;
            startingReferences.Add(location);
            string directoryName = new FileInfo(location).DirectoryName;
            string item4 = directoryName + "\\BioFoundry.ApplicationManager.dll";
            startingReferences.Add(item4);
            string item5 = directoryName + "\\EdgyCode.ApplicationManager.dll";
            startingReferences.Add(item5);
            string item6 = directoryName + "\\BioHanlder.Utilities.dll";
            startingReferences.Add(item6);
            foreach (string reference in from r in BootStrapper.GetInstance<ConfigurationManager>().GetOrDefault("Common Script References", "").Split(new string[2]
                {
                ",",
                Environment.NewLine
                }, StringSplitOptions.RemoveEmptyEntries)
                                         where !string.IsNullOrWhiteSpace(r)
                                         select r.Trim())
            {
                if (reference.StartsWith("?"))
                {
                    string item7 = (from a in AppDomain.CurrentDomain.GetAssemblies()
                                    where a.ManifestModule.Name == reference.Replace("?", string.Empty)
                                    select a.Location).Last();
                    startingReferences.Add(item7);
                }
                else
                {
                    startingReferences.Add(reference);
                }
            }
        }

        public CSharpAndVBScriptEngine(List<string> referencedAssemblies)
        {
            startingReferences = referencedAssemblies;
        }

        public object ExecuteScript(IScript script, Dictionary<string, object> variables, RuntimeInfo runtimeInfo, object[] inputParameters)
        {
            string text = script.Name.Replace(' ', '_');
            if (text.Length > 0 && !char.IsLetter(text[0]))
            {
                text = "_" + text;
            }
            switch (script.Language)
            {
                case ScriptLanguage.CSharp:
                    text = text.Replace(".cs", string.Empty);
                    break;
                case ScriptLanguage.VisualBasic:
                    text = text.Replace(".vb", string.Empty);
                    break;
            }
            object obj = CompileToExecute(script).CompiledAssembly.CreateInstance("BioFoundry.ApplicationManager.Scripts." + text); // BioFoundry.Scripting
            try
            {
                MethodInfo method = obj.GetType().GetMethod("Run");
                ParameterInfo[] parameters = method.GetParameters();
                List<object> list = new List<object> { variables, runtimeInfo };
                if (inputParameters != null)
                {
                    list.AddRange(inputParameters);
                }
                foreach (ParameterInfo item2 in parameters.Skip(list.Count()))
                {
                    object item = GetDefault(item2.ParameterType);
                    if (item2.IsOptional)
                    {
                        item = item2.RawDefaultValue;
                    }
                    list.Add(item);
                }
                return method.Invoke(obj, list.ToArray());
            }
            catch (Exception ex)
            {
                string text2 = string.Empty;
                if (ex.InnerException != null)
                {
                    text2 = " " + ex.InnerException.Message;
                }
                throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Script compiled, but error in execution. Message =") + ex.Message + text2);
            }
        }

        private CompilerResults CompileToExecute(IScript script)
        {
            CompilerResults compilerResults = null;
            if (CompilationLookup.ContainsKey(script.Text))
            {
                compilerResults = CompilationLookup[script.Text];
            }
            else
            {
                compilerResults = CompileForResult(script);
                CompilationLookup.Add(script.Text, compilerResults);
            }
            IEnumerable<string> enumerable = CheckCompilationForErrors(compilerResults);
            if (enumerable.Any())
            {
                throw new InvalidOperationException("Script failed to compile. " + script.Name + " - Errors: " + Environment.NewLine + string.Join(Environment.NewLine, enumerable));
            }
            return compilerResults;
        }

        public bool CanCompile(IScript script, out IEnumerable<string> errors)
        {
            CompilerResults compilerResults = null;
            if (CompilationLookup.ContainsKey(script.Text))
            {
                compilerResults = CompilationLookup[script.Text];
            }
            else
            {
                compilerResults = CompileForResult(script);
                CompilationLookup.Add(script.Text, compilerResults);
            }
            errors = CheckCompilationForErrors(compilerResults);
            return !errors.Any();
        }

        private CodeDomProvider GetProvider(string langage)
        {
            IEnumerable<ICodeDomProvider> instances = BootStrapper.GetInstances<ICodeDomProvider>();
            if (!instances.Any())
            {
                return new DefaultCodeDomProvider().GetProvider(langage);
            }
            return instances.First().GetProvider(langage);
        }

        private CompilerResults CompileForResult(IScript script)
        {
            string langage = script.Language.ToString();
            CodeDomProvider provider = GetProvider(langage);
            CompilerParameters compilerParameters = new CompilerParameters();
            compilerParameters.WarningLevel = 3;
            compilerParameters.GenerateExecutable = false;
            compilerParameters.GenerateInMemory = true;
            compilerParameters.CompilerOptions = "/target:library";
            string formatedText = string.Empty;
            foreach (string reference in GetReferences(script, out formatedText))
            {
                compilerParameters.ReferencedAssemblies.Add(reference);
            }
            return provider.CompileAssemblyFromSource(compilerParameters, formatedText);
        }

        private IEnumerable<string> CheckCompilationForErrors(CompilerResults compilerResults)
        {
            if (!compilerResults.Errors.HasErrors)
            {
                return new string[0];
            }
            return from CompilerError e in compilerResults.Errors
                   where !e.IsWarning
                   select "(Line " + (e.Line - 1) + ") " + e.ErrorText;
        }

        private List<string> GetReferences(IScript script, out string formatedText)
        {
            formatedText = string.Empty;
            List<string> list = new List<string>();
            List<string> list2 = new List<string>();
            StringReader stringReader = new StringReader(script.Text);
            bool flag = false;
            string text;
            while ((text = stringReader.ReadLine()) != null)
            {
                string text2 = text.ToUpper();
                if (!flag && text2.StartsWith("REFERENCE"))
                {
                    list2.Add(text);
                    formatedText += Environment.NewLine;
                    continue;
                }
                if (!string.IsNullOrWhiteSpace(text) && !text.Trim().StartsWith("//") && !text.StartsWith("'"))
                {
                    flag = true;
                }
                formatedText += Environment.NewLine;
                formatedText += text;
            }
            foreach (string item2 in list2)
            {
                if (!(item2 != ""))
                {
                    continue;
                }
                string scriptReference = item2.Remove(0, 9);
                scriptReference = scriptReference.Trim();
                if (scriptReference.EndsWith(";"))
                {
                    scriptReference = scriptReference.Substring(0, scriptReference.Length - 1);
                }
                if (scriptReference.StartsWith("?"))
                {
                    string item = (from a in AppDomain.CurrentDomain.GetAssemblies()
                                   where a.ManifestModule.Name == scriptReference.Replace("?", string.Empty)
                                   select a.Location).Last();
                    list.Add(item);
                }
                else
                {
                    list.Add(scriptReference);
                }
            }
            if (script.Language == ScriptLanguage.VisualBasic)
            {
                list.Add("Microsoft.VisualBasic.dll");
            }
            foreach (string startingReference in startingReferences)
            {
                string text3 = startingReference.Trim();
                if (text3 != "")
                {
                    list.Add(text3);
                }
            }
            return list;
        }

        public List<ScriptParameter> GetInputParameters(IScript script)
        {
            if (script.Language != 0)
            {
                return new List<ScriptParameter>();
            }
            string runLine = GetRunLine(script);
            return ParseInputParameters(runLine);
        }

        public List<ScriptParameter> GetOutputParameters(IScript script)
        {
            if (script.Language != 0)
            {
                return new List<ScriptParameter>();
            }
            string runLine = GetRunLine(script);
            return ParseOutputParameters(runLine);
        }

        private List<ScriptParameter> ParseInputParameters(string runLine)
        {
            string[] array = runLine.Split(new string[1] { "runtimeInfo" }, StringSplitOptions.RemoveEmptyEntries).Last().Replace(")", string.Empty)
                .Trim()
                .Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            List<ScriptParameter> list = new List<ScriptParameter>();
            string[] array2 = array;
            for (int i = 0; i < array2.Length; i++)
            {
                string[] array3 = array2[i].Trim().Split(' ');
                string name = array3[1].Split('=')[0].Trim();
                string text = array3[0].ToLower().Trim();
                ScriptParameter scriptParameter = new ScriptParameter
                {
                    Name = name
                };
                list.Add(scriptParameter);
                switch (text)
                {
                    case "double":
                        scriptParameter.Type = ScriptParameterType.Double;
                        break;
                    case "int":
                        scriptParameter.Type = ScriptParameterType.Int;
                        break;
                    case "bool":
                        scriptParameter.Type = ScriptParameterType.Bool;
                        break;
                    default:
                        scriptParameter.Type = ScriptParameterType.String;
                        break;
                }
            }
            return list;
        }

        private List<ScriptParameter> ParseOutputParameters(string runLine)
        {
            string text = runLine.Trim().ToLower();
            if (text.StartsWith("public void run("))
            {
                return new List<ScriptParameter>();
            }
            if (text.StartsWith("public int run("))
            {
                return new List<ScriptParameter>
            {
                new ScriptParameter
                {
                    Name = "Result",
                    Type = ScriptParameterType.Int
                }
            };
            }
            if (text.StartsWith("public double run("))
            {
                return new List<ScriptParameter>
            {
                new ScriptParameter
                {
                    Name = "Result",
                    Type = ScriptParameterType.Double
                }
            };
            }
            if (text.StartsWith("public bool run("))
            {
                return new List<ScriptParameter>
            {
                new ScriptParameter
                {
                    Name = "Result",
                    Type = ScriptParameterType.Bool
                }
            };
            }
            if (text.StartsWith("public string run("))
            {
                return new List<ScriptParameter>
            {
                new ScriptParameter
                {
                    Name = "Result",
                    Type = ScriptParameterType.String
                }
            };
            }
            return new List<ScriptParameter>();
        }

        private string GetRunLine(IScript script)
        {
            string[] array = script.Text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string text in array)
            {
                string text2 = text.Trim().ToLower();
                if (text2.StartsWith("public void run(") || text2.StartsWith("public int run(") || text2.StartsWith("public double run(") || text2.StartsWith("public string run("))
                {
                    return text;
                }
            }
            throw new InvalidOperationException("Could not find script entry method: Run(...)");
        }

        public static object GetDefault(Type type)
        {
            if (type == null || !type.IsValueType || type == typeof(void))
            {
                return null;
            }
            if (type.ContainsGenericParameters)
            {
                throw new ArgumentException("{" + MethodBase.GetCurrentMethod()?.ToString() + "} Error:\n\nThe supplied value type <" + type?.ToString() + "> contains generic parameters, so the default value cannot be retrieved");
            }
            if (type.IsPrimitive || !type.IsNotPublic)
            {
                try
                {
                    return Activator.CreateInstance(type);
                }
                catch (Exception ex)
                {
                    throw new ArgumentException("{" + MethodBase.GetCurrentMethod()?.ToString() + "} Error:\n\nThe Activator.CreateInstance method could not create a default instance of the supplied value type <" + type?.ToString() + "> (Inner Exception message: \"" + ex.Message + "\")", ex);
                }
            }
            throw new ArgumentException("{" + MethodBase.GetCurrentMethod()?.ToString() + "} Error:\n\nThe supplied value type <" + type?.ToString() + "> is not a publicly-visible type, so the default value cannot be retrieved");
        }
    }
}
