using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.UI;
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
    /// <summary>
    /// ProcessStatusRecordView.xaml 的交互逻辑
    /// </summary>
    public partial class ProcessStatusRecordCtr : UserControl
    {
        public ProcessStatusRecordCtr()
        {
            InitializeComponent();
        }

        private void Button_Click_Refresh(object sender, RoutedEventArgs e)
        {
            ProcessStatusRecordManager instance = BootStrapper.GetInstance<ProcessStatusRecordManager>();
            if (instance.SelectedWorkcellProcess == null)
            {
                instance.SelectedWorkcellProcess = instance.WorkcellProcesses.FirstOrDefault();
            }
            base.DataContext = null;
            base.DataContext = instance;
            this.UpdateBindingTargets();
        }
    }
}
