
using BioFoundry.LiquidHandler.Deck;
using BioFoundry.ApplicationManager;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Xml.Serialization;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.Base.Common;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Instruments;

namespace BioFoundry.LiquidHandler.Sequences
{
    [Serializable]
    public class Sequence : Command
    {
        private ProgramManager ProgramManagerPrivate;
        [XmlIgnore]
        public object SequenceStepLock = new object();
        private ObservableCollection<SequenceStep> StepsPrivate = new ObservableCollection<SequenceStep>();
        private string WorkcellProcessNamePrivate;
        private string NamePrivate;
        private string InstrumentNamePrivate;

        [XmlIgnore]
        public ProgramManager ProgramManager
        {
            get
            {
                if (this.ProgramManagerPrivate == null)
                    this.ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                return this.ProgramManagerPrivate;
            }
        }

        [XmlIgnore]
        public int CurrentStep
        {
            get
            {
                if (this.ProgramManager == null || this.ProgramManager.CurrentProgram == null)
                    return -1;
                this.ValidateStepVariable();
                return this.GetStepVariableValue();
            }
            set
            {
                if (this.ProgramManager == null || this.ProgramManager.CurrentProgram == null)
                    return;
                this.ValidateStepVariable();
                this.SetStepVariableValue(value);
            }
        }

        [XmlIgnore]
        public List<SequenceEvaluationRecord> Records { get; set; } = new List<SequenceEvaluationRecord>();

        public ObservableCollection<SequenceStep> Steps
        {
            get => this.StepsPrivate;
            set
            { 
                if (this.StepsPrivate == value)
                    return;
                this.UnhookCommands();
                this.StepsPrivate = value;
                this.HookupCommands();
                this.OnPropertyChanged(nameof(Steps));
            }
        }

        public string WorkcellProcessName
        {
            get => this.WorkcellProcessNamePrivate;
            set
            {
                if (!(this.WorkcellProcessNamePrivate != value))
                    return;
                this.WorkcellProcessNamePrivate = value;
                this.OnPropertyChanged(nameof(WorkcellProcessName));
            }
        }

        //public string Name
        //{
        //    get => this.NamePrivate;
        //    set
        //    {
        //        if (!(this.NamePrivate != value))
        //            return;
        //        this.NamePrivate = value;
        //        this.OnPropertyChanged(nameof(Name));
        //    }
        //}

        public string InstrumentName
        {
            get => this.InstrumentNamePrivate;
            set
            {
                if (!(this.InstrumentNamePrivate != value))
                    return;
                this.InstrumentNamePrivate = value;
                this.OnPropertyChanged(nameof(InstrumentName));
            }
        }

        [XmlIgnore]
        public virtual SequenceManager SequenceManager { get; set; }

        public Sequence()
        {
            this.Steps.CollectionChanged -= new NotifyCollectionChangedEventHandler(this.Steps_CollectionChanged);
            this.Steps.CollectionChanged += new NotifyCollectionChangedEventHandler(this.Steps_CollectionChanged);
        }

        public void Initialize(SequenceManager sequenceManager)
        {
            this.Records.Clear();
            WorkcellProcess workcellProcess = ((IEnumerable<WorkcellProcess>)this.ProgramManager.CurrentProgram.Assays).FirstOrDefault<WorkcellProcess>();
            if (workcellProcess != null && string.IsNullOrEmpty(this.WorkcellProcessName))
                this.WorkcellProcessName = ((Process)workcellProcess).Name;
            this.SequenceManager = sequenceManager;
            foreach (SequenceStep step in (Collection<SequenceStep>)this.Steps)
                step.Initialize(sequenceManager);
        }

        private void Steps_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            int sequenceNumber = 1;
            IEnumerableExtensions.ForEach<SequenceStep>((IEnumerable<SequenceStep>)this.Steps, (Action<SequenceStep>)(ss => ss.SequenceNumber = sequenceNumber++));
        }

        public void IncrementStep()
        {
            if (this.CurrentStep == this.Steps.Count)
                this.CurrentStep = 1;
            else
                ++this.CurrentStep;
            int currentStep = this.CurrentStep;
        }

        public void IncrementStepFrom(int fromStepNumber)
        {
            if (fromStepNumber < 1 || fromStepNumber > this.Steps.Count)
                throw new InvalidOperationException(string.Format("Sequence {0} could not increment step number as current step of {1} was out of the acceptable range of 1 to {2}", (object)this.Name, (object)fromStepNumber, (object)this.Steps.Count));
            this.CurrentStep = fromStepNumber;
            if (this.CurrentStep == this.Steps.Count)
                this.CurrentStep = 1;
            else
                ++this.CurrentStep;
            int currentStep = this.CurrentStep;
        }

        private string GetStepVariableName() => this.Name + " Current Step";

        public void ValidateStepVariable()
        {
            if (this.ProgramManager == null || this.ProgramManager.CurrentProgram == null || ((IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables).Any<VariableBase>((Func<VariableBase, bool>)(v => v.Name == this.GetStepVariableName())))
                return;
            Application.Current.Dispatcher.Invoke((Delegate)(() => this.ProgramManager.CurrentProgram.Variables.Add((VariableBase)new NumberVariable(this.GetStepVariableName(), true, (double)int.MinValue, (double)int.MaxValue, 1.0))));
        }

        private void SetStepVariableValue(int value)
        {
            if (this.ProgramManager == null || this.ProgramManager.CurrentProgram == null)
                return;
            if (!(((IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables).Where<VariableBase>((Func<VariableBase, bool>)(v => v.Name == this.GetStepVariableName())).FirstOrDefault<VariableBase>() is NumberVariable numberVariable))
                throw new InvalidOperationException("Liquid handler could not set step variable named '" + this.GetStepVariableName() + "' since the variable was not found");
            ((VariableBase)numberVariable).BaseValue = value.ToString();
        }

        private int GetStepVariableValue()
        {
            if (this.ProgramManager == null || this.ProgramManager.CurrentProgram == null)
                return -1;
            if (!(((IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables).Where<VariableBase>((Func<VariableBase, bool>)(v => v.Name == this.GetStepVariableName())).FirstOrDefault<VariableBase>() is NumberVariable numberVariable))
                throw new InvalidOperationException("Liquid handler could not set step variable named '" + this.GetStepVariableName() + "' since the variable was not found");
            return (int)((Variable<double>)numberVariable).GetValue();
        }

        public bool OwnsProcess(InstrumentProcess process) => this.Steps.Where<SequenceStep>((Func<SequenceStep, bool>)(s => s.MatchedWithProcess(process))).FirstOrDefault<SequenceStep>() != null;

        public ProcessStatus IsProcessReady(
          InstrumentProcess process,
          out string processStatusReason)
        {
            if (this.SequenceManager == null)
                throw new InvalidOperationException("Cannot check process status as Sequence Manager is null");
            int index1 = this.CurrentStep - 1;
            if (index1 < 0)
                index1 = 0;
            if (index1 >= this.Steps.Count)
            {
                processStatusReason = "This sequence is complete based on the current step.";
                return (ProcessStatus)1;
            }
            SequenceStep sequenceStep1 = this.Steps[index1];
            if (!(sequenceStep1 is MoveStep))
            {
                processStatusReason = "Current step for this sequence is not a move step.";
                return (ProcessStatus)1;
            }
            SequenceStep sequenceStep2 = sequenceStep1;
            int num1 = this.CurrentStep;
            int num2 = num1;
            while (!sequenceStep1.ShouldExecute())
            {
                if (num1 == this.Steps.Count)
                    num1 = 1;
                else
                    ++num1;
                int index2 = num1 - 1;
                sequenceStep1 = index2 >= 0 ? this.Steps[index2] : throw new InvalidOperationException("Sequence process ready evaluation failed: current step cannot be set below '1'");
                if (sequenceStep1 != sequenceStep2)
                {
                    if (!(sequenceStep1 is MoveStep) && sequenceStep1.ShouldExecute())
                        throw new InvalidOperationException(string.Format("Sequence '{0}' evaluated step number {1} to be optional and not to be used at this time. The next step that evaluated as ready to run was number {2}, but this is not a move step. Set step count variable to desired move step.", (object)this.Name, (object)num2, (object)num1));
                }
                else
                    break;
            }
            if (sequenceStep2 != sequenceStep1)
                this.CurrentStep = num1;
            if (sequenceStep1.MatchedWithProcess(process))
            {
                switch (sequenceStep1)
                {
                    case AddPlateStep _:
                        processStatusReason = "Next step in this sequence is an Add Plate step using the specified process. Next step is '" + this.CurrentStep.ToString() + "'";
                        return (ProcessStatus)0;
                    case RemovePlateStep _:
                        processStatusReason = "Next step in this sequence is a Remove Plate step using the specified process. Next step is '" + this.CurrentStep.ToString() + "'";
                        return (ProcessStatus)2;
                    default:
                        processStatusReason = "Next step in this sequence is not a movement, but does use the specified process. Next step is '" + this.CurrentStep.ToString() + "'";
                        return (ProcessStatus)1;
                }
            }
            else
            {
                processStatusReason = "Next step in this sequence does not use the specified process. Next step is '" + this.CurrentStep.ToString() + "'";
                return (ProcessStatus)1;
            }
        }

        public string GetNestVariableName(InstrumentProcess process)
        {
            int index1 = this.CurrentStep - 1;
            if (index1 < 0)
                index1 = 0;
            else if (index1 >= this.Steps.Count)
                throw new InvalidOperationException("The current step index is out of range. Current step must be between 1 and " + this.Steps.Count.ToString() + ". Current step is set to '" + this.CurrentStep.ToString() + "'");
            for (int index2 = index1; index2 >= 0; --index2)
            {
                SequenceStep step = this.Steps[index1];
                if (step.MatchedWithProcess(process) && step is MoveStep)
                    return (step as MoveStep).GetNestVariableName();
            }
            if (this.Steps.Any<SequenceStep>())
                return "Plate On " + this.Steps[0].InstrumentInstanceName;
            throw new InvalidOperationException("Sequence could not get nest variable name for plate process '" + process.PlateProcessName + "' process '" + ((Process)process).Name + "'");
        }

        public string GetNestVariableName(InstrumentProcess process, InstrumentProcess.NestVariableNameRequestContex context)
        {
            RemovePlateStep removePlateStep = null;
            //removePlateStep = (RemovePlateStep)null;
            if (context == InstrumentProcess.NestVariableNameRequestContex.LogProcessEnd || context == InstrumentProcess.NestVariableNameRequestContex.MoveFrom)
            {
                int currentStep = this.CurrentStep;
                List<SequenceStep> list = this.Steps.Where<SequenceStep>((Func<SequenceStep, bool>)(s => s is RemovePlateStep && s.TriggeringPlateProcess == process.PlateProcessName && s.TriggeringInstrumentProcess == ((Process)process).Name)).ToList<SequenceStep>();
                if (!(list.Where<SequenceStep>((Func<SequenceStep, bool>)(s => s is RemovePlateStep && (s as RemovePlateStep).SequenceNumber == currentStep)).FirstOrDefault<SequenceStep>() is RemovePlateStep))
                    removePlateStep = list.FirstOrDefault<SequenceStep>() as RemovePlateStep;
            }
            if (removePlateStep != null)
                return removePlateStep.GetNestVariableName();
            int currentStep1 = this.CurrentStep;
            List<SequenceStep> list1 = this.Steps.Where<SequenceStep>((Func<SequenceStep, bool>)(s => s is AddPlateStep && s.TriggeringPlateProcess == process.PlateProcessName && s.TriggeringInstrumentProcess == ((Process)process).Name)).ToList<SequenceStep>();
            if (!(list1.Where<SequenceStep>((Func<SequenceStep, bool>)(s => s is AddPlateStep && (s as AddPlateStep).SequenceNumber == currentStep1)).FirstOrDefault<SequenceStep>() is AddPlateStep addPlateStep))
                addPlateStep = list1.FirstOrDefault<SequenceStep>() as AddPlateStep;
            if (addPlateStep != null)
                return addPlateStep.GetNestVariableName();
            if (this.Steps.Any<SequenceStep>())
                return "Plate On " + this.Steps[0].InstrumentInstanceName;
            throw new InvalidOperationException("Sequence could not get nest variable name for plate process '" + process.PlateProcessName + "' process '" + ((Process)process).Name + "'");
        }

        internal void UpdateGUI()
        {
            foreach (SequenceStep step in (Collection<SequenceStep>)this.Steps)
                step.UpdateGUI();
        }

        public List<SequenceStep> GetNonMoveSteps()
        {
            int index = this.CurrentStep - 1;
            List<SequenceStep> nonMoveSteps = new List<SequenceStep>();
            for (; index >= 0 && index < this.Steps.Count && !this.Steps[index].IsExecutableMoveStep(); ++index)
            {
                if (!(this.Steps[index] is MoveStep) && this.Steps[index].ShouldExecute())
                    nonMoveSteps.Add(this.Steps[index]);
            }
            return nonMoveSteps;
        }

        public MoveStep GetMoveStep()
        {
            int index = this.CurrentStep - 1;
            if (index < 0 || index >= this.Steps.Count)
            {
                string[] strArray = new string[5]
                {
          "The current step index is out of range. Current step must be between 1 and ",
          null,
          null,
          null,
          null
                };
                int num = this.Steps.Count;
                strArray[1] = num.ToString();
                strArray[2] = ". Current step is set to '";
                num = this.CurrentStep;
                strArray[3] = num.ToString();
                strArray[4] = "'";
                throw new InvalidOperationException(string.Concat(strArray));
            }
            return this.Steps[index] is MoveStep ? this.Steps[index] as MoveStep : throw new InvalidOperationException("An add or remove plate step was expected, but the current step of '" + this.CurrentStep.ToString() + "' is not an add or remove plate step.");
        }

        private void UnhookCommands()
        {
            if (this.StepsPrivate == null)
                return;
            this.StepsPrivate.CollectionChanged -= new NotifyCollectionChangedEventHandler(this.CommandsPrivate_CollectionChanged);
            foreach (Command viewModel in (Collection<SequenceStep>)this.StepsPrivate)
                viewModel.PropertyChanged -= new PropertyChangedEventHandler(this.command_PropertyChanged);
        }

        private void command_PropertyChanged(object sender, PropertyChangedEventArgs e) => this.OnPropertyChanged("Command." + e.PropertyName);

        private void CommandsPrivate_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (Command newItem in (IEnumerable)e.NewItems)
                    newItem.PropertyChanged += new PropertyChangedEventHandler(this.command_PropertyChanged);
            }
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (Command oldItem in (IEnumerable)e.OldItems)
                    oldItem.PropertyChanged -= new PropertyChangedEventHandler(this.command_PropertyChanged);
            }
            this.OnPropertyChanged("Commands.Collection");
        }

        public void HookupCommands()
        {
            if (this.StepsPrivate == null)
                return;
            this.StepsPrivate.CollectionChanged += new NotifyCollectionChangedEventHandler(this.CommandsPrivate_CollectionChanged);
            foreach (SequenceStep sequenceStep in (Collection<SequenceStep>)this.StepsPrivate)
            {
                sequenceStep.PropertyChanged -= new PropertyChangedEventHandler(this.command_PropertyChanged);
                sequenceStep.PropertyChanged += new PropertyChangedEventHandler(this.command_PropertyChanged);
            }
        }

        public object GetDeckView(SequenceStep currentStep)
        {
            DeckState state = new DeckState();
            RuntimeDeckView2 deckView = new RuntimeDeckView2();
            SequenceBasedLiquidHandlerInstrument handlerInstrument = ((IEnumerable<Instrument>)this.ProgramManager.CurrentProgram.Instruments).FirstOrDefault<Instrument>((Func<Instrument, bool>)(i => i.InstanceName == this.InstrumentName)) as SequenceBasedLiquidHandlerInstrument;
            state.DeckViewModel.BuildNests(handlerInstrument.DeckLayout);
            deckView.DataContext = (object)state.DeckViewModel;
            foreach (SequenceStep step in (Collection<SequenceStep>)this.Steps)
            { 
               step.UpdateDeckState(state);
                if (step == currentStep)
                    return (object)deckView;
            }
            throw new InvalidOperationException("Get deck view did not find the current step");
        }

        public void CleanRecords()
        {
            for (int index = this.Records.Count - 1; index >= 0; --index)
            {
                if (!this.Records[index].Used)
                    this.Records.RemoveAt(index);
            }
        }
    }
}
