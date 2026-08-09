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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BioFoundry.ApplicationManager.Views
{ 
    public partial class WriteToFileParametersView : UserControl
    {
        public WriteToFileParametersView()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (base.DataContext is WriteToFileParametersViewModel)
            {
                (base.DataContext as WriteToFileParametersViewModel).InsertVariableName(this.TextBox.SelectionStart);
            }
        }
    }
}
