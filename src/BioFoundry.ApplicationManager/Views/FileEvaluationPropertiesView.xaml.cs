using BioFoundry.ApplicationManager.Variables;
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
    public partial class FileEvaluationPropertiesView : UserControl
    {
        public FileEvaluationPropertiesView()
        {
            InitializeComponent();
        }

        private void FilterVariables(object sender, FilterEventArgs e)
        {
            if (e.Item is StringVariable)
            {
                e.Accepted = true;
            }
            else
            {
                e.Accepted = false;
            }
        }
    }
   

}
