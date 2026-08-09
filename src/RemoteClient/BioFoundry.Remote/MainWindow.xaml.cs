using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Ctrs;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace BioFoundry.Remote
{
    public partial class MainWindow : XWindow
    { 

        public string LogText { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            base.Loaded += MainWindow_Loaded;
            base.Closing += MainWindow_Closing;
        }

        private void MainWindow_Closing(object sender, CancelEventArgs e)
        {
            RemoteViewModel mainWindowViewModel = base.DataContext as RemoteViewModel;

            if (mainWindowViewModel.ActiveInstruments.Keys.Any() && MessageBox.Show("Closing this program while instruments are active may result in problems if a BioFoundry run is in progress.", "Are you sure?", MessageBoxButton.OKCancel) != MessageBoxResult.OK)
            {
                e.Cancel = true;
                return;
            }

            mainWindowViewModel.ShutdownAll();
            mainWindowViewModel?.Dispose();
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BootStrapper.InitializeRemote(new FileInfo(Assembly.GetExecutingAssembly().Location).Directory.FullName);
                BootStrapper.AddInstance(new ProgramManager());
                BootStrapper.AddInstance(new ConfigurationManager());
                base.DataContext = BootStrapper.GetInstance<RemoteViewModel>();
            }
            catch (Exception exception)
            {
                string error = "Error loading drivers: " + exception.FormatException();
                if (base.DataContext != null)
                {
                    BootStrapper.GetInstance<RemoteViewModel>().Log(error);
                    return;
                }
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    LogText = error;
                    base.DataContext = this;
                });
            }
        }

        private void textBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            textBox.ScrollToEnd();
        }

    }
}
