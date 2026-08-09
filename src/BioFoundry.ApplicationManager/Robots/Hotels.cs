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
    public class Hotels : BindableBase
    {
        [XmlArray]
        public ObservableCollection<HotelDefinition> HotelDefinitions { get; set; }

        public event EventHandler HotelsModified;

        public Hotels()
        {
            HotelDefinitions = new ObservableCollection<HotelDefinition>();
            HotelDefinitions.CollectionChanged += HotelDefinitions_CollectionChanged;
        }

        private void HotelDefinitions_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnHotelsModified();
            HookupChangedEvents();
        }

        internal void HookupChangedEvents()
        {
            foreach (HotelDefinition hotelDefinition in HotelDefinitions)
            {
                hotelDefinition.PropertyChanged -= hotel_PropertyChanged;
                hotelDefinition.PropertyChanged += hotel_PropertyChanged;
            }
        }

        private void hotel_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnHotelsModified();
        }

        private string SaveToString()
        {
            return Serializer.SerializeToXmlString(this);
        }

        private static Hotels LoadFromString(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return new Hotels();
            }
            Hotels hotels = Serializer.DeserializeFromXmlString<Hotels>(value);
            hotels.HookupChangedEvents();
            return hotels;
        }

        public void SaveToFile(IRobotInstrument robot)
        {
            File.WriteAllText(ConfigurationManager.AppDataFolder + "\\" + robot.InstanceName + " Hotels.xml", SaveToString());
        }

        public static Hotels LoadFromFile(IRobotInstrument robot)
        {
            string path = ConfigurationManager.AppDataFolder + "\\" + robot.InstanceName + " Hotels.xml";
            if (!File.Exists(path))
            {
                new Hotels().SaveToFile(robot);
            }
            return LoadFromString(File.ReadAllText(path));
        }

        protected virtual void OnHotelsModified()
        {
            if (this.HotelsModified != null)
            {
                this.HotelsModified(this, EventArgs.Empty);
            }
        }
    }
}
