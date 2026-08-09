using BioFoundry.ApplicationManager.Programes;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export]
    public class EnvironmnetVariablesManager : BindableBase
    {
        private ProgramManager ProgramManagerPrivate;

        public ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapCache.ProgramManager;
                }
                return ProgramManagerPrivate;
            }
            set
            {
              SetProperty(ref ProgramManagerPrivate, value);
            }
        }

        public string GetValue(string key)
        {
            if (!key.StartsWith("%") && !key.EndsWith("%"))
            {
                throw new ArgumentException("Environment Variable must start and end with '%'");
            }
            if (!ProgramManager.CurrentProgram.ProgramEnvironmentVariables.ContainsKey(key))
            {
                throw new ArgumentException("Environment Variable named " + key + " does not exist.");
            }
            return ProgramManager.CurrentProgram.ProgramEnvironmentVariables[key]();
        }

        public string ReplaceEnvironmentVariablesInString(string text)
        {
            string text2 = text;
            if (!text.Contains("%"))
            {
                return text;
            }
            foreach (string key in ProgramManager.CurrentProgram.ProgramEnvironmentVariables.Keys)
            {
                text2 = text2.Replace(key, ProgramManager.CurrentProgram.ProgramEnvironmentVariables[key]());
            }
            return text2;
        }

        public static void BuildDefaultEnvironmentVariables(Program program)
        {
            if (program.ProgramEnvironmentVariables == null)
            {
                program.ProgramEnvironmentVariables = new Dictionary<string, Func<string>>();
            }
            if (!program.ProgramEnvironmentVariables.ContainsKey("%datafolder%"))
            {
                program.ProgramEnvironmentVariables.Add("%datafolder%", () => Path.Combine(program.RootFilePath, program.DataFolder.TrimStart("\\".ToCharArray())));
            }
            if (!program.ProgramEnvironmentVariables.ContainsKey("%datetime%"))
            {
                program.ProgramEnvironmentVariables.Add("%datetime%", () => Clock.Get().NowString);
            }
            if (!program.ProgramEnvironmentVariables.ContainsKey("%user%"))
            {
                program.ProgramEnvironmentVariables.Add("%user%", () => program.CurrentUser.Name);
            }
            if (!program.ProgramEnvironmentVariables.ContainsKey("%guid%"))
            {
                program.ProgramEnvironmentVariables.Add("%guid%", () => Guid.NewGuid().ToString());
            }
            if (!program.ProgramEnvironmentVariables.ContainsKey("%program%"))
            {
                program.ProgramEnvironmentVariables.Add("%program%", () => program.DisplayName);
            }
            if (!program.ProgramEnvironmentVariables.ContainsKey("%programfullname%"))
            {
                program.ProgramEnvironmentVariables.Add("%programfullname%", () => program.FileName);
            }
            if (!program.ProgramEnvironmentVariables.ContainsKey("%diagnosticslog%"))
            {
                program.ProgramEnvironmentVariables.Add("%diagnosticslog%", () => BootStrapCache.ProgramManager.DiagnosticsLogFile);
            }
        }
    }
}
