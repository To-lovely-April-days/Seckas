using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Storages
{
    [XmlRoot]
    [XmlInclude(typeof(LIFOStack))]
    [XmlInclude(typeof(RandomAccessHotel))]
    public class PlateSource : INotifyPropertyChanged
    {
        private string NamePrivate;

        [XmlAttribute]
        public virtual string Name
        {
            get
            {
                return NamePrivate;
            }
            set
            {
                if (NamePrivate != value)
                {
                    NamePrivate = value;
                    OnPropertyChanged("Name");
                }
            }
        }

        [XmlIgnore]
        public virtual string TypeName => string.Empty;

        [XmlIgnore]
        public virtual UIElement View => null;

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual PlateSource Clone(string name)
        {
            throw new NotImplementedException("Cannot Clone");
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
