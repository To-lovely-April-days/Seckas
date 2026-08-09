using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Managers;

namespace BioFoundry.ApplicationManager.Engine
{
    [Serializable]
    [Export(typeof(WorkFlow))]
    public class CallProcedureWorkflow : WorkFlow, ISelectable, IViewable, IDoubleClickable
    { 
        private DocumentManager DocumentManager; 
        private bool HasCalled;

        private string _ProcedureName;
        [XmlAttribute]
        public string ProcedureName
        {
            get
            {
                return _ProcedureName;
            }
            set
            {
                if (_ProcedureName != value)
                {
                    _ProcedureName=value;OnPropertyChanged();
                    OnPropertyChanged("Description");
                }
            }
        }
         
        private bool _ShowVariables;
        [XmlAttribute]
        public bool ShowVariables
        {
            get
            {
                return _ShowVariables;
            }
            set
            {
                if (_ShowVariables != value)
                {
                    _ShowVariables = value; OnPropertyChanged();
                    OnPropertyChanged("AllProcedureNames");
                }
            }
        }
         
        private IMessagingService _MessagingService;
        [XmlIgnore]
        public IMessagingService MessagingService
        {
            get
            {
                if (_MessagingService == null)
                {
                    _MessagingService = BootStrapper.GetInstance<IMessagingService>();
                }
                return _MessagingService;
            }
        }

        public IEnumerable<string> AllProcedureNames
        {
            get
            {
                List<Procedure> source = new List<Procedure>(base.ProgramManager.CurrentProgram.Procedures.Where((Procedure p) => !p.IsStartupProcedure));
                if (!ShowVariables)
                {
                    return source.Select((Procedure p) => p.Title);
                }
                return source.Select((Procedure p) => p.Title).Concat(from v in base.ProgramManager.CurrentProgram.Variables
                                                                      where v is StringVariable
                                                                      select "{" + v.Name + "}");
            }
        }

        private bool _IsSelected;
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

        public CallProcedureWorkflow()
        {
            ProcedureName = "";
            PaletteIndex = 2.0;
            ImageLocation = "pack://application:,,,/BioFoundry.ApplicationManager;component/Images/procedure.png";
            Name = "Run Procedure";
            base.Info = "Select a procedure to execute at this point. The program will resume here after the procedure is completed or exited.";
        }

        public override bool Operate(WorkFlowEngine engine)
        {
            if (DocumentManager == null)
            {
                DocumentManager = BootStrapper.GetInstance<DocumentManager>();
            }
            Log.WriteLine(EventType.Operation, this, "Procedure: " + ProcedureName);
            if (HasCalled)
            {
                Procedure procedure = base.ProgramManager.ProcedureStack.Pop();
                MessagingService.SafePublish(new ProcedureCompleteMessage(this, procedure.FileName, Clock.Get().Now));
                if (base.ProgramManager.ProcedureStack.Count > 0 && !base.ProgramManager.CurrentProgram.DisableAutoScroll)
                {
                    Procedure procedure2 = base.ProgramManager.ProcedureStack.Peek();
                    if (base.ProgramManager.CurrentProgram.ShowSchedulerTrace || !(procedure2.Title == "Scheduler Trace"))
                    {
                        DocumentManager.OpenDocument(procedure2);
                        foreach (Instrument instrument in base.ProgramManager.CurrentProgram.Instruments)
                        {
                            instrument.UpdatePlatesOnNest();
                        }
                    }
                }
                if (base.ProgramManager.ProcedureStack.Count > 0)
                {
                    Procedure procedure3 = base.ProgramManager.ProcedureStack.Peek();
                    if (!base.SkipLogging)
                    {
                        Log.LogWorkflow(procedure.Title, procedure.Title, "Leaving Procedure " + procedure.Title);
                        Log.LogWorkflow(procedure3.Title, procedure3.Title, "Entering Procedure " + procedure3.Title);
                    }
                }
                HasCalled = false;
                return false;
            }
            Procedure procedure4 = base.ProgramManager.CurrentProgram.Procedures.Where((Procedure p) => p.Title == ProcedureName).FirstOrDefault();
            if (procedure4 == null)
            {
                string name = (from v in base.ProgramManager.CurrentProgram.Variables
                               where ProcedureName == "{" + v.Name + "}"
                               select v.BaseValue).FirstOrDefault();
                procedure4 = base.ProgramManager.CurrentProgram.Procedures.Where((Procedure p) => p.Title == name).FirstOrDefault();
                if (procedure4 == null)
                {
                    throw new InvalidOperationException("Could not find procedure named " + ProcedureName);
                }
            }
            procedure4.WorkFlow.Initialize();
            if (base.ProgramManager.ProcedureStack.Contains(procedure4))
            {
                throw new InvalidOperationException("Recursive call to a procedure that is already running cannot be made.");
            }
            base.ProgramManager.ProcedureStack.Push(procedure4);
            MessagingService.SafePublish(new ProcedureStartMessage(this, procedure4.FileName, Clock.Get().Now));
            foreach (Procedure procedure5 in base.ProgramManager.CurrentProgram.Procedures)
            {
                procedure5.IsActive = false;
            }
            procedure4.IsActive = true;
            if (!base.ProgramManager.CurrentProgram.DisableAutoScroll && (base.ProgramManager.CurrentProgram.ShowSchedulerTrace || !(procedure4.Title == "Scheduler Trace")))
            {
                DocumentManager.OpenDocument(procedure4);
            }
            HasCalled = true;
            engine.Push(procedure4.WorkFlow);
            return true;
        }

        public override void Initialize()
        {
            HasCalled = false;
            base.Initialize();
        }

        public override bool StepBack(WorkFlowEngine engine)
        {
            Initialize();
            try
            {
                if (base.ProgramManager.ProcedureStack.Peek() == base.ProgramManager.CurrentProgram.Procedures.FirstOrDefault((Procedure p) => p.Title == ProcedureName))
                {
                    base.ProgramManager.ProcedureStack.Pop();
                }
                Procedure procedure = base.ProgramManager.ProcedureStack.Peek();
                foreach (Procedure procedure2 in base.ProgramManager.CurrentProgram.Procedures)
                {
                    procedure2.IsActive = false;
                }
                procedure.IsActive = true;
                DocumentManager.OpenDocument(procedure);
            }
            catch
            {
            }
            return false;
        }

        public override WorkFlow Create()
        {
            return new CallProcedureWorkflow();
        }

        public override WorkFlow Clone()
        {
            CallProcedureWorkflow callProcedureWorkflow = new CallProcedureWorkflow();
            callProcedureWorkflow.ProcedureName = ProcedureName;
            callProcedureWorkflow.IsDisabled = IsDisabled;
            callProcedureWorkflow.ShowVariables = ShowVariables;
            callProcedureWorkflow.OnLoaded();
            return callProcedureWorkflow;
        }

        public object GetView(ViewContext context)
        {
            switch (context)
            {
                case ViewContext.Properties:
                    {
                        CallProcedurePropertyView propertiesView = new CallProcedurePropertyView
                        {
                            DataContext = this
                        };
                        if (string.IsNullOrEmpty(ProcedureName))
                        {
                            ProcedureName = AllProcedureNames.FirstOrDefault();
                        }
                        AdvancedCommandPropertiesView advancedPropertiesView = new AdvancedCommandPropertiesView
                        {
                            DataContext = this
                        };
                        return new WorkFlowPropertiesTabControlView(propertiesView, advancedPropertiesView, null, this);
                    }
                default:
                    return Name;
            }
        }

        public void OnDoubleClick()
        {
            if (DocumentManager == null)
            {
                DocumentManager = BootStrapper.GetInstance<DocumentManager>();
            }
            Procedure procedure = base.ProgramManager.CurrentProgram.Procedures.Where((Procedure p) => p.Title == ProcedureName).FirstOrDefault();
            if (procedure != null)
            {
                DocumentManager.OpenDocument(procedure);
            }
            else
            {
                if (!string.IsNullOrEmpty(ProcedureName) || System.Windows.MessageBox.Show("No procedure has been selected, or procedure does not exist. Create a new procedure?", "Create Procedure?", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                {
                    return;
                }
                Procedure[] array = base.ProgramManager.CurrentProgram.Procedures.ToArray();
                base.ProgramManager.NewProcedureCommand.Execute();
                Procedure[] afterProcedures = base.ProgramManager.CurrentProgram.Procedures.ToArray();
                if (array.Length < afterProcedures.Length)
                {
                    Procedure procedure2 = afterProcedures.FirstOrDefault((Procedure p) => !afterProcedures.Contains(p));
                    if (procedure2 != null)
                    {
                        ProcedureName = procedure2.Title;
                        DocumentManager.OpenDocument(procedure2);
                    }
                }
            }
        }

        public override IEnumerable<WorkFlow> GetChildren()
        {
            return new WorkFlow[0];
        }

        public override string ToString()
        {
            return ProcedureName;
        }

        public override bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            if (IsDisabled)
            {
                return true;
            }
            if (string.IsNullOrEmpty(ProcedureName) || (!program.Procedures.Any((Procedure p) => p.Title == ProcedureName) && !program.Variables.Any((VariableBase v) => v is StringVariable && "{" + v.Name + "}" == ProcedureName)))
            {
                errors.Add(new ValidationError("Please select a valid procedure to run.", this));
                return false;
            }
            return true;
        }
    }
}
 