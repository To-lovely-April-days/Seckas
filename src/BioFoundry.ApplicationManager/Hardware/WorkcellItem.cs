using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Hardware
{
    /// <summary>
    /// 工作单元（仪器）外形参数数据，长，宽，高，旋转角度，离左边，上边距离
    /// </summary>
    public class WorkcellItem : BindableBase, ISelectable
    {      
        private double _WidthInMillimeters;
        public double WidthInMillimeters
        {
            get
            {
                if (_WidthInMillimeters == 0.0)
                {
                    return 152;
                } 
                return _WidthInMillimeters;
            }
            set
            {
                if (_WidthInMillimeters != value)
                { 
                     SetProperty(ref _WidthInMillimeters, value);
                    OnLayoutUpdated();
                }
            }
        }

        private double _HeithInMillimeters;
        public double HeithInMillimeters
        {
            get
            {
                if (_HeithInMillimeters == 0.0)
                {
                    return 152;
                }
                return _HeithInMillimeters;
            }
            set
            {
                if (_HeithInMillimeters != value)
                {
                    SetProperty(ref _HeithInMillimeters, value);
                    OnLayoutUpdated();
                }
            }
        }

        private double _HeightInMillimeters;
        public double HeightInMillimeters
        {
            get
            {
                if (_HeightInMillimeters == 0.0)
                {
                    return 152;
                }
                return _HeightInMillimeters;
            }
            set
            {
                if (_HeightInMillimeters != value)
                {
                    SetProperty(ref _HeightInMillimeters, value);
                    OnLayoutUpdated();
                }
            }
        }
         
        private double _Rotation;
        public double Rotation
        {
            get
            { 
                return _Rotation;
            }
            set
            {
                if (_Rotation != value)
                {
                    SetProperty(ref _Rotation, value);
                    OnLayoutUpdated();
                }
            }
        }
         
        private double _LayoutPositionLeftInMillimeters;
        public double LayoutPositionLeftInMillimeters
        {
            get
            {
                return _LayoutPositionLeftInMillimeters;
            }
            set
            {
                if (_LayoutPositionLeftInMillimeters != value)
                { 
                    SetProperty(ref _LayoutPositionLeftInMillimeters, value);
                    OnLayoutUpdated();
                }
            }
        }

        private double _LayoutPositionTopInMillimeters;
        public double LayoutPositionTopInMillimeters
        {
            get
            {
                return _LayoutPositionTopInMillimeters;
            }
            set
            {
                if (_LayoutPositionTopInMillimeters != value)
                {
                    SetProperty(ref _LayoutPositionTopInMillimeters, value);
                    OnLayoutUpdated();
                }
            }
        }


        private bool _IsSelected;
        public bool IsSelected
        {
            get
            {
                return _IsSelected;
            }
            set
            {
                if (_IsSelected != value)
                { 
                    SetProperty(ref _IsSelected, value);
                    OnLayoutUpdated();
                }
            }
        }

        protected virtual void OnLayoutUpdated()
        {
        }
    }
}
