using BioFoundry.ApplicationManager;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows; 

namespace BioFoundry.StorageBaseDrvier.ViewModels
{
    public class UserInputViewModel : BindableBase
    {
        private string _title = "";

        private string _prompt = "";

        private ObservableCollection<string> _options = new ObservableCollection<string>();

        private string _comboValue = "";

        private string _textValue = "";

        private bool _comboIsEditable;

        private Visibility _showComboBox = Visibility.Hidden;

        private Visibility _showTextBox = Visibility.Hidden;

        public static readonly string DEFAULT_REGEX_PATTERN = "[^A-Za-z0-9_ ]";

        private Regex _regexValidator;

        private Func<string, bool> _validationTest;

        private List<string> _disallowedValues = new List<string>();

        private bool _comboBoxPrompt;


        public XRelayCommand OKCommand { get; set; }

        public XRelayCommand CancelCommand { get; set; }

        public string Result { get; private set; }

        public string Title
        {
            get
            {
                return _title;
            }
            set
            {
              SetProperty(ref _title, value);
            }
        }

        public string Prompt
        {
            get
            {
                return _prompt;
            }
            set
            {
              SetProperty(ref _prompt, value);
            }
        }

        public ObservableCollection<string> Options
        {
            get
            {
                return _options;
            }
            set
            {
               SetProperty(ref _options, value);
            }
        }

        public string ComboValue
        {
            get
            {
                return _comboValue;
            }
            set
            {
                SetProperty(ref _comboValue, value);
            }
        }

        public string TextValue
        {
            get
            {
                return _textValue;
            }
            set
            {
              SetProperty(ref _textValue, value);
            }
        }

        public bool ComboIsEditable
        {
            get
            {
                return _comboIsEditable;
            }
            private set
            {
              SetProperty(ref _comboIsEditable, value);
            }
        }

        public Visibility ShowComboBox
        {
            get
            {
                return _showComboBox;
            }
            private set
            {
                SetProperty(ref _showComboBox, value);
            }
        }

        public Visibility ShowTextBox
        {
            get
            {
                return _showTextBox;
            }
            private set
            {
               SetProperty(ref _showTextBox, value);
            }
        }

        private bool TextIsValid()
        {
            string text = (_comboBoxPrompt ? _comboValue : _textValue).Trim();
            return _comboBoxPrompt && !ComboIsEditable || (_validationTest == null || _validationTest(text)) && !_disallowedValues.Contains(text) && (_regexValidator == null || !_regexValidator.IsMatch(text));
        }

        public UserInputViewModel(string regexTest, List<string> disallowedValues)
        {
            ShowComboBox = Visibility.Hidden;
            ShowTextBox = Visibility.Visible;
            Init(null, regexTest, disallowedValues);
        }

        public UserInputViewModel(Func<string, bool> validationTest)
        {
            ShowComboBox = Visibility.Hidden;
            ShowTextBox = Visibility.Visible;
            Init(validationTest, null, null);
        }

        public UserInputViewModel(List<string> options)
        {
            Init(null, "", null);
            foreach (string item in options)
            {
                Options.Add(item);
            }
            ComboValue = Options.Count != 0 ? Options[0] : "";
            ComboIsEditable = false;
            _comboBoxPrompt = true;
            ShowComboBox = Visibility.Visible;
            ShowTextBox = Visibility.Hidden;
        }

        public UserInputViewModel(List<string> options, string regexTest, List<string> disallowedValues = null)
        {
            Init(null, regexTest, disallowedValues);
            foreach (string item in options)
            {
                Options.Add(item);
            }
            ComboValue = "";
            ComboIsEditable = true;
            _comboBoxPrompt = true;
            ShowComboBox = Visibility.Visible;
            ShowTextBox = Visibility.Hidden;
        }

        private void Init(Func<string, bool> validationTest, string regexTest, List<string> disallowedValues)
        {
            _comboBoxPrompt = false;
            ShowComboBox = Visibility.Hidden;
            ShowTextBox = Visibility.Visible;
            _validationTest = validationTest;
            if (validationTest == null)
            {
                if (regexTest == string.Empty)
                {
                    _regexValidator = null;
                }
                else if (regexTest == null)
                {
                    _regexValidator = new Regex(DEFAULT_REGEX_PATTERN);
                }
                else
                {
                    _regexValidator = new Regex(regexTest);
                }
            }
            if (disallowedValues != null)
            {
                foreach (string item in disallowedValues)
                {
                    _disallowedValues.Add(item);
                }
            }
            OKCommand = new XRelayCommand(delegate ( )
            {
                Result = _comboBoxPrompt ? _comboValue : _textValue;
            }, ( ) => TextIsValid());
            CancelCommand = new XRelayCommand(delegate ( )
            {
                Result = null;
            }, ( ) => true);
        }

    
    }
}
