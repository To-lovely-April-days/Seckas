using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Robots
{
    [Serializable]
    public class Stacks : BindableBase
    {
        [XmlArray]
        public ObservableCollection<StackDefinition> StackDefinitions { get; set; }

        public event EventHandler StacksModified;

        public Stacks()
        {
            StackDefinitions = new ObservableCollection<StackDefinition>();
            StackDefinitions.CollectionChanged += StackDefinitions_CollectionChanged;
        }

        private void StackDefinitions_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnStacksModified();
            HookupChangedEvent();
        }

        internal void HookupChangedEvent()
        {
            foreach (StackDefinition stackDefinition in StackDefinitions)
            {
                stackDefinition.PropertyChanged -= stackDefinition_PropertyChanged;
                stackDefinition.PropertyChanged += stackDefinition_PropertyChanged;
            }
        }

        private void stackDefinition_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnStacksModified();
        }

        private string SaveToString()
        {
            return Serializer.SerializeToXmlString(this);
        }

        private static Stacks LoadFromString(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return new Stacks();
            }
            Stacks stacks = Serializer.DeserializeFromXmlString<Stacks>(value);
            stacks.HookupChangedEvent();
            return stacks;
        }

        public void SaveToFile(IRobotInstrument robot)
        {
            File.WriteAllText(ConfigurationManager.AppDataFolder + "\\" + robot.InstanceName + " Stacks.xml", SaveToString());
        }

        public static Stacks LoadFromFile(IRobotInstrument robot)
        {
            string path = ConfigurationManager.AppDataFolder + "\\" + robot.InstanceName + " Stacks.xml";
            if (!File.Exists(path))
            {
                new Stacks().SaveToFile(robot);
            }
            return LoadFromString(File.ReadAllText(path));
        }

        protected virtual void OnStacksModified()
        {
            if (this.StacksModified != null)
            {
                this.StacksModified(this, EventArgs.Empty);
            }
        }
    }
}
