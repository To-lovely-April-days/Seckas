using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Storages
{
    public class LIFOStack : PlateSource
    {
        public static string TypeNameRef = "LIFO";

        private static ConfigurationManager ConfigurationManagerPrivate;

        private double HeightPrivate;

        private static ConfigurationManager ConfigurationManager
        {
            get
            {
                if (ConfigurationManagerPrivate == null)
                {
                    ConfigurationManagerPrivate = BootStrapper.GetInstance<ConfigurationManager>();
                }
                return ConfigurationManagerPrivate;
            }
        }

        [XmlAttribute]
        public double Height
        {
            get
            {
                return HeightPrivate;
            }
            set
            {
                if (HeightPrivate != value)
                {
                    HeightPrivate = value;
                    ConfigurationManager.Set("LIFOStackHeight", value);
                }
            }
        }

        [XmlIgnore]
        public override string TypeName => TypeNameRef;

        [XmlIgnore]
        public override UIElement View => new DefaultLIFOSettingsView
        {
            DataContext = this
        };

        public LIFOStack()
        {
            HeightPrivate = ConfigurationManager.GetOrDefault("LIFOStackHeight", 700.0);
        }

        public override PlateSource Clone(string name)
        {
            return new LIFOStack
            {
                Name = name,
                HeightPrivate = Height
            };
        }
    }
}
