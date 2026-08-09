using Prism.Commands;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BioFoundry.ApplicationManager.Views
{
    public partial class UserInputWindow : Window, INotifyPropertyChanged, IDataErrorInfo 
    {
        private string TitlePrivate = "Enter Value";

        private string TextPrivate = "Enter Value";

        private string ValuePrivate;

        private Func<string, bool> ValidationPrivate;

        private ObservableCollection<string> _Options;

      
        public XRelayCommand Okay { get; private set; }

        public XRelayCommand Cancel { get; private set; }

        public new string Title
        {
            get
            {
                return TitlePrivate;
            }
            set
            {
                if (TitlePrivate != value)
                {
                    TitlePrivate = value;
                    OnPropertyChanged("Title");
                }
            }
        }

        public string Text
        {
            get
            {
                return TextPrivate;
            }
            set
            {
                if (TextPrivate != value)
                {
                    TextPrivate = value;
                    OnPropertyChanged("Text");
                }
            }
        }

        public string Value
        {
            get
            {
                return ValuePrivate;
            }
            set
            {
                if (ValuePrivate != value)
                {
                    ValuePrivate = value;
                    OnPropertyChanged("Value");
                    Okay.RaiseCanExecuteChanged();
                }
            }
        }

        public Func<string, bool> Validation
        {
            get
            {
                return ValidationPrivate;
            }
            set
            {
                if (ValidationPrivate != value)
                {
                    ValidationPrivate = value;
                    OnPropertyChanged("Validation");
                }
            }
        }

        public Visibility ShowComboBox { get; set; } = Visibility.Collapsed;


        public Visibility ShowTextBox { get; set; }

        public ObservableCollection<string> Options
        {
            get
            {
                return _Options;
            }
            set
            {
                _Options = value;
                OnPropertyChanged("Options");
                if (value != null)
                {
                    ShowComboBox = Visibility.Visible;
                    ShowTextBox = Visibility.Collapsed;
                }
            }
        }

        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                if (columnName == "Value" && Validation != null && !Validation(Value))
                {
                    return "Invalid Value";
                }

                return string.Empty;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public UserInputWindow()
        {
            InitializeComponent();
            base.DataContext = this;
            base.Loaded += delegate
            {
                if (ShowComboBox == Visibility.Visible)
                {
                    ComboBox.Focus();
                    Keyboard.Focus(ComboBox);
                }
                else
                {
                    TextBox.Focus();
                    Keyboard.Focus(TextBox);
                    TextBox.SelectAll();
                }
            };
            Okay = new XRelayCommand(delegate
            {
                base.DialogResult = true;
                Close();
            }, ( ) => (Validation != null) ? Validation(Value) : (!string.IsNullOrEmpty(Value)));
            Cancel = new XRelayCommand(delegate
            {
                base.DialogResult = false;
                Close();
            });
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

      
    }
}
