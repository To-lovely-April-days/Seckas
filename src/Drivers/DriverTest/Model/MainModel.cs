using DriverTest.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DriverTest.Model
{
    public class MainModel : NotifyBase
    {
        private string _UserName;
        public string UserName
        {
            get { return _UserName; }
            set
            {
                _UserName = value;
                this.NotifyChanged();
            }
        }

        private string _Time;
        public string Time
        {
            get { return _Time; }
            set
            {
                _Time = value;
                this.NotifyChanged();
            }
        }

        private string _Avtar;
        public string Avtar
        {
            get { return _Avtar; }
            set
            {
                _Avtar = value;
                this.NotifyChanged();
            }
        }

        private UIElement _MainContent;
        public UIElement MainContent
        {
            get { return _MainContent; }
            set
            {
                _MainContent = value;
                this.NotifyChanged();
            }
        }

    }
}
