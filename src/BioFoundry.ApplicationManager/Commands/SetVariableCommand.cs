using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Commands
{
    [Export(typeof(Command))]
    public class SetVariableCommand : Command
    {
        private bool IsUnaryOperationPrivate;

        private string TargetVariablePrivate;

        private Operator OperationPrivate;

        private string LeftPrivate;

        private string RightPrivate;

        private bool LeftIsVariablePrivate;

        private bool RightIsVariablePrivate;

        private bool JavaScriptPrivate;

        private string JavaScriptTextPrivate = string.Empty;

        private static JavaScriptEngine ScriptEnginePrivate;

        private ProgramManager ProgramManagerPrivate;

        private SetVariableParametersViewModel Model;

        [XmlAttribute]
        public bool IsUnaryOperation
        {
            get
            {
                return IsUnaryOperationPrivate;
            }
            set
            {
                if (IsUnaryOperationPrivate != value)
                {
                    LogChange("Unary", IsUnaryOperationPrivate, value);
                    IsUnaryOperationPrivate = value;
                    OnPropertyChanged("IsUnaryOperation");
                }
            }
        }

        [XmlAttribute]
        public string TargetVariable
        {
            get
            {
                return TargetVariablePrivate;
            }
            set
            {
                if (TargetVariablePrivate != value)
                {
                    LogChange("Target Variable", TargetVariablePrivate, value);
                    TargetVariablePrivate = value;
                    OnPropertyChanged("TargetVariable");
                }
            }
        }

        [XmlAttribute]
        public Operator Operation
        {
            get
            {
                return OperationPrivate;
            }
            set
            {
                if (OperationPrivate != value)
                {
                    LogChange("Operation", OperationPrivate, value);
                    OperationPrivate = value;
                    OnPropertyChanged("Operation");
                }
            }
        }

        [XmlAttribute]
        public string Left
        {
            get
            {
                return LeftPrivate;
            }
            set
            {
                if (LeftPrivate != value)
                {
                    LogChange("Left", LeftPrivate, value);
                    LeftPrivate = value;
                    OnPropertyChanged("Left");
                }
            }
        }

        [XmlAttribute]
        public string Right
        {
            get
            {
                return RightPrivate;
            }
            set
            {
                if (RightPrivate != value)
                {
                    LogChange("Right", RightPrivate, value);
                    RightPrivate = value;
                    OnPropertyChanged("Right");
                }
            }
        }

        [XmlAttribute]
        public bool LeftIsVariable
        {
            get
            {
                return LeftIsVariablePrivate;
            }
            set
            {
                if (LeftIsVariablePrivate != value)
                {
                    LeftIsVariablePrivate = value;
                    OnPropertyChanged("LeftIsVariable");
                }
            }
        }

        [XmlAttribute]
        public bool RightIsVariable
        {
            get
            {
                return RightIsVariablePrivate;
            }
            set
            {
                if (RightIsVariablePrivate != value)
                {
                    RightIsVariablePrivate = value;
                    OnPropertyChanged("RightIsVariable");
                }
            }
        }

        [XmlAttribute]
        public bool JavaScript
        {
            get
            {
                return JavaScriptPrivate;
            }
            set
            {
                if (JavaScriptPrivate != value)
                {
                    LogChange("Is Javascript", JavaScriptPrivate, value);
                    JavaScriptPrivate = value;
                    OnPropertyChanged("JavaScript");
                }
            }
        }

        [XmlAttribute]
        public string JavaScriptText
        {
            get
            {
                return JavaScriptTextPrivate;
            }
            set
            {
                if (JavaScriptTextPrivate != value)
                {
                    LogChange("Javascript Code", JavaScriptTextPrivate, value);
                    JavaScriptTextPrivate = value;
                    OnPropertyChanged("JavaScriptText");
                }
            }
        }

        private static JavaScriptEngine ScriptEngine
        {
            get
            {
                if (ScriptEnginePrivate == null)
                {
                    ScriptEnginePrivate = new JavaScriptEngine();
                }
                return ScriptEnginePrivate;
            }
        }

        [XmlIgnore]
        public ProgramManager ProgramManager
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

        public SetVariableCommand()
        {
            base.Name = "Set Variable";
            PaletteIndex = 5.0;
            base.Info = "Used to change a variable's value during a run. Many options are available, including setting a variable to the value of another variable of the same type.";
            base.ImageLocation = "/BioFoundry.ApplicationManager;component/Images/VariableEquals64.png";
            IsUnaryOperation = true;
            base.ViewKey = GetType().ToString();
            BootStrapper.GetInstance<ViewProvider>().RegisterViewBuilder(base.ViewKey, delegate (ViewContext v, object c)
            {
                if (v == ViewContext.Properties)
                {
                    SetVariableParametersView setVariableParametersView = new SetVariableParametersView();
                    Model = new SetVariableParametersViewModel(c as SetVariableCommand);
                    setVariableParametersView.DataContext = Model;
                    return new CommandPropertiesTabControlView(setVariableParametersView, c as Command);
                }
                return (c as Command).Name;
            });
        }

        public override void Execute()
        {
            ObservableCollection<VariableBase> variables = ProgramManager.CurrentProgram.Variables;
            VariableBase variableBase = variables.First((VariableBase v) => v.Name == TargetVariable);
            if (JavaScript)
            {
                _ = string.Empty;
                string javaScriptText = JavaScriptText;
                Log.WriteLine(EventType.Operation, this, "JavaScript: " + javaScriptText);
                string baseValue;
                try
                {
                    Dictionary<string, object> dictionary = ((IEnumerable<VariableBase>)variables).ToDictionary((Func<VariableBase, string>)((VariableBase v) => v.Name), (Func<VariableBase, object>)((VariableBase v) => v.BaseValue));
                    dictionary.Add("ProgramManager", ProgramManager);
                    baseValue = ScriptEngine.ExecuteFunction(JavaScriptText, dictionary).ToString();
                }
                catch (Exception)
                {
                    Dictionary<string, object> dictionary2 = ((IEnumerable<VariableBase>)variables).ToDictionary((Func<VariableBase, string>)((VariableBase v) => v.Name), (Func<VariableBase, object>)((VariableBase v) => v.BaseValue));
                    dictionary2.Add("ProgramManager", ProgramManager);
                    baseValue = ScriptEngine.ExecuteFunction(JavaScriptText, dictionary2).ToString();
                }
                variableBase.BaseValue = baseValue;
                return;
            }
            if (IsUnaryOperation)
            {
                if (LeftIsVariable)
                {
                    VariableBase variableBase2 = variables.First((VariableBase v) => v.Name == Left);
                    variableBase.BaseValue = variableBase2.BaseValue;
                }
                else if (Left == StringVariable.DateTimeIdentifier)
                {
                    variableBase.BaseValue = base.Clock.NowString;
                }
                else if (BooleanVariable.IsValueValid(Left) && !(variableBase is NumberVariable) && !(variableBase is StringVariable))
                {
                    variableBase.BaseValue = BooleanVariable.ParseValue(Left).ToString();
                }
                else
                {
                    variableBase.BaseValue = Left;
                }
                Log.WriteLine(EventType.Operation, this, TargetVariable + " = " + variableBase.BaseValue);
            }
            else
            {
                object obj;
                if (LeftIsVariable)
                {
                    string left = Left;
                    if (left.StartsWith("{") && left.EndsWith("}"))
                    {
                        left = left.Substring(1, left.Length - 2);
                    }
                    obj = variables.First((VariableBase v) => v.Name == left).BaseValue;
                }
                else
                {
                    obj = Left;
                }
                object obj2;
                if (RightIsVariable)
                {
                    string right = Right;
                    if (right.StartsWith("{") && right.EndsWith("}"))
                    {
                        right = right.Substring(1, right.Length - 2);
                    }
                    obj2 = variables.First((VariableBase v) => v.Name == right).BaseValue;
                }
                else
                {
                    obj2 = Right;
                }
                Log.WriteLine(EventType.Operation, this, TargetVariable + " = " + obj?.ToString() + " " + Operation.ToString() + " " + obj2);
                variableBase.Operate(obj, Operation, obj2);
            }
            string errorMessage = string.Empty;
            if (VerifyVariablesAreStillValid(out errorMessage))
            {
                return;
            }
            throw new InvalidOperationException(errorMessage);
        }

        private bool VerifyVariablesAreStillValid(out string errorMessage)
        {
            VariableBase variableBase = ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == TargetVariable);
            string errorReason = string.Empty;
            if (!variableBase.IsValueValid(variableBase.BaseValue, ProgramManager.CurrentProgram, out errorReason))
            {
                errorMessage = "Set Variable has changed the variable " + TargetVariable + " to an invalid value: " + variableBase.BaseValue + " Error message: " + errorReason;
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }

        public override void SimulateExecution()
        {
            Execute();
        }

        public override Command CreateNewInstance()
        {
            return new SetVariableCommand();
        }

        public override string ToString()
        {
            if (JavaScript)
            {
                return TargetVariable + " = " + JavaScriptText;
            }
            if (IsUnaryOperation)
            {
                return TargetVariable + " = " + Left;
            }
            return TargetVariable + " = " + Left + " " + EnumHelper.GetDescription(Operation) + " " + Right;
        }

        public override void RenameVariableReferences(string oldName, string newName)
        {
            if (TargetVariable != null)
            {
                TargetVariable = TargetVariable.Replace(oldName, newName);
                if (LeftIsVariable)
                {
                    Left = Left.Replace(oldName, newName);
                }
                if (RightIsVariable)
                {
                    Right = Right.Replace(oldName, newName);
                }
            }
            if (Model != null)
            {
                Model.UpdateTargetVariable(TargetVariable);
            }
        }

        public override bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            string text = (LeftIsVariable ? ("{" + Left + "}") : Left);
            string text2 = (RightIsVariable ? ("{" + Right + "}") : Right);
            string errorReason = string.Empty;
            if (base.IsDisabled)
            {
                return true;
            }
            bool result = true;
            if (JavaScript)
            {
                try
                {
                    Dictionary<string, object> dictionary = ((IEnumerable<VariableBase>)program.Variables).ToDictionary((Func<VariableBase, string>)((VariableBase v) => v.Name), (Func<VariableBase, object>)((VariableBase v) => v.BaseValue));
                    dictionary.Add("ProgramManager", ProgramManager);
                    ScriptEngine.ExecuteFunction(JavaScriptText, dictionary).ToString();
                    return result;
                }
                catch (Exception)
                {
                    errorReason = LanguageManager.Instance.GetLangValue("Expression is not a valid function. Please use valid JavaScript.");
                    errors.Add(new ValidationError(errorReason, this));
                    return false;
                }
            }
            bool flag = false;
            VariableBase variableBase = program.Variables.FirstOrDefault((VariableBase v) => v.Name == TargetVariable);
            if (variableBase == null)
            {
                if (string.IsNullOrEmpty(TargetVariable))
                {
                    errors.Add(new ValidationError(LanguageManager.Instance.GetLangValue("Set Variable needs a variable to set."), this));
                }
                else
                {
                    errors.Add(new ValidationError(TargetVariable + LanguageManager.Instance.GetLangValue("is not a variable."), this));
                }
                return false;
            }
            if (variableBase is StringVariable)
            {
                flag = true;
            }
            if (string.IsNullOrEmpty(Left))
            {
                Left = string.Empty;
            }
            if (string.IsNullOrEmpty(Left) && !flag)
            {
                result = false;
                errors.Add(new ValidationError("Set Variable needs a value or variable to set to.", this));
            }
            else if (LeftIsVariable && !program.Variables.Any((VariableBase v) => v.Name == Left))
            {
                result = false;
                errors.Add(new ValidationError(Left + " is not a variable.", this));
            }
            if (!variableBase.IsValueValid(text, program, out errorReason))
            {
                errors.Add(new ValidationError(errorReason, this));
                result = false;
            }
            if (!IsUnaryOperation)
            {
                if (variableBase is NumberVariable && !variableBase.IsValueValid(text2, program, out errorReason))
                {
                    result = false;
                    errors.Add(new ValidationError(errorReason, this));
                }
                if (string.IsNullOrEmpty(Right))
                {
                    result = false;
                    errors.Add(new ValidationError("Perform Operation is checked, but a second value or variable has not been chosen.", this));
                }
                if (!string.IsNullOrEmpty(Right) && RightIsVariable && !program.Variables.Any((VariableBase v) => v.Name == Right))
                {
                    result = false;
                    errors.Add(new ValidationError("The second value or variable was originally entered with brackets but is not a valid variable. Re-enter without brackets if this is supposed to be a value.", this));
                }
            }
            bool flag2 = false;
            if (Operation == Operator.AddSeconds || Operation == Operator.AddMinutes || Operation == Operator.AddHours)
            {
                flag2 = true;
            }
            if (flag2)
            {
                if (!LeftIsVariable && Left != StringVariable.DateTimeIdentifier && Left != "%datetime%" && !base.Clock.TryParse(text, out var _))
                {
                    result = false;
                    errors.Add(new ValidationError("Date/Time not found: To add seconds, minutes, or hours, a parsable Date/Time must be used, and a number must be added.", this));
                }
                if (!RightIsVariable && !double.TryParse(text2, out var _))
                {
                    result = false;
                    errors.Add(new ValidationError("Number not found: To add seconds, minutes, or hours, a parsable Date/Time must be used, and a number must be added.", this));
                }
            }
            return result;
        }
    }
}
