using BioFoundry.Base.Common;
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
    public partial class ScheduleWorkcellProcessView : XWindow
    {
        public ScheduleWorkcellProcessView()
        {
            InitializeComponent();
        }

        private void Button_Click_OK(object sender, RoutedEventArgs e)
        {
            IUserPromptHelper userPromptHelper = base.DataContext as IUserPromptHelper;
            if (userPromptHelper == null || userPromptHelper.ConfirmOkToClose == null || (userPromptHelper.OkToClose = userPromptHelper.ConfirmOkToClose()))
            {
                base.DialogResult = true;
                Close();
            }
        }

        private void Button_Click_Cancel(object sender, RoutedEventArgs e)
        {
            base.DialogResult = false;
            Close();
        }



    }
}
