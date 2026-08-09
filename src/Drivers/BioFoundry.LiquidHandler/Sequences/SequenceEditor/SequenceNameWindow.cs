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

namespace BioFoundry.LiquidHandler.Sequences
{
//    public partial class SequenceNameWindow22222222222222222:XWindow
//    , INotifyPropertyChanged
//    //, IComponentConnector
//    {
//        private SequenceManager _sequenceManager;
//        private string _sequenceName;
//        private string TextPrivate;
//        private string ValidationMessagePrivate;
//        private RuntimeDataManager RuntimeDataManagerPrivate;
//        //internal TextBox ValueBox;
//        //internal StackPanel stackPanel1;
//        //internal Button OkayButton;
//        //internal Canvas appbar_check;
//        //internal Button CancelButton;
//        //internal Canvas appbar_close;
//        //private bool _contentLoaded;

//        public event PropertyChangedEventHandler PropertyChanged;

//        public DelegateCommand<object> Okay { get; private set; }

//        public string Text
//        {
//            get => this.TextPrivate;
//            set
//            {
//                if (!(this.TextPrivate != value))
//                    return;
//                this.TextPrivate = value;
//                this.OnPropertyChanged(nameof(Text));
//                this.Okay?.RaiseCanExecuteChanged();
//            }
//        }

//        public string ValidationMessage
//        {
//            get => this.ValidationMessagePrivate;
//            set
//            {
//                if (!(this.ValidationMessagePrivate != value))
//                    return;
//                this.ValidationMessagePrivate = value;
//                this.OnPropertyChanged(nameof(ValidationMessage));
//            }
//        }

//        public RuntimeDataManager RuntimeDataManager
//        {
//            get
//            {
//                if (this.RuntimeDataManagerPrivate == null)
//                    this.RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
//                return this.RuntimeDataManagerPrivate;
//            }
//        }

//        public SequenceNameWindow2(string sequenceName, SequenceManager sequenceManager)
//        {
//            //this.InitializeComponent();
//            //((FrameworkElement)this).DataContext = (object)this;
//            this._sequenceManager = sequenceManager;
//            this._sequenceName = sequenceName;
//            this.Text = sequenceName;
//            this.Okay = new DelegateCommand<object>(
//                (Action<object>)(o =>
//            {
//                ((XWindow)this).DialogResult = new bool?(true);
//                ((XWindow)this).Close();
//            }), (Func<object, bool>)(o => this.ValidateSequenceName()));

//            this.Loaded += (RoutedEventHandler)((s, e) =>
//            {
//                this.ValueBox.Focus();
//                Keyboard.Focus((IInputElement)this.ValueBox);
//                this.SelectText();
//            }
//            );
//        }

//        private void SelectText()
//        {
//            if (this.ValueBox == null)
//                return;
//            UIHelper.FindChild<TextBox>((DependencyObject)this.ValueBox, "PART_EditableTextBox")?.SelectAll();
//        } 

//        protected virtual void OnPropertyChanged(string propertyName)
//        {
//            PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
//            if (propertyChanged == null)
//                return;
//            propertyChanged((object)this, new PropertyChangedEventArgs(propertyName));
//        }

//        private bool ValidateSequenceName()
//        {
//            this.ValidationMessage = (string)null;
//            if (this.Text.Trim() == this._sequenceName)
//                return true;
//            if (string.IsNullOrEmpty(this.Text.Trim()))
//            {
//                this.ValidationMessage = "Name is required.";
//            }
//            else
//            { 
//                int num = this.Text.IndexOf('\'');
//                if (FileHelper.PathContainsIllegalCharacters(this.Text.Trim(), out string empty) || num > -1)
//                {
//                    if (num > -1)
//                        empty += string.IsNullOrEmpty(empty) ? "'" : ",'";
//                    this.ValidationMessage = "Invalid chars in the Name: " + empty;
//                }
//                else if (this._sequenceManager.Sequences != null && this._sequenceManager.Sequences.Any<Sequence>((Func<Sequence, bool>)(s => ((DatabaseManager)this.RuntimeDataManager).CleanName(s.Name) == ((DatabaseManager)this.RuntimeDataManager).CleanName(this.Text.Trim()))))
//                    this.ValidationMessage = "Specified name is not unique. Note that non-alphanumeric characters do not count in evaluating a unique name because of database restrictions.";
//            }
//            return string.IsNullOrEmpty(this.ValidationMessage);
//        }

//        //public static explicit operator Window(SequenceNameWindow2 v)
//        //{
//        //    throw new NotImplementedException();
//        //}

//        //[DebuggerNonUserCode]
//        //[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
//        //public void InitializeComponent()
//        //{
//        //    if (this._contentLoaded)
//        //        return;
//        //    this._contentLoaded = true;
//        //    Application.LoadComponent((object)this, new Uri("/BioFoundry.LiquidHandler;component/sequences/sequenceeditor/sequencenamewindow.xaml", UriKind.Relative));
//        //}

//        //[DebuggerNonUserCode]
//        //[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
//        //[EditorBrowsable(EditorBrowsableState.Never)]
//        //void IComponentConnector.Connect(int connectionId, object target)
//        //{
//        //    switch (connectionId)
//        //    {
//        //        case 1:
//        //            this.ValueBox = (TextBox)target;
//        //            break;
//        //        case 2:
//        //            this.stackPanel1 = (StackPanel)target;
//        //            break;
//        //        case 3:
//        //            this.OkayButton = (Button)target;
//        //            break;
//        //        case 4:
//        //            this.appbar_check = (Canvas)target;
//        //            break;
//        //        case 5:
//        //            this.CancelButton = (Button)target;
//        //            this.CancelButton.Click += new RoutedEventHandler(this.Button_Click_1);
//        //            break;
//        //        case 6:
//        //            this.appbar_close = (Canvas)target;
//        //            break;
//        //        default:
//        //            this._contentLoaded = true;
//        //            break;
//        //    }
//        //}
//    }

}
