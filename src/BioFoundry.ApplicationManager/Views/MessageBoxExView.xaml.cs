using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BioFoundry.ApplicationManager.Views
{
    public enum MessageBoxExWrapRule
    {
        NeverHScrollLines,
        AllowHScrollLines,
        HScrollIfMoreThan5Lines
    }
    public partial class MessageBoxExView : Window
    {
        static MessageBoxExView()
        {
            BitmapSource value = Imaging.CreateBitmapSourceFromHIcon(SystemIcons.Error.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            MessageBoxExView._stdIcons[MessageBoxImage.Hand] = value;
            MessageBoxExView._defaultSounds[MessageBoxImage.Hand] = new Action(SystemSounds.Hand.Play);
            BitmapSource value2 = Imaging.CreateBitmapSourceFromHIcon(SystemIcons.Question.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            MessageBoxExView._stdIcons[MessageBoxImage.Question] = value2;
            MessageBoxExView._defaultSounds[MessageBoxImage.Question] = new Action(SystemSounds.Question.Play);
            BitmapSource value3 = Imaging.CreateBitmapSourceFromHIcon(SystemIcons.Exclamation.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            MessageBoxExView._stdIcons[MessageBoxImage.Exclamation] = value3;
            MessageBoxExView._defaultSounds[MessageBoxImage.Exclamation] = new Action(SystemSounds.Exclamation.Play);
            BitmapSource value4 = Imaging.CreateBitmapSourceFromHIcon(SystemIcons.Asterisk.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            MessageBoxExView._stdIcons[MessageBoxImage.Asterisk] = value4;
            MessageBoxExView._defaultSounds[MessageBoxImage.Asterisk] = new Action(SystemSounds.Asterisk.Play);
        }

        protected MessageBoxExView()
        {
            this.InitializeComponent();
            this._messageBoxResult = MessageBoxResult.None;
            this._dialogResultTag = null;
        }

        protected MessageBoxExView(string message, string caption, MessageBoxImage image, MessageBoxButton messageBoxButton, Dictionary<string, object> buttonOverride, bool showClipboard, Exception exception, MessageBoxExWrapRule messageBoxExWrapRule, bool topmost) : this()
        {
            this._showClipboard = showClipboard;
            this._exceptionText = null;
            this._messageBoxButton = messageBoxButton;
            this._messageBoxImage = null;
            this._soundAction = null;
            this._messageBoxText = message;
            this._messageBoxExWrapRule = messageBoxExWrapRule;
            if (image != MessageBoxImage.None)
            {
                this._messageBoxImage = MessageBoxExView._stdIcons[image];
                this._soundAction = (MessageBoxExView._defaultSounds.ContainsKey(image) ? MessageBoxExView._defaultSounds[image] : null);
            }
            if (this._messageBoxImage != null)
            {
                Grid.SetColumn(this.MessageText, 1);
                this.MessageText.Margin = new Thickness(5.0, 10.0, 7.0, 15.0);
                this.OptionalIcon.Source = this._messageBoxImage;
                this.OptionalIcon.Visibility = Visibility.Visible;
            }
            if (this._messageBoxText == null)
            {
                this._messageBoxText = "<null>";
            }
            else if (string.IsNullOrWhiteSpace(this._messageBoxText))
            {
                this._messageBoxText = "<empty>";
            }
            if (caption == null)
            {
                caption = "<null>";
            }
            else if (string.IsNullOrWhiteSpace(caption))
            {
                caption = "<empty>";
            }
            this.MessageText.Text = this._messageBoxText.Trim();
            if (exception != null)
            {
                this._exceptionText = new StringBuilder();
                this.ExpandException(exception, 0, this._exceptionText);
                this._showClipboard = true;
                this.ClipboardButton.ToolTip = "Copy message to clipboard.\nThe copied text will include exception information.";
                TextBox messageText = this.MessageText;
                messageText.Text += "\nException message: ";
                TextBox messageText2 = this.MessageText;
                messageText2.Text += exception.Message;
                TextBox messageText3 = this.MessageText;
                messageText3.Text += "\nThe full exception data is available by copying to the clipboard";
            }
            this.TheWindow.Title = caption;
            if (this._showClipboard)
            {
                this.ClipboardButton.Visibility = Visibility.Visible;
                this.ClipboardButton.IsEnabled = true;
            }
            else
            {
                this.ClipboardButton.Visibility = Visibility.Hidden;
                this.ClipboardButton.IsEnabled = false;
            }
            this._stdButtons = true;
            if (buttonOverride != null)
            {
                if (buttonOverride.Count == 0)
                {
                    throw new ArgumentException("Custom button collection is empty.");
                }
                if (buttonOverride.Count > 5)
                {
                    throw new ArgumentException("Custom button collection greater than 5 elements.");
                }
                foreach (KeyValuePair<string, object> keyValuePair in buttonOverride)
                {
                    string[] array = keyValuePair.Key.Split(new char[]
                    {
                        MessageBoxExView.ToolTipDelimiter
                    }, StringSplitOptions.RemoveEmptyEntries);
                    if (array.Length == 0)
                    {
                        throw new ArgumentException("Custom button element does not contain a caption.");
                    }
                    this._buttonInfo.Add(new MessageBoxExView.ButtonInfo
                    {
                        Content = array[0],
                        ToolTip = ((array.Length > 1) ? array[1] : null),
                        Tag = keyValuePair.Value
                    });
                }
                this._stdButtons = false;
            }
            else if (this._messageBoxButton == MessageBoxButton.OK)
            {
                this._buttonInfo.Add(new MessageBoxExView.ButtonInfo
                {
                    Content = "OK",
                    Tag = MessageBoxResult.OK,
                    IsDefault = true
                });
            }
            else if (this._messageBoxButton == MessageBoxButton.OKCancel)
            {
                this._buttonInfo.Add(new MessageBoxExView.ButtonInfo
                {
                    Content = "OK",
                    Tag = MessageBoxResult.OK,
                    IsDefault = true
                });
                this._buttonInfo.Add(new MessageBoxExView.ButtonInfo
                {
                    Content = "Cancel",
                    Tag = MessageBoxResult.Cancel,
                    IsCancel = true
                });
            }
            else if (this._messageBoxButton == MessageBoxButton.YesNo)
            {
                this._buttonInfo.Add(new MessageBoxExView.ButtonInfo
                {
                    Content = "Yes",
                    Tag = MessageBoxResult.Yes,
                    IsDefault = true
                });
                this._buttonInfo.Add(new MessageBoxExView.ButtonInfo
                {
                    Content = "No",
                    Tag = MessageBoxResult.No,
                    IsCancel = true
                });
            }
            else
            {
                this._buttonInfo.Add(new MessageBoxExView.ButtonInfo
                {
                    Content = "Yes",
                    Tag = MessageBoxResult.Yes,
                    IsDefault = true
                });
                this._buttonInfo.Add(new MessageBoxExView.ButtonInfo
                {
                    Content = "No",
                    Tag = MessageBoxResult.No
                });
                this._buttonInfo.Add(new MessageBoxExView.ButtonInfo
                {
                    Content = "Cancel",
                    Tag = MessageBoxResult.Cancel,
                    IsCancel = true
                });
            }
            this._buttonInfo.Reverse();
            foreach (MessageBoxExView.ButtonInfo buttonInfo in this._buttonInfo)
            {
                buttonInfo.Button = this.AddButton(buttonInfo.Content, buttonInfo.ToolTip, buttonInfo.Tag, buttonInfo.IsDefault, buttonInfo.IsCancel);
            }
            this._minWidthFromButtons = 85 * this._buttonInfo.Count;
            Trace.WriteLineIf(false, " widthFromButtons = " + this._minWidthFromButtons.ToString());
            if (this._showClipboard)
            {
                this._minWidthFromButtons += 115;
                Trace.WriteLineIf(false, " widthFromButtons after adding clipboard button = " + this._minWidthFromButtons.ToString());
            }
            this._minWidthFromButtons += 20;
            Trace.WriteLineIf(false, " widthFromButtons after adding _edgeMargin = " + this._minWidthFromButtons.ToString());
            this._minWidthFromButtons = Math.Max(this._minWidthFromButtons, 250);
            Trace.WriteLineIf(false, " final widthFromButtons = " + this._minWidthFromButtons.ToString());
            if (this._messageBoxExWrapRule == MessageBoxExWrapRule.AllowHScrollLines)
            {
                this.MessageText.TextWrapping = TextWrapping.NoWrap;
            }
            else if (this._messageBoxExWrapRule == MessageBoxExWrapRule.HScrollIfMoreThan5Lines && this._messageBoxText.Split(new char[]
            {
                '\n'
            }).Length > 5)
            {
                this.MessageText.TextWrapping = TextWrapping.NoWrap;
            }
            else
            {
                this.MessageText.TextWrapping = TextWrapping.Wrap;
            }
            this.TheWindow.Topmost = topmost;
        }

        private void ExpandException(Exception ex, int depth, StringBuilder sb)
        {
            if (ex == null)
            {
                return;
            }
            string str = new string(' ', depth * 3);
            sb.AppendLine(str + ((depth == 0) ? "" : "Inner ") + "Exception: " + ex.GetType().ToString());
            sb.AppendLine(str + "Message: " + ex.Message);
            if (ex.StackTrace != null)
            {
                foreach (string str2 in ex.StackTrace.ToString().Split(new string[]
                {
                    "\n",
                    "\r",
                    Environment.NewLine
                }, StringSplitOptions.RemoveEmptyEntries))
                {
                    sb.AppendLine(str + str2);
                }
            }
            if (ex.InnerException != null)
            {
                this.ExpandException(ex.InnerException, depth + 1, sb);
            }
        }

        private void btn_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                if (button.Tag != null && Enum.IsDefined(typeof(MessageBoxResult), button.Tag) && this._stdButtons)
                {
                    this._messageBoxResult = (MessageBoxResult)button.Tag;
                }
                else
                {
                    this._messageBoxResult = MessageBoxResult.None;
                }
                this._dialogResultButtonText = button.Content.ToString();
                this._dialogResultTag = button.Tag;
                base.DialogResult = new bool?(!button.IsCancel);
            }
            base.Close();
        }

        private Button AddButton(string content, string toolTip, object tag, bool isDefault = false, bool isCancel = false)
        {
            Button button = new Button();
            ResourceDictionary resources = base.Resources;
            button.Style = (base.FindResource("NormalButtonStyle") as Style);
            button.Content = content;
            button.ToolTip = (string.IsNullOrEmpty(toolTip) ? null : toolTip);
            button.Tag = tag;
            button.IsCancel = isCancel;
            button.IsDefault = isDefault;
            button.Width = 75.0;
            button.HorizontalAlignment = HorizontalAlignment.Right;
            button.VerticalAlignment = VerticalAlignment.Bottom;
            button.Margin = new Thickness(3.0, 7.0, 7.0, 7.0);
            Grid.SetRow(button, 0);
            Grid.SetColumn(button, 0);
            button.Click += this.btn_Click;
            this.ButtonStack.Children.Insert(0, button);
            return button;
        }

        private void ClipboardButton_Click(object sender, RoutedEventArgs e)
        {
            string text = this.TheWindow.Title + Environment.NewLine + this._messageBoxText;
            if (this._exceptionText != null)
            {
                if (!text.EndsWith(Environment.NewLine))
                {
                    text += Environment.NewLine;
                }
                text += "\n--- Exception Data ---\n";
                string str = text;
                StringBuilder exceptionText = this._exceptionText;
                text = str + ((exceptionText != null) ? exceptionText.ToString() : null);
            }
            Clipboard.SetText(text);
        }

        private void TheWindow_Loaded(object sender, RoutedEventArgs e)
        { 
            FormattedText formattedText = new FormattedText(this.MessageText.Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(this.MessageText.FontFamily, this.MessageText.FontStyle, this.MessageText.FontWeight, this.MessageText.FontStretch), this.MessageText.FontSize, System.Windows.Media.Brushes.Black, new NumberSubstitution(), TextFormattingMode.Display);
            int num = (int)(formattedText.Height - this.MessageText.ActualHeight);
            int num2 = (int)this.TheWindow.Height;
            if (num > 0)
            {
                num2 += num;
            }
            this.TheWindow.MaxHeight = (this.TheWindow.Height = Math.Min((double)num2 * 1.2, 500.0));
            int num3 = (int)(formattedText.Width - this.MessageText.ActualWidth);
            int num4 = (int)this.TheWindow.Width;
            if (num3 > 0)
            {
                num4 += num3;
            }
            this.TheWindow.Width = (double)num4;
            this.TheWindow.MinWidth = (double)this._minWidthFromButtons;
            Action soundAction = this._soundAction;
            if (soundAction == null)
            {
                return;
            }
            soundAction();
        }

        private static Dictionary<MessageBoxImage, BitmapSource> _stdIcons = new Dictionary<MessageBoxImage, BitmapSource>();

        private static Dictionary<MessageBoxImage, Action> _defaultSounds = new Dictionary<MessageBoxImage, Action>();

        private const bool TRACE = false;

        private const int _buttonWidth = 75;

        private const int _buttonMargin = 10;

        private const int _edgeMargin = 20;

        private const int _extraClipboardSpacing = 30;

        private const int _maxWindowHeight = 500;

        private const string EXCEPTION_NOTICE = "\nException message: ";

        private const string CLIPBOARD_EXCEPTION_NOTICE = "\nThe full exception data is available by copying to the clipboard";

        private const string EXCEPTION_HEADER = "\n--- Exception Data ---\n";

        private List<MessageBoxExView.ButtonInfo> _buttonInfo = new List<MessageBoxExView.ButtonInfo>();

        private bool _showClipboard;

        private MessageBoxButton _messageBoxButton;

        protected BitmapSource _messageBoxImage;

        private bool _stdButtons;

        private int _minWidthFromButtons;

        private Action _soundAction;

        protected MessageBoxResult _messageBoxResult;

        protected object _dialogResultTag;

        protected string _dialogResultButtonText;

        private MessageBoxExWrapRule _messageBoxExWrapRule;

        protected StringBuilder _exceptionText;

        protected string _messageBoxText;

        public static char ToolTipDelimiter = ';';

        internal class ButtonInfo
        {
            public string Content { get; set; }

            public string ToolTip { get; set; }

            public object Tag { get; set; }

            public bool IsCancel { get; set; }

            public bool IsDefault { get; set; }

            public Button Button { get; set; }
        }
    }
}
