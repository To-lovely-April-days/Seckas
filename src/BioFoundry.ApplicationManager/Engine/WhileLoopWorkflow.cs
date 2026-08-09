using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Engine
{
    [Serializable]
    [Export(typeof(WorkFlow))]
    public class WhileLoopWorkflow : WorkFlow, ISelectable, IViewable, IWorkFlowLoop
    {
        private string CountIndexVariableNamePrivate; 
        private string LoopCountPrivate = "5"; 
        private int CounterPrivate; 
        private bool EvaluateAtEndPrivate; 
        private TypeOfLoop LoopTypePrivate; 
        private bool CountDownPrivate; 
        private SequentialWorkflow SequencePrivate; 
        private bool IsSelectedPrivate; 
        private bool DoEvaluation; 
        private bool ShowAdvancedPrivate; 
        private string StartNumberPrivate = "0"; 
        private string CountByPrivate = "1"; 
        private string ForeachCollectionVariablePrivate; 
        private string ForeachItemVariablePrivate; 
        private string ForeachDelimiterPrivate = ",";

        [XmlAttribute]
        public string CountIndexVariableName
        {
            get
            {
                return CountIndexVariableNamePrivate;
            }
            set
            {
                if (CountIndexVariableNamePrivate != value)
                {
                    LogChange("Count Index Variable", CountIndexVariableNamePrivate, value);
                    CountIndexVariableNamePrivate = value;
                    OnPropertyChanged("CountIndexVariableName");
                    OnPropertyChanged("Description");
                }
            }
        }

        [XmlAttribute]
        public string LoopCount
        {
            get
            {
                return LoopCountPrivate;
            }
            set
            {
                if (LoopCountPrivate != value)
                {
                    LogChange("Loop Count", LoopCountPrivate, value);
                    LoopCountPrivate = value;
                    OnPropertyChanged("LoopCount");
                    OnPropertyChanged("Description");
                }
            }
        }

        [XmlIgnore]
        public int Counter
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
                    OnPropertyChanged("Counter");
                    OnPropertyChanged("CounterForAdvancedEdit");
                }
            }
        }

        [XmlIgnore]
        public int CounterForAdvancedEdit
        {
            get
            {
                return Counter;
            }
            set
            {
                Counter = value;
            }
        }

        [XmlAttribute]
        public bool EvaluateAtEnd
        {
            get
            {
                return EvaluateAtEndPrivate;
            }
            set
            {
                if (EvaluateAtEndPrivate != value)
                {
                    LogChange("Evaluate At End", EvaluateAtEndPrivate, value);
                    EvaluateAtEndPrivate = value;
                    OnPropertyChanged("EvaluateAtEnd");
                    RefreshDescription();
                }
            }
        }

        [XmlAttribute]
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
                    LogChange("Loop Type", LoopTypePrivate, value);
                    LoopTypePrivate = value;
                    OnPropertyChanged("LoopType");
                    if (LoopType == TypeOfLoop.Count)
                    {
                        base.Info = "This loop will occur for the number of times given in the \"Count\" textbox, unless an End Loop command is used.";
                    }
                    else if (LoopType == TypeOfLoop.While)
                    {
                        base.Info = "This loop will occur while its evaluation returns a \"Yes\", or until an End Loop command is used.";
                    }
                    else if (LoopType == TypeOfLoop.Forever)
                    {
                        base.Info = "This loop will continue forever, or until an End Loop command is executed.";
                    }
                    else if (LoopType == TypeOfLoop.For_Each)
                    {
                        base.Info = "This loop will itterate over every item in sequence. Items are parsed from a string based on the specified delimiter.";
                    }
                    else
                    {
                        base.Info = string.Empty;
                    }
                    OnPropertyChanged("Description");
                }
            }
        }

        [XmlAttribute]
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
                    LogChange("Count Down", CountDownPrivate, value);
                    CountDownPrivate = value;
                    OnPropertyChanged("CountDown");
                }
            }
        }

        [XmlElement]
        public SequentialWorkflow Sequence
        {
            get
            {
                return SequencePrivate;
            }
            set
            {
                SequencePrivate = value;
                InitializeSequence();
            }
        }

        [XmlElement]
        public VariableEvaluation Evaluation { get; set; }

        [XmlIgnore]
        public bool IsSelected
        {
            get
            {
                return IsSelectedPrivate;
            }
            set
            {
                if (IsSelectedPrivate != value)
                {
                    IsSelectedPrivate = value;
                    OnPropertyChanged("IsSelected");
                }
            }
        }

        [XmlAttribute]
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
                }
            }
        }

        [XmlAttribute]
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
                    LogChange("Start Number", StartNumberPrivate, value);
                    StartNumberPrivate = value;
                    OnPropertyChanged("StartNumber");
                }
            }
        }

        [XmlAttribute]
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
                    LogChange("Count By", CountByPrivate, value);
                    CountByPrivate = value;
                    OnPropertyChanged("CountBy");
                }
            }
        }

        [XmlAttribute]
        public string ForeachCollectionVariable
        {
            get
            {
                return ForeachCollectionVariablePrivate;
            }
            set
            {
                if (ForeachCollectionVariablePrivate != value)
                {
                    LogChange("Foreach Collection Variable", ForeachCollectionVariablePrivate, value);
                    ForeachCollectionVariablePrivate = value;
                    OnPropertyChanged("ForeachCollectionVariable");
                }
            }
        }

        [XmlAttribute]
        public string ForeachItemVariable
        {
            get
            {
                return ForeachItemVariablePrivate;
            }
            set
            {
                if (ForeachItemVariablePrivate != value)
                {
                    LogChange("Foreach Item Variable", ForeachItemVariablePrivate, value);
                    ForeachItemVariablePrivate = value;
                    OnPropertyChanged("ForeachItemVariable");
                }
            }
        }

        [XmlAttribute]
        public string ForeachDelimiter
        {
            get
            {
                return ForeachDelimiterPrivate;
            }
            set
            {
                if (ForeachDelimiterPrivate != value)
                {
                    LogChange("Foreach Delimiter", ForeachDelimiterPrivate, value);
                    ForeachDelimiterPrivate = value;
                    OnPropertyChanged("ForeachDelimiter");
                }
            }
        }

        public WhileLoopWorkflow()
        {
            ImageLocation = "/BioFoundry.ApplicationManager;component/Images/loop64.png";
            Name = "Loop";
            PaletteIndex = 5.0;
            Sequence = new SequentialWorkflow();
            Sequence.Parent = this;
            Evaluation = new VariableEvaluation();
            Evaluation.PropertyChanged += delegate
            {
                OnPropertyChanged("Description");
            };
            Counter = int.MinValue;
        }

        private void InitializeSequence()
        {
            DoEvaluation = false;
            OnPropertyChanged("Sequence");
            Sequence.Changed += delegate
            {
                OnChanged();
            };
            Sequence.Parent = this;
        }

        public override bool Operate(WorkFlowEngine engine)
        {
            switch (LoopType)
            {
                case TypeOfLoop.Count:
                    {
                        if (!int.TryParse(Variable.ReplaceVariablesInText(LoopCount, engine.Parameters.Variables), out var result))
                        {
                            throw new InvalidOperationException("The Count Loop requires a valid integer (non decimal) number for the loop count, or a valid number variable.");
                        }
                        int result2 = 0;
                        int result3 = 1;
                        if (ShowAdvanced)
                        {
                            if (!int.TryParse(Variable.ReplaceVariablesInText(StartNumber, engine.Parameters.Variables), out result2))
                            {
                                throw new InvalidOperationException("The Count Loop requires a valid integer (non decimal) number for the start number, or a valid number variable.");
                            }
                            if (!int.TryParse(Variable.ReplaceVariablesInText(CountBy, engine.Parameters.Variables), out result3))
                            {
                                throw new InvalidOperationException("The Count Loop requires a valid integer (non decimal) number for the number to count by, or a valid number variable.");
                            }
                        }
                        result2 = (ShowAdvanced ? (result2 - result3) : (CountDown ? (result + 1) : 0));
                        if (!ShowAdvanced)
                        {
                            result3 = (!CountDown) ? 1 : (-1);
                        }
                        if (Counter == int.MinValue)
                        {
                            Counter = result2;
                        }
                        if (Counter != result2 + result3 * result)
                        {
                            if (!base.SkipLogging)
                            {
                                Log.LogWorkflow(Name, base.Guid, "Executing Count Loop: Times to loop= " + LoopCount + ";Counter=" + (Counter + result3) + ";Assigning counter to variable=" + ((!string.IsNullOrEmpty(CountIndexVariableName)) ? CountIndexVariableName : "None"));
                            }
                            Sequence.Initialize();
                            engine.Push(Sequence);
                            if (!string.IsNullOrEmpty(CountIndexVariableName))
                            {
                                VariableBase variableBase2 = engine.Parameters.Variables.FirstOrDefault((VariableBase v) => v.Name == CountIndexVariableName);
                                if (variableBase2 == null)
                                {
                                    throw new InvalidOperationException("Index variable " + CountIndexVariableName + " not found.");
                                }
                                variableBase2.BaseValue = (Counter + result3).ToString();
                            }
                            Counter += result3;
                            return true;
                        }
                        Log.LogWorkflow(Name, base.Guid, "Completed Count Loop");
                        return false;
                    }
                case TypeOfLoop.While:
                    {
                        bool flag = true;
                        bool flag2 = Counter == int.MinValue;
                        Counter = 0;
                        if (Evaluation.Left.Contains(".Status") && Evaluation.Right.Contains("Busy") && Sequence.Sequence.Count == 1)
                        {
                            flag = false;
                        }
                        if (EvaluateAtEnd)
                        {
                            if (DoEvaluation)
                            {
                                _ = string.Empty;
                                bool flag3 = Evaluation == null || Evaluation.Evaluate(engine.Parameters);
                                if (flag)
                                {
                                    Log.LogWorkflow(Name, base.Guid, "Evaluating While Loop expression: " + Evaluation.ToString() + " Result = " + flag3);
                                }
                                else if (flag2)
                                {
                                    Log.LogWorkflow(Name, base.Guid, "Looping While: " + Evaluation.ToString() + " Result = " + flag3 + (flag3 ? " - exiting loop" : string.Empty));
                                }
                                DoEvaluation = false;
                                return flag3;
                            }
                            DoEvaluation = true;
                            if (flag && !base.SkipLogging)
                            {
                                Log.LogWorkflow(Name, base.Guid, "Executing While Loop. Evaluation will take place at end of loop.");
                            }
                            Sequence.Initialize();
                            engine.Push(Sequence);
                            return true;
                        }
                        bool flag4 = Evaluation == null || Evaluation.Evaluate(engine.Parameters);
                        if (flag && !base.SkipLogging)
                        {
                            Log.LogWorkflow(Name, base.Guid, "Executing While Loop. Evaluating expression: " + Evaluation.ToString() + " Result = " + flag4 + (flag4 ? " - continuing execution of loop content." : "exiting loop"));
                        }
                        else if (flag2 && !base.SkipLogging)
                        {
                            Log.LogWorkflow(Name, base.Guid, "Looping While: " + Evaluation.ToString() + " Result = " + flag4 + (flag4 ? " - continuing execution of loop content." : "exiting loop"));
                        }
                        if (flag4)
                        {
                            Sequence.Initialize();
                            engine.Push(Sequence);
                        }
                        return flag4;
                    }
                case TypeOfLoop.Forever:
                    if (!base.SkipLogging)
                    {
                        Log.LogWorkflow(Name, base.Guid, "Forever Loop");
                    }
                    Sequence.Initialize();
                    engine.Push(Sequence);
                    return true;
                case TypeOfLoop.For_Each:
                    {
                        string text = Variable.ReplaceVariablesInText(ForeachCollectionVariable, engine.Parameters.Variables);
                        string text2 = Variable.ReplaceVariablesInText(ForeachDelimiter, engine.Parameters.Variables);
                        switch (text2.ToLower())
                        {
                            case "[cr][nl]":
                            case "[crnl]":
                            case "crnl":
                            case "newline":
                            case "\\r\\n":
                                text2 = Environment.NewLine;
                                break;
                            case "[cr]":
                            case "cr":
                            case "\\r":
                                text2 = "\r";
                                break;
                            case "tab":
                            case "[tab]":
                            case "\\t":
                                text2 = "\t";
                                break;
                        }
                        string[] array = text.Split(new string[1] { text2 }, StringSplitOptions.None);
                        int num = array.Length;
                        int num2 = 0;
                        int num3 = 1;
                        if (Counter == int.MinValue)
                        {
                            Counter = num2;
                        }
                        if (Counter != num2 + num3 * num)
                        {
                            if (array.Length < Counter + 1)
                            {
                                throw new InvalidOperationException("Foreach loop variable contains less than " + (Counter + 1) + " elements.");
                            }
                            if (!base.SkipLogging)
                            {
                                Log.LogWorkflow(Name, base.Guid, "Executing For Each Loop: Count = " + num + "; Counter=" + (Counter + num3) + "; Value=" + array[Counter]);
                            }
                            Sequence.Initialize();
                            engine.Push(Sequence);
                            VariableBase variableBase = engine.Parameters.Variables.FirstOrDefault((VariableBase v) => v.InsertionName == ForeachItemVariable || v.Name == ForeachItemVariable);
                            if (variableBase != null)
                            {
                                variableBase.BaseValue = array[Counter].Trim();
                                Counter += num3;
                                return true;
                            }
                            throw new InvalidOperationException("Foreach Item Variable " + ForeachItemVariable + " not found.");
                        }
                        if (!base.SkipLogging)
                        {
                            Log.LogWorkflow(Name, base.Guid, "Completed For Each Loop");
                        }
                        return false;
                    }
                default:
                    throw new NotImplementedException("A type of loop has been requested that is not provided for.");
            }
        }

        public override bool StepBack(WorkFlowEngine engine)
        {
            switch (LoopType)
            {
                case TypeOfLoop.Count:
                    Counter = int.MinValue;
                    return false;
                case TypeOfLoop.While:
                    DoEvaluation = false;
                    return false;
                case TypeOfLoop.Forever:
                    return false;
                case TypeOfLoop.For_Each:
                    Counter = int.MinValue;
                    return false;
                default:
                    throw new NotImplementedException("A type of loop has been requested that is not provided for.");
            }
        }

        public override void OnLoaded()
        {
            base.OnLoaded();
        }

        public override WorkFlow Create()
        {
            return new WhileLoopWorkflow();
        }

        public override void Remove(WorkFlow child)
        {
            if (Sequence.Sequence.Contains(child))
            {
                Sequence.Sequence.Remove(child);
            }
        }

        public override void RenameVariableReferences(string oldName, string newName)
        {
            base.RenameVariableReferences(oldName, newName);
            if (!string.IsNullOrEmpty(CountIndexVariableName))
            {
                CountIndexVariableName = CountIndexVariableName.Replace(oldName, newName);
            }
            Evaluation.RenameVariableReferences(oldName, newName);
            if (!string.IsNullOrEmpty(LoopCount))
            {
                LoopCount = LoopCount.Replace("{" + oldName + "}", "{" + newName + "}");
            }
        }

        public object GetView(ViewContext context)
        {
            if (context == ViewContext.Properties)
            {
                if (Evaluation == null)
                {
                    Evaluation = new VariableEvaluation();
                }
                LoopParametersView loopParametersView = new LoopParametersView();
                LoopParametersViewModel loopParametersViewModel2 = (LoopParametersViewModel)(loopParametersView.DataContext = new LoopParametersViewModel(Evaluation, this));
                loopParametersView.SetChildBinding(loopParametersViewModel2.EvaluationViewModel);
                AdvancedCommandPropertiesView advancedPropertiesView = new AdvancedCommandPropertiesView
                {
                    DataContext = this
                };
                return new WorkFlowPropertiesTabControlView(loopParametersView, advancedPropertiesView, null, this);
            }
            return null;
        }

        public override bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            if (IsDisabled)
            {
                return true;
            }
            if (Evaluation == null)
            {
                Evaluation = new VariableEvaluation();
            }
            Evaluation.ErrorSource = this;
            LoopParametersViewModel loopParametersViewModel = new LoopParametersViewModel(Evaluation, this);
            if (LoopType == TypeOfLoop.Count && loopParametersViewModel != null)
            {
                return loopParametersViewModel.IsValid(errors) & Sequence.IsValid(program, errors);
            }
            if (LoopType == TypeOfLoop.While)
            {
                return Evaluation.IsValid(program, errors) & Sequence.IsValid(program, errors);
            }
            return Sequence.IsValid(program, errors);
        }

        public override IEnumerable<WorkFlow> GetChildren()
        {
            return Sequence.Sequence;
        }

        public override string ToString()
        {
            if (Evaluation == null)
            {
                return "Loop";
            }
            switch (LoopType)
            {
                case TypeOfLoop.Count:
                    {
                        string text = "Loop " + LoopCount + " Times";
                        if (LoopCount == "1")
                        {
                            text = "Loop 1 Time";
                        }
                        if (!string.IsNullOrEmpty(CountIndexVariableName))
                        {
                            text = text + ", Index = " + CountIndexVariableName;
                        }
                        return text;
                    }
                case TypeOfLoop.While:
                    if (EvaluateAtEnd)
                    {
                        return "Loop while " + Evaluation.ToString() + " at end";
                    }
                    return "Loop while " + Evaluation.ToString();
                case TypeOfLoop.Forever:
                    return "Loop Forever";
                case TypeOfLoop.For_Each:
                    return "Foreach (" + ForeachItemVariable + " in " + ForeachCollectionVariable + ")";
                default:
                    throw new ArgumentException("Invalid Loop Type");
            }
        }

        public void RefreshDescription()
        {
            OnPropertyChanged("Description");
        }

        public override void Initialize()
        {
            base.Initialize();
            Sequence.Initialize();
            Counter = int.MinValue;
            DoEvaluation = false;
        }

        public override bool ContainsText(string text)
        {
            if (!base.ContainsText(text) && !ForeachCollectionVariable.ContainsAnyCase(text) && !ForeachItemVariable.ContainsAnyCase(text) && !ForeachDelimiter.ContainsAnyCase(text) && !LoopCount.ContainsAnyCase(text) && !CountIndexVariableName.ContainsAnyCase(text) && !Evaluation.Left.ContainsAnyCase(text))
            {
                return Evaluation.Right.ContainsAnyCase(text);
            }
            return true;
        }
    }
}
