using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.Base.Common;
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
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Variables
{
    public class BooleanVariable : Variable<bool>, IViewable
    { 
        [XmlAttribute]
        public string True { get; set; }

        [XmlAttribute]
        public string False { get; set; }

        private ObservableCollection<string> _BooleanDisplayOptionse; 
        [XmlIgnore]
        public ObservableCollection<string> BooleanDisplayOptions
        {
            get
            {
                return _BooleanDisplayOptionse;
            }
            set
            {
             if(_BooleanDisplayOptionse !=null)
                {
                    _BooleanDisplayOptionse = value;OnPropertyChanged();
                }
            }
        }

        [XmlAttribute]
        public override string InitialValue
        {
            get
            {
                return base.InitialValue;
            }
            set
            {
                base.InitialValue = value;
            }
        }

        public BooleanVariable(string name, bool initialValue)
            : this(name)
        {
            SetNullsToEmpty();
            base.BaseValue = initialValue.ToString();
        }

        public BooleanVariable(string name) : base(name)
        {
            SetNullsToEmpty();
            base.Type = VariableType.Boolean;
            True = "True";
            False = "False";
            base.BaseValue = False;
            BooleanDisplayOptions = new ObservableCollection<string> { True, False };
        }

        public BooleanVariable()  : this(string.Empty)
        {
        }

        private void SetNullsToEmpty()
        {
            if (InitialValue == null)
            {
                InitialValue = "False";
            }

            if (base.Name == null)
            {
                base.Name = string.Empty;
            }

            if (base.BaseValue == null)
            {
                base.BaseValue = "False";
            }
        }

        public override bool GetValue()
        {
            return ParseValue(base.BaseValue);
        }

        public static bool IsValueValid(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            switch (value.ToLower())
            {
                case "yes":
                case "true":
                case "t":
                case "1":
                case "y":
                case "on":
                    return true;
                case "no":
                case "false":
                case "f":
                case "0":
                case "n":
                case "off":
                    return true;
                default:
                    return false;
            }
        }

        public static bool ParseValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            switch (value.ToLower())
            {
                case "yes":
                case "true":
                case "t":
                case "1":
                case "y":
                case "on":
                    return true;
                default:
                    return false;
            }
        }

        public override bool IsValueValid(string value, Program program, out string errorReason, int timeThrough = 1)
        {
            errorReason = string.Empty;
            if (base.SkipValidation)
            {
                return true;
            }

            if (!value.Contains("{") && !value.Contains("}") && !IsValueValid(value))
            {
                errorReason = "The value " + value + " is not a valid value. Valid values include yes/no, true/false, t/f, 1/0, on/off, y/n.";
                return false;
            }

            return base.IsValueValid(value, program, out errorReason);
        }

        public override bool Evaluate(Evaluator operate, string value)
        {
            bool flag = ParseValue(value);
            return operate switch
            {
                Evaluator.Equal => flag == base.Value,
                Evaluator.NotEqual => flag != base.Value,
                Evaluator.LessThan => false,
                Evaluator.GreaterThan => false,
                Evaluator.GreaterThanOrEqual => false,
                Evaluator.LessThanOrEqual => false,
                Evaluator.Contains => false,
                Evaluator.StartsWith => false,
                Evaluator.EndsWith => false,
                _ => false,
            };
        }

        public override void Operate(object left, Operator operate, object right)
        {
            throw new InvalidOperationException("Can not operate on True/False variables.");
        }

        protected override bool IsInitialValueValid(Program program, out string errorReason)
        {
            errorReason = "";
            if (base.SkipValidation)
            {
                return true;
            }

            if (InitialValue.Trim().StartsWith("{"))
            {
                errorReason = "The initial value of a variable cannot be set to another variable.";
                return false;
            }

            return IsValueValid(InitialValue, program, out errorReason);
        }

        public override bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            return IsValid(program, errors, null);
        }

        public override bool IsValid(Program program, ObservableCollection<ValidationError> errors, object context)
        {
            if (base.SkipValidation)
            {
                return true;
            }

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

            if (string.IsNullOrWhiteSpace(base.BaseValue))
            {
                errors.Add(new ValidationError("Value can not be empty.", context));
                return false;
            }

            bool result2 = true;
            int num = base.BaseValue.Count((char c) => c == '{');
            int num2 = base.BaseValue.Count((char c) => c == '}');
            if (num > 1 || num2 > 1)
            {
                errors.Add(new ValidationError("Value can only be set to one variable.", context));
                result2 = false;
            }
            else if (num == 1 && num2 > 1)
            {
                errors.Add(new ValidationError("Variable names must be surrounded with { } brackets.", context));
                result2 = false;
            }
            else if (num == 1 && num2 == 1)
            {
                string text = base.BaseValue.Trim();
                if (text.IndexOf('{') != 0 || text.IndexOf('}') != text.Length - 1)
                {
                    errors.Add(new ValidationError("Please select only True, False, or a variable. Variable names must be surrounded with { } brackets and no other text can be present.", context));
                    result2 = false;
                }
                else
                {
                    string name2 = text.Substring(1, text.Length - 2).Trim();
                    VariableBase variableBase = program.Variables.FirstOrDefault((VariableBase v) => v.Name == name2);
                    if (variableBase == null)
                    {
                        errors.Add(new ValidationError("A variable with the name " + name2 + " could not be found. Variable names are case sensitive.", context));
                        result2 = false;
                    }
                    else if (!(variableBase is BooleanVariable))
                    {
                        errors.Add(new ValidationError("The variable " + name2 + " is not a True/False variable.", context));
                        result2 = false;
                    }
                }
            }
            else if (!IsValueValid(base.BaseValue))
            {
                errors.Add(new ValidationError("Please enter only a True/False value or a variable name. Variable names must be surrounded with { } brackets and no other text can be present.", context));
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

            return result2;
        }

        protected override SortableObservableCollection<string> BuildSettableValuesAndVariables()
        {
            SortableObservableCollection<string> sortableObservableCollection = base.BuildSettableValuesAndVariables();
            if (!sortableObservableCollection.Contains("True"))
            {
                sortableObservableCollection.Insert(0, "True");
            }

            if (!sortableObservableCollection.Contains("False"))
            {
                sortableObservableCollection.Insert(1, "False");
            }

            return sortableObservableCollection;
        }

        public override VariableBase Clone()
        {
            return new BooleanVariable(base.Name)
            {
                InitialValue = InitialValue,
                True = True,
                False = False,
                BaseValue = (base.ActualValueIsBackedUp ? BackupBaseValue : base.BaseValue),
                IsQuery = base.IsQuery,
                QueryGet = base.QueryGet,
                QuerySet = base.QuerySet,
                HelpText = base.HelpText,
                ContextInfo = base.ContextInfo,
                Tags = base.Tags,
                CreatedBy = base.CreatedBy
            };
        }

        public override string ToString()
        {
            if (!base.Value)
            {
                return False;
            }

            return True;
        }

        public object GetView(ViewContext context)
        {
            return context switch
            {
                ViewContext.Control => base.Name,
                ViewContext.TreeView => base.Name + " = " + base.BaseValue,
                ViewContext.Icon => base.Name,
                ViewContext.Title => base.Name,
                //ViewContext.Properties => new BooleanVariablePropertiesView
                //{
                //    DataContext = this
                //},
                ViewContext.Edit => base.Name,
                _ => base.Name,
            };
        }
    }
}
