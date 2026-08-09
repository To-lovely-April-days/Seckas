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
    public class StackDefinition : BindableBase
    { 
      
        private string _Name;
        [XmlAttribute]
        public string Name
        {
            get
            {
                return _Name;
            }
            set
            {
               SetProperty(ref _Name, value);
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
                SetProperty(ref _SelectedGripMode, value);
            }
        } 

        private double _StackHeightInMM;
        [XmlAttribute]
        public double StackHeightInMM
        {
            get
            {
                return _StackHeightInMM;
            }
            set
            {
             SetProperty(ref _StackHeightInMM, value);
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

        private double _TeachPlateGripHeightInMM;
        [XmlAttribute]
        public double TeachPlateGripHeightInMM
        {
            get
            {
                return _TeachPlateGripHeightInMM;
            }
            set
            {
                SetProperty(ref _TeachPlateGripHeightInMM, value);
            }
        }

        private double _SensorOffsetFromGripInMM;
        [XmlAttribute]
        public double SensorOffsetFromGripInMM
        {
            get
            {
                return _SensorOffsetFromGripInMM;
            }
            set
            {
                SetProperty(ref _SensorOffsetFromGripInMM, value);
            }
        }
         
        private bool _UseSensorToFindPlate;
        [XmlAttribute]
        public bool UseSensorToFindPlate
        {
            get
            {
                return _UseSensorToFindPlate;
            }
            set
            {
             SetProperty(ref _UseSensorToFindPlate, value);
            }
        }

        private double _XOffset;
        [XmlAttribute]
        public double XOffset
        {
            get
            {
                return _XOffset;
            }
            set
            {
                SetProperty(ref _XOffset, value);
            }
        }
         
        private double _YOffset;
        [XmlAttribute]
        public double YOffset
        {
            get
            {
                return _YOffset;
            }
            set
            {
                SetProperty(ref _YOffset, value);
            }
        }
    }
}
