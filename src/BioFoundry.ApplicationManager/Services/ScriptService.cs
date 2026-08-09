using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Loggers;
using System.IO;
using BioFoundry.Controls.Languages;

namespace BioFoundry.ApplicationManager.Services
{
    [Export(typeof(IService))]
    public class ScriptService : IService, IDisposable
    {
        [Import]
        private IMessagingService MessagingService;

        private ProgramManager ProgramManager;

        public void Intitialize()
        {
            MessagingService.Subscribe(delegate (ProgramErrorMessage m)
            {
                if (ProgramManager == null)
                {
                    ProgramManager = BootStrapper.GetInstance<ProgramManager>();
                }
                if (ProgramManager.CurrentProgram == null)
                {
                    throw new InvalidOperationException("Program error message published, but no program loaded.");
                }
                if ((ProgramManager.CurrentProgram.LocalConfigurationManager ?? throw new InvalidOperationException("Program error message published, but local configuration manager was null.")).GetOrDefault("RunScriptOnError", defaultValue: false))
                {
                    RunScriptOnError(m);
                }
            });
        }

        public void RunScriptOnError(ProgramErrorMessage message)
        {
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            if (ProgramManager.CurrentProgram == null)
            {
                throw new InvalidOperationException("Program error message published, but no program loaded.");
            }
            ConfigurationManager localConfigurationManager = ProgramManager.CurrentProgram.LocalConfigurationManager;
            if (localConfigurationManager == null)
            {
                throw new InvalidOperationException("Program error message published, but local configuration manager was null.");
            }
            string scriptToRun = localConfigurationManager.GetOrDefault("ScriptNameOnError", string.Empty);
            try
            {
                if (ProgramManager == null)
                {
                    ProgramManager = BootStrapper.GetInstance<ProgramManager>();
                }
                Script script = ProgramManager.CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Name == scriptToRun);
                if (script == null)
                {
                    script = TryToGetScriptFromFile(scriptToRun);
                }
                if (script == null)
                {
                    throw new InvalidOperationException("Could not find script " + localConfigurationManager.GetOrDefault("ScriptNameOnError", string.Empty));
                }
                ProgramManager.CurrentProgram.RuntimeInfo.LogAction = delegate (string t)
                {
                    Log.Trace(t);
                };
                if (!ProgramManager.CurrentProgram.RuntimeInfo.ObjectBag.ContainsKey("Program Error Message"))
                {
                    ProgramManager.CurrentProgram.RuntimeInfo.ObjectBag.Add("Program Error Message", message);
                }
                else
                {
                    ProgramManager.CurrentProgram.RuntimeInfo.ObjectBag["Program Error Message"] = message;
                }
                script.Run(ProgramManager.CurrentProgram.Parameters, ProgramManager.CurrentProgram.RuntimeInfo);
                ProgramManager.CurrentProgram.RuntimeInfo.ObjectBag["Program Error Message"] = null;
            }
            catch (Exception ex)
            {
                string text = string.Empty;
                if (ex.InnerException != null)
                {
                    text = " " + ex.InnerException.Message;
                }
                Log.WriteLine(EventType.Error, "An attempt to run a script on an error has failed, possibly due to an exception in the script itself. Script name: " + scriptToRun + "  Error: " + ex.Message + text);
                if (!localConfigurationManager.ContainsKey("HaltProgamOnScriptFailure"))
                {
                    localConfigurationManager.Create("HaltProgamOnScriptFailure", value: true);
                }
                if (localConfigurationManager.GetOrDefault("HaltProgamOnScriptFailure", defaultValue: true))
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("An attempt to run a script on an error has failed. Please check for errors in the designated script."), LanguageManager.Instance.GetLangValue("Error Script Failure"), MessageBoxButton.OK);
                    Application.Current.Dispatcher.BeginInvoke((Action)delegate
                    {
                        ApplicationCommands.Stop.Execute(null, null);
                    });
                }
            }
        }

        public void RunScriptOnError(string scriptToRun)
        {
            try
            {
                if (ProgramManager == null)
                {
                    ProgramManager = BootStrapper.GetInstance<ProgramManager>();
                }
                Script script = ProgramManager.CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Name == scriptToRun);
                if (script == null)
                {
                    script = TryToGetScriptFromFile(scriptToRun);
                }
                if (script == null)
                {
                    throw new InvalidOperationException("Could not find script " + scriptToRun);
                }
                script.Run(ProgramManager.CurrentProgram.Parameters, ProgramManager.CurrentProgram.RuntimeInfo);
            }
            catch (Exception ex)
            {
                Log.WriteLine(EventType.Error, LanguageManager.Instance.GetLangValue("An attempt to run a script on an error has failed, possibly due to an exception in the script itself. Script name:") + scriptToRun + " Error: " + ex.Message);
            }
        }

        private Script TryToGetScriptFromFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                return Script.Load(filePath);
            }
            return null;
        }

        public void Dispose()
        {
        }
    }
}
