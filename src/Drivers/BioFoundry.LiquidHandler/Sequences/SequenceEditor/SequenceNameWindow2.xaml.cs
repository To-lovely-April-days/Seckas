using BioFoundry.Controls.Ctrs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.UI;
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BioFoundry.ApplicationManager.Datas;
using Prism.Commands;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Controls.Ctrs;


namespace BioFoundry.LiquidHandler.Sequences.SequenceEditor
{
    /// <summary>
    /// SequenceNameWindow2.xaml 的交互逻辑
    /// </summary>
    public partial class SequenceNameWindow2 : XWindow
    {
        private SequenceManager _sequenceManager;
        private string _sequenceName;
        private string TextPrivate;
        private string ValidationMessagePrivate;
        private RuntimeDataManager RuntimeDataManagerPrivate;

        public SequenceNameWindow2()
        {
            InitializeComponent();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public DelegateCommand<object> Okay { get; private set; }

        public string Text
        {
            get => this.TextPrivate;
            set
            {
                if (!(this.TextPrivate != value))
                    return;
                this.TextPrivate = value;
                this.OnPropertyChanged(nameof(Text));
                this.Okay?.RaiseCanExecuteChanged();
            }
        }

        public string ValidationMessage
        {
            get => this.ValidationMessagePrivate;
            set
            {
                if (!(this.ValidationMessagePrivate != value))
                    return;
                this.ValidationMessagePrivate = value;
                this.OnPropertyChanged(nameof(ValidationMessage));
            }
        }

        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (this.RuntimeDataManagerPrivate == null)
                    this.RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                return this.RuntimeDataManagerPrivate;
            }
        }

        public SequenceNameWindow2(string sequenceName, SequenceManager sequenceManager)
        {
            this.InitializeComponent();
            ((FrameworkElement)this).DataContext = (object)this;
            this._sequenceManager = sequenceManager;
            this._sequenceName = sequenceName;
            this.Text = sequenceName;
            this.Okay = new DelegateCommand<object>(
                (Action<object>)(o =>
                {
                    ((XWindow)this).DialogResult = new bool?(true);
                    ((XWindow)this).Close();
                }), (Func<object, bool>)(o => this.ValidateSequenceName()));

            this.Loaded += (RoutedEventHandler)((s, e) =>
            {
                this.NameValueBox.Focus();
                Keyboard.Focus((IInputElement)this.NameValueBox);
                this.SelectText();
            }
            );
        }

        private void SelectText()
        {
            if (this.NameValueBox == null)
                return;
            UIHelper.FindChild<TextBox>((DependencyObject)this.NameValueBox, "PART_EditableTextBox")?.SelectAll();
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
            if (propertyChanged == null)
                return;
            propertyChanged((object)this, new PropertyChangedEventArgs(propertyName));
        }

        private bool ValidateSequenceName()
        {
            this.ValidationMessage = (string)null;
            if (this.Text.Trim() == this._sequenceName)
                return true;
            if (string.IsNullOrEmpty(this.Text.Trim()))
            {
                this.ValidationMessage = "Name is required.";
            }
            else
            {
                int num = this.Text.IndexOf('\'');
                if (FileHelper.PathContainsIllegalCharacters(this.Text.Trim(), out string empty) || num > -1)
                {
                    if (num > -1)
                        empty += string.IsNullOrEmpty(empty) ? "'" : ",'";
                    this.ValidationMessage = "Invalid chars in the Name: " + empty;
                }
                else if (this._sequenceManager.Sequences != null && this._sequenceManager.Sequences.Any<Sequence>((Func<Sequence, bool>)(s => ((DatabaseManager)this.RuntimeDataManager).CleanName(s.Name) == ((DatabaseManager)this.RuntimeDataManager).CleanName(this.Text.Trim()))))
                    this.ValidationMessage = "Specified name is not unique. Note that non-alphanumeric characters do not count in evaluating a unique name because of database restrictions.";
            }
            return string.IsNullOrEmpty(this.ValidationMessage);
        }

    }
}
