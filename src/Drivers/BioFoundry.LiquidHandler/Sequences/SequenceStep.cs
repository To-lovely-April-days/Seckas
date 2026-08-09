
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Xml.Serialization;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class SequenceStep : Command
    {
        private ProgramManager ProgramManagerPrivate;
        [XmlElement]
        private VariableEvaluation EvaluationPrivate;
        private bool IsConditionalPrivate;
        private string TriggeringPlateProcessPrivate;
        private string TriggeringInstrumentProcessPrivate;
        private string InstrumentInstanceNamePrivate;
        private int SequenceNumberPrivate;

        public ProgramManager ProgramManager
        {
            get
            {
                if (this.ProgramManagerPrivate == null)
                    this.ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                return this.ProgramManagerPrivate;
            }
        }

        public VariableEvaluation Evaluation
        {
            get => this.EvaluationPrivate;
            set
            {
                this.EvaluationPrivate = value;
                this.InitializeEvaluation();
            }
        }

        [XmlIgnore]
        public object GetEvaluationView
        {
            get
            {
                if (this.Evaluation == null)
                    this.Evaluation = new VariableEvaluation();
                EvaluationParametersView2 getEvaluationView = new EvaluationParametersView2();
                getEvaluationView.DataContext = (object)new VariableEvaluationParametersViewModel(this.Evaluation);
                return (object)getEvaluationView;
            }
        }

        public bool IsExecutableMoveStep() => this is MoveStep && this.ShouldExecute();

        public bool IsConditional
        {
            get => this.IsConditionalPrivate;
            set
            {
                if (this.IsConditionalPrivate == value)
                    return;
                this.IsConditionalPrivate = value;
                this.OnPropertyChanged(nameof(IsConditional));
            }
        }

        protected bool IgnoreChanged { get; set; }

        public string TriggeringPlateProcess
        {
            get => this.TriggeringPlateProcessPrivate;
            set
            {
                if (!(this.TriggeringPlateProcessPrivate != value))
                    return;
                this.TriggeringPlateProcessPrivate = value;
                this.OnPropertyChanged(nameof(TriggeringPlateProcess));
                this.OnPropertyChanged("InstrumentProcesses");
                if (this.SequenceManager != null)
                    this.SequenceManager.UpdateGUI();
                if (string.IsNullOrEmpty(this.TriggeringInstrumentProcess) && !string.IsNullOrEmpty(this.TriggeringPlateProcess))
                    this.TriggeringInstrumentProcess = this.InstrumentProcesses.FirstOrDefault<string>();
            }
        }

        public string TriggeringInstrumentProcess
        {
            get => this.TriggeringInstrumentProcessPrivate;
            set
            {
                if (!(this.TriggeringInstrumentProcessPrivate != value))
                    return;
                this.TriggeringInstrumentProcessPrivate = value;
                this.OnPropertyChanged(nameof(TriggeringInstrumentProcess));
            }
        }

        public string InstrumentInstanceName
        {
            get => this.InstrumentInstanceNamePrivate;
            set
            {
                if (!(this.InstrumentInstanceNamePrivate != value))
                    return;
                this.InstrumentInstanceNamePrivate = value;
                this.OnPropertyChanged(nameof(InstrumentInstanceName));
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> PlateProcesses
        {
            get
            {
                if (this.ProgramManager.CurrentProgram != null && this.SequenceManager != null && this.SequenceManager.SequenceEditorViewModel != null && this.SequenceManager.SequenceEditorViewModel.SelectedSequence != null && !string.IsNullOrWhiteSpace(this.SequenceManager.SequenceEditorViewModel.SelectedSequence.WorkcellProcessName))
                {
                    WorkcellProcess workcellProcess = ((IEnumerable<WorkcellProcess>)this.ProgramManager.CurrentProgram.Assays).Where<WorkcellProcess>((Func<WorkcellProcess, bool>)(a => ((Process)a).Name == this.SequenceManager.SequenceEditorViewModel.SelectedSequence.WorkcellProcessName)).FirstOrDefault<WorkcellProcess>();
                    if (workcellProcess != null)
                        return new ObservableCollection<string>(((IEnumerable<Process>)((Process)workcellProcess).SubProcesses).Select<Process, string>((Func<Process, string>)(p => p.Name)));
                }
                return new ObservableCollection<string>();
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> InstrumentProcesses
        {
            get
            {
                if (this.ProgramManager.CurrentProgram != null && this.SequenceManager != null && this.SequenceManager.SequenceEditorViewModel != null && this.SequenceManager.SequenceEditorViewModel.SelectedSequence != null && !string.IsNullOrWhiteSpace(this.SequenceManager.SequenceEditorViewModel.SelectedSequence.WorkcellProcessName))
                {
                    WorkcellProcess workcellProcess = ((IEnumerable<WorkcellProcess>)this.ProgramManager.CurrentProgram.Assays).Where<WorkcellProcess>((Func<WorkcellProcess, bool>)(a => ((Process)a).Name == this.SequenceManager.SequenceEditorViewModel.SelectedSequence.WorkcellProcessName)).FirstOrDefault<WorkcellProcess>();
                    if (workcellProcess != null && this.SequenceManager != null && this.SequenceManager.SequenceEditorViewModel != null && this.SequenceManager.SequenceEditorViewModel.SelectedCommand != null && ((IEnumerable<Process>)((Process)workcellProcess).SubProcesses).Where<Process>((Func<Process, bool>)(p => p.Name == this.SequenceManager.SequenceEditorViewModel.SelectedCommand.TriggeringPlateProcess)).FirstOrDefault<Process>() is PlateProcess plateProcess)
                        return new ObservableCollection<string>(((IEnumerable<InstrumentProcess>)plateProcess.GetAllInstrumentProcesses()).Where<InstrumentProcess>((Func<InstrumentProcess, bool>)(ip => ip.InstrumentInstanceName == this.InstrumentInstanceName)).Select<InstrumentProcess, string>((Func<InstrumentProcess, string>)(ip => ((Process)ip).Name)));
                }
                return new ObservableCollection<string>();
            }
        }

        public virtual string Name => ((object)this).ToString();

        public virtual string GenericDescription => string.Empty;

        public virtual string SpecificDescription => string.Empty;

        public int SequenceNumber
        {
            get => this.SequenceNumberPrivate;
            set
            {
                if (this.SequenceNumberPrivate == value)
                    return;
                this.SequenceNumberPrivate = value;
                this.OnPropertyChanged(nameof(SequenceNumber));
            }
        }

        public string HelpText { get; set; }

        [XmlIgnore]
        public virtual SequenceManager SequenceManager { get; set; }

        [XmlIgnore]
        public object PropertiesView => this.GetPropertiesView(this.SequenceManager);

        [XmlIgnore]
        public object DeckView => this.GetDeckView(this.SequenceManager);

        public SequenceStep() => this.Evaluation = new VariableEvaluation();

        public virtual void OnSkip()
        {
        }

        public bool MatchedWithProcess(InstrumentProcess process) => this.TriggeringPlateProcess == process.PlateProcessName && this.TriggeringInstrumentProcess == ((Process)process).Name;

        public virtual SequenceStep Clone() => throw new NotImplementedException("Clone has been called on the base implementation of Sequence Step, but must be overridden");

        public virtual SequenceStep CreateNew()
        {
            SequenceStep instance = (SequenceStep)Activator.CreateInstance(((object)this).GetType());
            instance.HelpText = this.HelpText;
            return instance;
        }

        public virtual void Initialize(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            if (!string.IsNullOrWhiteSpace(this.InstrumentInstanceName) || this.SequenceManager == null)
                return;
            this.InstrumentInstanceName = this.SequenceManager.Instrument.InstanceName;
        }

        public virtual object GetPropertiesView(SequenceManager sequenceManager) => (object)((object)this).ToString();

        public virtual object GetDeckView(SequenceManager sequenceManager)
        {
            try
            {
                return sequenceManager.GetDeckView(this);
            }
            catch (Exception ex)
            {
                Log.LogException(ex, "Sequence Step error getting deck view");
                return (object)null;
            }
        }

        public void UpdateGUI()
        {
            this.OnPropertyChanged("SpecificDescription");
            this.OnPropertyChanged("DeckView");
        }

        private void InitializeEvaluation()
        {
            this.OnPropertyChanged("Evaluation");
            if (this.IgnoreChanged)
                return;
            ((Evaluation)this.Evaluation).PropertyChanged += (PropertyChangedEventHandler)((s, e) => this.OnPropertyChanged("Evaluation." + e.PropertyName));
            ((Evaluation)this.Evaluation).PropertyChanged -= (PropertyChangedEventHandler)((s, e) => this.OnPropertyChanged("Description"));
            ((Evaluation)this.Evaluation).PropertyChanged += (PropertyChangedEventHandler)((s, e) => this.OnPropertyChanged("Description"));
        }

        public virtual bool ShouldExecute() => !this.IsConditional || ((Evaluation)this.Evaluation).Evaluate(this.ProgramManager.CurrentProgram.Parameters);

        public virtual void UpdateDeckState(DeckState state)
        {
        }

        public virtual void ExecuteStep(
          SequenceManager sequenceManager,
          string sequenceName,
          bool isContinueAfterError,
          bool simulate,
          Program currentProgram,
          SequenceBasedLiquidHandlerInstrument instrument)
        {
            throw new NotImplementedException();
        }
    }
}
