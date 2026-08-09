using DriverTest.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DriverTest.Model
{
    public class CartesianTranModel : NotifyBase
    {
        private double _X=11;
        public double X
        {
            get { return _X; }
            set
            {
                _X = value;
                this.NotifyChanged();
            }
        }

        private double _Y=-13;
        public double Y
        {
            get { return _Y; }
            set
            {
                _Y = value;
                this.NotifyChanged();
            }
        }


        private double _Z=7;
        public double Z
        {
            get { return _Z; }
            set
            {
                _Z = value;
                this.NotifyChanged();
            }
        }

        private double _Rx=174;
        public double Rx
        {
            get { return _Rx; }
            set
            {
                _Rx = value;
                this.NotifyChanged();
            }
        }

        private double _Ry=-14;
        public double Ry
        {
            get { return _Ry; }
            set
            {
                _Ry = value;
                this.NotifyChanged();
            }
        }

        private double _Rz=146;
        public double Rz
        {
            get { return _Rz; }
            set
            {
                _Rz = value;
                this.NotifyChanged();
            }
        }
    }
}
