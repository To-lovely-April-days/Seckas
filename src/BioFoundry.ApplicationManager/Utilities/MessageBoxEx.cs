using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Utilities
{
    public class MessageBoxEx : MessageBoxExView
    {
        protected MessageBoxEx(string message, string title, MessageBoxButton messageBoxButton, Dictionary<string, object> buttonOverride, MessageBoxImage image, bool showClipboard, Exception exception, MessageBoxExWrapRule messageBoxExWrapRule, bool topmostOnly)
            : base(message, title, image, messageBoxButton, buttonOverride, showClipboard, exception, messageBoxExWrapRule, topmostOnly)
        {
        }

        private static MessageBoxResult BaseShow(string messageBoxText, string caption, MessageBoxButton messageBoxButton, Dictionary<string, object> buttonOverride, MessageBoxImage image, bool showClipboard, Exception exception, MessageBoxExWrapRule messageBoxExWrapRule, Window owner, bool topmostOnly, Action<string> notificationDelegate, out object lastDialogResultTag)
        {
            lastDialogResultTag = null;
            MessageBoxEx messageBoxEx = new MessageBoxEx(messageBoxText, caption, messageBoxButton, buttonOverride, image, showClipboard, exception, messageBoxExWrapRule, topmostOnly);
            if (owner == null)
            {
                if (Application.Current != null)
                {
                    Window window = null;
                    try
                    {
                        window = Application.Current.MainWindow;
                    }
                    catch
                    {
                    }

                    if (window != null && messageBoxEx != window)
                    {
                        messageBoxEx.Owner = window;
                    }
                }
            }
            else
            {
                messageBoxEx.Owner = owner;
            }

            messageBoxEx.WindowStartupLocation = ((messageBoxEx.Owner == null) ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner);
            messageBoxEx.ShowDialog();
            lastDialogResultTag = messageBoxEx._dialogResultTag;
            notificationDelegate?.Invoke(messageBoxEx._dialogResultButtonText);
            return messageBoxEx._messageBoxResult;
        }

        public static MessageBoxResult Show(string messageBoxText, string caption, bool showClipboard = false)
        {
            BaseShow(messageBoxText, caption, MessageBoxButton.OK, null, MessageBoxImage.None, showClipboard, null, MessageBoxExWrapRule.AllowHScrollLines, null, topmostOnly: false, null, out var _);
            return MessageBoxResult.OK;
        }

        public static void Show(string messageBoxText, string caption, Exception exception, MessageBoxImage image = MessageBoxImage.Exclamation)
        {
            BaseShow(messageBoxText, caption, MessageBoxButton.OK, null, MessageBoxImage.None, showClipboard: true, exception, MessageBoxExWrapRule.NeverHScrollLines, null, topmostOnly: false, null, out var _);
        }

        public static MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton buttons, MessageBoxImage image = MessageBoxImage.None, bool showClipboard = false, Window owner = null, bool topmost = false, MessageBoxExWrapRule messageBoxExWrapRule = MessageBoxExWrapRule.NeverHScrollLines, Action<string> notificationDelegate = null)
        {
            object lastDialogResultTag;
            return BaseShow(messageBoxText, caption, buttons, null, image, showClipboard, null, messageBoxExWrapRule, owner, topmost, notificationDelegate, out lastDialogResultTag);
        }

        public static object Show(string messageBoxText, string caption, Dictionary<string, object> buttons, MessageBoxImage image = MessageBoxImage.None, bool showClipboard = false, Window owner = null, bool topmost = false, MessageBoxExWrapRule messageBoxExWrapRule = MessageBoxExWrapRule.NeverHScrollLines, Action<string> notificationDelegate = null)
        {
            BaseShow(messageBoxText, caption, MessageBoxButton.OK, buttons, image, showClipboard, null, messageBoxExWrapRule, owner, topmost, notificationDelegate, out var lastDialogResultTag);
            return lastDialogResultTag;
        }

        public static void Test()
        {
            Test(null);
        }

        public static void Test(Window windowOwner)
        {
            Show(null, "Caption - message is null");
            Show("Message - caption is null", null);
            Show("Message", "Caption");
            Show("Message, with clipboard button enabled", "Caption", showClipboard: true);
            try
            {
                throw new InvalidOperationException("An InvalidOperationException");
            }
            catch (Exception ex)
            {
                Show("An exception occured: " + ex.Message, "Exception 1", ex);
            }

            try
            {
                new TcpClient().Connect("123.456.789.100", 8888);
            }
            catch (Exception exception)
            {
                Show("An exception made me sad.", "Exception 2", exception);
            }

            try
            {
                new TcpClient().Connect("localhost", 8888);
            }
            catch (Exception exception2)
            {
                Show("An exception made me sad.", "Exception 2", exception2);
            }

            try
            {
                throw new TestException("Test-Exception", new TestException("Test-Inner-exception", new TestException("Test-Innermost-Exception", null)));
            }
            catch (Exception exception3)
            {
                Show(LanguageManager.Instance.GetLangValue("A set of inner exceptions happened."), LanguageManager.Instance.GetLangValue("Test Exception Inner"), exception3);
            }

            string text = "A longer message to show what happens when the text exceeds the default size of the text box. It should wrap around and display much like the default message box.";
            string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("1: " + text, "\n2: ", text), "\n3: ", text), "\n4: ", text), "\n5: ", text), "\n6: IF there are more than 5 lines and HScrollIfMoreThan5Lines is specified then the dialog will implement a horizontal scroll bar.");
            string text2 = "Test an increasingly larger message:\n";
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    int num = i * 10 + j;
                    for (int k = 0; k < num; k++)
                    {
                        text2 = text2 + "line" + num;
                    }

                    text2 += "\n";
                }

                MessageBox.Show(text2, "Std MessageBox for comparison...");
            }

            _ = "Here is the stack trace:\n" + Environment.StackTrace;
            Dictionary<string, object> buttons = new Dictionary<string, object>
            {
                { "Retry", 0 },
                { "Abort", "abort was selected" },
                { "Get Help;Send a message to the supervisor.", 2 },
                {
                    "Singularity" + MessageBoxExView.ToolTipDelimiter + "Activate the robot self-destruct sequence.",
                    3
                },
                { "Cancel", 4 }
            };
            Trace.WriteLine("Dialog result was " + Show("Error icon", "Caption", MessageBoxButton.YesNo, MessageBoxImage.Hand, showClipboard: false, windowOwner));
            Trace.WriteLine("Dialog result was " + Show("Question icon", "Caption", MessageBoxButton.YesNo, MessageBoxImage.Question, showClipboard: false, windowOwner));
            Trace.WriteLine("Dialog result was " + Show("Exclamation icon", "Caption", MessageBoxButton.YesNo, MessageBoxImage.Exclamation, showClipboard: false, windowOwner));
            Trace.WriteLine("Dialog result was " + Show("Asterisk icon", "Caption", MessageBoxButton.YesNo, MessageBoxImage.Asterisk, showClipboard: false, windowOwner));
            Trace.WriteLine("Dialog result was " + Show("Notification delegate test", "Test notification delegate from standard buttons.", MessageBoxButton.YesNoCancel, MessageBoxImage.Asterisk, showClipboard: true, windowOwner, topmost: false, MessageBoxExWrapRule.NeverHScrollLines, delegate (string o)
            {
                Show("You clicked '" + o.ToString() + "'", "Caption");
            }));
            Trace.WriteLine("Dialog result was " + Show("Notification delegate test", "Test notification delegate from custom buttons.", buttons, MessageBoxImage.Asterisk, showClipboard: true, windowOwner, topmost: true, MessageBoxExWrapRule.NeverHScrollLines, delegate (string o)
            {
                Show("You clicked '" + o.ToString() + "'", "Caption");
            }));
        }
    }
}
