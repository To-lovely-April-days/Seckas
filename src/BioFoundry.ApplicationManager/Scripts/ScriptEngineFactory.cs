using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scripts
{
    public static class ScriptEngineFactory
    {
        private static IScriptEngine VbEngine;

        private static IScriptEngine CSharpEngine;

        private static IScriptEngine JavaScriptEngine;

        private static IScriptEngine PythonScriptEngine;

        public static IScriptEngine GetEngine(ScriptLanguage language)
        {
            switch (language)
            {
                case ScriptLanguage.CSharp:
                    if (CSharpEngine == null)
                    {
                        CSharpEngine = new CSharpAndVBScriptEngine();
                    }
                    return CSharpEngine;
                case ScriptLanguage.VisualBasic:
                    if (VbEngine == null)
                    {
                        VbEngine = new CSharpAndVBScriptEngine();
                    }
                    return VbEngine;
                case ScriptLanguage.Javascript:
                    if (JavaScriptEngine == null)
                    {
                        JavaScriptEngine = new JavaScriptEngine();
                    }
                    return JavaScriptEngine;
                case ScriptLanguage.Python:
                    if (PythonScriptEngine == null)
                    {
                       // PythonScriptEngine = new PythonScriptEngine();
                    }
                    return PythonScriptEngine;
                default:
                    throw new InvalidOperationException("Invalid Language.");
            }
        }
    }

}
