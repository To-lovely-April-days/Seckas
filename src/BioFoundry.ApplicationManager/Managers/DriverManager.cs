using BioFoundry.ApplicationManager.Drivers;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    public class DriverManager
    {
        public void CreateDriverListFile()
        {
            try
            {
                IEnumerable<InstalledDriver> source = from i in BootStrapper.GetInstances<Instrument>()
                                                      select new InstalledDriver(i);
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.AppendLine("Manufacturer,Instrument,Version,Dll");
                stringBuilder.Append(string.Join(Environment.NewLine, source.Select((InstalledDriver i) => i.Manufacturer + "," + i.Name + "," + i.Version + "," + i.Location)));
                File.WriteAllText(Path.Combine(ConfigurationManager.AppDataFolder, "InstalledDrivers.csv"), stringBuilder.ToString());
            }
            catch (Exception exception)
            {
                Log.LogException(exception, LanguageManager.Instance.GetLangValue("Building driver list file."));
            }
        }

        public bool AllNecessaryDriversAreLoaded(string programFile, List<InstalledDriver> missingDrivers, List<InstalledDriver> olderVersionDrivers = null)
        {
            InstalledDriver[] source = (from i in BootStrapper.GetInstances<Instrument>()
                                        select new InstalledDriver(i)).ToArray();
            missingDrivers.Clear();
            olderVersionDrivers?.Clear();
            InstalledDriver[] array = InstalledDriver.RequiredProgramDrivers(programFile);
            foreach (InstalledDriver required in array)
            {
                Version version = new Version(required.Version);
                InstalledDriver installedDriver = source.FirstOrDefault((InstalledDriver d) => d.Manufacturer == required.Manufacturer && d.Name == required.Name);
                if (installedDriver == null)
                {
                    missingDrivers.Add(required);
                }
                else if (olderVersionDrivers != null && version > new Version(installedDriver.Version))
                {
                    olderVersionDrivers.Add(required);
                }
            }
            if (missingDrivers.Count == 0)
            {
                if (olderVersionDrivers != null)
                {
                    return olderVersionDrivers.Count == 0;
                }
                return true;
            }
            return false;
        }

        public bool AllNecessaryDriversAreLoaded(List<string> programFiles, Dictionary<string, InstalledDriver[]> missing, Dictionary<string, InstalledDriver[]> olderVersions = null)
        {
            List<InstalledDriver> list = new List<InstalledDriver>();
            List<InstalledDriver> list2 = null;
            missing.Clear();
            if (olderVersions != null)
            {
                list2 = new List<InstalledDriver>();
                olderVersions.Clear();
            }
            bool result = true;
            foreach (string programFile in programFiles)
            {
                try
                {
                    if (!AllNecessaryDriversAreLoaded(programFile, list, list2))
                    {
                        if (list.Count != 0)
                        {
                            missing.Add(programFile, list.ToArray());
                            result = false;
                        }
                        if (list2 != null && olderVersions != null && list2.Count != 0)
                        {
                            olderVersions.Add(programFile, list2.ToArray());
                            result = false;
                        }
                    }
                }
                catch
                {
                }
            }
            return result;
        }
    }
}
