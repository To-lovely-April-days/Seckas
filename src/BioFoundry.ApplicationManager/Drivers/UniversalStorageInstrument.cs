using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Drivers
{
    public class UniversalStorageInstrument : Instrument
    {
        private RuntimeDataManager RuntimeDataManagerPrivate;

        private ProgramManager ProgramManagerPrivate;

        public static string[] PickListColumns = new string[4] { "Barcode", "Hotel", "Shelf", "Complete" };

        private List<string> ContentsTableColumns = new List<string> { "Barcode", "Hotel", "Shelf", "Previous_Hotel", "Previous_Shelf", "In_Time", "Desired_Duration" };

        [XmlIgnore]
        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (RuntimeDataManagerPrivate == null)
                {
                    RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                }
                return RuntimeDataManagerPrivate;
            }
        }

        [XmlIgnore]
        public ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public string ContentsTableName => RuntimeDataManager.CleanName(base.InstanceName + "_Contents");

        public string PickListTableName => RuntimeDataManager.CleanName(base.InstanceName + "_Pick_List");

        public DateTime LastPlateGet { get; set; }

        public UniversalStorageInstrument()
        {
            this.SetPropertyIfExists("IsLinkable", value: true);
            base.PropertiesButtons.Add(new PropertiesButton
            {
                Name = "Configure",
                ToolTip = "Configure Storage",
                Command = new XRelayCommand<object>(delegate
                {
                    LaunchStorageConfiguration();
                })
            });
            base.PropertiesButtons.Add(new PropertiesButton
            {
                Name = "Content",
                ToolTip = "Edit Content",
                Command = new XRelayCommand<object>(delegate
                {
                    ContentManager.BuildDataTables();
                    LaunchStorageContentView();
                })
            });
            base.RunTimeButton = new PropertiesButton
            {
                Name = "Content",
                ToolTip = "Edit Content",
                Command = new XRelayCommand<object>(delegate
                {
                    LaunchStorageContentView();
                })
            };
            if (base.SelectedStorageConfiguration == null && base.StorageConfigurations != null && base.StorageConfigurations.Count > 0)
            {
                base.SelectedStorageConfiguration = base.StorageConfigurations.FirstOrDefault();
            }
            base.Nests.Clear();
        }
    }
}
