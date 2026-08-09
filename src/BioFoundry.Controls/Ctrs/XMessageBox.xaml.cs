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

namespace BioFoundry.Controls.Ctrs
{
    /// <summary>
    /// XMessageBox.xaml 的交互逻辑
    /// </summary>
    public partial class XMessageBox : Window
    {
        private MessageBoxButton _Buttons;

        private MessageBoxResult _Result;



        internal MessageBoxButton Buttons
        {
            get
            {
                return _Buttons;
            }
            set
            {
                _Buttons = value;
                SetButtonsVisibility();
            }
        }

        internal MessageBoxResult Result
        {
            get
            {
                return _Result;
            }
            set
            {
                _Result = value;
            }
        }

        public XMessageBox()
        {
            InitializeComponent();
        }

        protected override void OnActivated(EventArgs e)
        {
            if (base.Owner != null)
            {
                _ = base.Owner.WindowState;
                _ = 2;
            }
            base.OnActivated(e);
        }

        internal void SetButtonsVisibility()
        {
            switch (_Buttons)
            {
                case MessageBoxButton.OK:
                    btnOk.Visibility = Visibility.Visible;
                    btnCancel.Visibility = Visibility.Collapsed;
                    btnYes.Visibility = Visibility.Collapsed;
                    btnNo.Visibility = Visibility.Collapsed;
                    break;
                case MessageBoxButton.OKCancel:
                    btnOk.Visibility = Visibility.Visible;
                    btnCancel.Visibility = Visibility.Visible;
                    btnYes.Visibility = Visibility.Collapsed;
                    btnNo.Visibility = Visibility.Collapsed;
                    break;
                case MessageBoxButton.YesNo:
                    btnOk.Visibility = Visibility.Collapsed;
                    btnCancel.Visibility = Visibility.Collapsed;
                    btnYes.Visibility = Visibility.Visible;
                    btnNo.Visibility = Visibility.Visible;
                    break;
                case MessageBoxButton.YesNoCancel:
                    btnOk.Visibility = Visibility.Collapsed;
                    btnCancel.Visibility = Visibility.Visible;
                    btnYes.Visibility = Visibility.Visible;
                    btnNo.Visibility = Visibility.Visible;
                    break;
                case (MessageBoxButton)2:
                    break;
            }
        }

        private void btnYes_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResult.Yes;
            Close();
        }

        private void btnNo_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResult.No;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResult.Cancel;
            Close();
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResult.OK;
            Close();
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void Window_Deactivated(object sender, EventArgs e)
        {
            if (Buttons == MessageBoxButton.OK)
            {
                Close();
            }
        }

        public MessageBoxResult Show(string message)
        {
            return Show(message, string.Empty, MessageBoxButton.OK);
        }

        public MessageBoxResult Show(string message, string caption)
        {
            return Show(message, caption, MessageBoxButton.OK);
        }

        public MessageBoxResult Show(string message, string caption, MessageBoxButton buttons)
        {
            base.Owner = Application.Current.MainWindow;
            base.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            MessageBoxResult result = MessageBoxResult.None;
            base.Title = caption;
            tbMessage.Text = message;
            Buttons = buttons;
            if (buttons == MessageBoxButton.OK)
            {
                ShowDialog();
            }
            else
            {
                ShowDialog();
                result = Result;
            }
            return result;
        }

    }
}
