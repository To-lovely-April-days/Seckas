using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.ViewModels
{
    public class SetVariableParametersViewModel : BindableBase
    {
        private VariableBase TargetVariablePrivate;

        private string LeftValuePrivate;

        private string RightValuePrivate;

        private bool IsOperationPrivate;

        private Operator OperatorPrivate;

        private SetVariableCommand Command;

        private ProgramManager ProgramManager;

        public ObservableCollection<VariableBase> TargetVariables { get; private set; }

        public ObservableCollection<VariableBase> Variables => VariableBase.GetVarsSortedByTypeAndName();

        public ObservableCollection<string> RightVariables
        {
            get
            {
                if (ProgramManager == null)
                {
                    ProgramManager = BootStrapper.GetInstance<ProgramManager>();
                }
                if (TargetVariable == null)
                {
                    return null;
                }
                SortableObservableCollection<string> sortableObservableCollection = new SortableObservableCollection<string>(from v in ProgramManager.CurrentProgram.Variables
                                                                                                                             where TargetVariable.Type == VariableType.String || v.Type == TargetVariable.Type
                                                                                                                             select v.InsertionName);
                sortableObservableCollection.Sort((string i) => i);
                return new ObservableCollection<string>(sortableObservableCollection.Where((string v) => ProgramManager.CurrentProgram.StringVariableInsertionNames.Contains(v)).Union(sortableObservableCollection.Where((string v) => ProgramManager.CurrentProgram.NumberVariableInsertionNames.Contains(v)).Union(sortableObservableCollection.Where((string v) => ProgramManager.CurrentProgram.BooleanVariableInsertionNames.Contains(v)))));
            }
        }

        public VariableBase TargetVariable
        {
            get
            {
                return TargetVariablePrivate;
            }
            set
            {
                if (TargetVariablePrivate == value)
                {
                    return;
                }
                string leftValue = LeftValue;
                SetProperty(ref TargetVariablePrivate, value);
                RaisePropertyChanged("RightVariables");
                RaisePropertyChanged("BooleanVariableVisibility");
                LeftValue = leftValue;
                if (value != null)
                {
                    if (string.IsNullOrEmpty(LeftValue))
                    {
                        LeftValue = string.Empty;
                    }
                    Command.TargetVariable = value.Name;
                }
                else
                {
                    Command.TargetVariable = string.Empty;
                }
            }
        }

        public bool JavaScript
        {
            get
            {
                return Command.JavaScript;
            }
            set
            {
                if (Command.JavaScript != value)
                {
                    Command.JavaScript = value;
                    RaisePropertyChanged("JavaScript");
                }
            }
        }

        public string JavaScriptText
        {
            get
            {
                return Command.JavaScriptText;
            }
            set
            {
                if (Command.JavaScriptText != value)
                {
                    Command.JavaScriptText = value;
                    RaisePropertyChanged("JavaScriptText");
                }
            }
        }

        public string LeftValue
        {
            get
            {
                return LeftValuePrivate;
            }
            set
            {
                if (LeftValuePrivate != value && value != null)
                {
                    SetProperty(ref LeftValuePrivate, value);
                    Command.LeftIsVariable = LeftValue.StartsWith("{") && LeftValue.EndsWith("}") && LeftValue.Count((char c) => c == '{') == 1;
                    if (Command.LeftIsVariable)
                    {
                        Command.Left = LeftValue.Substring(1, LeftValue.Length - 2);
                    }
                    else
                    {
                        Command.Left = LeftValue;
                    }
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
                if (RightValuePrivate != value && value != null)
                {
                    SetProperty(ref RightValuePrivate, value);
                    Command.RightIsVariable = RightValue.StartsWith("{") && RightValue.EndsWith("}");
                    if (Command.RightIsVariable)
                    {
                        Command.Right = value.Substring(1, value.Length - 2);
                    }
                    else
                    {
                        Command.Right = value;
                    } 
                }
            }
        }

        public bool IsOperation
        {
            get
            {
                return IsOperationPrivate;
            }
            set
            {
                if (IsOperationPrivate != value)
                {
                    SetProperty(ref IsOperationPrivate, value);
                    Command.IsUnaryOperation = !value; 
                }
            }
        }

        public Operator Operator
        {
            get
            {
                return OperatorPrivate;
            }
            set
            {
                if (OperatorPrivate != value)
                {
                    SetProperty(ref OperatorPrivate, value);
                    Command.Operation = value;
                }
            }
        }

        public Visibility BooleanVariableVisibility
        {
            get
            {
                if (TargetVariable is BooleanVariable)
                {
                    return Visibility.Collapsed;
                }
                return Visibility.Visible;
            }
        }

        public SetVariableParametersViewModel(SetVariableCommand command)
        {
            Command = command;
            ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            TargetVariables = VariableBase.GetVarsSortedByTypeAndName();
            LeftValuePrivate = command.Left;
            RightValuePrivate = command.Right;
            TargetVariable = ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == command.TargetVariable);
            Operator = command.Operation;
            IsOperation = !command.IsUnaryOperation;
            Variables.CollectionChanged += Variables_CollectionChanged;
        }

        private void Variables_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("RightVariables");
        }

        public void UpdateTargetVariable(string newTargetVariable)
        {
            RaisePropertyChanged("Variables");
            RaisePropertyChanged("TargetVariables");
            VariableBase variableBase = Variables.Where((VariableBase v) => v.Name == newTargetVariable).FirstOrDefault();
            if (variableBase != null)
            {
                TargetVariable = null;
                TargetVariable = variableBase;
            }
        }
    }
}
