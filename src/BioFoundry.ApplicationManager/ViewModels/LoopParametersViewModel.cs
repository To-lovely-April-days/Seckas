using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.ViewModels
{
    public class LoopParametersViewModel : BindableBase
    {
        private ProgramManager ProgramManager;

        public VariableEvaluationParametersViewModel EvaluationViewModel;

        private bool IsCountLoopPrivate = true;

        private bool IsWhileLoopPrivate;

        private bool IsForeachLoopPrivate;

        private string CounterPrivate;

        private ObservableCollection<TypeOfLoop> LoopTypesPrivate;

        private TypeOfLoop LoopTypePrivate;

        private bool CountDownPrivate;

        private bool CountIsVisiblePrivate;

        private bool CountIsEnabledPrivate;

        private string ForNumberPrivate;

        private VariableBase CounterVariablePrivate;

        private ObservableCollection<VariableBase> NumberVariablesPrivate;

        private ObservableCollection<VariableBase> AllVariablesPrivate;

        private ObservableCollection<VariableBase> TextVariablesPrivate;

        private bool UseCounterPrivate;

        private bool ShowAdvancedPrivate;

        private string StartNumberPrivate;

        private string CountByPrivate;

        public WhileLoopWorkflow WorkFlow { get; set; }

        public bool IsCountLoop
        {
            get
            {
                return IsCountLoopPrivate;
            }
            set
            {
                if (IsCountLoopPrivate != value)
                {
                    IsCountLoopPrivate = value;
                    OnPropertyChanged("IsCountLoop");
                }
            }
        }

        public bool IsWhileLoop
        {
            get
            {
                return IsWhileLoopPrivate;
            }
            set
            {
                if (IsWhileLoopPrivate != value)
                {
                    IsWhileLoopPrivate = value;
                    OnPropertyChanged("IsWhileLoop");
                }
            }
        }

        public bool EvaluateAtEnd
        {
            get
            {
                return WorkFlow.EvaluateAtEnd;
            }
            set
            {
                if (WorkFlow.EvaluateAtEnd != value)
                {
                    WorkFlow.EvaluateAtEnd = value;
                    OnPropertyChanged("EvaluateAtEnd");
                }
            }
        }

        public bool IsForeachLoop
        {
            get
            {
                return IsForeachLoopPrivate;
            }
            set
            {
                if (IsForeachLoopPrivate != value)
                {
                    IsForeachLoopPrivate = value;
                    OnPropertyChanged("IsForeachLoop");
                }
            }
        }

        public string Counter
        {
            get
            {
                return CounterPrivate;
            }
            set
            {
                if (CounterPrivate != value)
                {
                    CounterPrivate = value;
                    WorkFlow.CounterForAdvancedEdit = int.Parse(value);
                    OnPropertyChanged("Counter");
                }
            }
        }

        public ObservableCollection<TypeOfLoop> LoopTypes
        {
            get
            {
                return LoopTypesPrivate;
            }
            set
            {
                if (LoopTypesPrivate != value)
                {
                    LoopTypesPrivate = value;
                    OnPropertyChanged("LoopTypes");
                }
            }
        }

        public TypeOfLoop LoopType
        {
            get
            {
                return LoopTypePrivate;
            }
            set
            {
                if (LoopTypePrivate != value)
                {
                    LoopTypePrivate = value;
                    OnPropertyChanged("LoopType");
                    if (LoopType == TypeOfLoop.Count)
                    {
                        IsCountLoop = true;
                        IsWhileLoop = false;
                        IsForeachLoop = false;
                        WorkFlow.LoopType = TypeOfLoop.Count;
                    }
                    else if (LoopType == TypeOfLoop.While)
                    {
                        IsWhileLoop = true;
                        IsCountLoop = false;
                        IsForeachLoop = false;
                        WorkFlow.LoopType = TypeOfLoop.While;
                    }
                    else if (LoopType == TypeOfLoop.Forever)
                    {
                        IsWhileLoop = false;
                        IsCountLoop = false;
                        IsForeachLoop = false;
                        WorkFlow.LoopType = TypeOfLoop.Forever;
                    }
                    else if (LoopType == TypeOfLoop.For_Each)
                    {
                        IsWhileLoop = false;
                        IsCountLoop = false;
                        IsForeachLoop = true;
                        WorkFlow.LoopType = TypeOfLoop.For_Each;
                    }
                }
            }
        }

        public bool CountDown
        {
            get
            {
                return CountDownPrivate;
            }
            set
            {
                if (CountDownPrivate != value)
                {
                    CountDownPrivate = value;
                    OnPropertyChanged("CountDown");
                    if (WorkFlow != null)
                    {
                        WorkFlow.CountDown = value;
                    }
                }
            }
        }

        public bool CountIsVisible
        {
            get
            {
                return CountIsVisiblePrivate;
            }
            set
            {
                if (CountIsVisiblePrivate != value)
                {
                    CountIsVisiblePrivate = value;
                    OnPropertyChanged("CountIsVisible");
                }
            }
        }

        public bool CountIsEnabled
        {
            get
            {
                return CountIsEnabledPrivate;
            }
            set
            {
                if (CountIsEnabledPrivate != value)
                {
                    CountIsEnabledPrivate = value;
                    OnPropertyChanged("CountIsEnabled");
                }
            }
        }

        public string ItemVariable
        {
            get
            {
                return WorkFlow?.ForeachItemVariable;
            }
            set
            {
                if (WorkFlow?.ForeachItemVariable != value)
                {
                    WorkFlow.ForeachItemVariable = value;
                    OnPropertyChanged("ItemVariable");
                }
            }
        }

        public string ItemsVariable
        {
            get
            {
                return WorkFlow?.ForeachCollectionVariable;
            }
            set
            {
                if (WorkFlow?.ForeachCollectionVariable != value)
                {
                    WorkFlow.ForeachCollectionVariable = value;
                    OnPropertyChanged("ItemsVariable");
                }
            }
        }

        public string Delimiter
        {
            get
            {
                return WorkFlow?.ForeachDelimiter;
            }
            set
            {
                if (WorkFlow?.ForeachDelimiter != value)
                {
                    WorkFlow.ForeachDelimiter = value;
                    OnPropertyChanged("Delimiter");
                }
            }
        }

        public string ForNumber
        {
            get
            {
                return ForNumberPrivate;
            }
            set
            {
                if (ForNumberPrivate != value)
                {
                    ForNumberPrivate = value;
                    OnPropertyChanged("ForNumber");
                    WorkFlow.LoopCount = value;
                }
            }
        }

        public VariableBase CounterVariable
        {
            get
            {
                return CounterVariablePrivate;
            }
            set
            {
                if (CounterVariablePrivate != value)
                {
                    CounterVariablePrivate = value;
                    OnPropertyChanged("CounterVariable");
                    if (value != null)
                    {
                        WorkFlow.CountIndexVariableName = value.Name;
                    }
                    else
                    {
                        WorkFlow.CountIndexVariableName = null;
                    }
                    UseCounter = CounterVariablePrivate != null;
                }
            }
        }

        public ObservableCollection<VariableBase> NumberVariables
        {
            get
            {
                return NumberVariablesPrivate;
            }
            set
            {
                if (NumberVariablesPrivate != value)
                {
                    NumberVariablesPrivate = value;
                    OnPropertyChanged("NumberVariables");
                }
            }
        }

        public ObservableCollection<VariableBase> AllVariables
        {
            get
            {
                return AllVariablesPrivate;
            }
            set
            {
                if (AllVariablesPrivate != value)
                {
                    AllVariablesPrivate = value;
                    OnPropertyChanged("AllVariables");
                }
            }
        }

        public ObservableCollection<VariableBase> TextVariables
        {
            get
            {
                return TextVariablesPrivate;
            }
            set
            {
                if (TextVariablesPrivate != value)
                {
                    TextVariablesPrivate = value;
                    OnPropertyChanged("TextVariables");
                }
            }
        }

        public bool UseCounter
        {
            get
            {
                return UseCounterPrivate;
            }
            set
            {
                if (UseCounterPrivate != value)
                {
                    UseCounterPrivate = value;
                    if (!value)
                    {
                        CounterVariable = null;
                    }
                    OnPropertyChanged("UseCounter");
                }
            }
        }

        public bool ShowAdvanced
        {
            get
            {
                return ShowAdvancedPrivate;
            }
            set
            {
                if (ShowAdvancedPrivate != value)
                {
                    ShowAdvancedPrivate = value;
                    OnPropertyChanged("ShowAdvanced");
                    if (WorkFlow != null)
                    {
                        WorkFlow.ShowAdvanced = value;
                    }
                }
            }
        }

        public string StartNumber
        {
            get
            {
                return StartNumberPrivate;
            }
            set
            {
                if (StartNumberPrivate != value)
                {
                    StartNumberPrivate = value;
                    OnPropertyChanged("StartNumber");
                    if (WorkFlow != null)
                    {
                        WorkFlow.StartNumber = value;
                    }
                }
            }
        }

        public string CountBy
        {
            get
            {
                return CountByPrivate;
            }
            set
            {
                if (CountByPrivate != value)
                {
                    CountByPrivate = value;
                    OnPropertyChanged("CountBy");
                    if (WorkFlow != null)
                    {
                        WorkFlow.CountBy = value;
                    }
                }
            }
        }

        public LoopParametersViewModel(VariableEvaluation evaluation, WhileLoopWorkflow workFlow)
        {
            LoopParametersViewModel loopParametersViewModel = this;
            ShowAdvanced = workFlow.ShowAdvanced;
            StartNumber = workFlow.StartNumber;
            CountBy = workFlow.CountBy;
            CountDown = workFlow.CountDown;
            EvaluationViewModel = new VariableEvaluationParametersViewModel(evaluation);
            EvaluationViewModel.PropertyChanged += delegate
            {
                loopParametersViewModel.OnPropertyChanged("EvaluationViewModel");
            };
            workFlow.PropertyChanged += delegate (object s, PropertyChangedEventArgs e)
            {
                if (e.PropertyName != "Description")
                {
                    loopParametersViewModel.OnPropertyChanged("");
                }
            };
            WorkFlow = workFlow;
            LoopTypes = new ObservableCollection<TypeOfLoop>
            {
                TypeOfLoop.Count,
                TypeOfLoop.While,
                TypeOfLoop.For_Each,
                TypeOfLoop.Forever
            };
            LoopType = TypeOfLoop.Count;
            ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            CountIsVisible = ProgramManager.CurrentProgram.IsRunning;
            CountIsEnabled = ProgramManager.CurrentProgram.IsPaused && ProgramManager.CurrentProgram.UIEnabled;
            ProgramManager.CurrentProgram.PropertyChanged += delegate
            {
                loopParametersViewModel.CountIsVisible = loopParametersViewModel.ProgramManager.CurrentProgram.IsRunning;
                loopParametersViewModel.CountIsEnabled = loopParametersViewModel.ProgramManager.CurrentProgram.IsPaused && loopParametersViewModel.ProgramManager.CurrentProgram.UIEnabled;
            };
            NumberVariables = new ObservableCollection<VariableBase>(ProgramManager.CurrentProgram.NumberVariables.OrderBy((VariableBase v) => v.Name));
            TextVariables = ProgramManager.CurrentProgram.StringVariables;
            AllVariables = ProgramManager.CurrentProgram.Variables;
            ForNumber = workFlow.LoopCount;
            CounterVariable = NumberVariables.FirstOrDefault((VariableBase v) => v.Name == workFlow.CountIndexVariableName);
            UseCounterPrivate = CounterVariable != null;
            LoopType = workFlow.LoopType;
            Counter = WorkFlow.CounterForAdvancedEdit.ToString();
          //  base.ErrorCheckFunctions.Add("Counter", () => (int.TryParse(loopParametersViewModel.CounterPrivate, out var result) && result > 0) ? string.Empty : "Invalid value.  Must be a number > 0.");
        }

        protected  string CheckForError(string propertyName)
        {
            if (propertyName == "ForNumber")
            {
                if (string.IsNullOrEmpty(ForNumber))
                {
                    ForNumber = string.Empty;
                }
                if (ForNumber.StartsWith("{"))
                {
                    if (!ForNumber.EndsWith("}"))
                    {
                        return "Variables must be surrounded by {} brackets.";
                    }
                    string name = ForNumber.Substring(1, ForNumber.Length - 2);
                    if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v is NumberVariable && v.Name == name))
                    {
                        return "A number variable with the name " + name + " could not be found.";
                    }
                }
                else
                {
                    if (!int.TryParse(ForNumber, out var result))
                    {
                        return "The loop count must be a whole number or a variable.  Variable names must be surrounded by {} brackets.";
                    }
                    if (result < 0)
                    {
                        return "Number must be 0 or greater.";
                    }
                }
            }
            if (propertyName == "StartNumber")
            {
                if (string.IsNullOrEmpty(StartNumber))
                {
                    StartNumber = string.Empty;
                }
                int result2;
                if (StartNumber.StartsWith("{"))
                {
                    if (!StartNumber.EndsWith("}"))
                    {
                        return "Variables must be surrounded by {} brackets.";
                    }
                    string name2 = StartNumber.Substring(1, StartNumber.Length - 2);
                    if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v is NumberVariable && v.Name == name2))
                    {
                        return "A number variable with the name " + name2 + " could not be found.";
                    }
                }
                else if (!int.TryParse(StartNumber, out result2))
                {
                    return "The loop start number must be a whole number or a variable.  Variable names must be surrounded by {} brackets.";
                }
            }
            if (propertyName == "CountBy")
            {
                if (string.IsNullOrEmpty(CountBy))
                {
                    CountBy = string.Empty;
                }
                int result3;
                if (CountBy.StartsWith("{"))
                {
                    if (!CountBy.EndsWith("}"))
                    {
                        return "Variables must be surrounded by {} brackets.";
                    }
                    string name3 = CountBy.Substring(1, CountBy.Length - 2);
                    if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v is NumberVariable && v.Name == name3))
                    {
                        return "A number variable with the name " + name3 + " could not be found.";
                    }
                }
                else if (!int.TryParse(CountBy, out result3))
                {
                    return "The number to count by must be a whole number or a variable.  Variable names must be surrounded by {} brackets.";
                }
            }
            return string.Empty;
        }

        protected  void OnPropertyChanged(string propertyName)
        {
            base.RaisePropertyChanged(propertyName);
            if (WorkFlow != null)
            {
                if (propertyName == "EvaluationViewModel")
                {
                    WorkFlow.RefreshDescription();
                }
                Counter = WorkFlow.CounterForAdvancedEdit.ToString();
            }
        }

        public bool IsValid(ObservableCollection<ValidationError> errors)
        {
            bool result = true;
            foreach (string item in new List<string>
            {
                CheckForError("ForNumber"),
                CheckForError("StartNumber"),
                CheckForError("CountBy")
            })
            {
                if (!string.IsNullOrEmpty(item))
                {
                    errors.Add(new ValidationError(item, WorkFlow));
                    result = false;
                }
            }
            return result;
        }
    }
}
