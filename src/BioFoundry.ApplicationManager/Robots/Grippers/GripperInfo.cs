using BioFoundry.Base.Common;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Robots
{
    [Serializable]
    public class GripperInfo : INotifyPropertyChanged
    {
        private double PortraitOpenPositionPrivate=1000d;

        private double PortraitClosedPositionPrivate;

        private double LandscapeOpenPositionPrivate=830d;

        private double LandscapeClosedPositionPrivate;

        [XmlAttribute]
        public double PortraitOpenPosition
        {
            get
            {
                return PortraitOpenPositionPrivate;
            }
            set
            {
                if (PortraitOpenPositionPrivate != value)
                {
                    PortraitOpenPositionPrivate = value;
                    OnPropertyChanged("PortraitOpenPosition");
                }
            }
        }

        [XmlAttribute]
        public double PortraitClosedPosition
        {
            get
            {
                return PortraitClosedPositionPrivate;
            }
            set
            {
                if (PortraitClosedPositionPrivate != value)
                {
                    PortraitClosedPositionPrivate = value;
                    OnPropertyChanged("PortraitClosedPosition");
                }
            }
        }

        [XmlAttribute]
        public double LandscapeOpenPosition
        {
            get
            {
                return LandscapeOpenPositionPrivate;
            }
            set
            {
                if (LandscapeOpenPositionPrivate != value)
                {
                    LandscapeOpenPositionPrivate = value;
                    OnPropertyChanged("LandscapeOpenPosition");
                }
            }
        }

        [XmlAttribute]
        public double LandscapeClosedPosition
        {
            get
            {
                return LandscapeClosedPositionPrivate;
            }
            set
            {
                if (LandscapeClosedPositionPrivate != value)
                {
                    LandscapeClosedPositionPrivate = value;
                    OnPropertyChanged("LandscapeClosedPosition");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public double GetGripTarget(GripMode mode, GripState state)
        {
            if (mode == GripMode.Landscape)
            {
                if (state == GripState.Closed)
                {
                    return LandscapeClosedPosition;
                }
                return LandscapeOpenPosition;
            }
            if (state == GripState.Closed)
            {
                return PortraitClosedPosition;
            }
            return PortraitOpenPosition;
        }

        public string SaveToString()
        {
            return Serializer.SerializeToXmlString(this);
        }

        public static GripperInfo LoadFromString(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return new GripperInfo
                {
                    LandscapeOpenPosition = 133.0,
                    LandscapeClosedPosition = 120.0,
                    PortraitOpenPosition = 100.0,
                    PortraitClosedPosition = 75.0
                };
            }
            return Serializer.DeserializeFromXmlString<GripperInfo>(value);
        }

        public void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
