using BioFoundry.ApplicationManager.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Robots
{
    /// <summary>
    /// 关节坐标
    /// </summary>
    [Serializable]
    [XmlInclude(typeof(VisionLocation))]
    public class JointLocation : Location
    {

        private double Joint1Private;
        public double Joint1
        {
            get
            {
                return Joint1Private;
            }
            set
            {
                if (Joint1Private != value)
                {
                    Joint1Private = value;
                    RaisePropertyChanged("Joint1");
                    RaisePropertyChanged(string.Empty);
                }
            }
        }
         
        private double Joint2Private;
        public double Joint2
        {
            get
            {
                return Joint2Private;
            }
            set
            {
                if (Joint2Private != value)
                {
                    Joint2Private = value;
                    RaisePropertyChanged("Joint2");
                    RaisePropertyChanged(string.Empty);
                }
            }
        }
         
        private double Joint3Private;
        public double Joint3
        {
            get
            {
                return Joint3Private;
            }
            set
            {
                if (Joint3Private != value)
                {
                    Joint3Private = value;
                    RaisePropertyChanged("Joint3");
                    RaisePropertyChanged(string.Empty);
                }
            }
        }
         
        private double Joint4Private;
        public double Joint4
        {
            get
            {
                return Joint4Private;
            }
            set
            {
                if (Joint4Private != value)
                {
                    Joint4Private = value;
                    RaisePropertyChanged("Joint4");
                    RaisePropertyChanged(string.Empty);
                }
            }
        }

        private double Joint5Private;
        public double Joint5
        {
            get
            {
                return Joint5Private;
            }
            set
            {
                if (Joint5Private != value)
                {
                    Joint5Private = value;
                    RaisePropertyChanged("Joint5");
                    RaisePropertyChanged(string.Empty);
                }
            }
        }
         
        private double Joint6Private;
        public double Joint6
        {
            get
            {
                return Joint6Private;
            }
            set
            {
                if (Joint6Private != value)
                {
                    Joint6Private = value;
                    RaisePropertyChanged("Joint6");
                    RaisePropertyChanged(string.Empty);
                }
            }
        }
         
        private double _joint7;
        public double Joint7
        {
            get
            {
                return _joint7;
            }
            set
            {
                if (_joint7 != value)
                {
                    _joint7 = value;
                    RaisePropertyChanged("Joint7");
                    RaisePropertyChanged(string.Empty);
                }
            }
        }

        public double this[int index]
        {
            get
            {
                return index switch
                {
                    0 => Joint1,
                    1 => Joint2,
                    2 => Joint3,
                    3 => Joint4,
                    4 => Joint5,
                    5 => Joint6,
                    6 => Joint7,
                    _ => double.NaN,
                };
            }
            set
            {
                switch (index)
                {
                    case 0:
                        Joint1 = value;
                        break;
                    case 1:
                        Joint2 = value;
                        break;
                    case 2:
                        Joint3 = value;
                        break;
                    case 3:
                        Joint4 = value;
                        break;
                    case 4:
                        Joint5 = value;
                        break;
                    case 5:
                        Joint6 = value;
                        break;
                    case 6:
                        Joint7 = value;
                        break;
                    default:
                        throw new InvalidOperationException("Invalid joint index.");
                }
            }
        }

        public JointLocation()
        {
        }

        public JointLocation(string name)
        {
            base.Name = name;
        }

        public JointLocation(string name, int index, double joint1, double joint2, double joint3, double joint4, double joint5, double joint6, double joint7, double zClearance = 50.0, bool verticalOffset = true)
        {
            base.Name = name;
            base.Index = index;
            Joint1 = joint1;
            Joint2 = joint2;
            Joint3 = joint3;
            Joint4 = joint4;
            Joint5 = joint5;
            Joint6 = joint6;
            Joint7 = joint7;
            base.ZClearance = zClearance;
            base.VerticalOffset = verticalOffset;
        }

        public JointLocation(string name, int index, double joint1, double joint2, double joint3, double joint4, double joint5, double joint6, double zClearance = 50.0, bool verticalOffset = true)
            : this(name, index, joint1, joint2, joint3, joint4, joint5, joint6, double.NaN, zClearance, verticalOffset)
        {
        }

        public override string ToString()
        {
            string text = base.Name + " - Joint - Joint 1: " + Joint1 + ", Joint 2: " + Joint2 + ", Joint 3: " + Joint3 + ", Joint 4: " + Joint4 + ", Joint 5: " + Joint5 + ", Joint 6: " + Joint6;
            if (!double.IsNaN(_joint7))
            {
                text = text + ", Joint 7: " + _joint7;
            }
            return text;
        }

        protected override object BuildPropertiesView()
        {
            return new JointLocationPropertiesView
            {
                DataContext = this
            };
        }

        public bool Matches(JointLocation location)
        {
            if (Joint1 == location.Joint1 && Joint2 == location.Joint2 && Joint3 == location.Joint3 && Joint4 == location.Joint4 && Joint5 == location.Joint5 && Joint6 == location.Joint6 && Joint7 == location.Joint7)
            {
                return base.Index == location.Index;
            }
            return false;
        }

        public JointLocation Clone()
        {
            return new JointLocation(base.Name, base.Index, Joint1, Joint2, Joint3, Joint4, Joint5, Joint6, Joint7, base.ZClearance, base.VerticalOffset);
        }
    }
}
