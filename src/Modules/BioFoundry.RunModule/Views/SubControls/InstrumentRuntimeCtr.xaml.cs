using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager;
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

namespace BioFoundry.RunModule.Views
{
    public partial class InstrumentRuntimeCtr : UserControl
    {
        public InstrumentRuntimeCtr()
        {
            InitializeComponent();
        }

        private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            BootStrapper.GetInstance<SelectionManager>().Select(this, base.DataContext);
            e.Handled = true;
        }
    }
}
