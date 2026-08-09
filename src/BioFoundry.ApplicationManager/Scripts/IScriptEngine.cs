using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scripts
{
    public interface IScriptEngine
    {
        bool CanCompile(IScript script, out IEnumerable<string> errors);

        object ExecuteScript(IScript script, Dictionary<string, object> variables, RuntimeInfo runtimeInfo, object[] inputParameters);

        List<ScriptParameter> GetInputParameters(IScript script);

        List<ScriptParameter> GetOutputParameters(IScript script);
    }
}
