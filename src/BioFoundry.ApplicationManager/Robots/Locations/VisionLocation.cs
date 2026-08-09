using BioFoundry.ApplicationManager.Views;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Robots
{
    [Serializable]
    public class VisionLocation : JointLocation
    {
        private Pose _visionPosePrivate = new Pose();

        private string _locationCodeDataPrivate = "";

        private string _visionSystemNamePrivate = "";

        private string _visionCalibrationNamePrivate = "";

        private string _gripperProfileName = "";

        private bool subscribedToVisionPose;

        [XmlIgnore]
        public XRelayCommand VisionTeachData { get; private set; }

        public Pose VisionPose
        {
            get
            {
                if (!subscribedToVisionPose)
                {
                    _visionPosePrivate.PropertyChanged += VisionPose_PropertyChanged;
                    subscribedToVisionPose = true;
                }
                return _visionPosePrivate;
            }
            set
            {
                if (!subscribedToVisionPose)
                {
                    _visionPosePrivate.PropertyChanged += VisionPose_PropertyChanged;
                    subscribedToVisionPose = true;
                }
                if (_visionPosePrivate != value)
                {
                    _visionPosePrivate.PropertyChanged -= VisionPose_PropertyChanged;
                    _visionPosePrivate = value;
                    _visionPosePrivate.PropertyChanged += VisionPose_PropertyChanged;
                    RaisePropertyChanged("VisionPose");
                    RaisePropertyChanged(string.Empty);
                }
            }
        }

        public string LocationCodeData
        {
            get
            {
                return _locationCodeDataPrivate;
            }
            set
            {
                if (_locationCodeDataPrivate != value)
                {
                    _locationCodeDataPrivate = value;
                    RaisePropertyChanged("LocationCodeData");
                    RaisePropertyChanged(string.Empty);
                }
            }
        }

        public string VisionSystemName
        {
            get
            {
                return _visionSystemNamePrivate;
            }
            set
            {
                if (_visionSystemNamePrivate != value)
                {
                    _visionSystemNamePrivate = value;
                    RaisePropertyChanged("VisionSystemName");
                    RaisePropertyChanged(string.Empty);
                }
            }
        }

        public string VisionCalibrationName
        {
            get
            {
                return _visionCalibrationNamePrivate;
            }
            set
            {
                if (_visionCalibrationNamePrivate != value)
                {
                    _visionCalibrationNamePrivate = value;
                    RaisePropertyChanged("VisionCalibrationName");
                    RaisePropertyChanged(string.Empty);
                }
            }
        }

        public string GripperProfileName
        {
            get
            {
                return _gripperProfileName;
            }
            set
            {
                if (value != _gripperProfileName)
                {
                    _gripperProfileName = value;
                    RaisePropertyChanged("GripperProfileName");
                }
            }
        }

        private void VisionPose_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            RaisePropertyChanged("VisionPose");
        }

        public VisionLocation()
        {
            VisionTeachData = new XRelayCommand(delegate
            {
                VisionDataView visionDataView = new VisionDataView();
                visionDataView.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                visionDataView.DataContext = this;
                visionDataView.Show();
            });
        }

        public void CopyToVisionLocation(JointLocation jointLocation)
        {
            base.Joint1 = jointLocation.Joint1;
            base.Joint2 = jointLocation.Joint2;
            base.Joint3 = jointLocation.Joint3;
            base.Joint4 = jointLocation.Joint4;
            base.Joint5 = jointLocation.Joint5;
            base.Joint6 = jointLocation.Joint6;
            base.Joint7 = jointLocation.Joint7;
            base.Name = jointLocation.Name;
            base.Index = jointLocation.Index;
        }

        public JointLocation CopyToJointLocation()
        {
            return new JointLocation
            {
                Joint1 = base.Joint1,
                Joint2 = base.Joint2,
                Joint3 = base.Joint3,
                Joint4 = base.Joint4,
                Joint5 = base.Joint5,
                Joint6 = base.Joint6,
                Joint7 = base.Joint7,
                Name = base.Name,
                Index = base.Index
            };
        }

        protected override object BuildPropertiesView()
        {
            return new VisionLocationPropertiesView
            {
                DataContext = this
            };
        }
    }
}
