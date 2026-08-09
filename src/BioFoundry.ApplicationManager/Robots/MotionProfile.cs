using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Robots
{
    [Serializable]
    public class MotionProfile : BindableBase
    {
        private string NamePrivate; 
        private double VelocityPrivate; 
        private double AccelerationPrivate=0.5; 
        private double DecelerationPrivate; 
        private bool StraightPrivate;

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

        [XmlAttribute]
        public double Velocity
        {
            get
            {
                return VelocityPrivate;
            }
            set
            {
               SetProperty(ref VelocityPrivate, value);
            }
        }

        [XmlAttribute]
        public double Acceleration
        {
            get
            {
                return AccelerationPrivate;
            }
            set
            {
               SetProperty(ref AccelerationPrivate, value);
            }
        }

        [XmlAttribute]
        public double Deceleration
        {
            get
            {
                return DecelerationPrivate;
            }
            set
            {
              SetProperty(ref DecelerationPrivate, value);
            }
        }

        [XmlAttribute]
        public bool Straight
        {
            get
            {
                return StraightPrivate;
            }
            set
            {
              SetProperty(ref StraightPrivate, value);
            }
        }
    }
}
