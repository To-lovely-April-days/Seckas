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
    public class RandomAccessHotel : PlateSource
    {
        public static string TypeNameRef = "Random Access";

        private static ConfigurationManager ConfigurationManagerPrivate;

        private int ShelvesPrivate;

        private double PitchPrivate;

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
        public virtual int Shelves
        {
            get
            {
                return ShelvesPrivate;
            }
            set
            {
                if (ShelvesPrivate != value)
                {
                    ShelvesPrivate = value;
                    ConfigurationManager.Set("RandomAccessHotelShelves", value);
                }
            }
        }

        [XmlAttribute]
        public virtual double Pitch
        {
            get
            {
                return PitchPrivate;
            }
            set
            {
                if (PitchPrivate != value)
                {
                    PitchPrivate = value;
                    ConfigurationManager.Set("RandomAccessHotelPitch", value);
                }
            }
        }

        [XmlIgnore]
        public override string TypeName => TypeNameRef;

        [XmlIgnore]
        public override UIElement View => new DefaultRandomAccessSettingsView
        {
            DataContext = this
        };

        public RandomAccessHotel()
        {
            ShelvesPrivate = ConfigurationManager.GetOrDefault("RandomAccessHotelShelves", 22);
            PitchPrivate = ConfigurationManager.GetOrDefault("RandomAccessHotelPitch", 23.0);
        }

        public override PlateSource Clone(string name)
        {
            return new RandomAccessHotel
            {
                Name = name,
                ShelvesPrivate = Shelves,
                PitchPrivate = Pitch
            };
        }
    }
}
