using BioFoundry.ApplicationManager.Hardware;
using BioFoundry.ApplicationManager.Storages;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Instruments
{
    [Serializable]
    public class InstrumentInstance : WorkcellItem
    {
        [XmlAttribute]
        public string InstrumentName { get; set; }

        [XmlAttribute]
        public string InstanceName { get; set; }

        [XmlAttribute]
        public string AssemblyVersion { get; set; }

        [XmlAttribute]
        public string Manufacturer { get; set; }

        [XmlElement]
        public Parameters Parameters { get; set; }

        [XmlArray]
        public ObservableCollection<StorageConfiguration> StorageConfigurations { get; set; }

        [XmlAttribute]
        public string SelectedStorageConfiguration { get; set; }

        [XmlAttribute]
        public string SelectedInstrumentConfiguration { get; set; }

        [XmlAttribute]
        public string BackgroundImageLocation { get; set; }

        [XmlAttribute]
        public bool IsSelectivelySimulated { get; set; }

        [XmlAttribute]
        public bool IsDisabled { get; set; }

        [XmlAttribute]
        public bool IsLocked { get; set; }

        public bool IsRemote { get; set; }

        public bool ConnectOnDemand { get; set; }

        public bool DelayShutdown { get; set; }

        public string ShutdownDelay { get; set; }

        public bool IsLandscape { get; set; }

        public string RemoteIP { get; set; }

        public int RemotePort { get; set; }

        public bool IsLinked { get; set; }

        public string LinkedTo { get; set; }

        public bool DisableTraceLogging { get; set; }

        public string DesignatedRobot { get; set; }

        public string Station { get; set; }

        public NestGrip Grip { get; set; }

        [XmlAttribute]
        public string SerialNumber { get; set; }

        public InstrumentInstance()
        {
        }

        public InstrumentInstance(Instrument instrument)
        {
            Grip = instrument.Grip;
            InstanceName = instrument.InstanceName;
            InstrumentName = instrument.Name;
            Parameters = instrument.Parameters;
            StorageConfigurations = instrument.StorageConfigurations;
            SelectedStorageConfiguration = ((instrument.SelectedStorageConfiguration != null) ? instrument.SelectedStorageConfiguration.Name : string.Empty);
            SelectedInstrumentConfiguration = ((instrument.SelectedConfiguration != null) ? instrument.SelectedConfiguration.Name : string.Empty);
            Manufacturer = instrument.Manufacturer;
            AssemblyVersion = instrument.GetAssemblyVersion();
            BackgroundImageLocation = GetInstanceBackgroundFromInstrument(instrument.BackgroundImageLocation);
            IsSelectivelySimulated = instrument.IsSelectivelySimulated;
            IsDisabled = instrument.IsDisabled;
            IsLocked = instrument.IsLocked;
            base.HeithInMillimeters = instrument.HeithInMillimeters;
            base.LayoutPositionLeftInMillimeters = instrument.LayoutPositionLeftInMillimeters;
            base.LayoutPositionTopInMillimeters = instrument.LayoutPositionTopInMillimeters;
            base.Rotation = instrument.Rotation;
            base.WidthInMillimeters = instrument.WidthInMillimeters;
            IsLandscape = instrument.IsLandscape;
            IsRemote = instrument.IsRemote;
            RemoteIP = instrument.RemoteIP;
            RemotePort = instrument.RemotePort;
            ConnectOnDemand = instrument.ConnectOnDemand;
            DelayShutdown = instrument.DelayShutdown;
            ShutdownDelay = instrument.ShutdownMinutes;
            IsLinked = instrument.Linked;
            LinkedTo = instrument.LinkedTo;
            DesignatedRobot = instrument.DesignatedRobot;
            Station = instrument.Station;
            SerialNumber = instrument.SerialNumber;
        }

        public string GetInstanceBackgroundFromInstrument(string instrumentBackground)
        {
            if (string.IsNullOrEmpty(instrumentBackground))
            {
                return string.Empty;
            }
            string[] array = instrumentBackground.Split("\\".ToCharArray());
            if (array.Length > 1)
            {
                return "%InstallFolder%" + array[array.Length - 1];
            }
            return instrumentBackground;
        }
    }
}
