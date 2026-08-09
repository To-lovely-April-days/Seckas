using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Ctrs;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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
    public partial class ErrorPopupWindowView : XWindow//, IComponentConnector
    {

        public bool Modify { get; set; }

        public ErrorPopupWindowView()
        {
            InitializeComponent();
            Modify = false;
            base.KeyDown += window_KeyDown;
            BootStrapper.GetInstance<IMessagingService>().Subscribe(delegate (ErrorResponseMessage m)
            {
                HandleRemoteResponse(m);
            });
        }

        private void window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.D && (Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt)) && (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl)))
            {
                try
                {
                    BootStrapper.GetInstance<ProgramManager>().CurrentProgram.DeveloperMode = true;
                    (base.DataContext as ErrorPopupWindowViewModel).ShowModifyButton = true;
                }
                catch
                {
                }
            }
        }

        public void HandleRemoteResponse(ErrorResponseMessage message)
        {
            ErrorPopupWindowViewModel errorPopupWindowViewModel = base.DataContext as ErrorPopupWindowViewModel;
            if (errorPopupWindowViewModel != null)
            {
                if (message.Response == ErrorResponse.Ignore)
                {
                    errorPopupWindowViewModel.Ignore.Execute();
                }
                if (message.Response == ErrorResponse.Retry)
                {
                    errorPopupWindowViewModel.Retry.Execute();
                }
                if (message.Response == ErrorResponse.Stop)
                {
                    errorPopupWindowViewModel.Stop.Execute();
                }
                Close();
            }
        }

        private void IgnoreButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void RetryButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ModifyButton_Click(object sender, RoutedEventArgs e)
        {
            Modify = true;
            Close();
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            if (e.Uri.ToString().Contains("CallStack"))
            {
                ErrorPopupWindowViewModel errorPopupWindowViewModel = base.DataContext as ErrorPopupWindowViewModel;
                if (errorPopupWindowViewModel != null && errorPopupWindowViewModel.Exception != null)
                {
                    string text = ConfigurationManager.AppDataFolder + "\\error stack trace.txt";
                    File.WriteAllText(text, errorPopupWindowViewModel.Exception.FormatException());
                    Process.Start("Notepad.exe", text);
                }
                else
                {
                    MessageBox.Show("Stack Trace data not available for this error.");
                }
            }
            else
            {
                ErrorManagerView errorManagerView = new ErrorManagerView();
                errorManagerView.Owner = Application.Current.MainWindow;
                errorManagerView.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                errorManagerView.Show();
            }
        }

        private void ContinueButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }


    }
}
