using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Views;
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
    [XmlRoot("Number")]
    public class NumberVariable : Variable<double>, IViewable
    {
         
        private bool _IsInteger;
        [XmlAttribute]
        public bool IsInteger
        {
            get
            {
                return _IsInteger;
            }
            set
            {
                if (_IsInteger != value)
                {
                    LogChange("IsInteger", _IsInteger, value);
                    _IsInteger=value;OnPropertyChanged();
                }
            }
        }
         
        private double _Minimum;
        [XmlAttribute]
        public double Minimum
        {
            get
            {
                return _Minimum;
            }
            set
            {
                if (_Minimum != value)
                {
                    LogChange("Minimum", _Minimum, value);
                    _Minimum = value; OnPropertyChanged();
                }
            }
        }
         
        private double _Maximum;
        [XmlAttribute]
        public double Maximum
        {
            get
            {
                return _Maximum;
            }
            set
            {
                if (_Maximum != value)
                {
                    LogChange("Maximum", _Maximum, value);
                    _Maximum = value; OnPropertyChanged();
                }
            }
        }

        public NumberVariable(string name, bool isInteger, double minValue, double maxValue, double initialValue)
            : this(name, isInteger, minValue, maxValue)
        {
            InitialValue = initialValue.ToString();
            base.BaseValue = initialValue.ToString();
        }

        public NumberVariable(string name, bool isInteger, double minValue, double maxValue)
        {
            SetNullsToZero();
            base.Type = VariableType.Number;
            IsInteger = isInteger;
            base.Name = name;
            Minimum = minValue;
            Maximum = maxValue;
            if (minValue <= 0.0)
            {
                base.BaseValue = "0";
            }
            else
            {
                base.BaseValue = minValue.ToString();
            }

            if (maxValue < 0.0)
            {
                base.BaseValue = maxValue.ToString();
            }

            base.ValidOperators.Add(Evaluator.LessThan);
            base.ValidOperators.Add(Evaluator.LessThanOrEqual);
            base.ValidOperators.Add(Evaluator.GreaterThan);
            base.ValidOperators.Add(Evaluator.GreaterThanOrEqual);
            base.ValidOperations.Add(Operator.Add);
            base.ValidOperations.Add(Operator.Subtract);
            base.ValidOperations.Add(Operator.Multiply);
            base.ValidOperations.Add(Operator.Divide);
        }

        public NumberVariable(string name, bool isInteger)
            : this(name, isInteger, double.MinValue, double.MaxValue)
        {
        }

        public NumberVariable(string name)
            : this(name, isInteger: false, double.MinValue, double.MaxValue)
        {
        }

        public NumberVariable()
            : this(string.Empty)
        {
        }

        private void SetNullsToZero()
        {
            if (InitialValue == null)
            {
                InitialValue = "0";
            }

            if (base.Name == null)
            {
                base.Name = string.Empty;
            }

            if (base.BaseValue == null)
            {
                base.BaseValue = "0";
            }
        }

        public override double GetValue()
        {
            if (!double.TryParse(base.BaseValue, out var result))
            {
                return GetValue(Variable.ReplaceVariablesInText(base.BaseValue, base.ProgramManager.CurrentProgram.Variables));
            }

            if (IsInteger)
            {
                return (int)result;
            }

            return result;
        }

        private double GetValue(string baseValue)
        {
            if (!double.TryParse(baseValue, out var result))
            {
                throw new InvalidOperationException("The variable " + base.Name + " has a value other than a number: " + base.BaseValue);
            }

            if (IsInteger)
            {
                return (int)result;
            }

            return result;
        }

        public override bool Evaluate(Evaluator operate, string value)
        {
            if (!double.TryParse(value, out var result))
            {
                throw new InvalidOperationException("Could not evaluate expression because the value " + value + " is not a number.");
            }

            return operate switch
            {
                Evaluator.Equal => Convert.ToDouble(base.BaseValue) == result,
                Evaluator.NotEqual => Convert.ToDouble(base.BaseValue) != result,
                Evaluator.LessThan => Convert.ToDouble(base.BaseValue) < result,
                Evaluator.GreaterThan => Convert.ToDouble(base.BaseValue) > result,
                Evaluator.GreaterThanOrEqual => Convert.ToDouble(base.BaseValue) >= result,
                Evaluator.LessThanOrEqual => Convert.ToDouble(base.BaseValue) <= result,
                Evaluator.Contains => base.BaseValue.ToString().Contains(value),
                Evaluator.StartsWith => base.BaseValue.ToString().StartsWith(value),
                Evaluator.EndsWith => base.BaseValue.ToString().EndsWith(value),
                _ => throw new InvalidOperationException("Could not evaluate expression because of an invalid operator - " + operate),
            };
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

            bool result2 = true;
            if (string.IsNullOrWhiteSpace(base.BaseValue))
            {
                errors.Add(new ValidationError("Value can not be empty.", context));
                return false;
            }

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
                    errors.Add(new ValidationError("Please select only a number or a variable. Variable names must be surrounded with { } brackets and no other text can be present.", context));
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
                    else if (!(variableBase is NumberVariable))
                    {
                        errors.Add(new ValidationError("The variable " + name2 + " is not a number variable.", context));
                        result2 = false;
                    }
                }
            }
            else
            {
                string errorReason2 = string.Empty;
                if (!IsValueValid(base.BaseValue, IsInteger, Minimum, Maximum, out errorReason2))
                {
                    errors.Add(new ValidationError(errorReason2, context));
                    result2 = false;
                }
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

        public override void Operate(object left, Operator operate, object right)
        {
            switch (operate)
            {
                case Operator.Add:
                    base.Value = Convert.ToDouble(left) + Convert.ToDouble(right);
                    break;
                case Operator.Subtract:
                    base.Value = Convert.ToDouble(left) - Convert.ToDouble(right);
                    break;
                case Operator.Multiply:
                    base.Value = Convert.ToDouble(left) * Convert.ToDouble(right);
                    break;
                case Operator.Divide:
                    if (IsInteger)
                    {
                        base.Value = (int)(Convert.ToDouble(left) / Convert.ToDouble(right));
                    }
                    else
                    {
                        base.Value = Convert.ToDouble(left) / Convert.ToDouble(right);
                    }

                    break;
                default:
                    throw new InvalidOperationException("Invalid operation for number variable.");
            }
        }

        public override VariableBase Clone()
        {
            return new NumberVariable(base.Name)
            {
                InitialValue = InitialValue,
                IsInteger = IsInteger,
                Minimum = Minimum,
                Maximum = Maximum,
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

        public static bool IsValueValid(string value, bool requireInteger, double minimum, double maximum, out string errorReason)
        {
            errorReason = string.Empty;
            if (!double.TryParse(value, out var result))
            {
                errorReason = "Please enter only a number or a variable. Variable names must be surrounded with { } brackets and no other text can be present.";
                return false;
            }

            if (result < minimum || result > maximum)
            {
                errorReason = "Number is out of range.  It must be >= " + minimum + " and <= " + maximum + ".";
                return false;
            }

            if (requireInteger && !int.TryParse(value, out var _))
            {
                errorReason = "Value must be a whole/natural number (integer), with no decimal point.";
                return false;
            }

            return true;
        }

        public override bool IsValueValid(string value, Program program, out string errorReason, int timeThrough = 1)
        {
            string text = (string.IsNullOrEmpty(value) ? string.Empty : value);
            errorReason = string.Empty;
            if (base.SkipValidation)
            {
                return true;
            }

            if (!text.Contains("{") && !text.Contains("}"))
            {
                if (IsInteger)
                {
                    if (!int.TryParse(text, out var result))
                    {
                        errorReason = "Specified value must be an integer (no decimal point) number in order to be compatible with " + base.Name;
                        return false;
                    }

                    if ((double)result < Minimum || (double)result > Maximum)
                    {
                        errorReason = "Specified value is outside of the minimum/maximum range specified by " + base.Name;
                        return false;
                    }
                }
                else
                {
                    if (!double.TryParse(text, out var result2))
                    {
                        errorReason = "Specified value must be a number in order to be compatible with " + base.Name;
                        return false;
                    }

                    if (result2 < Minimum || result2 > Maximum)
                    {
                        errorReason = "Specified value is outside of the minimum/maximum range specified by " + base.Name;
                        return false;
                    }
                }

                return true;
            }

            if (program == null)
            {
                errorReason = "Program is null so a variable specification in brackets ({}) is not valid.";
                return false;
            }

            if (!base.IsValueValid(text, program, out errorReason))
            {
                return false;
            }

            text = Variable.ReplaceVariablesInText(text, program.Variables);
            if (timeThrough <= 10)
            {
                return IsValueValid(text, program, out errorReason, timeThrough + 1);
            }

            errorReason = "Possible recursive call detected. Check variable name to base value relationship.";
            return false;
        }

        public override object AsObject()
        {
            if (IsInteger)
            {
                return Convert.ToInt32(base.AsObject());
            }

            return base.AsObject();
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
                ViewContext.Properties => new NumberVariablePropertiesView
                {
                    DataContext = this
                },
                ViewContext.Edit => base.Name,
                _ => base.Name,
            };
        }
    }
}
