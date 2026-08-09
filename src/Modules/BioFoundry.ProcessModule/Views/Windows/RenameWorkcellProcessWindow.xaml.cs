using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Controls.Ctrs;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BioFoundry.ProcessModule.Views
{
    public partial class RenameWorkcellProcessWindow : XWindow, INotifyPropertyChanged //, IComponentConnector
    {
        private string _workcellProcessName;

        private string TextPrivate;

        private string ValidationMessagePrivate;

        private static ProgramManager ProgramManagerPrivate;

        private RuntimeDataManager RuntimeDataManagerPrivate;

        public XRelayCommand Okay { get; private set; }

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
                    Okay?.RaiseCanExecuteChanged();
                }
            }
        }

        public string ValidationMessage
        {
            get
            {
                return ValidationMessagePrivate;
            }
            set
            {
                if (ValidationMessagePrivate != value)
                {
                    ValidationMessagePrivate = value;
                    OnPropertyChanged("ValidationMessage");
                }
            }
        }

        public static ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (RuntimeDataManagerPrivate == null)
                {
                    RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                }
                return RuntimeDataManagerPrivate;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public RenameWorkcellProcessWindow(string workcellProcessName)
        {
            InitializeComponent();
            base.DataContext = this;
            _workcellProcessName = workcellProcessName;
            Okay = new XRelayCommand(delegate
            {
                base.DialogResult = true;
                Close();
            }, () => ValidateWorkcellName());
            base.Loaded += delegate
            {
                ValueBox.Focus();
                Keyboard.Focus(ValueBox);
                SelectText();
            };
        }

        private void SelectText()
        {
            if (ValueBox != null)
            {
                UIHelper.FindChild<TextBox>(ValueBox, "PART_EditableTextBox")?.SelectAll();
            }
        }

        protected string CheckForError(string propertyName)
        {
            return string.Empty;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private bool ValidateWorkcellName()
        {
            ValidationMessage = null;
            if (Text.Trim() == _workcellProcessName)
            {
                return true;
            }
            if (string.IsNullOrEmpty(Text.Trim()))
            {
                ValidationMessage = "Name is required.";
            }
            else
            {
                string invalidCharacters = string.Empty;
                int num = Text.IndexOf('\'');
                if (FileHelper.PathContainsIllegalCharacters(Text.Trim(), out invalidCharacters) || num > -1)
                {
                    if (num > -1)
                    {
                        invalidCharacters += (string.IsNullOrEmpty(invalidCharacters) ? "'" : ",'");
                    }
                    ValidationMessage = "Invalid chars in the Name: " + invalidCharacters;
                }
                else if (ProgramManager.CurrentProgram.Assays.Any((WorkcellProcess w) => RuntimeDataManager.CleanName(w.Name) == RuntimeDataManager.CleanName(Text.Trim())))
                {
                    ValidationMessage = "Specified name is not unique. Note that non-alphanumeric characters do not count in evaluating a unique name because of database restrictions.";
                }
            }
            return string.IsNullOrEmpty(ValidationMessage);
        }


    }
}
