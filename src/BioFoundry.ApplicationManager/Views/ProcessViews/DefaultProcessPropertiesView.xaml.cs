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
    /// <summary>
    /// DefaultProcessPropertiesView.xaml 的交互逻辑
    /// </summary>
    public partial class DefaultProcessPropertiesView : UserControl
    {
        private bool _isSubscribed;

        public DefaultProcessPropertiesView()
        {
            InitializeComponent();
            ProgramManager programManager = BootStrapCache.ProgramManager;
            Strategies.IsEnabled = programManager != null && (!programManager.CurrentProgram.IsRunning || programManager.CurrentProgram.IsPaused);
            if (_isSubscribed)
            {
                return;
            }
            BootStrapCache.MessagingService.Subscribe<ProgramRunMessage>(delegate
            {
                Application.Current.Dispatcher.Invoke(delegate
                {
                    Strategies.IsEnabled = false;
                });
            });
            BootStrapCache.MessagingService.Subscribe<ProgramPauseMessage>(delegate
            {
                Application.Current.Dispatcher.Invoke(delegate
                {
                    Strategies.IsEnabled = true;
                });
            });
            BootStrapCache.MessagingService.Subscribe<ProgramStopMessage>(delegate
            {
                Application.Current.Dispatcher.Invoke(delegate
                {
                    Strategies.IsEnabled = true;
                });
            });
            _isSubscribed = true;
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (e.Key == Key.Return)
            {
                textBox.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
            }
        }

    }
}
