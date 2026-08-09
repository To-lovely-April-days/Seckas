using Prism.Mvvm;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace JAKA.Zu.Driver
{ 
    public class JAKAAdvancedSettings : INotifyPropertyChanged
    {
        private bool UseWarningAlarmPrivate;

        private DateTime LastSettingsSaveTimePrivate;

        private bool SaveOperationalDataPrivate;

        public bool UseWarningAlarm
        {
            get
            {
                return UseWarningAlarmPrivate;
            }
            set
            {
                if (UseWarningAlarmPrivate != value)
                {
                    UseWarningAlarmPrivate = value;
                    OnPropertyChanged("UseWarningAlarm");
                }
            }
        }

        public DateTime LastSettingsSaveTime
        {
            get
            {
                return LastSettingsSaveTimePrivate;
            }
            set
            {
                if (LastSettingsSaveTimePrivate != value)
                {
                    LastSettingsSaveTimePrivate = value;
                    OnPropertyChanged("LastSettingsSaveTime");
                }
            }
        }

        public bool SaveOperationalData
        {
            get
            {

                return SaveOperationalDataPrivate;
            }
            set
            {
                if (SaveOperationalDataPrivate != value)
                {
                    SaveOperationalDataPrivate = value;
                    OnPropertyChanged("SaveOperationalData");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
