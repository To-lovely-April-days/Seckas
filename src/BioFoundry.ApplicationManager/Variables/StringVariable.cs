using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using Microsoft.Win32;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Serialization;
using ValidationError = BioFoundry.ApplicationManager.Validates.ValidationError;

namespace BioFoundry.ApplicationManager.Variables
{
    public class StringVariable : Variable<string>, IViewable
    {
        #region 属性字段
        public static string DateTimeIdentifier = "[Date/Time: Now]";

        private static Clock _Clock;
        private static Clock Clock
        {
            get
            {
                if (_Clock == null)
                {
                    _Clock = BootStrapper.GetInstance<Clock>();
                }

                return _Clock;
            }
        }

        private ObservableCollection<string> _Options = new ObservableCollection<string>();
        [XmlArray]
        public ObservableCollection<string> Options
        {
            get
            {
                return _Options;
            }
            set
            {
                if (_Options != value)
                {
                    if (_Options != null)
                    {
                        _Options.CollectionChanged -= OptionsPrivate_CollectionChanged;
                    }
                    _Options=value;OnPropertyChanged();
                    if (_Options != null)
                    {
                        _Options.CollectionChanged += OptionsPrivate_CollectionChanged;
                    }
                }
            }
        }

        private bool _AllowAllVariableTypes;
        [XmlAttribute]
        public bool AllowAllVariableTypes
        {
            get
            {
                return _AllowAllVariableTypes;
            }
            set
            {
                _AllowAllVariableTypes = value; OnPropertyChanged();
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> ValidOutputVariables
        {
            get
            {
                if (!AllowAllVariableTypes)
                {
                    return base.ProgramManager.CurrentProgram.StringVariableInsertionNames;
                }

                return base.ProgramManager.CurrentProgram.VariableInsertionNames;
            }
        }

        private bool _ConstrainToOptions;
        [XmlAttribute]
        public bool ConstrainToOptions
        {
            get
            {
                return _ConstrainToOptions;
            }
            set
            {
                if (_ConstrainToOptions != value)
                {
                    LogChange("ConstrainToOptions", _ConstrainToOptions, value);
                    _ConstrainToOptions = value; OnPropertyChanged();
                }
            }
        }

        private bool _CanBeEmptyPrivate = true;
        [XmlAttribute]
        public bool CanBeEmpty
        {
            get
            {
                return _CanBeEmptyPrivate;
            }
            set
            {
                if (_CanBeEmptyPrivate != value)
                {
                    LogChange("CanBeEmpty", _CanBeEmptyPrivate, value);
                    _CanBeEmptyPrivate = value; OnPropertyChanged();
                }
            }
        }

        private string _NewItem;
        [XmlIgnore]
        public string NewItem
        {
            get
            {
                return _NewItem;
            }
            set
            {
                if (_NewItem != value)
                {
                    _NewItem = value; OnPropertyChanged();
                    if (Add != null)
                    {
                        Add.RaiseCanExecuteChanged();
                        Delete.RaiseCanExecuteChanged();
                    }
                }
            }
        }


        private string _SelectedItem;
        [XmlIgnore]
        public string SelectedItem
        {
            get
            {
                return _SelectedItem;
            }
            set
            {
                if(value != _SelectedItem)
                { 
                    _SelectedItem = value; OnPropertyChanged();
                }
            }
        }

        private bool _IsFile;
        [XmlAttribute]
        public bool IsFile
        {
            get
            {
                return _IsFile;
            }
            set
            {
                if (value != _IsFile)
                {
                    _IsFile = value; OnPropertyChanged();
                }
            }
        }


        private string _FileExtensionFilter;
        [XmlAttribute]
        public string FileExtensionFilter
        {
            get
            {
                return _FileExtensionFilter;
            }
            set
            {
                if (value != _FileExtensionFilter)
                {
                    _FileExtensionFilter = value; OnPropertyChanged();
                }
            }
        }

        private bool _IsComPort;
        [XmlAttribute]
        public bool IsComPort
        {
            get
            {
                return _IsComPort;
            }
            set
            {
                if (value != _IsComPort)
                {
                    _IsComPort = value; OnPropertyChanged();
                }
            }
        }

        [XmlIgnore]
        public XRelayCommand Add { get; private set; }

        [XmlIgnore]
        public XRelayCommand Delete { get; private set; }

        [XmlIgnore]
        public XRelayCommand Browse { get; private set; }

        [XmlIgnore]
        public XRelayCommand BrowseFileForInitialValue { get; private set; } 
        #endregion

        public StringVariable(string name, string initialValue, bool canBeEmpty)
            : this(name)
        {
            CanBeEmpty = canBeEmpty;
            SetNullsToEmpty();
            base.BaseValue = initialValue;
        }

        public StringVariable(string name, string initialValue)
            : this(name)
        {
            SetNullsToEmpty();
            base.BaseValue = initialValue;
        }

        public StringVariable(string name)
            : base(name)
        {
            SetNullsToEmpty();
            base.Type = VariableType.String;
            base.ValidOperators.Add(Evaluator.Contains);
            base.ValidOperators.Add(Evaluator.StartsWith);
            base.ValidOperators.Add(Evaluator.EndsWith);
            base.ValidOperators.Add(Evaluator.After);
            base.ValidOperators.Add(Evaluator.Before);
            base.ValidOperators.Add(Evaluator.SameTime);
            base.ValidOperations.Add(Operator.Append);
            base.ValidOperations.Add(Operator.Prepend);
            base.ValidOperations.Add(Operator.Remove);
            base.ValidOperations.Add(Operator.AddSeconds);
            base.ValidOperations.Add(Operator.AddMinutes);
            base.ValidOperations.Add(Operator.AddHours);
            Add = new XRelayCommand(delegate
            {
                if (Options == null)
                {
                    Options = new ObservableCollection<string>();
                }

                if (!string.IsNullOrEmpty(NewItem) && !Options.Contains(NewItem))
                {
                    string oldValue2 = string.Join(",", Options);
                    Options.Add(NewItem);
                    OnPropertyChanged("Options");
                    LogChange("Options", oldValue2, string.Join(",", Options));
                }
            }, () => !string.IsNullOrEmpty(NewItem) || (Options != null && !string.IsNullOrEmpty(NewItem) && !Options.Contains(NewItem)));
            Delete = new XRelayCommand(delegate
            {
                if (Options == null)
                {
                    Options = new ObservableCollection<string>();
                }

                if (SelectedItem != null && Options.Contains(SelectedItem))
                {
                    string oldValue = string.Join(",", Options);
                    Options.Remove(SelectedItem);
                    OnPropertyChanged("Options");
                    LogChange("Options", oldValue, string.Join(",", Options));
                    SelectedItem = null;
                }
            }, () => SelectedItem != null);

            Browse = new XRelayCommand(delegate
            {
                OpenFileDialog openFileDialog2 = new OpenFileDialog
                {
                    Filter = (string.IsNullOrEmpty(FileExtensionFilter) ? "All Files (*.*)|*.*" : FileExtensionFilter),
                    CheckFileExists = false,
                    CheckPathExists = false
                };
                bool? flag2 = openFileDialog2.ShowDialog(Application.Current.MainWindow);
                if (flag2.HasValue && flag2.Value)
                {
                    base.BaseValue = openFileDialog2.FileName;
                }

                OnPropertyChanged("UIBindingBaseValue");
            });
            BrowseFileForInitialValue = new XRelayCommand(delegate
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "All Files (*.*)|*.*"
                };
                bool? flag = openFileDialog.ShowDialog();
                if (flag.HasValue && flag.Value)
                {
                    InitialValue = openFileDialog.FileName;
                }
            });
        }

        public StringVariable()   : this(string.Empty)
        {
        }

        private void SetNullsToEmpty()
        {
            if (InitialValue == null)
            {
                InitialValue = string.Empty;
            }

            if (base.Name == null)
            {
                base.Name = string.Empty;
            }

            if (base.BaseValue == null)
            {
                base.BaseValue = string.Empty;
            }
        }

        public override string GetValue()
        {
            if (base.BaseValue == null)
            {
                base.BaseValue = string.Empty;
            }

            return base.BaseValue;
        }

        private void OptionsPrivate_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (Options != null && Options.Count > 0 && ConstrainToOptions && !Options.Contains(base.Value))
            {
                base.Value = Options.First();
            }

            if (base.SettableValuesAndVariables == null)
            {
                return;
            }

            SortableObservableCollection<string> settableValuesAndVariables = base.SettableValuesAndVariables;
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (object newItem in e.NewItems)
                {
                    settableValuesAndVariables.Add(newItem as string);
                }

                return;
            }

            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (object oldItem in e.OldItems)
                {
                    if (settableValuesAndVariables.Contains(oldItem as string))
                    {
                        settableValuesAndVariables.Remove(oldItem as string);
                    }
                }

                return;
            }

            string[] array = settableValuesAndVariables.ToArray();
            foreach (string text in array)
            {
                if (!text.StartsWith("{") && text.EndsWith("}") && !Options.Contains(text))
                {
                    settableValuesAndVariables.Remove(text);
                }
            }

            foreach (string option in Options)
            {
                if (!settableValuesAndVariables.Contains(option))
                {
                    settableValuesAndVariables.Add(option);
                }
            }
        }

        protected override void OnPropertyChanged([CallerMemberName]string propertyName="")
        {
            base.OnPropertyChanged(propertyName);
            if (Add == null || Delete == null)
            {
                return;
            }

            if (Application.Current == null || Application.Current.Dispatcher.CheckAccess())
            {
                Add.RaiseCanExecuteChanged();
                Delete.RaiseCanExecuteChanged();
                return;
            }

            Action method = delegate
            {
                Add.RaiseCanExecuteChanged();
                Delete.RaiseCanExecuteChanged();
            };
            Application.Current.Dispatcher.BeginInvoke(method);
        }

        public override bool Evaluate(Evaluator operate, string value)
        {
            DateTime time;
            DateTime time2;
            switch (operate)
            {
                case Evaluator.Equal:
                    return base.BaseValue.ToString() == value;
                case Evaluator.NotEqual:
                    return base.BaseValue.ToString() != value;
                case Evaluator.LessThan:
                    throw new InvalidOperationException("Could not evaluate expression because of an invalid operator - " + operate);
                case Evaluator.GreaterThan:
                    throw new InvalidOperationException("Could not evaluate expression because of an invalid operator - " + operate);
                case Evaluator.GreaterThanOrEqual:
                    throw new InvalidOperationException("Could not evaluate expression because of an invalid operator - " + operate);
                case Evaluator.LessThanOrEqual:
                    throw new InvalidOperationException("Could not evaluate expression because of an invalid operator - " + operate);
                case Evaluator.Contains:
                    return base.BaseValue.ToString().Contains(value);
                case Evaluator.StartsWith:
                    return base.BaseValue.ToString().StartsWith(value);
                case Evaluator.EndsWith:
                    return base.BaseValue.ToString().EndsWith(value);
                case Evaluator.After:
                    {
                        string text = base.BaseValue;
                        if (text == DateTimeIdentifier)
                        {
                            text = Clock.NowString;
                        }

                        if (!Clock.TryParse(text, out time))
                        {
                            throw new InvalidOperationException("Could not evaluate variable value " + base.BaseValue + " as a Date/Time.");
                        }

                        text = value;
                        if (text == DateTimeIdentifier)
                        {
                            text = Clock.NowString;
                        }

                        if (!Clock.TryParse(text, out time2))
                        {
                            throw new InvalidOperationException("Could not evaluate value " + value + " as a Date/Time.");
                        }

                        return time > time2;
                    }
                case Evaluator.Before:
                    {
                        string text = base.BaseValue;
                        if (text == DateTimeIdentifier)
                        {
                            text = Clock.NowString;
                        }

                        if (!Clock.TryParse(text, out time))
                        {
                            throw new InvalidOperationException("Could not evaluate variable value " + base.BaseValue + " as a Date/Time.");
                        }

                        text = value;
                        if (text == DateTimeIdentifier)
                        {
                            text = Clock.NowString;
                        }

                        if (!Clock.TryParse(text, out time2))
                        {
                            throw new InvalidOperationException("Could not evaluate value " + value + " as a Date/Time.");
                        }

                        return time < time2;
                    }
                case Evaluator.SameTime:
                    {
                        string text = base.BaseValue;
                        if (text == DateTimeIdentifier)
                        {
                            text = Clock.NowString;
                        }

                        if (!Clock.TryParse(text, out time))
                        {
                            throw new InvalidOperationException("Could not evaluate variable value " + base.BaseValue + " as a Date/Time.");
                        }

                        text = value;
                        if (text == DateTimeIdentifier)
                        {
                            text = Clock.NowString;
                        }

                        if (!Clock.TryParse(text, out time2))
                        {
                            throw new InvalidOperationException("Could not evaluate value " + value + " as a Date/Time.");
                        }

                        return time == time2;
                    }
                default:
                    throw new InvalidOperationException("Could not evaluate expression because of an invalid operator - " + operate);
            }
        }

        public override VariableBase Clone()
        {
            return new StringVariable(base.Name)
            {
                InitialValue = InitialValue,
                Options = Options,
                IsFile = IsFile,
                FileExtensionFilter = FileExtensionFilter,
                IsComPort = IsComPort,
                ConstrainToOptions = ConstrainToOptions,
                BaseValue = (base.ActualValueIsBackedUp ? BackupBaseValue : base.BaseValue),
                AllowAllVariableTypes = AllowAllVariableTypes,
                IsQuery = base.IsQuery,
                QueryGet = base.QueryGet,
                QuerySet = base.QuerySet,
                HelpText = base.HelpText,
                ContextInfo = base.ContextInfo,
                Tags = base.Tags,
                CreatedBy = base.CreatedBy
            };
        }

        public override bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            return IsValid(program, errors, null);
        }

        public override bool IsValid(Program program, ObservableCollection<ValidationError> errors, object context)
        {
            if (context == null)
            {
                context = this;
            }

            if (program.Variables.Contains(this))
            {
                string errorReason;
                bool result = IsInitialValueValid(program, out errorReason);
                if (!string.IsNullOrEmpty(errorReason))
                {
                    errors.Add(new ValidationError(errorReason, context));
                }

                return result;
            }

            bool result2 = true;
            try
            {
                Variable.ReplaceVariablesInText(base.BaseValue, program.Variables);
            }
            catch (VariableTextFormatException ex)
            {
                errors.Add(new ValidationError(ex.Message, context));
                result2 = false;
            }

            if (!string.IsNullOrWhiteSpace(base.OutputMappedToGlobalVariable))
            {
                string name = base.OutputMappedToGlobalVariable.Trim();
                if (name.StartsWith("{") && name.EndsWith("}"))
                {
                    name = name.Substring(1, name.Length - 2);
                }

                if (program.Variables.FirstOrDefault((VariableBase v) => v.Name == name) == null)
                {
                    errors.Add(new ValidationError("Output mapping is invalid - could not find variable named " + name + ".", context));
                    result2 = false;
                }
            }

            if (!CanBeEmpty && string.IsNullOrEmpty(base.BaseValue))
            {
                errors.Add(new ValidationError("Value can not be empty.", context));
                result2 = false;
            }

            return result2;
        }

        public override void Operate(object left, Operator operate, object right)
        {
            if (left.ToString() == DateTimeIdentifier)
            {
                left = Clock.NowString;
            }

            DateTime time;
            double result;
            switch (operate)
            {
                case Operator.Append:
                    base.Value = left.ToString() + right.ToString();
                    break;
                case Operator.Prepend:
                    base.Value = right.ToString() + left.ToString();
                    break;
                case Operator.Remove:
                    base.Value = left.ToString().Replace(right.ToString(), string.Empty);
                    break;
                case Operator.AddSeconds:
                    if (!Clock.TryParse(left.ToString(), out time))
                    {
                        throw new InvalidOperationException("Can not parse date time value from " + left.ToString());
                    }

                    if (!double.TryParse(right.ToString(), out result))
                    {
                        throw new InvalidOperationException("Can not parse a seconds value from " + right.ToString());
                    }

                    base.Value = (time + TimeSpan.FromSeconds(result)).ToString(Clock.DateTimeFormat);
                    break;
                case Operator.AddHours:
                    if (!Clock.TryParse(left.ToString(), out time))
                    {
                        throw new InvalidOperationException("Can not parse date time value from " + left.ToString());
                    }

                    if (!double.TryParse(right.ToString(), out result))
                    {
                        throw new InvalidOperationException("Can not parse an hours value from " + right.ToString());
                    }

                    base.Value = (time + TimeSpan.FromHours(result)).ToString(Clock.DateTimeFormat);
                    break;
                case Operator.AddMinutes:
                    if (!Clock.TryParse(left.ToString(), out time))
                    {
                        throw new InvalidOperationException("Can not parse date time value from " + left.ToString());
                    }

                    if (!double.TryParse(right.ToString(), out result))
                    {
                        throw new InvalidOperationException("Can not parse a minutes value from " + right.ToString());
                    }

                    base.Value = (time + TimeSpan.FromMinutes(result)).ToString(Clock.DateTimeFormat);
                    break;
                default:
                    throw new InvalidOperationException("Invalid operation for number variable.");
            }
        }

        protected override bool IsInitialValueValid(Program program, out string errorReason)
        {
            errorReason = string.Empty;
            if (base.SkipValidation)
            {
                return true;
            }

            if (InitialValue.Trim().StartsWith("{"))
            {
                errorReason = "The initial value of a variable cannot be set to another variable.";
                return false;
            }

            if (ConstrainToOptions && !Options.Contains(InitialValue))
            {
                errorReason = "The variable " + base.Name + " has \"Constrain To Options\" selected, and the initial value must be set to one of the options.";
                return false;
            }

            return true;
        }

        public override bool IsValueValid(string value, Program program, out string errorReason, int timeThrough = 1)
        {
            errorReason = string.Empty;
            if (base.SkipValidation)
            {
                return true;
            }

            if (value == null)
            {
                errorReason = "Null is not a valid value for a text variable." + string.Join(", ", Options) + ".";
                return false;
            }

            if (!value.Contains("{") && !value.Contains("}"))
            {
                if (ConstrainToOptions && !Options.Contains(value))
                {
                    errorReason = "The value " + value + " is not a valid value option. Valid values include " + string.Join(", ", Options) + ".";
                    return false;
                }

                if (!CanBeEmpty && string.IsNullOrWhiteSpace(value))
                {
                    errorReason = "The value can not be empty.";
                    return false;
                }
            }

            return base.IsValueValid(value, program, out errorReason);
        }

        protected override SortableObservableCollection<string> BuildSettableValuesAndVariables()
        {
            SortableObservableCollection<string> sortableObservableCollection = null;
            sortableObservableCollection = (AllowAllVariableTypes ? GetAllVariables() : base.BuildSettableValuesAndVariables());
            int num = 0;
            for (int i = 0; i < Options.Count; i++)
            {
                string text = Options[i];
                if (text.StartsWith("[") && text.EndsWith("]"))
                {
                    string[] source = base.ProgramManager.CurrentProgram.DynamicStringOptionsProvider.GetOptions(text).ToArray();
                    if (source.Any())
                    {
                        foreach (string item in source.Reverse())
                        {
                            sortableObservableCollection.Insert(i, item);
                            num++;
                        }
                    }
                    else
                    {
                        sortableObservableCollection.Insert(i + num, text);
                    }
                }
                else
                {
                    sortableObservableCollection.Insert(i + num, text);
                }
            }

            sortableObservableCollection.Insert(0, DateTimeIdentifier);
            return sortableObservableCollection;
        }

        private SortableObservableCollection<string> GetAllVariables()
        {
            if (base.ProgramManager.CurrentProgram == null)
            {
                return new SortableObservableCollection<string>();
            }

            SortableObservableCollection<string> result = new SortableObservableCollection<string>(from v in base.ProgramManager.CurrentProgram.Variables
                                                                                                   orderby v.Type, v.Name
                                                                                                   select "{" + v.Name + "}");
            base.ProgramManager.CurrentProgram.Variables.CollectionChanged -= Variables_CollectionChanged;
            base.ProgramManager.CurrentProgram.Variables.CollectionChanged += Variables_CollectionChanged;
            return result;
        }

        protected void Variables_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (base.SettableValuesAndVariables == null)
            {
                return;
            }

            SortableObservableCollection<string> settableValuesAndVariables = base.SettableValuesAndVariables;
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (object newItem in e.NewItems)
                {
                    VariableBase variableBase = newItem as VariableBase;
                    if (variableBase.Type == base.Type)
                    {
                        settableValuesAndVariables.Add("{" + variableBase.Name + "}");
                    }
                }

                return;
            }

            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (object oldItem in e.OldItems)
                {
                    VariableBase variableBase2 = oldItem as VariableBase;
                    if (variableBase2.Type == base.Type)
                    {
                        string item = "{" + variableBase2.Name + "}";
                        if (settableValuesAndVariables.Contains(item))
                        {
                            settableValuesAndVariables.Remove(item);
                        }
                    }
                }

                return;
            }

            foreach (VariableBase variable in base.ProgramManager.CurrentProgram.Variables)
            {
                if (variable.Type == base.Type || AllowAllVariableTypes)
                {
                    string item2 = "{" + variable.Name + "}";
                    if (!settableValuesAndVariables.Contains(item2))
                    {
                        settableValuesAndVariables.Add(item2);
                    }
                }
            }

            string[] array = settableValuesAndVariables.ToArray();
            foreach (string text in array)
            {
                if (text.StartsWith("{") && text.EndsWith("}"))
                {
                    string name = text.Replace("{", string.Empty).Replace("}", string.Empty);
                    if (!base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => (v.Type == base.Type || AllowAllVariableTypes) && v.Name == name))
                    {
                        settableValuesAndVariables.Remove(text);
                    }
                }
            }
        }

        public override string ToString()
        {
            return base.BaseValue;
        }

        public object GetView(ViewContext context)
        {
            return context switch
            {
                ViewContext.Control => base.Name,
                ViewContext.TreeView => base.Name + " = " + base.BaseValue,
                ViewContext.Icon => base.Name,
                ViewContext.Title => base.Name,
                ViewContext.Properties => new StringVariablePropertiesView
                {
                    DataContext = this
                },
                ViewContext.Edit => base.Name,
                _ => base.Name,
            };
        }

        public override void Dispose()
        {
            base.Dispose();
            if (_Options != null)
            {
                _Options.CollectionChanged -= OptionsPrivate_CollectionChanged;
            }
        }
    }
}
