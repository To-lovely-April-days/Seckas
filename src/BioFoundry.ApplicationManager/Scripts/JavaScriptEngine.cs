using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Jint;
using BioFoundry.ApplicationManager.Utilities;

namespace BioFoundry.ApplicationManager.Scripts
{

    public class JavaScriptEngine : IScriptEngine
    {
        public JavaScriptEngine()
        {
            this.Engine = new JintEngine();
            this.Engine.AllowClr = true;
            this.Engine.DisableSecurity();
        }

        public bool CanCompile(IScript script, out IEnumerable<string> errors)
        {
            string text;
            if (JintEngine.HasErrors(script.Text, out text))
            {
                errors = new string[]
                {
                    text
                };
            }
            errors = new string[0];
            return true;
        }

        public bool HasErrors(string functionBody, out string errors)
        {
            string empty = string.Empty;
            if (string.IsNullOrEmpty(functionBody))
            {
                functionBody = "\"\"";
            }
            bool result = JintEngine.HasErrors("var myInternalFunction = function () { return " + functionBody + "; }", out empty);
            errors = empty;
            return result;
        }

        public object ExecuteScript(IScript script, Dictionary<string, object> variables, RuntimeInfo runtimeInfo, object[] inputParameters)
        {
            string text = string.Empty;
            foreach (KeyValuePair<string, object> keyValuePair in variables)
            {
                string text2 = ScriptHelper.CleanName(keyValuePair.Key);
                this.Engine.SetParameter(text2, keyValuePair.Value);
                text = string.Concat(new string[]
                {
                    text,
                    "var InternalCodeToGet",
                    text2,
                    " = function () { return ",
                    text2,
                    "; }",
                    Environment.NewLine
                });
            }
            this.Engine.SetParameter("RuntimeInfo", runtimeInfo);
            object result = this.Engine.Run(script.Text + Environment.NewLine + text);
            foreach (string text3 in variables.Keys.ToArray<string>())
            {
                string str = ScriptHelper.CleanName(text3);
                variables[text3] = this.Engine.CallFunction("InternalCodeToGet" + str, Array.Empty<object>());
            }
            return result;
        }

        public object ExecuteFunction(string functionBody, Dictionary<string, object> variables)
        {
            if (string.IsNullOrEmpty(functionBody))
            {
                functionBody = "\"\"";
            }
            foreach (KeyValuePair<string, object> keyValuePair in variables)
            {
                string text = ScriptHelper.CleanName(keyValuePair.Key);
                functionBody = functionBody.Replace("{" + keyValuePair.Key + "}", text);
                this.Engine.SetParameter(text, keyValuePair.Value);
            }
            string script = "var myInternalFunction = function () { return " + functionBody + "; }";
            this.Engine.Run(script);
            return this.Engine.CallFunction("myInternalFunction", Array.Empty<object>());
        }

        public List<ScriptParameter> GetInputParameters(IScript script)
        {
            return new List<ScriptParameter>();
        }

        public List<ScriptParameter> GetOutputParameters(IScript script)
        {
            return new List<ScriptParameter>();
        }

        private JintEngine Engine;
    }
}
