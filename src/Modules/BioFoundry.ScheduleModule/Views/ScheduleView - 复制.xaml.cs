using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.ViewModels.ScheduleViewModels;
using BioFoundry.ScheduleModule.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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

namespace BioFoundry.ScheduleModule.Views
{ 
    public partial class ScheduleView : UserControl
    {
        private SchedulePlusViewModel _viewModel;

        public ScheduleView()
        {
            InitializeComponent();
            if (BootStrapper.HasBeenInitialized)
            {
                base.DataContext = BootStrapper.GetInstance<SchedulePlusViewModel>();
                _viewModel = base.DataContext as SchedulePlusViewModel;
                _viewModel.ContentControl = MainContent;
            }

            // this.Loaded += ScheduleView_Loaded;
        }

        //private void ScheduleView_Loaded(object sender, RoutedEventArgs e)
        //{
        //    (this.DataContext as ScheduleViewModel).ContentControl = MainContent;
        //}
    }
}
