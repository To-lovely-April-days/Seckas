using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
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
    public partial class SetVariableControl : UserControl
    {
        private bool _isSubscribed;

        public SetVariableControl()
        {
            InitializeComponent();
            ProgramManager programManager = BootStrapCache.ProgramManager;
            comboBox.IsEnabled = programManager != null && (!programManager.CurrentProgram.IsRunning || programManager.CurrentProgram.IsPaused);
            if (_isSubscribed)
            {
                return;
            }
            BootStrapCache.MessagingService.Subscribe<ProgramRunMessage>(delegate
            {
                Application.Current.Dispatcher.Invoke(delegate
                {
                    comboBox.IsEnabled = false;
                });
            });
            BootStrapCache.MessagingService.Subscribe<ProgramPauseMessage>(delegate
            {
                Application.Current.Dispatcher.Invoke(delegate
                {
                    comboBox.IsEnabled = true;
                });
            });
            BootStrapCache.MessagingService.Subscribe<ProgramStopMessage>(delegate
            {
                Application.Current.Dispatcher.Invoke(delegate
                {
                    comboBox.IsEnabled = true;
                });
            });
            _isSubscribed = true;
        }


    }
}
