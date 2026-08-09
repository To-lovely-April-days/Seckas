using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace BioHandlerControl.Modle
{
    public class Status: INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private bool runing;
        /// <summary>
        /// 运行状态
        /// </summary>
        public bool Runing
        {
            get { return runing; }
            set { runing = value; NotifyPropertyChanged(); }
        }
        public bool holding;
        /// <summary>
        /// 暂停状态
        /// </summary>
        public bool Holding
        {
            get { return holding; }
            set { holding = value; NotifyPropertyChanged(); }
        }
        private bool reseting;
        /// <summary>
        /// 复位状态
        /// </summary>
        public bool Reseting
        {
            get { return reseting; }
            set { reseting = value; NotifyPropertyChanged(); }
        }
        private bool idle;
        /// <summary>
        /// 可启动停止
        /// </summary>
        public bool Idle
        {
            get { return idle; }
            set { idle = value; NotifyPropertyChanged(); }
        }
        private bool pauseable;
        /// <summary>
        /// 可暂停继续
        /// </summary>
        public bool Pauseable
        {
            get { return pauseable; }
            set { pauseable = value; NotifyPropertyChanged(); }
        }
        private bool resettable;
        /// <summary>
        /// 可复位
        /// </summary>
        public bool Resettable
        {
            get { return resettable; }
            set { resettable = value; NotifyPropertyChanged(); }
        }
        private bool openCtsable;
        /// <summary>
        /// 可打开CTS
        /// </summary>
        public bool OpenCtsable
        {
            get { return openCtsable; }
            set { openCtsable = value; NotifyPropertyChanged(); }
        }
        private bool initComplete;
        /// <summary>
        /// 复位完成
        /// </summary>
        public bool InitComplete
        {
            get { return initComplete; }
            set { initComplete = value; NotifyPropertyChanged(); }
        }
        private bool held;
        /// <summary>
        /// 暂停完成
        /// </summary>
        public bool Held
        {
            get { return held; }
            set { held = value; NotifyPropertyChanged(); }
        }
        private bool complete;
        /// <summary>
        /// 运行完成
        /// </summary>
        public bool Complete
        {
            get { return complete; }
            set { complete = value; NotifyPropertyChanged(); }
        }
        
        private bool remote;
        /// <summary>
        /// 远程模式
        /// </summary>
        public bool Remote
        {
            get { return remote; }
            set { remote = value; NotifyPropertyChanged(); }
        }
        private int error;
        /// <summary>
        /// 远程模式
        /// </summary>
        public int Error
        {
            get { return error; }
            set { error = value; NotifyPropertyChanged(); }
        }
    }
}
