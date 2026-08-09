using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using Prism.Mvvm;
using System.Threading;
using System.Windows.Controls;

namespace BioFoundry.ApplicationManager.ViewModels
{
    public class GenericPromptWithFilterVM : BindableBase
    {
        private const bool TRACE = true;

        private const string NAME_IN_USE = "That name is already in use.";

        public const string DEFAULT_REGEX_PATTERN = "[^A-Za-z0-9_. ]";

        private string _regexFilter;

        protected Regex _regex;

        private string[] _invalidNames;

        private Func<string, string> _isValidTestFunc;

        private string _originalName;

        private bool _dontAllowEmptyInput;

        private bool _filterInvalidCharInput;

        private bool _isOkButtonEnabled;

        private string _lastErrorMsgUpdate;

        private string _userInput = "";

        private string _title = "";

        private string _errorMsg = "";

        private string _errorMsgToolTip = "";

        public string RegexCharFilterForViewEvents
        {
            get
            {
                if (!_filterInvalidCharInput || string.IsNullOrEmpty(_regexFilter))
                {
                    return null;
                }
                return _regexFilter;
            }
        }

        public bool IsOkButtonEnabled => _isOkButtonEnabled;

        public virtual XRelayCommand OKCommand { get; set; }

        public XRelayCommand CancelCommand { get; set; }

        public string UserInput
        {
            get
            {
                return _userInput;
            }
            set
            {
                if (_userInput != value)
                {
                    _userInput = value;
                    RaisePropertyChanged("UserInput");
                }
            }
        }

        public string Title
        {
            get
            {
                return _title;
            }
            set
            {
                if (_title != value)
                {
                    _title = value;
                    RaisePropertyChanged("Title");
                }
            }
        }

        public string ErrorMsg
        {
            get
            {
                return _errorMsg;
            }
            set
            {
                if (_errorMsg != value)
                {
                    _errorMsg = value;
                    Trace.WriteLineIf(condition: true, "Set ErrorMsg to '" + ((_errorMsg == null) ? "<null>" : _errorMsg) + "'");
                    RaisePropertyChanged("ErrorMsg");
                }
            }
        }

        public string ErrorMsgToolTip
        {
            get
            {
                return _errorMsgToolTip;
            }
            set
            {
                if (_errorMsgToolTip != value)
                {
                    _errorMsgToolTip = value;
                    RaisePropertyChanged("ErrorMsgToolTip");
                }
            }
        }

        protected virtual void OnEnableOkButtonCanExecuteChanged()
        {
        }

        private static bool IsRegexInvalidChar(string stringToTest, Regex regex, out string result, out string errMsg)
        {
            Trace.WriteLineIf(condition: true, "IsRegexInvalidChar(" + stringToTest + ")");
            errMsg = null;
            result = regex.Replace(stringToTest, string.Empty);
            if (result == stringToTest)
            {
                return false;
            }
            for (int i = 0; i < stringToTest.Length; i++)
            {
                if (i == result.Length || result[i] != stringToTest[i])
                {
                    errMsg = "Invalid character '" + stringToTest[i] + "'";
                    return true;
                }
            }
            return false;
        }

        protected virtual void IsInputValid(string text, out string infoMessage, out string infoMessageTooltip, out bool enableOkButton)
        {
            infoMessage = null;
            string errMsg = null;
            if (text == null)
            {
                infoMessage = "Provided value is null";
            }
            else
            {
                text = text.Trim();
                string result;
                if (_originalName != null && string.Compare(_originalName, text, ignoreCase: true) == 0)
                {
                    infoMessage = "";
                }
                else if (_dontAllowEmptyInput && string.IsNullOrEmpty(text))
                {
                    infoMessage = "";
                }
                else if (_regex != null && IsRegexInvalidChar(text, _regex, out result, out errMsg))
                {
                    infoMessage = errMsg;
                }
                else if (_invalidNames != null && _invalidNames.FirstOrDefault((string s) => string.Compare(s.Trim(), text, ignoreCase: true) == 0) != null)
                {
                    infoMessage = "That name is already in use.";
                }
                else if (_isValidTestFunc != null && !string.IsNullOrEmpty(errMsg = _isValidTestFunc(text)))
                {
                    infoMessage = errMsg;
                }
            }
            infoMessageTooltip = infoMessage;
            enableOkButton = infoMessage == null;
        }

        protected virtual void OnOkButtonClick(object o)
        {
        }

        protected GenericPromptWithFilterVM(string formTitle, string originalName, string[] invalidNames, Func<string, string> isValidTestFunc, bool dontAllowEmptyInput, bool filterInvalidCharInput, string regexFilter)
        {
            _originalName = originalName?.Trim();
            _dontAllowEmptyInput = dontAllowEmptyInput;
            Title = formTitle;
            UserInput = _originalName;
            _invalidNames = invalidNames;
            _isValidTestFunc = isValidTestFunc;
            _filterInvalidCharInput = filterInvalidCharInput;
            if (!string.IsNullOrEmpty(regexFilter))
            {
                _regex = new Regex(_regexFilter = regexFilter);
            }
            OKCommand = new XRelayCommand(delegate
            {
                OnOkButtonClick(0);
            }, delegate
            {
                IsInputValid(UserInput, out var infoMessage, out var infoMessageTooltip, out _isOkButtonEnabled);
                if (_filterInvalidCharInput && !string.IsNullOrEmpty(ErrorMsg) && ErrorMsg != _lastErrorMsgUpdate && ErrorMsg != infoMessage)
                {
                    Thread.Sleep(1000);
                }
                ErrorMsg = infoMessage;
                ErrorMsgToolTip = infoMessageTooltip;
                OnEnableOkButtonCanExecuteChanged();
                return _isOkButtonEnabled;
            });
            CancelCommand = new XRelayCommand(delegate
            {
            });
        }

        public GenericPromptWithFilterVM(string formTitle, string originalName, string[] invalidNames, bool dontAllowEmptyInput, bool filterInvalidCharInput, string regexPattern = "[^A-Za-z0-9_. ]")
            : this(formTitle, originalName, invalidNames, null, dontAllowEmptyInput, filterInvalidCharInput, regexPattern)
        {
        }

        public GenericPromptWithFilterVM(string formTitle, string originalName, Func<string, string> isValidTestFunc, bool filterInvalidCharInput, string regexPattern = "[^A-Za-z0-9_. ]")
            : this(formTitle, originalName, null, isValidTestFunc, dontAllowEmptyInput: false, filterInvalidCharInput, regexPattern)
        {
        }

        public static void ApplyRegexForPreviewTextInput(Window window, TextCompositionEventArgs e)
        {
            GenericPromptWithFilterVM genericPromptWithFilterVM = window.DataContext as GenericPromptWithFilterVM;
            if (genericPromptWithFilterVM != null)
            {
                string regexCharFilterForViewEvents = genericPromptWithFilterVM.RegexCharFilterForViewEvents;
                if (!string.IsNullOrEmpty(regexCharFilterForViewEvents))
                {
                    Trace.WriteLineIf(condition: true, "ApplyRegexForPreviewTextInput");
                    Regex regex = new Regex(regexCharFilterForViewEvents);
                    e.Handled = IsRegexInvalidChar(e.Text, regex, out var result, out var errMsg);
                    result = (genericPromptWithFilterVM.ErrorMsgToolTip = (genericPromptWithFilterVM.ErrorMsg = (e.Handled ? errMsg : null)));
                }
            }
        }

        public static void ConfigureRegexForPastingHandler(Window window, TextBox editBox)
        {
            GenericPromptWithFilterVM vm = window.DataContext as GenericPromptWithFilterVM;
            if (vm == null)
            {
                return;
            }
            DataObject.AddPastingHandler(editBox, delegate (object o, DataObjectPastingEventArgs a)
            {
                string regexCharFilterForViewEvents = vm.RegexCharFilterForViewEvents;
                if (!string.IsNullOrEmpty(regexCharFilterForViewEvents))
                {
                    Trace.WriteLineIf(condition: true, "ApplyRegexForPastingHandler");
                    Regex regex = new Regex(regexCharFilterForViewEvents);
                    IsRegexInvalidChar(a.DataObject.GetData(typeof(string)) as string, regex, out var result, out var errMsg);
                    string text3 = (vm.ErrorMsgToolTip = (vm.ErrorMsg = errMsg));
                    int selectionStart = editBox.SelectionStart;
                    int selectionLength = editBox.SelectionLength;
                    int caretIndex = editBox.CaretIndex;
                    string text4 = editBox.Text.Substring(0, selectionStart);
                    text4 += editBox.Text.Substring(selectionStart + selectionLength);
                    string text5 = text4.Substring(0, editBox.CaretIndex) + result;
                    text5 += text4.Substring(caretIndex);
                    editBox.Text = text5;
                    editBox.CaretIndex = caretIndex + result.Length;
                    a.CancelCommand();
                }
            });
        }

        public static void ConfigureRegexForPastingHandler(Window window, ComboBox comboBox)
        {
            GenericPromptWithFilterVM vm = window.DataContext as GenericPromptWithFilterVM;
            if (vm == null)
            {
                return;
            }
            DataObject.AddPastingHandler(comboBox, delegate (object o, DataObjectPastingEventArgs a)
            {
                string regexCharFilterForViewEvents = vm.RegexCharFilterForViewEvents;
                if (!string.IsNullOrEmpty(regexCharFilterForViewEvents))
                {
                    Trace.WriteLineIf(condition: true, "ApplyRegexForPastingHandler");
                    Regex regex = new Regex(regexCharFilterForViewEvents);
                    IsRegexInvalidChar(a.DataObject.GetData(typeof(string)) as string, regex, out var _, out var errMsg);
                    vm.ErrorMsgToolTip = errMsg;
                    a.CancelCommand();
                }
            });
        }
    }

}
