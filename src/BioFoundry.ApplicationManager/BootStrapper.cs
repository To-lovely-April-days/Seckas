using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager
{
    /// <summary>
    /// MEF 容器
    /// </summary>
    public class BootStrapper
    {
        private static CompositionContainer Container;

        private static AggregateCatalog Catalog;

        private static readonly object ContainerLock = new object();

        public static bool HasBeenInitialized { get; set; }


        public static void AddAssembly(Assembly assembly)
        {
            Catalog.Catalogs.Add(new AssemblyCatalog(assembly));
        }

        public static void AddAssemblyFolder(string path)
        {
            DirectoryCatalog directoryCatalog = new DirectoryCatalog(path);
            foreach (string loadedFile in directoryCatalog.LoadedFiles)
            {
                _ = loadedFile;
            }

            Catalog.Catalogs.Add(directoryCatalog);
        }

        public static void Initialize()
        {
            HasBeenInitialized = false;
            AggregateCatalog aggregateCatalog = new AggregateCatalog();
            lock (ContainerLock)
            {
                Assembly callingAssembly = Assembly.GetCallingAssembly();
                aggregateCatalog.Catalogs.Add(new AssemblyCatalog(callingAssembly));
                aggregateCatalog.Catalogs.Add(new AssemblyCatalog(Assembly.GetAssembly(typeof(BootStrapper))));
                Initialize(aggregateCatalog);
            }

            HasBeenInitialized = true;
        }

        public static void InitializeRemote(string path)
        {
            HasBeenInitialized = false;
            lock (ContainerLock)
            {
                AggregateCatalog aggregateCatalog = new AggregateCatalog();
                DirectoryCatalog directoryCatalog = new DirectoryCatalog(path);
                foreach (string loadedFile in directoryCatalog.LoadedFiles)
                {
                    _ = loadedFile;
                }
                 
                aggregateCatalog.Catalogs.Add(directoryCatalog);
                Initialize(aggregateCatalog);
                HasBeenInitialized = true;
            }
        }

        public static void Initialize(string path)
        {
            HasBeenInitialized = false;
            lock (ContainerLock)
            {
                AggregateCatalog aggregateCatalog = new AggregateCatalog();
                DirectoryCatalog directoryCatalog = new DirectoryCatalog(path);
                foreach (string loadedFile in directoryCatalog.LoadedFiles)
                {
                    _ = loadedFile;
                }

                Assembly callingAssembly = Assembly.GetCallingAssembly();
                aggregateCatalog.Catalogs.Add(new AssemblyCatalog(callingAssembly));
                aggregateCatalog.Catalogs.Add(directoryCatalog);
                Initialize(aggregateCatalog);
                HasBeenInitialized = true;
            }
        }

        public static void Initialize(AggregateCatalog catalog)
        {
            HasBeenInitialized = false;
            Catalog = catalog;
            Container = new CompositionContainer(catalog);
            HasBeenInitialized = true;
        }

        public static void SatisfyImports(object attributedPart)
        {
            if (!(bool)DesignerProperties.IsInDesignModeProperty.GetMetadata(typeof(DependencyObject)).DefaultValue)
            {
                lock (ContainerLock)
                {
                    CompositionBatch compositionBatch = new CompositionBatch();
                    compositionBatch.AddPart(AttributedModelServices.CreatePart(attributedPart));
                    Container.Compose(compositionBatch);
                }
            }
        }

        public static void AddInstance<T>(T obj)
        {
            lock (ContainerLock)
            {
                Container.ComposeExportedValue(obj);
            }
        }

        public static void AddInstance<T>(T obj, string key)
        {
            lock (ContainerLock)
            {
                Container.ComposeExportedValue(key, obj);
            }
        }

        public static T GetInstance<T>()
        {
            lock (ContainerLock)
            {
                return Container.GetExportedValue<T>();
            }
        }

        public static T GetInstance<T>(string name)
        {
            lock (ContainerLock)
            {
                return Container.GetExportedValue<T>(name);
            }
        }

        public static IEnumerable<T> GetInstances<T>()
        {
            lock (ContainerLock)
            {
                return Container.GetExportedValues<T>();
            }
        }

        public static IEnumerable<Lazy<T>> GetLazyInstances<T>()
        {
            lock (ContainerLock)
            {
                return Container.GetExports<T>();
            }
        }

        public static CompositionContainer GetContainer()
        {
            return Container;
        }
    }
}
