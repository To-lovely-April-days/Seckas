using BioFoundry.Controls.Ctrs;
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
    
    public partial class PlateProcessTimingImportPromptView : XWindow
    {
        public PlateProcessTimingImportPromptView()
        {
            InitializeComponent();
        }

        private void _btnMinimum_Click(object sender, RoutedEventArgs e)
        {
            base.DialogResult = true;
        }

        private void _btnMaximum_Click(object sender, RoutedEventArgs e)
        {
            base.DialogResult = true;
        }

        private void _btnAverage_Click(object sender, RoutedEventArgs e)
        {
            base.DialogResult = true;
        }

        private void _btnMedian_Click(object sender, RoutedEventArgs e)
        {
            base.DialogResult = true;
        }

        private void _btnCancel_Click(object sender, RoutedEventArgs e)
        {
            base.DialogResult = true;
        }
    }
}
