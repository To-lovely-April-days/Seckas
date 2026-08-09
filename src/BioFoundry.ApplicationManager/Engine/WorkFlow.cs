using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.Base.Common;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Serialization;
using ValidationError = BioFoundry.ApplicationManager.Validates.ValidationError;

namespace BioFoundry.ApplicationManager.Engine
{
    [Serializable]
    public abstract class WorkFlow : INotifyPropertyChanged, IValidatable, IDeletable   //, IVisitable
    {
        #region 属性字段
        public event PropertyChangedEventHandler PropertyChanged;
        public static Dictionary<Type, XmlSerializer> SerializerLookup = new Dictionary<Type, XmlSerializer>();

        private string _BackgroundImageLocation = string.Empty;
        [XmlAttribute]
        public virtual string BackgroundImageLocation
        {
            get
            {
                return _BackgroundImageLocation;
            }
            set
            {
                if (value != _BackgroundImageLocation)
                {
                 _BackgroundImageLocation =value;OnPropertyChanged();
                }
              
            }
        }

        private string _Guid;
        [XmlAttribute]
        public string Guid
        {
            get
            {
                if (string.IsNullOrEmpty(_Guid))
                {
                    _Guid = System.Guid.NewGuid().ToString();
                }

                return _Guid;
            }
            set
            {
                if ( _Guid != value)
                {
                    _Guid = value; OnPropertyChanged();
                } 
            }
        }

        private bool _CanBeExecutedOutOfSequence;
        [XmlAttribute]
        public bool CanBeExecutedOutOfSequence
        {
            get
            {
                return _CanBeExecutedOutOfSequence;
            }
            set
            {
                if (_CanBeExecutedOutOfSequence != value)
                {
                    _CanBeExecutedOutOfSequence = value; OnPropertyChanged();
                }
            }
        }

        [XmlAttribute]
        public virtual string Name { get; set; }

        [XmlAttribute]
        public virtual string ImageLocation { get; set; }

        private bool _HasBreakPointSet;
        [XmlAttribute]
        public virtual bool HasBreakPointSet
        {
            get
            {
                return _HasBreakPointSet;
            }
            set
            {
                if (_HasBreakPointSet != value)
                {
                    _HasBreakPointSet=value; OnPropertyChanged(); 
                    SetPauseCommand.RaiseCanExecuteChanged();
                    RemovePauseCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private bool _HaltOnError;
        [XmlAttribute]
        public virtual bool HaltOnError
        {
            get
            {
                return _HaltOnError;
            }
            set
            {
                if (_HaltOnError != value)
                {
                    _HaltOnError = value; OnPropertyChanged();
                } 
            }
        }

        private bool _PublishError;
        [XmlAttribute]
        public bool PublishError
        {
            get
            {
                return _PublishError;
            }
            set
            {
                if (_PublishError != value)
                {
                    _PublishError = value; OnPropertyChanged();
                } 
            }
        }

        private bool _MapErrorToVariable;
        [XmlAttribute]
        public virtual bool MapErrorToVariable
        {
            get
            {
                return _MapErrorToVariable;
            }
            set
            {
                if (_MapErrorToVariable != value)
                {
                    _MapErrorToVariable = value; OnPropertyChanged();
                }
            }
        }

        private string _MapErrorToVariableName;
        [XmlAttribute]
        public virtual string MapErrorToVariableName
        {
            get
            {
                return _MapErrorToVariableName;
            }
            set
            {
                if (_MapErrorToVariableName != value)
                {
                    _MapErrorToVariableName = value; OnPropertyChanged();
                }
            }
        }

        private bool _RunScriptOnError;
        [XmlAttribute]
        public virtual bool RunScriptOnError
        {
            get
            {
                return _RunScriptOnError;
            }
            set
            {
                if (_RunScriptOnError != value)
                {
                    _RunScriptOnError = value; OnPropertyChanged();
                }
            }
        }

        private bool _RunScriptOnComplete;
        [XmlAttribute]
        public virtual bool RunScriptOnComplete
        {
            get
            {
                return _RunScriptOnComplete;
            }
            set
            {
                if (_RunScriptOnComplete != value)
                {
                    _RunScriptOnComplete = value; OnPropertyChanged();
                }
            }
        }

        private string _ScriptToRunOnError;
        [XmlAttribute]
        public virtual string ScriptToRunOnError
        {
            get
            {
                return _ScriptToRunOnError;
            }
            set
            {
                if (_ScriptToRunOnError != value)
                {
                    _ScriptToRunOnError = value; OnPropertyChanged();
                }
            }
        }

        private bool _IsDisabled;
        [XmlAttribute]
        public virtual bool IsDisabled
        {
            get
            {
                return _IsDisabled;
            }
            set
            {
                if (_IsDisabled != value)
                {
                    _IsDisabled = value; OnPropertyChanged();
                    OnPropertyChanged("IsDisabledOrNotViable");
                }
            }
        }


        [XmlIgnore]
        protected bool IgnoreChanged { get; set; }

        private object _OutOfSequenceExecutionContext;
        [XmlIgnore]
        public object OutOfSequenceExecutionContext
        {
            get
            {
                return _OutOfSequenceExecutionContext;
            }
            set
            {
                if (_OutOfSequenceExecutionContext != value)
                {
                    _OutOfSequenceExecutionContext = value; OnPropertyChanged();
                }
            }
        }

        [XmlIgnore]
        protected List<string> ChangesToIgnore { get; set; }

        private string _Info;
        [XmlIgnore]
        public string Info
        {
            get
            {
                return _Info;
            }
            set
            {
                if (_Info != value)
                {
                    _Info = value; OnPropertyChanged();
                }
            }
        }


        [XmlIgnore]
        public virtual bool IsAsyncronous
        {
            get
            {
                return false;
            }
            set
            {
                throw new InvalidOperationException("Can not set property IsAsyncronous on object");
            }
        }

        [XmlIgnore]
        public virtual bool AllowAsync
        {
            get
            {
                return false;
            }
            set
            {
                throw new InvalidOperationException("Can not set property AllowAsync on object");
            }
        }

        [XmlIgnore]
        public bool IsSimulatable { get; set; }

        [XmlIgnore]
        public string Description => ToString();

        private bool _IsActive;
        [XmlIgnore]
        public bool IsActive
        {
            get
            {
                return _IsActive;
            }
            set
            {
                if (_IsActive != value)
                {
                    _IsActive = value; OnPropertyChanged();
                }
            }
        }

        private bool _IsInError;
        [XmlIgnore]
        public bool IsInError
        {
            get
            {
                return _IsInError;
            }
            set
            {
                if (_IsInError != value)
                {
                    _IsInError = value; OnPropertyChanged();
                }
            }
        }

        [XmlIgnore]
        public WorkFlow Parent { get; set; }

        private double _Scale = 1.0;
        [XmlAttribute]
        public double Scale
        {
            get
            {
                return _Scale;
            }
            set
            {
                if (_Scale != value)
                {
                    _Scale = value; OnPropertyChanged();
                }
            }
        }

        [XmlIgnore]
        public virtual double PaletteIndex { get; set; }

        [XmlIgnore]
        public virtual bool IsDisabledOrNotViable => IsDisabled;


        private bool _SelectedForCloning;
        [XmlIgnore]
        public bool WasSelectedBeforeCloneing => _SelectedForCloning;
        [XmlAttribute("sfc")]
        public bool SelectedForCloning
        {
            get
            {
                if (this is ISelectable)
                {
                    return (this as ISelectable).IsSelected;
                }

                return _SelectedForCloning;
            }
            set
            {
                _SelectedForCloning = value;
            }
        }

        private ProgramManager _ProgramManager;
        [XmlIgnore]
        public ProgramManager ProgramManager
        {
            get
            {
                if (_ProgramManager == null)
                {
                    _ProgramManager = BootStrapper.GetInstance<ProgramManager>();
                }

                return _ProgramManager;
            }
        }

        private bool _SkipLogging;
        public bool SkipLogging
        {
            get
            {
                return _SkipLogging;
            }
            set
            {
                if (_SkipLogging != value)
                {
                    _SkipLogging = value; OnPropertyChanged();
                }
            }
        }

        [XmlIgnore]
        public bool Loaded { get; set; }


        [XmlIgnore]
        public XRelayCommand DeleteCommand { get; private set; }
        [XmlIgnore]
        public XRelayCommand SetPauseCommand { get; private set; }
        [XmlIgnore]
        public XRelayCommand RemovePauseCommand { get; private set; }
        [XmlIgnore]
        public XRelayCommand ExecuteFromContextMenu { get; set; }
        [XmlIgnore]
        public XRelayCommand IgnoreErrorCommand { get; set; }
        [XmlIgnore]
        public XRelayCommand ZoomTo100Percent { get; private set; }
        [XmlIgnore]
        public XRelayCommand Enable { get; protected set; }
        [XmlIgnore]
        public XRelayCommand Disable { get; private set; } 
        #endregion
         
        private event EventHandler _ChangedHandler; 
        public event EventHandler Changed
        {
            add
            {
                if (!IgnoreChanged)
                {
                    _ChangedHandler += value;
                }
            }
            remove
            {
                if (!IgnoreChanged)
                {
                    _ChangedHandler -= value;
                }
            }
        }
         

        public WorkFlow(bool ignoreChange = false)
        {
            IgnoreChanged = ignoreChange;
            CanBeExecutedOutOfSequence = false;
            ChangesToIgnore = new List<string> { "IsSelected", "IsActive", "Loaded" };
        
            DeleteCommand = new XRelayCommand(delegate
            {
                if (CanDelete())
                {
                    SelectionManager selection = BootStrapper.GetInstance<SelectionManager>();
                    if (selection.CurrentlySelectedItems.Contains(this))
                    {
                        selection.DeleteAllSelected();
                    }
                    else
                    {
                        Delete();
                    }
                }
            }, ( ) => CanDelete());
         
            SetPauseCommand = new XRelayCommand(delegate
            {
                HasBreakPointSet = true;
            }, ( ) => !HasBreakPointSet);
          
            RemovePauseCommand = new XRelayCommand(delegate
            {
                HasBreakPointSet = false;
            }, ( ) => HasBreakPointSet);
         
            ZoomTo100Percent = new XRelayCommand(delegate
            {
                Scale = 1.0;
            });
          
            Enable = new XRelayCommand(delegate
            {
                SelectionManager instance2 = BootStrapper.GetInstance<SelectionManager>();
                if (instance2.CurrentlySelectedItems.Contains(this))
                {
                    foreach (WorkFlow item in instance2.CurrentlySelectedItems.Where((object w) => w is WorkFlow).Cast<WorkFlow>())
                    {
                        item.IsDisabled = false;
                    }
                }

                IsDisabled = false;
            }, () => (ProgramManager.CurrentProgram == null || ProgramManager.CurrentProgram.UIEnabled) && IsDisabled);
        
            Disable = new XRelayCommand(delegate
            {
                SelectionManager instance = BootStrapper.GetInstance<SelectionManager>();
                if (instance.CurrentlySelectedItems.Contains(this))
                {
                    foreach (WorkFlow item2 in instance.CurrentlySelectedItems.Where((object w) => w is WorkFlow).Cast<WorkFlow>())
                    {
                        item2.IsDisabled = true;
                    }
                }

                IsDisabled = true;
            }, () => (ProgramManager.CurrentProgram == null || ProgramManager.CurrentProgram.UIEnabled) && !IsDisabled);
          
            ExecuteFromContextMenu = new XRelayCommand(delegate
            {
            }, () => false);
         
            IsSimulatable = false;
            HaltOnError = true;
        }

        public virtual bool Operate(WorkFlowEngine engine)
        {
            throw new NotImplementedException();
        }

        public virtual bool StepBack(WorkFlowEngine engine)
        {
            return false;
        }

        public virtual void Initialize()
        {
        }

        public virtual void Delete()
        {
            if (CanDelete())
            {
                Log.LogProgramChange("Delete workflow: " + GetNameWithLineage());
                Parent.Remove(this);
            }
        }

        public virtual bool CanDelete()
        {
            if (ProgramManager.CurrentProgram != null && !ProgramManager.CurrentProgram.UIEnabled)
            {
                return false;
            }

            if (Parent != null)
            {
                return true;
            }

            return false;
        }

        public virtual void OnLoaded()
        {
            Loaded = true;
        }

        protected virtual void OnPropertyChanged([CallerMemberName]string propertyName="")
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }

            if (!ChangesToIgnore.Contains(propertyName))
            {
                OnChanged();
            }

            switch (propertyName)
            {
                case "Command.IsDisabled":
                case "Command.HasBreakPointSet":
                case "IsDisabled":
                case "HasBreakPointSet":
                    if (ProgramManager.CurrentProgram == null || !ProgramManager.CurrentProgram.IsRunning)
                    {
                        break;
                    }

                    foreach (Procedure procedure in ProgramManager.CurrentProgram.Procedures)
                    {
                        procedure.PromptForSaveAfterRun = true;
                    }

                    break;
            }
        }

        public abstract IEnumerable<WorkFlow> GetChildren();

        public IEnumerable<WorkFlow> GetChildrenRecursive()
        {
            foreach (WorkFlow child in GetChildren())
            {
                yield return child;
                foreach (WorkFlow item in child.GetChildrenRecursive())
                {
                    yield return item;
                }
            }
        }

        public virtual WorkFlow Create()
        {
            throw new NotImplementedException();
        }

        private XmlSerializer GetSerializer()
        {
            Type type = GetType();
            if (SerializerLookup.TryGetValue(type, out var value))
            {
                return value;
            }

            value = new XmlSerializer(type, ProgramManager.CurrentProgram.KnownTypes);
            SerializerLookup.Add(type, value);
            return value;
        }

        public virtual WorkFlow Clone()
        {
            XmlSerializer serializer = GetSerializer();
            string s;
            using (StringWriter stringWriter = new StringWriter())
            {
                serializer.Serialize(stringWriter, this);
                s = stringWriter.ToString();
            }

            using StringReader textReader = new StringReader(s);
            WorkFlow obj = (WorkFlow)serializer.Deserialize(textReader);
            obj.OnLoaded();
            return obj;
        }

        public virtual void Remove(WorkFlow child)
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return Name;
        }

        public virtual void RequestStop()
        {
        }

        protected virtual void OnChanged()
        {
            if (this._ChangedHandler != null)
            {
                this._ChangedHandler(this, EventArgs.Empty);
            }
        }

        public virtual bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            _ = IsDisabled;
            return true;
        }

        public virtual void RenameVariableReferences(string oldName, string newName)
        {
            if (!string.IsNullOrEmpty(MapErrorToVariableName))
            {
                MapErrorToVariableName = MapErrorToVariableName.Replace(oldName, newName);
            }
        }

        public virtual bool ContainsText(string text)
        {
            if (Name.ContainsAnyCase(text) || Description.ContainsAnyCase(text) || MapErrorToVariableName.ContainsAnyCase(text) || ScriptToRunOnError.ContainsAnyCase(text))
            {
                return true;
            }

            return false;
        }

        public virtual void LogChange(string property, object oldValue, object newValue)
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

        public virtual void Terminate()
        {
        }

        public virtual void CheckViability()
        {
            foreach (WorkFlow child in GetChildren())
            {
                child.CheckViability();
            }
        }

        //public void Accept(IVisitor visitor)
        //{
        //    visitor.Visit(this);
        //    foreach (WorkFlow child in GetChildren())
        //    {
        //        child.Accept(visitor);
        //    }
        //}

        public void LogWorkflowTrace(string text)
        {
            if (!SkipLogging)
            {
                Log.Trace(Guid + " - " + Name + " - " + text);
            }
        }

        public virtual string GetNameWithLineage()
        {
            string text = Name;
            if (string.IsNullOrEmpty(text))
            {
                text = "";
            }

            WorkFlow workflow = this;
            for (WorkFlow parent = Parent; parent != null; parent = parent.Parent)
            {
                text = parent.Name + " - " + text;
                workflow = parent;
            }

            if (workflow != null)
            {
                Procedure procedure = BootStrapCache.ProgramManager.CurrentProgram.Procedures.FirstOrDefault((Procedure p) => p.WorkFlow == workflow);
                if (procedure != null)
                {
                    text = procedure.Title + (string.IsNullOrEmpty(text) ? text : (" - " + text));
                }
            }

            return text;
        }
    }
}
