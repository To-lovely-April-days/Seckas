using BioFoundry.ApplicationManager.ViewModels;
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

namespace BioFoundry.ApplicationManager.Views
{
    /// <summary>
    /// TeachPendantWindowView.xaml 的交互逻辑
    /// </summary>
    public partial class TeachPendantWindowView : Window
    {
        private static TeachPendantWindowView CurrentWindow { get; set; }

        public TeachPendantWindowView()
        {
            InitializeComponent();
            CurrentWindow = this;
        }

        public static void BringBackIntoView()
        {
            if (CurrentWindow != null)
            {
                try
                {
                    CurrentWindow.BringIntoView();
                }
                catch
                {
                }
            }
        }

        public static Window CreateWindow()
        {
            return new TeachPendantWindowView();
        }



        private void OnMinClick(object sender, MouseButtonEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }


        private void OnMaxClick(object sender, MouseButtonEventArgs e)
        {
            this.WindowState=this.WindowState==WindowState.Normal ? WindowState.Maximized : WindowState.Normal;
        }
        private void OnCloseClick(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

      
 
    }
}
