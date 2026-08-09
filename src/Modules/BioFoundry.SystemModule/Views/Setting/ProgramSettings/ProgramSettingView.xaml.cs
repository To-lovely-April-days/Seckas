using BioFoundry.SystemModule.ViewModels.Setting;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BioFoundry.SystemModule.Views.Setting.ProgramSettings
{
    /// <summary>
    /// ProgramSettingView.xaml 的交互逻辑
    /// </summary>
    public partial class ProgramSettingView : UserControl
    {
        public ProgramSettingView()
        {
            InitializeComponent();
            this.DataContext = new ProgramSettingViewModel();
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {

        }
    }
}
