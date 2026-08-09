using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Robots
{
    [Serializable]
    public class Pose : BindableBase
    {
        private double _x;

        private double _y;

        private double _z;

        private double _yaw;

        private double _pitch;

        private double _roll;

        private string _name = "";

        public double X
        {
            get
            {
                return _x;
            }
            set
            {
                if (value != _x)
                {
                    _x = value;
                    RaisePropertyChanged("X");
                }
            }
        }

        public double Y
        {
            get
            {
                return _y;
            }
            set
            {
                if (value != _y)
                {
                    _y = value;
                    RaisePropertyChanged("Y");
                }
            }
        }

        public double Z
        {
            get
            {
                return _z;
            }
            set
            {
                if (value != _z)
                {
                    _z = value;
                    RaisePropertyChanged("Z");
                }
            }
        }

        public double Yaw
        {
            get
            {
                return _yaw;
            }
            set
            {
                if (value != _yaw)
                {
                    _yaw = value;
                    RaisePropertyChanged("Yaw");
                }
            }
        }

        public double Pitch
        {
            get
            {
                return _pitch;
            }
            set
            {
                if (value != _pitch)
                {
                    _pitch = value;
                    RaisePropertyChanged("Pitch");
                }
            }
        }

        public double Roll
        {
            get
            {
                return _roll;
            }
            set
            {
                if (value != _roll)
                {
                    _roll = value;
                    RaisePropertyChanged("Roll");
                }
            }
        }

        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                if (value != _name)
                {
                    _name = value;
                    RaisePropertyChanged("Name");
                }
            }
        }

        public Pose()
        {
        }

        public Pose(double x, double y, double z, double yaw, double pitch, double roll)
        {
            X = x;
            Y = y;
            Z = z;
            Yaw = yaw;
            Pitch = pitch;
            Roll = roll;
        }

        public Pose SubtractPose(Pose subtractPose)
        {
            return new Pose
            {
                X = X - subtractPose.X,
                Y = Y - subtractPose.Y,
                Z = Z - subtractPose.Z,
                Yaw = Yaw - subtractPose.Yaw,
                Pitch = Pitch - subtractPose.Pitch,
                Roll = Roll - subtractPose.Roll
            };
        }

        public Pose AddPoses(Pose addPose)
        {
            return new Pose
            {
                X = X + addPose.X,
                Y = Y + addPose.Y,
                Z = Z + addPose.Z,
                Yaw = Yaw + addPose.Yaw,
                Pitch = Pitch + addPose.Pitch,
                Roll = Roll + addPose.Roll
            };
        }

        public override string ToString()
        {
            return X + " " + Y + " " + Z + " " + Yaw + " " + Pitch + " " + Roll;
        }
    }
}
