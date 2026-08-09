using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Robots
{
    [Serializable]
    [XmlInclude(typeof(CartesianLocation))]
    [XmlInclude(typeof(JointLocation))]
    [XmlInclude(typeof(VisionLocation))]
    public class Location : BindableBase
    {

        private string _Name; 
        public string Name
        {
            get
            {
                return _Name;
            }
            set
            {
                if (value.Contains(","))
                {
                    MessageBox.Show("Location Names cannot contain commas.");
                }
             SetProperty(ref _Name, value);
            }
        }

        private int _Index;
        public int Index
        {
            get
            {
                return _Index;
            }
            set
            {
               SetProperty(ref _Index, value);
            }
        }
         
        private double _ZClearance;
        public double ZClearance
        {
            get
            {
                return _ZClearance;
            }
            set
            {
                SetProperty(ref _ZClearance, value);
            }
        }
         
        private bool _VerticalOffset;
        public bool VerticalOffset
        {
            get
            {
                return _VerticalOffset;
            }
            set
            {
               SetProperty(ref _VerticalOffset, value);
            }
        }

        public object PropertiesView => BuildPropertiesView();

        public Location(string name)
        {
            Name = name;
            Index = -1;
            ZClearance = 0.0;
            VerticalOffset = true;
        }

        public Location(string name, int index, double zClearance, bool verticalOffset)
        {
            Name = name;
            Index = index;
            ZClearance = zClearance;
            VerticalOffset = verticalOffset;
        }

        public Location()
        {
        }

        protected virtual object BuildPropertiesView()
        {
            return ToString();
        }
    }
}
