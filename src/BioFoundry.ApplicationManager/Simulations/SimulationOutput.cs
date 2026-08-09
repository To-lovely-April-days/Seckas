using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Simulations
{
    [Serializable]
    public class SimulationOutput : INotifyPropertyChanged
    {
        private string OutputValuePrivate;

        [XmlAttribute]
        public string VariableName { get; set; }

        [XmlAttribute]
        public string OutputValue
        {
            get
            {
                return OutputValuePrivate;
            }
            set
            {
                if (OutputValuePrivate != value)
                {
                    OutputValuePrivate = value;
                    OnPropertyChanged("OutputValue");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
