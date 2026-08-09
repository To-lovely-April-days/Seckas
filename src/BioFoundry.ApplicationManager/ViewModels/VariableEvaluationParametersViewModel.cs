using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.ViewModels
{
    public class VariableEvaluationParametersViewModel : BindableBase
    {
        private VariableBase LeftVariablePrivate;

        private Evaluator ComparisonPrivate;

        private string RightValuePrivate;

        private VariableEvaluation Evaluation;

        private ProgramManager ProgramManager;

        public ObservableCollection<VariableBase> Variables => VariableBase.GetVarsSortedByTypeAndName();

        public VariableBase LeftVariable
        {
            get
            {
                return LeftVariablePrivate;
            }
            set
            {
                if (LeftVariablePrivate == value)
                {
                    return;
                }
                Evaluator comparison = Comparison;
                if (value != null)
                {
                    Evaluation.Left = value.Name;
                }
                Evaluation.LeftType = Identifier.Variable;
                LeftVariablePrivate = value;
                if (value != null)
                {
                    if (value.ValidOperators.Contains(comparison))
                    {
                        Comparison = comparison;
                    }
                    else
                    {
                        Comparison = value.ValidOperators.FirstOrDefault();
                    }
                }
                RaisePropertyChanged("LeftVariable");
            }
        }

        public Evaluator Comparison
        {
            get
            {
                return ComparisonPrivate;
            }
            set
            {
                if (ComparisonPrivate != value)
                {
                    ComparisonPrivate = value;
                    Evaluation.Evaluator = value;
                    RaisePropertyChanged("Comparison");
                }
            }
        }

        public string RightValue
        {
            get
            {
                return RightValuePrivate;
            }
            set
            {
                if (RightValuePrivate != value)
                {
                    RightValuePrivate = value;
                    if (value != null && value.StartsWith("{") && value.EndsWith("}"))
                    {
                        Evaluation.RightType = Identifier.Variable;
                        Evaluation.Right = value.Substring(1, value.Length - 2);
                    }
                    else
                    {
                        Evaluation.RightType = Identifier.Value;
                        Evaluation.Right = value;
                    }
                    RaisePropertyChanged("RightValue");
                }
            }
        }

        public VariableEvaluationParametersViewModel(VariableEvaluation evaluation)
        {
            ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            Evaluation = evaluation;
            ComparisonPrivate = evaluation.Evaluator;
            SetLeftValue();
            evaluation.Loaded = true;
        }

        private void SetLeftValue()
        {
            if (!string.IsNullOrEmpty(Evaluation.Left))
            {
                LeftVariable = Variables.FirstOrDefault((VariableBase v) => v.Name == Evaluation.Left);
            }
            if (LeftVariable == null)
            {
                LeftVariable = Variables.FirstOrDefault();
            }
            if (Evaluation.RightType == Identifier.Variable)
            {
                if (!string.IsNullOrEmpty(Evaluation.Right))
                {
                    RightValuePrivate = "{" + Evaluation.Right + "}";
                }
                else
                {
                    RightValuePrivate = string.Empty;
                }
            }
            else
            {
                RightValuePrivate = Evaluation.Right;
            }
        }
    }
}
