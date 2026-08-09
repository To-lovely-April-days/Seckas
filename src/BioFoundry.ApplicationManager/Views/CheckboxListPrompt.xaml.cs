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
    /// CheckboxListPrompt.xaml 的交互逻辑
    /// </summary>
    public partial class CheckboxListPrompt : Window
    {
        public CheckboxListPrompt()
        {
            InitializeComponent();
        }
        private void Okay_Button_Click(object sender, RoutedEventArgs e)
        {
            base.DialogResult = true;
            Close();
        }

        private void Cancel_Button_Click(object sender, RoutedEventArgs e)
        {
            base.DialogResult = false;
            Close();
        }

    }
}
