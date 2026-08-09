using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Validates
{
    [Serializable]
    public class VariableEvaluation : Evaluation, IValidatable
    {  

        private string _Left = string.Empty;
        [XmlAttribute]
        public string Left
        {
            get
            {
                return _Left;
            }
            set
            {
                if (_Left != value)
                {
                    LogChange("Evaluation Left", _Left, value);
                   SetProperty(ref _Left, value);
                }
            }
        }

        private string _Right = string.Empty;
        [XmlAttribute]
        public string Right
        {
            get
            {
                return _Right;
            }
            set
            {
                if (_Right != value)
                {
                    LogChange("Evaluation Right", _Right, value);
                SetProperty(ref _Right, value);
                }
            }
        }

        private Identifier _LeftType;
        [XmlAttribute]
        public Identifier LeftType
        {
            get
            {
                return _LeftType;
            }
            set
            {
                SetProperty(ref _LeftType, value);
            }
        }

        private Identifier _RightType;
        [XmlAttribute]
        public Identifier RightType
        {
            get
            {
                return _RightType;
            }
            set
            {
              SetProperty(ref _RightType, value);
            }
        }

        private Evaluator _Evaluator;
        [XmlAttribute]
        public Evaluator Evaluator
        {
            get
            {
                return _Evaluator;
            }
            set
            {
                if (_Evaluator != value)
                {
                    LogChange("Evaluator", _Evaluator.ToString(), value.ToString());
                  SetProperty(ref _Evaluator, value);
                }
            }
        }

        [XmlIgnore]
        public object ErrorSource { get; set; }

        [XmlIgnore]
        public bool Loaded { get; set; }

        public VariableEvaluation()
        {
            RightType = Identifier.Value;
        }

        private void LogChange(string property, object oldValue, object newValue)
        {
            if (Loaded)
            {
                if (oldValue == null)
                {
                    oldValue = "NULL";
                }
                if (newValue == null)
                {
                    newValue = "NULL";
                }
                Log.LogProgramChangeContext(property, oldValue.ToString(), newValue.ToString());
            }
        }

        public override bool Evaluate(Parameters parameters)
        {
            if (string.IsNullOrEmpty(Right) && RightType == Identifier.Variable)
            {
                RightType = Identifier.Value;
            }
            if (LeftType == Identifier.Variable && RightType == Identifier.Variable)
            {
                return parameters.Get(Left).Evaluate(Evaluator, parameters.Get(Right));
            }
            if (LeftType == Identifier.Value && RightType == Identifier.Variable)
            {
                throw new NotImplementedException();
            }
            if (LeftType == Identifier.Variable && RightType == Identifier.Value)
            {
                return parameters.Get(Left).Evaluate(Evaluator, Right);
            }
            if (LeftType == Identifier.Value && RightType == Identifier.Value)
            {
                throw new NotImplementedException();
            }
            return false;
        }

        public override string ToString()
        {
            return Left + " " + EnumHelper.GetDescription(Evaluator) + " " + Right;
        }

        public bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            if (ErrorSource == null)
            {
                ErrorSource = this;
            }
            if (Left == null || Right == null)
            {
                errors.Add(new ValidationError("Values being compared can be empty but cannot be null.", ErrorSource));
                return false;
            }
            if (LeftType == Identifier.Variable)
            {
                VariableBase variableBase = program.Variables.FirstOrDefault((VariableBase v) => v.Name == Left);
                if (variableBase == null)
                {
                    errors.Add(new ValidationError("The name " + Left + " did not resolve to a valid variable.", ErrorSource));
                    return false;
                }
                if (RightType == Identifier.Variable)
                {
                    VariableBase variableBase2 = program.Variables.FirstOrDefault((VariableBase v) => v.Name == Right);
                    if (variableBase2 == null)
                    {
                        errors.Add(new ValidationError("The name " + Right + " did not resolve to a valid variable.", ErrorSource));
                        return false;
                    }
                    if ((variableBase.Type == VariableType.Boolean && variableBase2.Type == VariableType.Boolean) || (variableBase.Type == VariableType.Number && variableBase2.Type == VariableType.Number) || (variableBase.Type == VariableType.String && variableBase2.Type == VariableType.String))
                    {
                        return true;
                    }
                    errors.Add(new ValidationError("In a loop evaluation, the left and right variables must be of the same type.", ErrorSource));
                    return false;
                }
                if (variableBase.Type == VariableType.Boolean)
                {
                    if (!BooleanVariable.IsValueValid(Right))
                    {
                        errors.Add(new ValidationError("A True/False variable cannot be compared to a value other than true, false, or a variation thereof.", ErrorSource));
                        return false;
                    }
                }
                else if (variableBase.Type == VariableType.Number)
                {
                    string errorReason = string.Empty;
                    if (!NumberVariable.IsValueValid(Right, (variableBase as NumberVariable).IsInteger, (variableBase as NumberVariable).Minimum, (variableBase as NumberVariable).Maximum, out errorReason))
                    {
                        errors.Add(new ValidationError(errorReason, ErrorSource));
                        return false;
                    }
                }
                else if (variableBase.Type == VariableType.String && (variableBase as StringVariable).ConstrainToOptions && !(variableBase as StringVariable).Options.Contains(Right))
                {
                    errors.Add(new ValidationError("The value " + Right + " is not a valid value option. Valid values include " + string.Join(", ", (variableBase as StringVariable).Options) + ".", ErrorSource));
                    return false;
                }
            }
            return true;
        }

        public virtual void RenameVariableReferences(string oldName, string newName)
        {
            if (!string.IsNullOrEmpty(Left))
            {
                Left = Left.Replace(oldName, newName);
            }
            if (!string.IsNullOrEmpty(Right))
            {
                Right = Right.Replace(oldName, newName);
            }
        }
    }
}
