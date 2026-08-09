using BioFoundry.ApplicationManager.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Robots
{
    /// <summary>
    /// 笛卡尔坐标
    /// </summary>
    [Serializable]
    public class CartesianLocation : Location
    {
        public const string SLIDE = "Slide";

        private double _x;

        private double _y;

        private double _z;

        private double _roll;

        private double _pitch; //pitch是围绕X轴旋转

        private double _yaw; //yaw是围绕Y轴旋转

        private double _slide; //roll是围绕Z轴旋转

        public static string[] Names = new string[7] { "X", "Y", "Z", "Yaw", "Pitch", "Roll", "Slide" };

        public double X
        {
            get
            {
                return _x;
            }
            set
            {
                if (_x != value)
                {
                    _x = value;
                    RaisePropertyChanged("X");
                    RaisePropertyChanged(string.Empty);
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
                if (_y != value)
                {
                    _y = value;
                    RaisePropertyChanged("Y");
                    RaisePropertyChanged(string.Empty);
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
                if (_z != value)
                {
                    _z = value;
                    RaisePropertyChanged("Z");
                    RaisePropertyChanged(string.Empty);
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
                if (_roll != value)
                {
                    _roll = value;
                    RaisePropertyChanged("Roll");
                    RaisePropertyChanged(string.Empty);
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
                if (_pitch != value)
                {
                    _pitch = value;
                    RaisePropertyChanged("Pitch");
                    RaisePropertyChanged(string.Empty);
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
                if (_yaw != value)
                {
                    _yaw = value;
                    RaisePropertyChanged("Yaw");
                    RaisePropertyChanged(string.Empty);
                }
            }
        }

        public double Slide
        {
            get
            {
                return _slide;
            }
            set
            {
                if (_slide != value)
                {
                    _slide = value;
                    RaisePropertyChanged("Slide");
                    RaisePropertyChanged(string.Empty);
                }
            }
        }

        public bool IsSlideValid { get; set; }

        public double Rx
        {
            get
            {
                return Roll;
            }
            set
            {
                Roll = value;
            }
        }

        public double Ry
        {
            get
            {
                return Pitch;
            }
            set
            {
                Pitch = value;
            }
        }

        public double Rz
        {
            get
            {
                return Yaw;
            }
            set
            {
                Yaw = value;
            }
        }

        public double GetValue(string name)
        {
            return name switch
            {
                "X" => X,
                "Y" => Y,
                "Z" => Z,
                "Yaw" => Yaw,
                "Pitch" => Pitch,
                "Roll" => Roll,
                "Slide" => Slide,
                _ => throw new InvalidOperationException("Invalid cartesian location value: " + name),
            };
        }

        public void SetValue(string name, double value)
        {
            switch (name)
            {
                case "X":
                    X = value;
                    break;
                case "Y":
                    Y = value;
                    break;
                case "Z":
                    Z = value;
                    break;
                case "Yaw":
                    Yaw = value;
                    break;
                case "Pitch":
                    Pitch = value;
                    break;
                case "Roll":
                    Roll = value;
                    break;
                case "Slide":
                    Slide = value;
                    break;
                default:
                    throw new InvalidOperationException("Invalid cartesian location value: " + name);
            }
        }

        public CartesianLocation()
        {
            IsSlideValid = false;
        }

        public CartesianLocation(string name, int index, double x, double y, double z, double yaw, double pitch, double roll, double slide, double zClearance = 50.0, bool verticalOffset = true)
        {
            base.Name = name;
            base.Index = index;
            X = x;
            Y = y;
            Z = z;
            Pitch = pitch;
            Roll = roll;
            Yaw = yaw;
            Slide = slide;
            base.ZClearance = zClearance;
            base.VerticalOffset = verticalOffset;
            IsSlideValid = true;
        }

        public CartesianLocation(string name, int index, double x, double y, double z, double yaw, double pitch, double roll, double zClearance = 50.0, bool verticalOffset = true)
            : this(name, index, x, y, z, yaw, pitch, roll, double.NaN, zClearance, verticalOffset)
        {
            IsSlideValid = false;
        }

        public override string ToString()
        {
            return base.Name + " - Cartesian - X: " + X.ToString("F2") + ", Y: " + Y.ToString("F2") + ", Z: " + Z.ToString("F2") + ", Yaw: " + Yaw.ToString("F3") + ", Pitch: " + Pitch.ToString("F3") + ", Roll: " + Roll.ToString("F3") + (IsSlideValid ? (", Slide: " + Slide.ToString("F1")) : "") + ", Z-Clearance: " + ZClearance.ToString("F1");
        }

        protected override object BuildPropertiesView()
        {
            return new CartesianLocationPropertiesView
            {
                DataContext = this
            };
        }

        public bool Matches(CartesianLocation location)
        {
            if (X == location.X && Y == location.Y && Z == location.Z && Yaw == location.Yaw && Pitch == location.Pitch && Roll == location.Roll && IsSlideValid == location.IsSlideValid && Slide == location.Slide)
            {
                return true;
            }
            return false;
        }

        public CartesianLocation Clone()
        {
            return new CartesianLocation(base.Name, base.Index, X, Y, Z, Yaw, Pitch, Roll, Slide, base.ZClearance, base.VerticalOffset)
            {
                IsSlideValid = IsSlideValid
            };
        }

        public JointLocation AsJointLocation()
        {
            return new JointLocation(base.Name, base.Index, X, Y, Z, Yaw, Pitch, Roll, base.ZClearance, base.VerticalOffset);
        }

        public static CartesianLocation GetWeightedAverage(CartesianLocation topLocation, CartesianLocation bottomLocation, double z)
        {
            double num = topLocation.Z - bottomLocation.Z;
            double num2 = ((num == 0.0) ? 0.0 : ((z - bottomLocation.Z) / num));
            CartesianLocation cartesianLocation = new CartesianLocation
            {
                Name = "Average",
                Index = 0,
                IsSlideValid = (topLocation.IsSlideValid && bottomLocation.IsSlideValid)
            };
            string[] names = Names;
            foreach (string name in names)
            {
                cartesianLocation.SetValue(name, bottomLocation.GetValue(name) + (topLocation.GetValue(name) - bottomLocation.GetValue(name)) * num2);
            }
            return cartesianLocation;
        }
    }
}
