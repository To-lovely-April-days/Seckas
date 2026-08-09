using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager
{
    public class UpdaterLauncher
    {
        public bool UpdaterInstalled => File.Exists(GetUpdaterPath());

        private string GetUpdaterPath()
        {
            return Path.Combine(ConfigurationManager.ProgramFolder, "BioFoundryPackageManager", "BioFoundryPackageManager.exe");
        }

        public void LaunchUpdater()
        {
            try
            {
                if (!UpdateHashKeysForFeedService())
                {
                    MessageBox.Show("BioFoundry and Driver updates are not currently licensed. Please contact BioHanlder for more information.", "BioFoundry", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
                else
                {
                    if (MessageBox.Show("BioFoundry needs to close for the update process.  Continue?", "Close BioFoundry?", MessageBoxButton.OKCancel) == MessageBoxResult.Cancel)
                    {
                        return;
                    }
                    bool flag = true;
                    if (BootStrapCache.ProgramManager.CurrentProgram != null)
                    {
                        flag = BootStrapCache.ProgramManager.CloseProgram();
                    }
                    if (flag)
                    {
                        Task.Factory.StartNew(delegate
                        {
                            Thread.Sleep(3000);
                            Environment.Exit(0);
                        });
                        string programFolder = ConfigurationManager.ProgramFolder;
                        string appDataFolder = ConfigurationManager.AppDataFolder;
                        string uniqueMachineId = String.Empty;// BootStrapper.GetInstance<LicensingManager>().UniqueMachineId;
                        string uniqueMachineId2 = String.Empty;//  BootStrapper.GetInstance<LicensingManager>().UniqueMachineId;
                        string orDefault = String.Empty;// BootStrapper.GetInstance<ProgramManager>().GlobalConfigurationManager.GetOrDefault("PackageServiceUrl", "https://pkgs.BioHanlder.com");
                        ProcessStartInfo processStartInfo = new ProcessStartInfo();
                        processStartInfo.FileName = GetUpdaterPath();
                        processStartInfo.Arguments = "\"" + programFolder + "\" \"" + appDataFolder + "\" \"" + uniqueMachineId + "\" \"" + uniqueMachineId2 + "\" \"" + orDefault + "\"";
                        Process.Start(processStartInfo);
                        Application.Current.MainWindow.Close();
                    }
                    return;
                }
            }
            catch (Exception ex)
            {
                Log.LogException(ex, "Update Launcher");
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Error: Could not launch updater:") + ex.Message);
            }
        }

        public bool UpdateHashKeysForFeedService()
        {
            return true;
            //bool result = false;
            //IEnumerable<string> source = BootStrapper.GetInstance<LicensingManager>().LicensedComponentList.Where((string c) => c.StartsWith("feed")).Select(delegate (string f)
            //{
            //    string[] array = f.Split(';');
            //    return (array.Length < 3) ? f : (array[0] + ";" + array[2]);
            //});
            //if (source.Any())
            //{
            //    File.WriteAllLines(ConfigurationManager.AppDataFolder + "\\apikeys.csv", source.Select((string f) => f));
            //    result = true;
            //}
            //return result;
        }
    }
}
