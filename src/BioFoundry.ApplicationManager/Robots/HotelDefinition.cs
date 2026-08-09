using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Robots
{
    [Serializable]
    public class HotelDefinition : BindableBase
    {  
        private string NamePrivate;
        [XmlAttribute]
        public string Name
        {
            get
            {
                return NamePrivate;
            }
            set
            {
              SetProperty(ref NamePrivate, value);
            }
        } 

        private string _TopTeachPoint;
        [XmlAttribute]
        public string TopTeachPoint
        {
            get
            {
                return _TopTeachPoint;
            }
            set
            {
               SetProperty(ref _TopTeachPoint, value);
            }
        }
         
        private string _BottomTeachPoint;
        [XmlAttribute]
        public string BottomTeachPoint
        {
            get
            {
                return _BottomTeachPoint;
            }
            set
            {
              SetProperty(ref _BottomTeachPoint, value);
            }
        } 

        private string _WayPoint;
        [XmlAttribute]
        public string WayPoint
        {
            get
            {
                return _WayPoint;
            }
            set
            {
              SetProperty(ref _WayPoint, value);
            }
        }
         
        private string _ScanTeachPoint;
        [XmlAttribute]
        public string ScanTeachPoint
        {
            get
            {
                return _ScanTeachPoint;
            }
            set
            {
            SetProperty(ref _ScanTeachPoint, value);
            }
        } 

        private string _RetractTeachPoint;
        [XmlAttribute]
        public string RetractTeachPoint
        {
            get
            {
                return _RetractTeachPoint;
            }
            set
            {
                SetProperty(ref _RetractTeachPoint, value);
            }
        }

        private short _HotelCapacity;
        [XmlAttribute]
        public short HotelCapacity
        {
            get
            {
                return _HotelCapacity;
            }
            set
            {
              SetProperty(ref _HotelCapacity, value);
            }
        }
         
        private double _LiftHeightInMM;
        [XmlAttribute]
        public double LiftHeightInMM
        {
            get
            {
                return _LiftHeightInMM;
            }
            set
            {
                SetProperty(ref _LiftHeightInMM, value);
            }
        }


        private ObservableCollection<GripMode> _GripModes = new ObservableCollection<GripMode>
        {
            GripMode.Portrait,
            GripMode.Landscape
        };
        [XmlIgnore]
        public ObservableCollection<GripMode> GripModes
        {
            get
            {
                return _GripModes;
            }
            set
            {
          SetProperty(ref _GripModes, value);
            }
        }


        private GripMode _SelectedGripMode;
        [XmlAttribute]
        public GripMode SelectedGripMode
        {
            get
            {
                return _SelectedGripMode;
            }
            set
            {
              SetProperty(ref _SelectedGripMode,value);
            }
        }
    }
}
