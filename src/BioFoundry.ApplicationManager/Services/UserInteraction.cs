using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Services
{
    public static class UserInteraction
    {
        public static Func<Window, string, string, MessageBoxButton, MessageBoxImage, MessageBoxResult, MessageBoxOptions, MessageBoxResult> MessageBoxFunction { get; set; }

        public static MessageBoxResult ShowWarning(string message, string title)
        {
            return ShowMessageBox(message, title, MessageBoxButton.OK, MessageBoxImage.Exclamation);
        }

        public static MessageBoxResult ShowError(string message, string title)
        {
            return ShowMessageBox(message, title, MessageBoxButton.OK, MessageBoxImage.Hand);
        }

        public static MessageBoxResult RequestResponse(string message, string title, MessageBoxButton buttons)
        {
            return ShowMessageBox(message, title, buttons, MessageBoxImage.Question);
        }

        public static MessageBoxResult ShowMessageBox(string messageBoxText)
        {
            return ShowMessageBox(() => Application.Current.MainWindow, messageBoxText, string.Empty, MessageBoxButton.OK, MessageBoxImage.None, MessageBoxResult.OK, MessageBoxOptions.None);
        }

        public static MessageBoxResult ShowMessageBox(string messageBoxText, string caption)
        {
            return ShowMessageBox(() => Application.Current.MainWindow, messageBoxText, caption, MessageBoxButton.OK, MessageBoxImage.None, MessageBoxResult.OK, MessageBoxOptions.None);
        }

        public static MessageBoxResult ShowMessageBox(Window owner, string messageBoxText)
        {
            return ShowMessageBox(() => Application.Current.MainWindow, messageBoxText, string.Empty, MessageBoxButton.OK, MessageBoxImage.None, MessageBoxResult.OK, MessageBoxOptions.None);
        }

        public static MessageBoxResult ShowMessageBox(string messageBoxText, string caption, MessageBoxButton button)
        {
            return ShowMessageBox(() => Application.Current.MainWindow, messageBoxText, caption, button, MessageBoxImage.None, MessageBoxResult.OK, MessageBoxOptions.None);
        }

        public static MessageBoxResult ShowMessageBox(Window owner, string messageBoxText, string caption)
        {
            return ShowMessageBox(() => owner, messageBoxText, caption, MessageBoxButton.OK, MessageBoxImage.None, MessageBoxResult.OK, MessageBoxOptions.None);
        }

        public static MessageBoxResult ShowMessageBox(string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon)
        {
            return ShowMessageBox(() => Application.Current.MainWindow, messageBoxText, caption, button, MessageBoxImage.None, MessageBoxResult.OK, MessageBoxOptions.None);
        }

        public static MessageBoxResult ShowMessageBox(Window owner, string messageBoxText, string caption, MessageBoxButton button)
        {
            return ShowMessageBox(() => owner, messageBoxText, caption, button, MessageBoxImage.None, MessageBoxResult.OK, MessageBoxOptions.None);
        }

        public static MessageBoxResult ShowMessageBox(string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult)
        {
            return ShowMessageBox(() => Application.Current.MainWindow, messageBoxText, caption, button, icon, defaultResult, MessageBoxOptions.None);
        }

        public static MessageBoxResult ShowMessageBox(Window owner, string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon)
        {
            return ShowMessageBox(() => Application.Current.MainWindow, messageBoxText, caption, button, icon, MessageBoxResult.OK, MessageBoxOptions.None);
        }

        public static MessageBoxResult ShowMessageBox(string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult, MessageBoxOptions options)
        {
            return ShowMessageBox(() => Application.Current.MainWindow, messageBoxText, caption, button, icon, defaultResult, MessageBoxOptions.None);
        }

        public static MessageBoxResult ShowMessageBox(Window owner, string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult)
        {
            return ShowMessageBox(() => owner, messageBoxText, caption, button, icon, defaultResult, MessageBoxOptions.None);
        }

        public static MessageBoxResult ShowMessageBox(Func<Window> ownerFunction, string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult, MessageBoxOptions options)
        {
            MessageBoxResult result = MessageBoxResult.Cancel;
            Action action = delegate
            {
                if (MessageBoxFunction != null)
                {
                    result = MessageBoxFunction(ownerFunction(), messageBoxText, caption, button, icon, defaultResult, options);
                }
                else
                {
                    result = MessageBox.Show(ownerFunction(), messageBoxText, caption, button, icon, defaultResult, options);
                }
            };
            if (Application.Current.Dispatcher.CheckAccess())
            {
                action();
                return result;
            }

            Application.Current.Dispatcher.Invoke(action);
            return result;
        }
    }
}
