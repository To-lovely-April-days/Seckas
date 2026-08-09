using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition.Hosting;
using System.ComponentModel.Composition.Primitives;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public class SafeDirectoryCatalog : ComposablePartCatalog
    {
        private AggregateCatalog Catalog { get; set; }

        public List<string> LoadErrors { get; set; }

        private string DirectoryPath { get; set; }

        public override IQueryable<ComposablePartDefinition> Parts => Catalog.Parts;

        public SafeDirectoryCatalog(string directoryPath)
        {
            DirectoryPath = directoryPath;
            LoadErrors = new List<string>();
            Load();
        }

        private void Load()
        {
            List<string> list = Directory.EnumerateFiles(DirectoryPath, "*.dll", SearchOption.TopDirectoryOnly).ToList();
            try
            {
                string path = Path.Combine(DirectoryPath, "biofoundry.ignore");
                if (File.Exists(path))
                {
                    foreach (string item in from l in File.ReadAllLines(path)
                                            where !string.IsNullOrWhiteSpace(l)
                                            select l)
                    {
                        string fullPath = Path.GetFullPath(Path.Combine(DirectoryPath, item.Trim()));
                        string[] array = list.ToArray();
                        foreach (string text in array)
                        {
                            string fullPath2 = Path.GetFullPath(text);
                            if (string.Equals(fullPath, fullPath2, StringComparison.OrdinalIgnoreCase))
                            {
                                ProgramLog.LogOperation("Ignoring load of " + text + " because it is listed in bioFoundry.ignore");
                                list.Remove(text);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ProgramLog.LogError(LanguageManager.Instance.GetLangValue("Could not load or process bioFoundry.ignore file:") + ex.Message);
            }

            Catalog = new AggregateCatalog();
            foreach (string item2 in list)
            {
                if (!FileUtilities.IsNetAssembly(item2))
                {
                    continue;
                }

                try
                {
                    AssemblyCatalog assemblyCatalog = new AssemblyCatalog(item2);
                    if (assemblyCatalog.Parts.ToList().Count > 0)
                    {
                        Catalog.Catalogs.Add(assemblyCatalog);
                    }

                    ProgramLog.LogOperation("Loaded " + assemblyCatalog.Assembly.GetName().FullName);
                }
                catch (ReflectionTypeLoadException ex2)
                {
                    Exception[] loaderExceptions = ex2.LoaderExceptions;
                    foreach (Exception ex3 in loaderExceptions)
                    {
                        LoadErrors.Add($"'{item2}': {ex3.Message}");
                    }
                }
                catch (Exception ex4)
                {
                    LoadErrors.Add($"'{item2}': {ex4.Message}");
                }
            }
        }
    }
}
