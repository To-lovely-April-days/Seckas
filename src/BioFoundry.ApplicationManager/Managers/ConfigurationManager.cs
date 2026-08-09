using BioFoundry.Base.Common;
using BioFoundry.Base.Globals;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;

namespace BioFoundry.ApplicationManager.Managers
{
    /// <summary>
    /// 配置管理类
    /// </summary>
    //[Export]
    public class ConfigurationManager
    {
        private static string AlternativeAppDataPath = string.Empty; 
        private static bool HasSearchedFroAlternativeAppDataPath = false; 
        private Dictionary<string, object> Store = new Dictionary<string, object>();

        public static string ProgramFolder => new FileInfo(Assembly.GetExecutingAssembly().Location).DirectoryName;
       
        public static string AppDataFolder
        {
            get
            {
                string folderPath = $@"{GlobalValue.FileRootPath}\BioFoundryApp";// Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData); 
                if(! Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                return folderPath;
            }
        }

        public List<Type> KnownTypes { get; private set; }

        public bool SyncChangesToFile { get; set; }

        public string ConfigFileName { get; set; }

        public event EventHandler<ConfigurationChangedEventArgs> ConfigurationChanged;

        public ConfigurationManager()
        {
            KnownTypes = new List<Type>();
        }

        public void Clear()
        {
            Store.Clear();
        }

        public virtual void Create<T>(string key, T value)
        {
            Store.Add(key, value);
            OnConfigurationChanged(key);
        }

        public virtual T Get<T>(string key)
        {
            return (T)Store[key];
        }

        public virtual T GetOrDefault<T>(string key, T defaultValue)
        {
            if (Store.TryGetValue(key, out var value))
            {
                return (T)value;
            }

            return defaultValue;
        }

        public virtual bool ContainsKey(string key)
        {
            return Store.ContainsKey(key);
        }

        public virtual void Set<T>(string key, T value)
        {
            Store[key] = value;
            OnConfigurationChanged(key);
        }

        public virtual bool TryRemove(string key)
        {
            if (Store.ContainsKey(key))
            {
                Store.Remove(key);
                OnConfigurationChanged(key);
                return true;
            }

            return false;
        }

        public void LoadFromFile(string path, bool continueToSyncChangesWithFile)
        {
            LoadFromFile(path);
            SyncChangesToFile = continueToSyncChangesWithFile;
            ConfigFileName = path;
        }

        private void LoadFromFile(string path)
        {
            using Stream stream = File.Open(path, FileMode.Open);
            DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(Dictionary<string, object>), KnownTypes);
            Store = (Dictionary<string, object>)dataContractSerializer.ReadObject(stream);
        }

        public void SaveToFile(string path)
        {
            using FileStream output = new FileStream(path, FileMode.Create);
            DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(Dictionary<string, object>), KnownTypes);
            XmlWriterSettings settings = new XmlWriterSettings
            {
                Indent = true
            };
            using XmlWriter writer = XmlWriter.Create(output, settings);
            dataContractSerializer.WriteObject(writer, Store);
        }

        public void SaveToFile(string path, bool continueToSyncChangesWithFile)
        {
            SaveToFile(path);
            if (continueToSyncChangesWithFile)
            {
                SyncChangesToFile = true;
                ConfigFileName = path;
            }
        }

        protected virtual void OnConfigurationChanged(string key)
        {
            if (SyncChangesToFile)
            {
                SaveToFile(ConfigFileName);
            }

            if (this.ConfigurationChanged != null)
            {
                this.ConfigurationChanged(this, new ConfigurationChangedEventArgs(key));
            }
        }

        private static T GetAssemblyAttribute<T>(Assembly assembly) where T : Attribute
        {
            object[] customAttributes = assembly.GetCustomAttributes(typeof(T), inherit: true);
            if (customAttributes == null || customAttributes.Length == 0)
            {
                return null;
            }

            return (T)customAttributes[0];
        }

        public static ConfigurationManager BuildConfigurationManager()
        {
            ConfigurationManager configurationManager = new ConfigurationManager();
            string appDataFolder = AppDataFolder;
            appDataFolder += "\\Settings.xml";
            if (File.Exists(appDataFolder))
            {
                try
                {
                    configurationManager.LoadFromFile(appDataFolder, continueToSyncChangesWithFile: true);
                    return configurationManager;
                }
                catch (Exception ex)
                {
                    //
                    //Can not load settings file. File may be corrupt. Restore default settings? Error message:
                    if (MessageBox.Show("加载配置文件失败，文件可能被破坏，是否恢复默认设置？错误信息： " + ex.Message, "恢复默认设置 ?", MessageBoxButton.YesNo, MessageBoxImage.Hand) != MessageBoxResult.Yes)
                    {
                        return configurationManager;
                    }

                    configurationManager.SaveToFile(appDataFolder, continueToSyncChangesWithFile: true);
                    return configurationManager;
                }
            }

            configurationManager.SaveToFile(appDataFolder, continueToSyncChangesWithFile: true);
            return configurationManager;
        }
    }
}
