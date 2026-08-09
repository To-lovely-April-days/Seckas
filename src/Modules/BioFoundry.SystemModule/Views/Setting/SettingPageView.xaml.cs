using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BioFoundry.SystemModule.Views.Setting
{
    /// <summary>
    /// SettingPageView2.xaml 的交互逻辑
    /// </summary>
    public partial class SettingPageView : UserControl
    {
        //private static SettingPageView CurrentWindow { get; set; }

        public SettingPageView()
        {
            InitializeComponent();
            //CurrentWindow = this;
        }

        //public static void BringBackIntoView()
        //{
        //    if (CurrentWindow != null)
        //    {
        //        try
        //        {
        //            CurrentWindow.BringIntoView();
        //        }
        //        catch
        //        {
        //        }
        //    }
        //}

        //public static Window CreateWindow()
        //{
        //    return new SettingPageView();
        //}

        private void OnMinClick(object sender, MouseButtonEventArgs e)
        {
            //this.WindowState = WindowState.Minimized;
        }

        private void OnMaxClick(object sender, MouseButtonEventArgs e)
        {
            //this.WindowState = this.WindowState == WindowState.Normal ? WindowState.Maximized : WindowState.Normal;
        }
        private void OnCloseClick(object sender, MouseButtonEventArgs e)
        {
            //this.Close();
        }
    }
}
