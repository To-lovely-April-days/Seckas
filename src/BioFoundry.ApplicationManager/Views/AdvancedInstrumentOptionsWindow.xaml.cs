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
    /// AdvancedInstrumentOptionsWindow.xaml 的交互逻辑
    /// </summary>
    public partial class AdvancedInstrumentOptionsWindow : Window
    {
        public AdvancedInstrumentOptionsWindow()
        {
            InitializeComponent();
            var a = DataContext;
        }

        private void Expander_Expanded(object sender, RoutedEventArgs e)
        {
            this.LogRowDefinition.Height = new GridLength(0.5, GridUnitType.Star);
        }

        private void Expander_Collapsed(object sender, RoutedEventArgs e)
        {
            this.LogRowDefinition.Height = new GridLength(1.0, GridUnitType.Auto);
        }
    }
}
