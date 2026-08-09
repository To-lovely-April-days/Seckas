using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.UserInterface
{
    public class ConfigurationFactory
    {
        private ConfigurationManager ConfigurationManagerPrivate;

        [Export]
        public ConfigurationManager ConfigurationManager
        {
            get
            {
                if (ConfigurationManagerPrivate == null)
                {
                    BuildConfigurationManager();
                }
                return ConfigurationManagerPrivate;
            }
        }

        private void BuildConfigurationManager()
        {
            ConfigurationManagerPrivate = new ConfigurationManager();
            AddKnownTypes();
            string path = Path.Combine(ConfigurationManager.AppDataFolder, "Settings.xml");
            DirectoryInfo directoryInfo = new DirectoryInfo(ConfigurationManager.AppDataFolder);
            if (!new CurrentUserSecurity().HasAccess(directoryInfo, FileSystemRights.Write))
            {
                MessageBox.Show("The current Windows user does not have write access to the following folder: " + directoryInfo.FullName + ". Write access is required for BioFoundry to run. Please configure the security settings on this folder or run BioFoundry as Administrator.");
            }
            if (File.Exists(path))
            {
                try
                {
                    ConfigurationManagerPrivate.LoadFromFile(path, continueToSyncChangesWithFile: true);
                    Assembly.GetExecutingAssembly().GetName().Version.ToString();
                    if (!ConfigurationManager.ContainsKey("Version"))
                    {
                        InitializeConfiguration(path);
                    }
                }
                catch (Exception ex)
                {
                    if (MessageBox.Show(LanguageManager.Instance.GetLangValue("Can not load settings file. File may be corrupt. Restore default settings? Error message:") + ex.Message, LanguageManager.Instance.GetLangValue("Restore default settings?"), MessageBoxButton.YesNo, MessageBoxImage.Hand) == MessageBoxResult.Yes)
                    {
                        InitializeConfiguration(path);
                    }
                }
            }
            else
            {
                InitializeConfiguration(path);
            }
        }


  
        private void InitializeConfiguration(string path)
        {
            try
            {
                string value = Assembly.GetExecutingAssembly().GetName().Version.ToString();
                ConfigurationManager.Set("Version", value);
                ConfigurationManager.Set("LogFilePath", Program.DefaultUserLogsFolder); 
                ConfigurationManagerPrivate.SaveToFile(path, continueToSyncChangesWithFile: true);
                ConfigurationManager.Set("LogFileExtension", ".txt");
                ConfigurationManager.Set("DiagnosticsLogFilePath", Program.DefaultDiagnosticLogsFolder);

                ConfigurationManager.Set("ProgramFilePath", Program.DefaultBioFoundryFolder);
            }
            catch (UnauthorizedAccessException)
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(ConfigurationManager.AppDataFolder);
                MessageBox.Show(LanguageManager.Instance.GetLangValue("The current Windows user does not have write access to the following folder:") + directoryInfo.FullName + LanguageManager.Instance.GetLangValue(". Write access is required for BioFoundry to run. Please configure the security settings on this folder or run BioFoundry as Administrator."));
            }
            try
            {
                if (!Directory.Exists(ConfigurationManager.GetOrDefault("ProgramFilePath", string.Empty)))
                {
                    Directory.CreateDirectory(ConfigurationManager.GetOrDefault("ProgramFilePath", string.Empty));
                }
                if (!Directory.Exists(ConfigurationManager.GetOrDefault("LogFilePath", string.Empty)))
                {
                    Directory.CreateDirectory(ConfigurationManager.GetOrDefault("LogFilePath", string.Empty));
                }
                if (!Directory.Exists(ConfigurationManager.GetOrDefault("DiagnosticsLogFilePath", string.Empty)))
                {
                    Directory.CreateDirectory(ConfigurationManager.GetOrDefault("DiagnosticsLogFilePath", string.Empty));
                }
            }
            catch (Exception ex2)
            {
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Can not create log file folders:") + ConfigurationManager.GetOrDefault("LogFilePath", string.Empty) + " and " + ConfigurationManager.GetOrDefault("DiagnosticsLogFilePath", string.Empty) + " Error = " + ex2.Message);
            }
        }

        private void AddKnownTypes()
        {
        }
    }
}
