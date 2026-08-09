using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.ViewModels;

namespace BioFoundry.ApplicationManager.Engine
{
    [Serializable]
    [Export(typeof(WorkFlow))]
    public class BranchingWorkflow : WorkFlow, ISelectable, IViewable
    {

        private bool _IsSelected;


        [XmlIgnore]
        public bool IsSelected
        {
            get
            {
                return _IsSelected;
            }
            set
            {
                if (_IsSelected != value)
                {
                    _IsSelected = value; OnPropertyChanged();
                }
            }
        }

        private SequentialWorkflow _YesBranch;
        [XmlElement]
        public SequentialWorkflow YesBranch
        {
            get
            {
                return _YesBranch;
            }
            set
            {
                if (YesBranch != value)
                {
                    if (_YesBranch != null)
                    {
                        _YesBranch.Changed -= YesBranchPrivate_Changed;
                    }
                    _YesBranch = value;
                    _YesBranch.Changed += YesBranchPrivate_Changed;
                    InitializeYesBranch();
                }
            }
        }
         
        private SequentialWorkflow _NoBranch;
        [XmlElement]
        public SequentialWorkflow NoBranch
        {
            get
            {
                return _NoBranch;
            }
            set
            {
                if (_NoBranch != value)
                {
                    if (_NoBranch != null)
                    {
                        _NoBranch.Changed -= NoBranchPrivate_Changed;
                    }
                    _NoBranch = value;
                    _NoBranch.Changed += NoBranchPrivate_Changed;
                    InitializeNoBranch();
                }
            }
        }

        [XmlElement]
        private VariableEvaluation _Evaluation;
        public VariableEvaluation Evaluation
        {
            get
            {
                return _Evaluation;
            }
            set
            {
                _Evaluation = value;
                InitializeEvaluation();
            }
        }

        [XmlIgnore]
        public bool HasEvaluated { get; set; }

        public BranchingWorkflow()
            : this(ignoreChange: false)
        {
        }

        public BranchingWorkflow(bool ignoreChange = false)
            : base(ignoreChange)
        {
            ImageLocation = "/BioFoundry.ApplicationManager;component/Images/QuestionYellow.png";
            Name = "Conditional Branch";
            PaletteIndex = 4.0;
            base.Info = "If this command's evaluation returns a \"Yes\", the right branch is executed. If the evaluation returns a \"No\", the left branch is executed.";
            YesBranch = new SequentialWorkflow();
            YesBranch.Parent = this;
            NoBranch = new SequentialWorkflow();
            NoBranch.Parent = this;
            Evaluation = new VariableEvaluation();
            if (!ignoreChange)
            {
                Evaluation.PropertyChanged += delegate
                {
                    OnPropertyChanged("Description");
                };
            }
        }

        public override void OnLoaded()
        {
            base.OnLoaded();
            Evaluation.Loaded = true;
        }

        public override bool Operate(WorkFlowEngine engine)
        {
            if (!IsDisabled && YesBranch.IsDisabled)
            {
                YesBranch.IsDisabled = false;
            }
            if (!IsDisabled && NoBranch.IsDisabled)
            {
                NoBranch.IsDisabled = false;
            }
            if (!HasEvaluated)
            {
                HasEvaluated = true;
                if (!base.SkipLogging)
                {
                    Log.WriteLine(EventType.Operation, this, Name + " - Executing Conditional Branch. Evaluating expression: " + Evaluation.ToString() + ".");
                }
                if (Evaluation != null && Evaluation.Evaluate(engine.Parameters))
                {
                    if (!base.SkipLogging)
                    {
                        Log.WriteLine(EventType.Operation, this, Name + " - Condition Branch evaluated to true, proceeding to execute contents of \"yes\" branch.");
                    }
                    YesBranch.Initialize();
                    engine.Push(YesBranch);
                }
                else
                {
                    if (!base.SkipLogging)
                    {
                        Log.WriteLine(EventType.Operation, this, Name + " - Condition Branch evaluated to false, proceeding to execute contents of \"no\" branch.");
                    }
                    NoBranch.Initialize();
                    engine.Push(NoBranch);
                }
                return true;
            }
            Initialize();
            return false;
        }

        public override bool StepBack(WorkFlowEngine engine)
        {
            HasEvaluated = false;
            Initialize();
            return false;
        }

        private void YesBranchPrivate_Changed(object sender, EventArgs e)
        {
            OnChanged();
        }

        private void NoBranchPrivate_Changed(object sender, EventArgs e)
        {
            OnChanged();
        }

        private void InitializeYesBranch()
        {
            YesBranch.Parent = this;
            OnPropertyChanged("YesBranch");
            if (!base.IgnoreChanged)
            {
                YesBranch.PropertyChanged += delegate (object s, PropertyChangedEventArgs e)
                {
                    OnPropertyChanged("YesBranch." + e.PropertyName);
                };
            }
        }

        private void InitializeNoBranch()
        {
            NoBranch.Parent = this;
            OnPropertyChanged("NoBranch");
            if (!base.IgnoreChanged)
            {
                YesBranch.PropertyChanged += delegate (object s, PropertyChangedEventArgs e)
                {
                    OnPropertyChanged("NoBranch." + e.PropertyName);
                };
            }
        }

        private void InitializeEvaluation()
        {
            OnPropertyChanged("Evaluation");
            if (!base.IgnoreChanged)
            {
                Evaluation.PropertyChanged += delegate (object s, PropertyChangedEventArgs e)
                {
                    OnPropertyChanged("Evaluation." + e.PropertyName);
                };
                Evaluation.PropertyChanged -= delegate
                {
                    OnPropertyChanged("Description");
                };
                Evaluation.PropertyChanged += delegate
                {
                    OnPropertyChanged("Description");
                };
            }
        }

        public override void Initialize()
        {
            HasEvaluated = false;
            base.Initialize();
            YesBranch.Initialize();
            NoBranch.Initialize();
        }

        public override WorkFlow Create()
        {
            return new BranchingWorkflow();
        }

        public override void Remove(WorkFlow child)
        {
            if (YesBranch.Sequence.Contains(child))
            {
                YesBranch.Sequence.Remove(child);
            }
            if (NoBranch.Sequence.Contains(child))
            {
                NoBranch.Sequence.Remove(child);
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
                EvaluationParametersView propertiesView = new EvaluationParametersView
                {
                    DataContext = new VariableEvaluationParametersViewModel(Evaluation)
                };
                AdvancedCommandPropertiesView advancedPropertiesView = new AdvancedCommandPropertiesView
                {
                    DataContext = this
                };
                return new WorkFlowPropertiesTabControlView(propertiesView, advancedPropertiesView, null, this);
            }
            return null;
        }

        public override IEnumerable<WorkFlow> GetChildren()
        {
            yield return YesBranch;
            yield return NoBranch;
        }

        public override void RenameVariableReferences(string oldName, string newName)
        {
            base.RenameVariableReferences(oldName, newName);
            Evaluation.RenameVariableReferences(oldName, newName);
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
            return Evaluation.IsValid(program, errors) & YesBranch.IsValid(program, errors) & NoBranch.IsValid(program, errors);
        }

        public override string ToString()
        {
            return "Branch if" + Environment.NewLine + Evaluation.ToString();
        }

        public override bool ContainsText(string text)
        {
            if (!base.ContainsText(text) && !Evaluation.Left.ContainsAnyCase(text))
            {
                return Evaluation.Right.ContainsAnyCase(text);
            }
            return true;
        }
    }
}
