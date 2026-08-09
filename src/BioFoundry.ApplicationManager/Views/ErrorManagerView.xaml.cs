using BioFoundry.ApplicationManager.Services;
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
    public partial class ErrorManagerView :  Window//, IComponentConnector
    {


        public ErrorManagerView()
        {
            InitializeComponent();
            base.DataContext = BootStrapper.GetInstance<ErrorDirectory>();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }


    }

}
