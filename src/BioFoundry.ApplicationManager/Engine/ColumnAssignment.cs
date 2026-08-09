using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Engine
{
    [Serializable]
    public class ColumnAssignment : INotifyPropertyChanged
    {
        private int ColumnPrivate = 1;

        private string VariablePrivate;

        [XmlAttribute]
        public int Column
        {
            get
            {
                return ColumnPrivate;
            }
            set
            {
                if (value < 1)
                {
                    throw new ArgumentException("Value must be > 0");
                }
                if (ColumnPrivate != value)
                {
                    ColumnPrivate = value;
                    OnPropertyChanged("Column");
                }
            }
        }

        [XmlAttribute]
        public string Variable
        {
            get
            {
                return VariablePrivate;
            }
            set
            {
                if (VariablePrivate != value)
                {
                    VariablePrivate = value;
                    OnPropertyChanged("Variable");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public ColumnAssignment()
        {
            ColumnPrivate = 1;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public override string ToString()
        {
            return "Column " + Column + " -> " + Variable;
        }
    }
}
